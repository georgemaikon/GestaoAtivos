using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Ativos.Remover;

public class RemoverAtivoUsoCase : IRemoverAtivoUsoCase
{
    private readonly IRepositorioAtivo _repositorioAtivo;

    public RemoverAtivoUsoCase(IRepositorioAtivo repositorioAtivo)
    {
        _repositorioAtivo = repositorioAtivo;
    }

    public async Task ExecutarAsync(RemoverAtivoComando comando, CancellationToken cancellationToken = default)
    {
        var ativo = await _repositorioAtivo.ObterPorIdAsync(comando.Id, cancellationToken)
            ?? throw new NaoEncontradoExcecao(nameof(Ativo), comando.Id);

        await _repositorioAtivo.RemoverAsync(ativo, cancellationToken);
    }
}
