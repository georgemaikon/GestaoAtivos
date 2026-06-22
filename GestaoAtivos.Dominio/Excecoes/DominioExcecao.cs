namespace GestaoAtivos.Dominio.Excecoes;

public class DominioExcecao : Exception
{
    public DominioExcecao(string mensagem) : base(mensagem) { }
}
