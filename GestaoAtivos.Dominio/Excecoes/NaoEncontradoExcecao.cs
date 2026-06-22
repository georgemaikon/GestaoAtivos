namespace GestaoAtivos.Dominio.Excecoes;

public class NaoEncontradoExcecao : DominioExcecao
{
    public NaoEncontradoExcecao(string entidade, object identificador)
        : base($"{entidade} com identificador '{identificador}' não foi encontrado.") { }
}
