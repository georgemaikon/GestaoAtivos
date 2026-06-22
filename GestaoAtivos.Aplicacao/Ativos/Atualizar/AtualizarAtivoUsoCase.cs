using GestaoAtivos.Aplicacao.Ativos.Dtos;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Ativos.Atualizar;

public class AtualizarAtivoUsoCase : IAtualizarAtivoUsoCase
{
    private readonly IRepositorioAtivo _repositorioAtivo;
    private readonly IRepositorioTipoAtivo _repositorioTipoAtivo;

    public AtualizarAtivoUsoCase(IRepositorioAtivo repositorioAtivo, IRepositorioTipoAtivo repositorioTipoAtivo)
    {
        _repositorioAtivo = repositorioAtivo;
        _repositorioTipoAtivo = repositorioTipoAtivo;
    }

    public async Task<AtivoDto> ExecutarAsync(AtualizarAtivoComando comando, CancellationToken cancellationToken = default)
    {
        var ativo = await _repositorioAtivo.ObterPorIdAsync(comando.Id, cancellationToken)
            ?? throw new NaoEncontradoExcecao(nameof(Ativo), comando.Id);

        var tipoAtivo = await _repositorioTipoAtivo.ObterPorIdAsync(comando.TipoAtivoId, cancellationToken)
            ?? throw new NaoEncontradoExcecao(nameof(TipoAtivo), comando.TipoAtivoId);

        ativo.Atualizar(comando.Nome, comando.TipoAtivoId, comando.Setor, comando.Segmento);
        await _repositorioAtivo.AtualizarAsync(ativo, cancellationToken);

        return new AtivoDto(ativo.Id, ativo.Ticker, ativo.Nome, tipoAtivo.Id, tipoAtivo.Nome, ativo.Setor, ativo.Segmento, ativo.CriadoEm);
    }
}
