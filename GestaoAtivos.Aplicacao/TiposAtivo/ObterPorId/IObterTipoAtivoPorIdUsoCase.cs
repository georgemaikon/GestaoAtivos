using GestaoAtivos.Aplicacao.TiposAtivo.Dtos;

namespace GestaoAtivos.Aplicacao.TiposAtivo.ObterPorId;

public interface IObterTipoAtivoPorIdUsoCase
{
    Task<TipoAtivoDto> ExecutarAsync(Guid id, CancellationToken cancellationToken = default);
}
