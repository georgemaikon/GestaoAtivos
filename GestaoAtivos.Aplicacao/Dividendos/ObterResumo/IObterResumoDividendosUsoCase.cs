using GestaoAtivos.Aplicacao.Dividendos.Dtos;

namespace GestaoAtivos.Aplicacao.Dividendos.ObterResumo;

public interface IObterResumoDividendosUsoCase
{
    Task<ResumoDividendosDto> ExecutarAsync(int ano, CancellationToken cancellationToken = default);
}
