using GestaoAtivos.Aplicacao.Ativos.Atualizar;
using GestaoAtivos.Aplicacao.Ativos.Cadastrar;
using GestaoAtivos.Aplicacao.Ativos.Listar;
using GestaoAtivos.Aplicacao.Ativos.ObterPorId;
using GestaoAtivos.Aplicacao.Ativos.Remover;
using Microsoft.AspNetCore.Mvc;

namespace GestaoAtivos.API.Controladores;

[ApiController]
[Route("api/ativos")]
public class AtivosControlador : ControllerBase
{
    private readonly ICadastrarAtivoUsoCase _cadastrar;
    private readonly IAtualizarAtivoUsoCase _atualizar;
    private readonly IRemoverAtivoUsoCase _remover;
    private readonly IListarAtivosUsoCase _listar;
    private readonly IObterAtivoPorIdUsoCase _obterPorId;

    public AtivosControlador(
        ICadastrarAtivoUsoCase cadastrar,
        IAtualizarAtivoUsoCase atualizar,
        IRemoverAtivoUsoCase remover,
        IListarAtivosUsoCase listar,
        IObterAtivoPorIdUsoCase obterPorId)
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
    public async Task<IActionResult> Cadastrar([FromBody] CadastrarAtivoComando comando, CancellationToken cancellationToken)
    {
        var resultado = await _cadastrar.ExecutarAsync(comando, cancellationToken);
        return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Id }, resultado);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarAtivoComando comando, CancellationToken cancellationToken)
    {
        var comandoComId = comando with { Id = id };
        var resultado = await _atualizar.ExecutarAsync(comandoComId, cancellationToken);
        return Ok(resultado);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remover(Guid id, CancellationToken cancellationToken)
    {
        await _remover.ExecutarAsync(new RemoverAtivoComando(id), cancellationToken);
        return NoContent();
    }
}
