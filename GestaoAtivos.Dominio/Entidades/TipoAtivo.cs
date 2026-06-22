using GestaoAtivos.Dominio.Comum;
using GestaoAtivos.Dominio.Excecoes;

namespace GestaoAtivos.Dominio.Entidades;

public class TipoAtivo : EntidadeBase
{
    public string Nome { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;

    private TipoAtivo() { }

    public TipoAtivo(string nome, string descricao)
    {
        ValidarNome(nome);
        ValidarDescricao(descricao);
        Nome = nome.Trim();
        Descricao = descricao.Trim();
    }

    public void Atualizar(string nome, string descricao)
    {
        ValidarNome(nome);
        ValidarDescricao(descricao);
        Nome = nome.Trim();
        Descricao = descricao.Trim();
        MarcarComoAtualizado();
    }

    private static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DominioExcecao("O nome do tipo de ativo não pode ser vazio.");
        if (nome.Length > 100)
            throw new DominioExcecao("O nome do tipo de ativo não pode ultrapassar 100 caracteres.");
    }

    private static void ValidarDescricao(string descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
            throw new DominioExcecao("A descrição do tipo de ativo não pode ser vazia.");
        if (descricao.Length > 500)
            throw new DominioExcecao("A descrição do tipo de ativo não pode ultrapassar 500 caracteres.");
    }
}
