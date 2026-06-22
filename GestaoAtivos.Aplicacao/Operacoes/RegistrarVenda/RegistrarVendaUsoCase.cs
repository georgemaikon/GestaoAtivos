using GestaoAtivos.Aplicacao.Operacoes.Dtos;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Operacoes.RegistrarVenda;

public class RegistrarVendaUsoCase : IRegistrarVendaUsoCase
{
    private readonly IRepositorioAtivo _repositorioAtivo;
    private readonly IRepositorioOperacao _repositorioOperacao;
    private readonly IRepositorioPosicaoAtivo _repositorioPosicao;

    public RegistrarVendaUsoCase(
        IRepositorioAtivo repositorioAtivo,
        IRepositorioOperacao repositorioOperacao,
        IRepositorioPosicaoAtivo repositorioPosicao)
    {
        _repositorioAtivo = repositorioAtivo;
        _repositorioOperacao = repositorioOperacao;
        _repositorioPosicao = repositorioPosicao;
    }

    public async Task<OperacaoDto> ExecutarAsync(RegistrarVendaComando comando, CancellationToken cancellationToken = default)
    {
        var ativo = await _repositorioAtivo.ObterPorIdAsync(comando.AtivoId, cancellationToken)
            ?? throw new NaoEncontradoExcecao(nameof(Ativo), comando.AtivoId);

        var posicao = await _repositorioPosicao.ObterPorAtivoIdAsync(ativo.Id, cancellationToken)
            ?? throw new OperacaoInvalidaExcecao($"Não há posição em carteira para o ativo '{ativo.Ticker}'.");

        var custoMedioNaVenda = posicao.CustoMedio;
        posicao.AplicarVenda(comando.Quantidade);
        await _repositorioPosicao.AtualizarAsync(posicao, cancellationToken);

        var operacao = Operacao.CriarVenda(ativo.Id, comando.Data, comando.Quantidade, comando.PrecoUnitario, custoMedioNaVenda);
        await _repositorioOperacao.AdicionarAsync(operacao, cancellationToken);

        return new OperacaoDto(operacao.Id, ativo.Id, ativo.Ticker, operacao.TipoOperacao, operacao.Data, operacao.Quantidade, operacao.PrecoUnitario, operacao.ValorTotal, operacao.CustoMedioNaVenda, operacao.LucroPrejuizoRealizado, operacao.CriadoEm);
    }
}
