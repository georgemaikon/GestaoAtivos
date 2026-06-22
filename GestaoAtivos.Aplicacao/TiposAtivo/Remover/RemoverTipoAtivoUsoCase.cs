using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.TiposAtivo.Remover;

public class RemoverTipoAtivoUsoCase : IRemoverTipoAtivoUsoCase
{
    private readonly IRepositorioTipoAtivo _repositorioTipoAtivo;

    public RemoverTipoAtivoUsoCase(IRepositorioTipoAtivo repositorioTipoAtivo)
    {
        _repositorioTipoAtivo = repositorioTipoAtivo;
    }

    public async Task ExecutarAsync(RemoverTipoAtivoComando comando, CancellationToken cancellationToken = default)
    {
        var tipoAtivo = await _repositorioTipoAtivo.ObterPorIdAsync(comando.Id, cancellationToken)
            ?? throw new NaoEncontradoExcecao(nameof(TipoAtivo), comando.Id);

        await _repositorioTipoAtivo.RemoverAsync(tipoAtivo, cancellationToken);
    }
}
