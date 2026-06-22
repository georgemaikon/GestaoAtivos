using GestaoAtivos.Aplicacao.TiposAtivo.Dtos;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.TiposAtivo.Listar;

public class ListarTiposAtivoUsoCase : IListarTiposAtivoUsoCase
{
    private readonly IRepositorioTipoAtivo _repositorioTipoAtivo;

    public ListarTiposAtivoUsoCase(IRepositorioTipoAtivo repositorioTipoAtivo)
    {
        _repositorioTipoAtivo = repositorioTipoAtivo;
    }

    public async Task<IReadOnlyList<TipoAtivoDto>> ExecutarAsync(CancellationToken cancellationToken = default)
    {
        var tipos = await _repositorioTipoAtivo.ListarTodosAsync(cancellationToken);
        return tipos.Select(t => new TipoAtivoDto(t.Id, t.Nome, t.Descricao, t.CriadoEm)).ToList();
    }
}
