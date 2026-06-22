using GestaoAtivos.Aplicacao.Dividendos.Dtos;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Dividendos.Lancar;

public class LancarDividendoUsoCase : ILancarDividendoUsoCase
{
    private readonly IRepositorioAtivo _repositorioAtivo;
    private readonly IRepositorioDividendo _repositorioDividendo;
    private readonly IRepositorioPosicaoAtivo _repositorioPosicao;

    public LancarDividendoUsoCase(
        IRepositorioAtivo repositorioAtivo,
        IRepositorioDividendo repositorioDividendo,
        IRepositorioPosicaoAtivo repositorioPosicao)
    {
        _repositorioAtivo = repositorioAtivo;
        _repositorioDividendo = repositorioDividendo;
        _repositorioPosicao = repositorioPosicao;
    }

    public async Task<DividendoDto> ExecutarAsync(LancarDividendoComando comando, CancellationToken cancellationToken = default)
    {
        var ativo = await _repositorioAtivo.ObterPorIdAsync(comando.AtivoId, cancellationToken)
            ?? throw new NaoEncontradoExcecao(nameof(Ativo), comando.AtivoId);

        var quantidadeNaData = await ResolverQuantidadeAsync(comando, ativo.Id, cancellationToken);

        var dividendo = new Dividendo(ativo.Id, comando.DataEx, comando.DataPagamento, comando.TipoProvento, comando.ValorPorCota, quantidadeNaData);
        await _repositorioDividendo.AdicionarAsync(dividendo, cancellationToken);

        return new DividendoDto(dividendo.Id, ativo.Id, ativo.Ticker, dividendo.DataEx, dividendo.DataPagamento, dividendo.TipoProvento, dividendo.ValorPorCota, dividendo.QuantidadeNaData, dividendo.ValorTotal, dividendo.CriadoEm);
    }

    private async Task<decimal> ResolverQuantidadeAsync(LancarDividendoComando comando, Guid ativoId, CancellationToken cancellationToken)
    {
        if (comando.QuantidadeNaData.HasValue)
            return comando.QuantidadeNaData.Value;

        var posicao = await _repositorioPosicao.ObterPorAtivoIdAsync(ativoId, cancellationToken);
        if (posicao is null || posicao.QuantidadeTotal == 0)
            throw new OperacaoInvalidaExcecao($"Não há posição em carteira para o ativo. Informe a quantidade na data do dividendo manualmente.");

        return posicao.QuantidadeTotal;
    }
}
