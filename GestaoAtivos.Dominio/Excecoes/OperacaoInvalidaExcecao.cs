namespace GestaoAtivos.Dominio.Excecoes;

public class OperacaoInvalidaExcecao : DominioExcecao
{
    public OperacaoInvalidaExcecao(string mensagem) : base(mensagem) { }
}
