using GestaoAtivos.Aplicacao.Posicoes.Dtos;
using GestaoAtivos.Aplicacao.Servicos;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Posicoes.ObterPorAtivo;

public class ObterPosicaoPorAtivoUsoCase : IObterPosicaoPorAtivoUsoCase
{
    private readonly IRepositorioPosicaoAtivo _repositorioPosicao;
    private readonly IServicoCotacao _servicoCotacao;

    public ObterPosicaoPorAtivoUsoCase(IRepositorioPosicaoAtivo repositorioPosicao, IServicoCotacao servicoCotacao)
    {
        _repositorioPosicao = repositorioPosicao;
        _servicoCotacao = servicoCotacao;
    }

    public async Task<PosicaoAtivoDto> ExecutarAsync(Guid ativoId, CancellationToken cancellationToken = default)
    {
        var posicao = await _repositorioPosicao.ObterPorAtivoIdAsync(ativoId, cancellationToken);
        if (posicao is null || posicao.Ativo is null)
            throw new NaoEncontradoExcecao(nameof(PosicaoAtivo), ativoId);

        var cotacaoAtual = await _servicoCotacao.ObterCotacaoAsync(posicao.Ativo.Ticker, cancellationToken);
        var valorAtual = cotacaoAtual.HasValue ? posicao.QuantidadeTotal * cotacaoAtual.Value : (decimal?)null;
        var ganhoPerda = valorAtual.HasValue ? valorAtual.Value - posicao.ValorInvestido : (decimal?)null;
        var ganhoPerdaPercent = ganhoPerda.HasValue && posicao.ValorInvestido > 0 ? ganhoPerda.Value / posicao.ValorInvestido * 100 : (decimal?)null;

        return new PosicaoAtivoDto(posicao.Id, posicao.AtivoId, posicao.Ativo.Ticker, posicao.Ativo.Nome, posicao.Ativo.TipoAtivo.Nome, posicao.QuantidadeTotal, posicao.CustoMedio, posicao.ValorInvestido, cotacaoAtual, valorAtual, ganhoPerda, ganhoPerdaPercent, null);
    }
}
