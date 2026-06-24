# Documentação Técnica — GestaoAtivos

> Material de apoio para apresentar a arquitetura e as decisões de desenvolvimento ao time. Cobre backend (.NET 8) e frontend (React + TypeScript).

## 1. Visão geral

Aplicação de gestão de carteira de investimentos (ações e fundos imobiliários, modelo B3). Permite cadastrar ativos, registrar operações de compra/venda, lançar dividendos/proventos e acompanhar a carteira consolidada através de um dashboard e um painel analítico.

**Stack:**

| Camada | Tecnologia |
|---|---|
| Backend | .NET 8, ASP.NET Core Web API |
| ORM | Entity Framework Core 8 + Npgsql (PostgreSQL) |
| Validação | FluentValidation |
| Testes | xUnit + Moq + FluentAssertions |
| Frontend | React 19 + TypeScript, Vite |
| UI | MUI (Material UI) v9 + `@mui/x-charts` |
| HTTP client | Axios |
| Roteamento | React Router v7 |
| Integração externa | Brapi (cotações de mercado) |

## 2. Arquitetura em camadas (backend)

```
GestaoAtivos.Dominio        → entidades, regras de negócio, exceções, contratos de repositório
GestaoAtivos.Aplicacao      → casos de uso (orquestração), DTOs, validadores
GestaoAtivos.Infraestrutura → EF Core, repositórios concretos, migrations, integrações externas
GestaoAtivos.API            → Controllers, middleware, configuração de DI, Swagger
GestaoAtivos.Testes         → testes de unidade (domínio + aplicação)
```

Fluxo de uma requisição:

```
Controller → UseCase (Aplicacao) → Entidade de Domínio (regra de negócio) → Repositório (Infraestrutura) → PostgreSQL
```

Cada camada só conhece a camada abaixo dela (API depende de Aplicacao e Infraestrutura; Aplicacao depende de Dominio; Dominio não depende de nada). Isso é Clean Architecture / DDD "light": o domínio é o centro, isolado de frameworks.

## 3. Padrão de Use Case

Todo caso de uso implementa a interface genérica:

```csharp
// GestaoAtivos.Aplicacao/Comum/ICasoDeUso.cs
public interface ICasoDeUso<TEntrada, TSaida>
{
    Task<TSaida> ExecutarAsync(TEntrada entrada, CancellationToken cancellationToken = default);
}
```

Cada feature vive em sua própria pasta com Interface + Implementação + Validador + (Comando/DTO), por exemplo:

```
Aplicacao/Ativos/Cadastrar/
  ICadastrarAtivoUsoCase.cs
  CadastrarAtivoUsoCase.cs
  CadastrarAtivoComando.cs      (record — entrada imutável)
  CadastrarAtivoValidador.cs    (FluentValidation)
```

Convenções:
- Comandos são `record`s imutáveis.
- UseCases retornam DTOs (nunca entidades de domínio direto), para não acoplar a API ao modelo interno.
- Erros são **exceções**, não um padrão `Result<T>`/Either. Ver seção 5.
- Injeção via construtor (repositórios e serviços de domínio).

Exemplo real (`RegistrarCompraUsoCase`): busca o ativo, cria a operação via factory method da entidade (`Operacao.CriarCompra(...)`), busca ou cria a posição consolidada do ativo e aplica a compra (`PosicaoAtivo.AplicarCompra(...)`), persiste e retorna o DTO.

## 4. Domínio (DDD)

As entidades não são DTOs anêmicos — concentram a regra de negócio.

- `EntidadeBase`: `Id` (Guid), `CriadoEm`, `AtualizadoEm`, todos com setter privado.
- Construtores privados/validados + **factory methods estáticos** quando a criação tem mais de uma forma válida (ex.: `Operacao.CriarCompra(...)` vs `Operacao.CriarVenda(...)`).
- Métodos de comportamento em vez de setters públicos (ex.: `PosicaoAtivo.AplicarCompra(...)`, `AplicarVenda(...)`).
- Toda regra inválida lança `DominioExcecao` (ou subclasse) — a validação acontece dentro da própria entidade, não em um service externo.

**Exemplo central — custo médio ponderado (`PosicaoAtivo`):**

```csharp
public void AplicarCompra(decimal quantidade, decimal precoUnitario)
{
    ValidarQuantidade(quantidade);
    ValidarPreco(precoUnitario);
    var novaQuantidadeTotal = QuantidadeTotal + quantidade;
    CustoMedio = (QuantidadeTotal * CustoMedio + quantidade * precoUnitario) / novaQuantidadeTotal;
    QuantidadeTotal = novaQuantidadeTotal;
    MarcarComoAtualizado();
}

public void AplicarVenda(decimal quantidade)
{
    ValidarQuantidade(quantidade);
    if (quantidade > QuantidadeTotal)
        throw new OperacaoInvalidaExcecao($"Quantidade vendida ({quantidade}) é maior que a quantidade em carteira ({QuantidadeTotal}).");
    QuantidadeTotal -= quantidade;
    MarcarComoAtualizado();
}
```

Vendas não alteram o custo médio (só reduzem a quantidade) — é assim que a B3/corretoras tratam o cálculo de lucro/prejuízo realizado, que é gravado na própria `Operacao` (`CustoMedioNaVenda`, `LucroPrejuizoRealizado`) no momento da venda.

## 5. Validação e tratamento de erros

**Duas camadas de validação:**
1. **FluentValidation** nos comandos (`CadastrarAtivoValidador`, `RegistrarCompraValidador`, etc.) — valida forma/presença dos dados de entrada (campos obrigatórios, tamanhos máximos, valores positivos). Registrado automaticamente via `AddValidatorsFromAssembly()`.
2. **Domínio** — valida regras de negócio que dependem do estado (ex.: "não pode vender mais do que tem em carteira"). Lança `DominioExcecao`/`OperacaoInvalidaExcecao`/`NaoEncontradoExcecao`.

**Erros são exceções, não `Result<T>`.** Um middleware global centraliza a tradução para HTTP:

```csharp
// GestaoAtivos.API/Middlewares/TratadorExcecaoMiddleware.cs
catch (NaoEncontradoExcecao ex)     → 404 Not Found
catch (OperacaoInvalidaExcecao ex)  → 422 Unprocessable Entity
catch (DominioExcecao ex)           → 400 Bad Request
catch (Exception)                   → 500 Internal Server Error
```

Resposta padronizada: `{ "erro": "mensagem", "statusCode": NNN }`. Os Controllers não têm `try/catch` — toda exceção sobe até o middleware.

## 6. Injeção de dependência

Cada camada expõe uma extensão de `IServiceCollection`, chamada a partir de `Program.cs`:

```csharp
builder.Services.AdicionarAplicacao();        // GestaoAtivos.Aplicacao/Extensoes/AplicacaoExtensoes.cs
builder.Services.AdicionarInfraestrutura(builder.Configuration); // GestaoAtivos.Infraestrutura/Extensoes/InfraestruturaExtensoes.cs
```

- `AdicionarAplicacao()`: registra os validadores FluentValidation e todos os UseCases (`AddScoped`).
- `AdicionarInfraestrutura()`: registra o `DbContext` (Npgsql), os repositórios concretos e o `HttpClient` tipado para o serviço de cotações (Brapi).

## 7. Persistência (EF Core + PostgreSQL)

- Banco: **PostgreSQL**, mapeado em snake_case (`posicoes_ativo`, `quantidade_total`, etc.) via Fluent API (`GestaoAtivos.Infraestrutura/Persistencia/Configuracoes/`).
- Migrations em `GestaoAtivos.Infraestrutura/Migrations/`:
  - `Inicial` — schema base.
  - `SeedDadosExemploB3` — popula 2 tipos de ativo, 12 ativos reais da B3, operações, posições consolidadas e dividendos de exemplo (útil para demonstração/dev).
- Migrations **não são aplicadas automaticamente no startup** — é preciso rodar manualmente:
  ```bash
  dotnet ef database update --project GestaoAtivos.Infraestrutura --startup-project GestaoAtivos.API
  ```
- Connection string em `GestaoAtivos.API/appsettings.json` (`ConnectionStrings:GestaoAtivos`) — credenciais de banco local de desenvolvimento.

## 8. Integração externa — cotações (Brapi)

`ServicoCotacao` (Infraestrutura) chama a API pública [Brapi](https://brapi.dev) para obter `regularMarketPrice` por ticker. Configurado via `appsettings.json` (`Brapi:BaseUrl`, `Brapi:Token`) e registrado como `HttpClient` tipado.

Falhas de rede ou tickers sem cotação retornam `null` silenciosamente (try/catch interno) — por isso a Carteira mostra "Cotações indisponíveis" quando o serviço não responde ou não há token configurado. Isso é tratado como dado opcional: o valor investido (baseado no custo médio) sempre é calculável; o valor de mercado depende dessa integração externa.

## 9. Testes

- **xUnit** + **Moq** (mock de repositórios) + **FluentAssertions** (asserções fluentes).
- Cobertura: UseCases da Aplicacao (com repositórios mockados) e entidades de Domínio (regras de negócio puras, sem mock).
- Builders de teste em `Fabricas/` (ex.: `AtivoFabrica.CriarValido()`) para reduzir boilerplate de setup.
- ~50 testes no total. Exemplo (cálculo de custo médio):

```csharp
[Fact]
public void AplicarCompra_NovaPosicao_AtualizaCustoMedioCorretamente()
{
    var posicao = PosicaoAtivoFabrica.CriarValida(quantidade: 100, custoMedio: 25.00m);
    posicao.AplicarCompra(100, 30.00m);

    posicao.QuantidadeTotal.Should().Be(200);
    posicao.CustoMedio.Should().Be(27.50m);
}
```

Rodar localmente: `dotnet test` na raiz, ou `dotnet test GestaoAtivos.Testes`.

## 10. Frontend

**Stack:** Vite + React 19 + TypeScript + MUI v9 + React Router + Axios.

**Estrutura:**
```
frontend/src/
  pages/          uma página por rota (Carteira, Painel, Ativos, Operações, Dividendos, Tipos de Ativo)
  components/
    layout/       AppBar + Drawer fixo (LayoutPrincipal), itens de menu
    comum/        componentes reutilizáveis (AlertaErro, EstadoCarregando, AutocompleteCriavel, SeletorAtivoComCriacao)
  services/       um arquivo por recurso, encapsula chamadas Axios (ativosService, operacoesService, ...)
  types/          interfaces TypeScript espelhando os DTOs do backend
  utils/          formatadores (moeda, número, percentual, data)
  theme.ts        tema MUI (azul royal + branco)
```

**Padrão de página** (repetido em todas): `useState` para dados/loading/erro, `useEffect` para carregar via service no mount, `EstadoCarregando` enquanto `null`, `AlertaErro` para exibir erros da API. Não há gerenciador de estado global (Redux/Zustand) — cada página é dona do seu próprio estado, o que é suficiente dado o tamanho da aplicação.

**Sem proxy/BFF:** o frontend chama a API diretamente (`baseURL` em `services/api.ts`, hoje `http://localhost:5276/api`), e a API libera CORS para qualquer origem (`AllowAnyOrigin`) — adequado para o estágio atual do projeto, mas a primeira coisa a revisar antes de um deploy real (restringir origem, autenticação).

**Gráficos:** `@mui/x-charts` (`PieChart`, `BarChart`) — escolhido por já compartilhar o tema visual do MUI sem dependência extra de estilo (alternativa avaliada: `recharts`).

**Agregações client-side:** o Painel (`/painel`) não tem endpoints dedicados no backend — ele consome os mesmos endpoints de `Carteira` (`/api/posicoes`), `Ativos` (`/api/ativos`) e `Dividendos` (`/api/dividendos`) e agrega os dados (por tipo de ativo, por setor, por mês, por tipo de provento) inteiramente no frontend com `useMemo`. Decisão consciente para não criar endpoints de relatório específicos enquanto o volume de dados for pequeno.

## 11. Convenções

- Código do backend **inteiramente em português** (classes, métodos, variáveis) — consistente em todas as camadas. Enums têm valores em português (`TipoOperacao.Compra`), exceto onde vieram de integrações externas.
- Sem `.editorconfig`/`Directory.Build.props` no repo hoje — convenções seguidas por padrão de equipe, não por enforcement automático. Possível melhoria futura.
- Frontend: nomes de variáveis/funções/arquivos também em português (`ativosService`, `obterMensagemErro`, `formatarMoeda`), JSX e props em português, exceto identificadores que vêm de bibliotecas (MUI, React Router).

## 12. Como rodar localmente

```bash
# Backend (na raiz do repo)
dotnet ef database update --project GestaoAtivos.Infraestrutura --startup-project GestaoAtivos.API
dotnet run --project GestaoAtivos.API   # http://localhost:5276 (Swagger em /swagger)

# Frontend
cd frontend
npm install
npm run dev                              # http://localhost:5173
```

Também é possível abrir `GestaoAtivos.sln` no Visual Studio, definir `GestaoAtivos.API` como projeto de inicialização e rodar com F5 (o frontend continua sendo iniciado separadamente via `npm run dev`, pois não faz parte da solution).

## 13. Limitações conhecidas / próximos passos

- Sem autenticação/autorização — API aberta, CORS liberado para qualquer origem. Necessário antes de expor fora da máquina local.
- Cotações de mercado dependem de serviço externo (Brapi) sem cache nem retry — falha silenciosa quando indisponível.
- Não há endpoint de listagem geral de operações (só por ativo: `GET /api/operacoes/ativo/{id}`) — limita relatórios de evolução de patrimônio ao longo do tempo sem antes adicionar esse endpoint.
- Migrations aplicadas manualmente — não há pipeline de CI/CD nem aplicação automática em deploy.
