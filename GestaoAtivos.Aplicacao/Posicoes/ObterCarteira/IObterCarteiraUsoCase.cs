using GestaoAtivos.Aplicacao.Posicoes.Dtos;

namespace GestaoAtivos.Aplicacao.Posicoes.ObterCarteira;

public interface IObterCarteiraUsoCase
{
    Task<IReadOnlyList<PosicaoAtivoDto>> ExecutarAsync(CancellationToken cancellationToken = default);
}
