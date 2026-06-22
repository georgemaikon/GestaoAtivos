using GestaoAtivos.Dominio.Excecoes;
using System.Text.Json;

namespace GestaoAtivos.API.Middlewares;

public class TratadorExcecaoMiddleware
{
    private readonly RequestDelegate _proximo;

    public TratadorExcecaoMiddleware(RequestDelegate proximo)
    {
        _proximo = proximo;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _proximo(contexto);
        }
        catch (NaoEncontradoExcecao ex)
        {
            await EscreverRespostaAsync(contexto, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (OperacaoInvalidaExcecao ex)
        {
            await EscreverRespostaAsync(contexto, StatusCodes.Status422UnprocessableEntity, ex.Message);
        }
        catch (DominioExcecao ex)
        {
            await EscreverRespostaAsync(contexto, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (Exception)
        {
            await EscreverRespostaAsync(contexto, StatusCodes.Status500InternalServerError, "Ocorreu um erro interno. Tente novamente mais tarde.");
        }
    }

    private static async Task EscreverRespostaAsync(HttpContext contexto, int statusCode, string mensagem)
    {
        contexto.Response.ContentType = "application/json";
        contexto.Response.StatusCode = statusCode;

        var resposta = new { erro = mensagem, statusCode };
        await contexto.Response.WriteAsync(JsonSerializer.Serialize(resposta));
    }
}
