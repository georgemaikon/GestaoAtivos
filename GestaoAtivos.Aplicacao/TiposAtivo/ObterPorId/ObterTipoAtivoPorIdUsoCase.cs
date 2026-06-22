using GestaoAtivos.Aplicacao.TiposAtivo.Dtos;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.TiposAtivo.ObterPorId;

public class ObterTipoAtivoPorIdUsoCase : IObterTipoAtivoPorIdUsoCase
{
    private readonly IRepositorioTipoAtivo _repositorioTipoAtivo;

    public ObterTipoAtivoPorIdUsoCase(IRepositorioTipoAtivo repositorioTipoAtivo)
    {
        _repositorioTipoAtivo = repositorioTipoAtivo;
    }

    public async Task<TipoAtivoDto> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tipoAtivo = await _repositorioTipoAtivo.ObterPorIdAsync(id, cancellationToken)
            ?? throw new NaoEncontradoExcecao(nameof(TipoAtivo), id);

        return new TipoAtivoDto(tipoAtivo.Id, tipoAtivo.Nome, tipoAtivo.Descricao, tipoAtivo.CriadoEm);
    }
}
