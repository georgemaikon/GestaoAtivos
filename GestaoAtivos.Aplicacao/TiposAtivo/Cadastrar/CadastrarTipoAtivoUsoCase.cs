using GestaoAtivos.Aplicacao.TiposAtivo.Dtos;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.TiposAtivo.Cadastrar;

public class CadastrarTipoAtivoUsoCase : ICadastrarTipoAtivoUsoCase
{
    private readonly IRepositorioTipoAtivo _repositorioTipoAtivo;

    public CadastrarTipoAtivoUsoCase(IRepositorioTipoAtivo repositorioTipoAtivo)
    {
        _repositorioTipoAtivo = repositorioTipoAtivo;
    }

    public async Task<TipoAtivoDto> ExecutarAsync(CadastrarTipoAtivoComando comando, CancellationToken cancellationToken = default)
    {
        var nomeJaExiste = await _repositorioTipoAtivo.ExistePorNomeAsync(comando.Nome, cancellationToken);
        if (nomeJaExiste)
            throw new OperacaoInvalidaExcecao($"Já existe um tipo de ativo com o nome '{comando.Nome}'.");

        var tipoAtivo = new TipoAtivo(comando.Nome, comando.Descricao);
        await _repositorioTipoAtivo.AdicionarAsync(tipoAtivo, cancellationToken);

        return new TipoAtivoDto(tipoAtivo.Id, tipoAtivo.Nome, tipoAtivo.Descricao, tipoAtivo.CriadoEm);
    }
}
