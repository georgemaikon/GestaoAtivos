using GestaoAtivos.Aplicacao.Servicos;
using GestaoAtivos.Dominio.Repositorios;
using GestaoAtivos.Dominio.Servicos;
using GestaoAtivos.Infraestrutura.Persistencia.Contexto;
using GestaoAtivos.Infraestrutura.Persistencia.Repositorios;
using GestaoAtivos.Infraestrutura.Servicos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GestaoAtivos.Infraestrutura.Extensoes;

public static class InfraestruturaExtensoes
{
    public static IServiceCollection AdicionarInfraestrutura(this IServiceCollection servicos, IConfiguration configuracao)
    {
        servicos.AddDbContext<GestaoAtivosContexto>(opcoes =>
            opcoes.UseNpgsql(configuracao.GetConnectionString("GestaoAtivos")));

        servicos.AddScoped<IRepositorioTipoAtivo, RepositorioTipoAtivo>();
        servicos.AddScoped<IRepositorioAtivo, RepositorioAtivo>();
        servicos.AddScoped<IRepositorioOperacao, RepositorioOperacao>();
        servicos.AddScoped<IRepositorioPosicaoAtivo, RepositorioPosicaoAtivo>();
        servicos.AddScoped<IRepositorioDividendo, RepositorioDividendo>();

        servicos.AddScoped<IServicoCalculoCustoMedio, ServicoCalculoCustoMedio>();

        var urlBrapi = configuracao["Brapi:BaseUrl"] ?? "https://brapi.dev/api/";
        var tokenBrapi = configuracao["Brapi:Token"] ?? string.Empty;

        servicos.AddHttpClient<IServicoCotacao, ServicoCotacao>(cliente =>
        {
            cliente.BaseAddress = new Uri(urlBrapi);
            if (!string.IsNullOrEmpty(tokenBrapi))
                cliente.DefaultRequestHeaders.Add("Authorization", $"Bearer {tokenBrapi}");
        });

        return servicos;
    }
}
