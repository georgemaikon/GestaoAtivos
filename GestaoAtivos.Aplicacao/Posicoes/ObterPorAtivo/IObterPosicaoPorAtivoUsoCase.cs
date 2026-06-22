using GestaoAtivos.Aplicacao.Posicoes.Dtos;

namespace GestaoAtivos.Aplicacao.Posicoes.ObterPorAtivo;

public interface IObterPosicaoPorAtivoUsoCase
{
    Task<PosicaoAtivoDto> ExecutarAsync(Guid ativoId, CancellationToken cancellationToken = default);
}
