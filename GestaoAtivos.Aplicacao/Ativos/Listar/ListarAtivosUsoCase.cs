using GestaoAtivos.Aplicacao.Ativos.Dtos;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Ativos.Listar;

public class ListarAtivosUsoCase : IListarAtivosUsoCase
{
    private readonly IRepositorioAtivo _repositorioAtivo;

    public ListarAtivosUsoCase(IRepositorioAtivo repositorioAtivo)
    {
        _repositorioAtivo = repositorioAtivo;
    }

    public async Task<IReadOnlyList<AtivoDto>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var ativos = await _repositorioAtivo.ListarComTipoAsync(cancellationToken);
        return ativos.Select(a => new AtivoDto(a.Id, a.Ticker, a.Nome, a.TipoAtivoId, a.TipoAtivo.Nome, a.Setor, a.Segmento, a.CriadoEm)).ToList();
    }
}
