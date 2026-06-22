using GestaoAtivos.Aplicacao.Posicoes.ObterCarteira;
using GestaoAtivos.Aplicacao.Posicoes.ObterPorAtivo;
using Microsoft.AspNetCore.Mvc;

namespace GestaoAtivos.API.Controladores;

[ApiController]
[Route("api/posicoes")]
public class PosicoesControlador : ControllerBase
{
    private readonly IObterCarteiraUsoCase _obterCarteira;
    private readonly IObterPosicaoPorAtivoUsoCase _obterPorAtivo;

    public PosicoesControlador(IObterCarteiraUsoCase obterCarteira, IObterPosicaoPorAtivoUsoCase obterPorAtivo)
    {
        _obterCarteira = obterCarteira;
        _obterPorAtivo = obterPorAtivo;
    }

    [HttpGet]
    public async Task<IActionResult> ObterCarteira(CancellationToken cancellationToken)
    {
        var resultado = await _obterCarteira.ExecutarAsync(cancellationToken);
        return Ok(resultado);
    }

    [HttpGet("ativo/{ativoId:guid}")]
    public async Task<IActionResult> ObterPorAtivo(Guid ativoId, CancellationToken cancellationToken)
    {
        var resultado = await _obterPorAtivo.ExecutarAsync(ativoId, cancellationToken);
        return Ok(resultado);
    }
}
