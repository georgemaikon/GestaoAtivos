using GestaoAtivos.Aplicacao.Operacoes.ListarPorAtivo;
using GestaoAtivos.Aplicacao.Operacoes.RegistrarCompra;
using GestaoAtivos.Aplicacao.Operacoes.RegistrarVenda;
using Microsoft.AspNetCore.Mvc;

namespace GestaoAtivos.API.Controladores;

[ApiController]
[Route("api/operacoes")]
public class OperacoesControlador : ControllerBase
{
    private readonly IRegistrarCompraUsoCase _registrarCompra;
    private readonly IRegistrarVendaUsoCase _registrarVenda;
    private readonly IListarOperacoesPorAtivoUsoCase _listarPorAtivo;

    public OperacoesControlador(
        IRegistrarCompraUsoCase registrarCompra,
        IRegistrarVendaUsoCase registrarVenda,
        IListarOperacoesPorAtivoUsoCase listarPorAtivo)
    {
        _registrarCompra = registrarCompra;
        _registrarVenda = registrarVenda;
        _listarPorAtivo = listarPorAtivo;
    }

    [HttpGet("ativo/{ativoId:guid}")]
    public async Task<IActionResult> ListarPorAtivo(Guid ativoId, CancellationToken cancellationToken)
    {
        var resultado = await _listarPorAtivo.ExecutarAsync(ativoId, cancellationToken);
        return Ok(resultado);
    }

    [HttpPost("compra")]
    public async Task<IActionResult> RegistrarCompra([FromBody] RegistrarCompraComando comando, CancellationToken cancellationToken)
    {
        var resultado = await _registrarCompra.ExecutarAsync(comando, cancellationToken);
        return Created(string.Empty, resultado);
    }

    [HttpPost("venda")]
    public async Task<IActionResult> RegistrarVenda([FromBody] RegistrarVendaComando comando, CancellationToken cancellationToken)
    {
        var resultado = await _registrarVenda.ExecutarAsync(comando, cancellationToken);
        return Created(string.Empty, resultado);
    }
}
