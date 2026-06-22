using GestaoAtivos.Dominio.Entidades;

namespace GestaoAtivos.Testes.Fabricas;

public static class TipoAtivoFabrica
{
    public static TipoAtivo CriarValido(string nome = "Ação", string descricao = "Ações listadas na B3")
        => new(nome, descricao);
}
