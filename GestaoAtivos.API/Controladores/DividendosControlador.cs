using GestaoAtivos.Aplicacao.Dividendos.Lancar;
using GestaoAtivos.Aplicacao.Dividendos.Listar;
using GestaoAtivos.Aplicacao.Dividendos.ObterResumo;
using Microsoft.AspNetCore.Mvc;

namespace GestaoAtivos.API.Controladores;

[ApiController]
[Route("api/dividendos")]
public class DividendosControlador : ControllerBase
{
    private readonly ILancarDividendoUsoCase _lancar;
    private readonly IListarDividendosUsoCase _listar;
    private readonly IObterResumoDividendosUsoCase _obterResumo;

    public DividendosControlador(
        ILancarDividendoUsoCase lancar,
        IListarDividendosUsoCase listar,
        IObterResumoDividendosUsoCase obterResumo)
    {
        _lancar = lancar;
        _listar = listar;
        _obterResumo = obterResumo;
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] Guid? ativoId, [FromQuery] DateOnly? dataInicio, [FromQuery] DateOnly? dataFim, CancellationToken cancellationToken)
    {
        var resultado = await _listar.ExecutarAsync(ativoId, dataInicio, dataFim, cancellationToken);
        return Ok(resultado);
    }

    [HttpGet("resumo/{ano:int}")]
    public async Task<IActionResult> ObterResumo(int ano, CancellationToken cancellationToken)
    {
        var resultado = await _obterResumo.ExecutarAsync(ano, cancellationToken);
        return Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> Lancar([FromBody] LancarDividendoComando comando, CancellationToken cancellationToken)
    {
        var resultado = await _lancar.ExecutarAsync(comando, cancellationToken);
        return Created(string.Empty, resultado);
    }
}
