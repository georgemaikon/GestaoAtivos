using GestaoAtivos.Aplicacao.Operacoes.Dtos;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Operacoes.RegistrarCompra;

public class RegistrarCompraUsoCase : IRegistrarCompraUsoCase
{
    private readonly IRepositorioAtivo _repositorioAtivo;
    private readonly IRepositorioOperacao _repositorioOperacao;
    private readonly IRepositorioPosicaoAtivo _repositorioPosicao;

    public RegistrarCompraUsoCase(
        IRepositorioAtivo repositorioAtivo,
        IRepositorioOperacao repositorioOperacao,
        IRepositorioPosicaoAtivo repositorioPosicao)
    {
        _repositorioAtivo = repositorioAtivo;
        _repositorioOperacao = repositorioOperacao;
        _repositorioPosicao = repositorioPosicao;
    }

    public async Task<OperacaoDto> ExecutarAsync(RegistrarCompraComando comando, CancellationToken cancellationToken = default)
    {
        var ativo = await _repositorioAtivo.ObterPorIdAsync(comando.AtivoId, cancellationToken)
            ?? throw new NaoEncontradoExcecao(nameof(Ativo), comando.AtivoId);

        var operacao = Operacao.CriarCompra(ativo.Id, comando.Data, comando.Quantidade, comando.PrecoUnitario);
        await _repositorioOperacao.AdicionarAsync(operacao, cancellationToken);

        var posicao = await _repositorioPosicao.ObterPorAtivoIdAsync(ativo.Id, cancellationToken);
        if (posicao is null)
        {
            var novaPosicao = new PosicaoAtivo(ativo.Id, comando.Quantidade, comando.PrecoUnitario);
            await _repositorioPosicao.AdicionarAsync(novaPosicao, cancellationToken);
        }
        else
        {
            posicao.AplicarCompra(comando.Quantidade, comando.PrecoUnitario);
            await _repositorioPosicao.AtualizarAsync(posicao, cancellationToken);
        }

        return new OperacaoDto(operacao.Id, ativo.Id, ativo.Ticker, operacao.TipoOperacao, operacao.Data, operacao.Quantidade, operacao.PrecoUnitario, operacao.ValorTotal, null, null, operacao.CriadoEm);
    }
}
