using GestaoAtivos.Aplicacao.Ativos.Dtos;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.Ativos.ObterPorId;

public class ObterAtivoPorIdUsoCase : IObterAtivoPorIdUsoCase
{
    private readonly IRepositorioAtivo _repositorioAtivo;

    public ObterAtivoPorIdUsoCase(IRepositorioAtivo repositorioAtivo)
    {
        _repositorioAtivo = repositorioAtivo;
    }

    public async Task<AtivoDto> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ativo = await _repositorioAtivo.ListarComTipoAsync(cancellationToken);
        var ativoEncontrado = ativo.FirstOrDefault(a => a.Id == id)
            ?? throw new NaoEncontradoExcecao(nameof(Ativo), id);

        return new AtivoDto(ativoEncontrado.Id, ativoEncontrado.Ticker, ativoEncontrado.Nome, ativoEncontrado.TipoAtivoId, ativoEncontrado.TipoAtivo.Nome, ativoEncontrado.Setor, ativoEncontrado.Segmento, ativoEncontrado.CriadoEm);
    }
}
