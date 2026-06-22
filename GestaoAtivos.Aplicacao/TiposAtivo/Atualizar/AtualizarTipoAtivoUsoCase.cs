using GestaoAtivos.Aplicacao.TiposAtivo.Dtos;
using GestaoAtivos.Dominio.Entidades;
using GestaoAtivos.Dominio.Excecoes;
using GestaoAtivos.Dominio.Repositorios;

namespace GestaoAtivos.Aplicacao.TiposAtivo.Atualizar;

public class AtualizarTipoAtivoUsoCase : IAtualizarTipoAtivoUsoCase
{
    private readonly IRepositorioTipoAtivo _repositorioTipoAtivo;

    public AtualizarTipoAtivoUsoCase(IRepositorioTipoAtivo repositorioTipoAtivo)
    {
        _repositorioTipoAtivo = repositorioTipoAtivo;
    }

    public async Task<TipoAtivoDto> ExecutarAsync(AtualizarTipoAtivoComando comando, CancellationToken cancellationToken = default)
    {
        var tipoAtivo = await _repositorioTipoAtivo.ObterPorIdAsync(comando.Id, cancellationToken)
            ?? throw new NaoEncontradoExcecao(nameof(TipoAtivo), comando.Id);

        var nomeJaUsado = await _repositorioTipoAtivo.ExistePorNomeExcetoIdAsync(comando.Nome, comando.Id, cancellationToken);
        if (nomeJaUsado)
            throw new OperacaoInvalidaExcecao($"Já existe outro tipo de ativo com o nome '{comando.Nome}'.");

        tipoAtivo.Atualizar(comando.Nome, comando.Descricao);
        await _repositorioTipoAtivo.AtualizarAsync(tipoAtivo, cancellationToken);

        return new TipoAtivoDto(tipoAtivo.Id, tipoAtivo.Nome, tipoAtivo.Descricao, tipoAtivo.CriadoEm);
    }
}
