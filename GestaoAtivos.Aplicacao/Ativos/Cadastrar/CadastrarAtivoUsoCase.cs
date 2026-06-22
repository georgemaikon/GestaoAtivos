using GestaoAtivos.Aplicacao.Ativos.Dtos;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Ativos.Cadastrar;

public class CadastrarAtivoUsoCase : ICadastrarAtivoUsoCase
{
    private readonly IRepositorioAtivo _repositorioAtivo;
    private readonly IRepositorioTipoAtivo _repositorioTipoAtivo;

    public CadastrarAtivoUsoCase(IRepositorioAtivo repositorioAtivo, IRepositorioTipoAtivo repositorioTipoAtivo)
    {
        _repositorioAtivo = repositorioAtivo;
        _repositorioTipoAtivo = repositorioTipoAtivo;
    }

    public async Task<AtivoDto> ExecutarAsync(CadastrarAtivoComando comando, CancellationToken cancellationToken = default)
    {
        var tipoAtivo = await _repositorioTipoAtivo.ObterPorIdAsync(comando.TipoAtivoId, cancellationToken)
            ?? throw new NaoEncontradoExcecao(nameof(TipoAtivo), comando.TipoAtivoId);

        var tickerJaExiste = await _repositorioAtivo.ExistePorTickerAsync(comando.Ticker, cancellationToken);
        if (tickerJaExiste)
            throw new OperacaoInvalidaExcecao($"Já existe um ativo com o ticker '{comando.Ticker.ToUpper()}'.");

        var ativo = new Ativo(comando.Ticker, comando.Nome, comando.TipoAtivoId, comando.Setor, comando.Segmento);
        await _repositorioAtivo.AdicionarAsync(ativo, cancellationToken);

        return new AtivoDto(ativo.Id, ativo.Ticker, ativo.Nome, tipoAtivo.Id, tipoAtivo.Nome, ativo.Setor, ativo.Segmento, ativo.CriadoEm);
    }
}
