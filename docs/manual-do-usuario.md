# Manual do Usuário — Gestão de Ativos de Bolsa

Guia rápido das telas do sistema, para quem vai usar a aplicação no dia a dia.

## Visão geral

O sistema ajuda a acompanhar uma carteira de investimentos na bolsa (ações e fundos imobiliários): você cadastra os ativos que possui, registra suas compras e vendas, lança os dividendos/proventos recebidos, e a aplicação calcula automaticamente quanto você tem investido, seu custo médio por ativo e os proventos recebidos por período.

O menu lateral tem 6 seções:

| Seção | Para quê serve |
|---|---|
| **Carteira** | Visão geral da posição atual — quanto você tem investido em cada ativo. |
| **Painel** | Gráficos e indicadores: distribuição da carteira e dividendos recebidos. |
| **Ativos** | Cadastro dos ativos (ações/fundos) que você acompanha. |
| **Operações** | Registro de compras e vendas. |
| **Dividendos** | Lançamento de proventos recebidos (dividendos, JCP, rendimentos). |
| **Tipos de Ativo** | Categorias usadas para classificar os ativos (Ação, Fundo Imobiliário, etc.). |

---

## Carteira

![Tela Carteira](imagens/carteira.png)

Tela inicial do sistema. Mostra:

- **Valor Investido** — soma do que você pagou por todos os ativos (quantidade × custo médio).
- **Valor Atual** — soma considerando a cotação de mercado mais recente. Aparece "Cotações indisponíveis" quando o serviço externo de cotações não retornou preço para os ativos.
- **Ganho/Perda** — diferença entre Valor Atual e Valor Investido (só calculado quando há cotação disponível).

A tabela abaixo lista cada ativo da carteira, com:

| Coluna | Significado |
|---|---|
| Ticker / Nome / Tipo | Identificação do ativo |
| Quantidade | Quantas cotas/ações você tem hoje |
| Custo Médio | Preço médio pago por cota (ver explicação em [Operações](#operações)) |
| Valor Investido | Quantidade × Custo Médio |
| Cotação Atual / Valor Atual | Preço de mercado e valor correspondente, quando disponível |
| Ganho/Perda | Diferença entre valor atual e valor investido, em R$ e % |
| % Carteira | Peso do ativo dentro do total investido |

---

## Painel

![Tela Painel](imagens/painel.png)

Painel de acompanhamento com gráficos:

- **Valor Investido por Tipo de Ativo** — quanto do seu dinheiro está em Ações vs. Fundos Imobiliários (ou outras categorias que você cadastrar).
- **Valor Investido por Setor** — mesma ideia, mas agrupado pelo campo "Setor" cadastrado em cada ativo (ex.: Financeiro, Energia).
- **Dividendos em [ano]** — seletor no topo direito para escolher o ano. Controla os dois gráficos abaixo e a tabela:
  - **Recebido por Mês** — total de proventos recebidos em cada mês do ano escolhido.
  - **Por Tipo de Provento** — quanto do total recebido foi Dividendo, JCP ou Rendimento.
  - **Detalhamento por Ativo e Mês** — tabela com uma linha por ativo (que recebeu pelo menos um provento naquele ano) e uma coluna por mês, mostrando exatamente quanto cada ativo pagou em cada mês, com totais no rodapé.

---

## Ativos

![Lista de Ativos](imagens/ativos-lista.png)

Lista todos os ativos cadastrados (ticker, nome, tipo, setor e segmento). Os ícones de lápis e lixeira na última coluna editam ou removem um ativo.

Clicando em **Novo Ativo**, abre o formulário de cadastro:

![Cadastro de Ativo](imagens/ativos-novo-dialogo.png)

| Campo | Explicação |
|---|---|
| Ticker | Código de negociação na bolsa (ex.: PETR4). Não pode ser alterado depois de cadastrado. |
| Nome | Nome da empresa/fundo. |
| Tipo de Ativo | Categoria (Ação, Fundo Imobiliário, ...). Se o tipo digitado ainda não existir, o sistema oferece a opção **"+ Cadastrar"** para criá-lo na hora, sem precisar ir até a tela de Tipos de Ativo. |
| Setor | Campo livre, usado no gráfico "Valor Investido por Setor" do Painel (ex.: Financeiro, Energia). |
| Segmento | Campo livre, mais específico que o Setor (ex.: Bancos, Energia Elétrica). Opcional. |

> Dica: tanto na tela de Operações quanto na de Dividendos, o campo de busca de ativo também permite cadastrar um ativo novo direto por lá, sem precisar vir até essa tela primeiro.

---

## Tipos de Ativo

![Lista de Tipos de Ativo](imagens/tipos-ativo-lista.png)

Cadastro das categorias usadas para classificar os Ativos (por padrão já vêm "Ação" e "Fundo Imobiliário", mas você pode criar outras, como "Renda Fixa" ou "Criptomoeda").

![Cadastro de Tipo de Ativo](imagens/tipos-ativo-novo-dialogo.png)

| Campo | Explicação |
|---|---|
| Nome | Nome da categoria. |
| Descrição | Texto livre explicando o que se encaixa nessa categoria. |

---

## Operações

Tela para registrar **compras** e **vendas** de ativos.

![Registrar Compra](imagens/operacoes-compra.png)

| Campo | Explicação |
|---|---|
| Compra / Venda | Escolha o tipo de operação no topo. |
| Ativo (busque pelo ticker) | Digite o ticker do ativo. Se ele ainda não existir, aparece a opção de cadastrá-lo na hora. |
| Data | Data em que a operação ocorreu. |
| Quantidade | Quantas cotas/ações foram compradas ou vendidas. |
| Preço Unitário (R$) | Preço pago (compra) ou recebido (venda) por cota. |

Depois de selecionar um ativo, aparece abaixo o **histórico** de operações daquele ativo específico, com Valor Total calculado e, no caso de vendas, o **Custo Médio na Venda** e o **Lucro/Prejuízo Realizado**.

**Como o Custo Médio é calculado:** toda vez que você registra uma compra, o sistema recalcula o custo médio do ativo, pela fórmula:

```
Novo Custo Médio = (Quantidade Atual × Custo Médio Atual + Quantidade Comprada × Preço Pago)
                    ÷ (Quantidade Atual + Quantidade Comprada)
```

Vendas não alteram o custo médio — elas só reduzem a quantidade em carteira e calculam o lucro ou prejuízo daquela venda específica, comparando o preço de venda com o custo médio vigente na hora.

![Registrar Venda](imagens/operacoes-venda.png)

Ao trocar para a aba **Venda**, os mesmos campos são usados — o botão muda de cor (vermelho) e passa a registrar uma saída de ativos, validando que você não venda mais do que possui em carteira.

---

## Dividendos

![Tela Dividendos](imagens/dividendos.png)

**Lançar Provento** (formulário no topo):

| Campo | Explicação |
|---|---|
| Ativo | Ticker que pagou o provento. |
| Tipo de Provento | Dividendo, JCP (Juros sobre Capital Próprio), Rendimento (FIIs) ou Liquidação. |
| Data Ex | Data-base de referência do provento (data "ex-dividendo"). |
| Data de Pagamento | Data em que o valor efetivamente cai na conta — é essa data que define em qual mês o provento aparece no Painel. |
| Valor por Cota (R$) | Valor pago por cota/ação. |
| Quantidade na Data | Opcional — quantas cotas você tinha na data-base. Se deixar em branco, o sistema usa a quantidade atual em carteira. |

**Resumo do Ano** (coluna esquerda): selecione o ano e veja o total recebido, com o detalhamento por ativo.

**Histórico de Lançamentos** (coluna direita): lista completa de todos os proventos já lançados, com tipo, datas, valor por cota, quantidade e valor total.
