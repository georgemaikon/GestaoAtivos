using GestaoAtivos.Aplicacao.Operacoes.Dtos;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Operacoes.ListarPorAtivo;

public class ListarOperacoesPorAtivoUsoCase : IListarOperacoesPorAtivoUsoCase
{
    private readonly IRepositorioAtivo _repositorioAtivo;
    private readonly IRepositorioOperacao _repositorioOperacao;

    public ListarOperacoesPorAtivoUsoCase(IRepositorioAtivo repositorioAtivo, IRepositorioOperacao repositorioOperacao)
    {
        _repositorioAtivo = repositorioAtivo;
        _repositorioOperacao = repositorioOperacao;
    }

    public async Task<IReadOnlyList<OperacaoDto>> ExecutarAsync(Guid ativoId, CancellationToken cancellationToken = default)
    {
        var ativo = await _repositorioAtivo.ObterPorIdAsync(ativoId, cancellationToken)
            ?? throw new NaoEncontradoExcecao(nameof(Ativo), ativoId);

        var operacoes = await _repositorioOperacao.ListarPorAtivoAsync(ativo.Id, cancellationToken);

        return operacoes.Select(o => new OperacaoDto(o.Id, ativo.Id, ativo.Ticker, o.TipoOperacao, o.Data, o.Quantidade, o.PrecoUnitario, o.ValorTotal, o.CustoMedioNaVenda, o.LucroPrejuizoRealizado, o.CriadoEm)).ToList();
    }
}
