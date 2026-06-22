using FluentValidation;
using GestaoAtivos.Aplicacao.Ativos.Atualizar;
using GestaoAtivos.Aplicacao.Ativos.Cadastrar;
using GestaoAtivos.Aplicacao.Ativos.Listar;
using GestaoAtivos.Aplicacao.Ativos.ObterPorId;
using GestaoAtivos.Aplicacao.Ativos.Remover;
using GestaoAtivos.Aplicacao.Dividendos.Lancar;
using GestaoAtivos.Aplicacao.Dividendos.Listar;
using GestaoAtivos.Aplicacao.Dividendos.ObterResumo;
using GestaoAtivos.Aplicacao.Operacoes.ListarPorAtivo;
using GestaoAtivos.Aplicacao.Operacoes.RegistrarCompra;
using GestaoAtivos.Aplicacao.Operacoes.RegistrarVenda;
using GestaoAtivos.Aplicacao.Posicoes.ObterCarteira;
using GestaoAtivos.Aplicacao.Posicoes.ObterPorAtivo;
using GestaoAtivos.Aplicacao.TiposAtivo.Atualizar;
using GestaoAtivos.Aplicacao.TiposAtivo.Cadastrar;
using GestaoAtivos.Aplicacao.TiposAtivo.Listar;
using GestaoAtivos.Aplicacao.TiposAtivo.ObterPorId;
using GestaoAtivos.Aplicacao.TiposAtivo.Remover;
using Microsoft.Extensions.DependencyInjection;

namespace GestaoAtivos.Aplicacao.Extensoes;

public static class AplicacaoExtensoes
{
    public static IServiceCollection AdicionarAplicacao(this IServiceCollection servicos)
    {
        servicos.AddValidatorsFromAssembly(typeof(AplicacaoExtensoes).Assembly);

        servicos.AddScoped<ICadastrarTipoAtivoUsoCase, CadastrarTipoAtivoUsoCase>();
        servicos.AddScoped<IAtualizarTipoAtivoUsoCase, AtualizarTipoAtivoUsoCase>();
        servicos.AddScoped<IRemoverTipoAtivoUsoCase, RemoverTipoAtivoUsoCase>();
        servicos.AddScoped<IListarTiposAtivoUsoCase, ListarTiposAtivoUsoCase>();
        servicos.AddScoped<IObterTipoAtivoPorIdUsoCase, ObterTipoAtivoPorIdUsoCase>();

        servicos.AddScoped<ICadastrarAtivoUsoCase, CadastrarAtivoUsoCase>();
        servicos.AddScoped<IAtualizarAtivoUsoCase, AtualizarAtivoUsoCase>();
        servicos.AddScoped<IRemoverAtivoUsoCase, RemoverAtivoUsoCase>();
        servicos.AddScoped<IListarAtivosUsoCase, ListarAtivosUsoCase>();
        servicos.AddScoped<IObterAtivoPorIdUsoCase, ObterAtivoPorIdUsoCase>();

        servicos.AddScoped<IRegistrarCompraUsoCase, RegistrarCompraUsoCase>();
        servicos.AddScoped<IRegistrarVendaUsoCase, RegistrarVendaUsoCase>();
        servicos.AddScoped<IListarOperacoesPorAtivoUsoCase, ListarOperacoesPorAtivoUsoCase>();

        servicos.AddScoped<IObterCarteiraUsoCase, ObterCarteiraUsoCase>();
        servicos.AddScoped<IObterPosicaoPorAtivoUsoCase, ObterPosicaoPorAtivoUsoCase>();

        servicos.AddScoped<ILancarDividendoUsoCase, LancarDividendoUsoCase>();
        servicos.AddScoped<IListarDividendosUsoCase, ListarDividendosUsoCase>();
        servicos.AddScoped<IObterResumoDividendosUsoCase, ObterResumoDividendosUsoCase>();

        return servicos;
    }
}
