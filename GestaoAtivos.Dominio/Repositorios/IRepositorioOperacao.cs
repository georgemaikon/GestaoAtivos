using GestaoAtivos.Dominio.Entidades;

namespace GestaoAtivos.Dominio.Repositorios;

public interface IRepositorioOperacao : IRepositorioBase<Operacao>
{
    Task<IReadOnlyList<Operacao>> ListarPorAtivoAsync(Guid ativoId, CancellationToken cancellationToken = default);
}
