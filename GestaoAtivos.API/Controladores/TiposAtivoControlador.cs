using GestaoAtivos.Aplicacao.TiposAtivo.Atualizar;
using GestaoAtivos.Aplicacao.TiposAtivo.Cadastrar;
using GestaoAtivos.Aplicacao.TiposAtivo.Listar;
using GestaoAtivos.Aplicacao.TiposAtivo.ObterPorId;
using GestaoAtivos.Aplicacao.TiposAtivo.Remover;
using Microsoft.AspNetCore.Mvc;

namespace GestaoAtivos.API.Controladores;

[ApiController]
[Route("api/tipos-ativo")]
public class TiposAtivoControlador : ControllerBase
{
    private readonly ICadastrarTipoAtivoUsoCase _cadastrar;
    private readonly IAtualizarTipoAtivoUsoCase _atualizar;
    private readonly IRemoverTipoAtivoUsoCase _remover;
    private readonly IListarTiposAtivoUsoCase _listar;
    private readonly IObterTipoAtivoPorIdUsoCase _obterPorId;

    public TiposAtivoControlador(
        ICadastrarTipoAtivoUsoCase cadastrar,
        IAtualizarTipoAtivoUsoCase atualizar,
        IRemoverTipoAtivoUsoCase remover,
        IListarTiposAtivoUsoCase listar,
        IObterTipoAtivoPorIdUsoCase obterPorId)
    {
        _cadastrar = cadastrar;
        _atualizar = atualizar;
        _remover = remover;
        _listar = listar;
        _obterPorId = obterPorId;
    }

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var resultado = await _listar.ExecutarAsync(cancellationToken);
        return Ok(resultado);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var resultado = await _obterPorId.ExecutarAsync(id, cancellationToken);
        return Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar([FromBody] CadastrarTipoAtivoComando comando, CancellationToken cancellationToken)
    {
        var resultado = await _cadastrar.ExecutarAsync(comando, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Id }, resultado);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarTipoAtivoComando comando, CancellationToken cancellationToken)
    {
        var comandoComId = comando with { Id = id };
        var resultado = await _atualizar.ExecutarAsync(comandoComId, cancellationToken);
        return Ok(resultado);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remover(Guid id, CancellationToken cancellationToken)
    {
        await _remover.ExecutarAsync(new RemoverTipoAtivoComando(id), cancellationToken);
        return NoContent();
    }
}
