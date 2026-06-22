using GestaoAtivos.Aplicacao.Ativos.Dtos;

namespace GestaoAtivos.Aplicacao.Ativos.ObterPorId;

public interface IObterAtivoPorIdUsoCase
{
    Task<AtivoDto> ExecutarAsync(Guid id, CancellationToken cancellationToken = default);
}
