using GestaoAtivos.Dominio.Entidades;

namespace GestaoAtivos.Testes.Fabricas;

public static class AtivoFabrica
{
    public static Ativo CriarValido(string ticker = "PETR4", string nome = "Petrobras", Guid? tipoAtivoId = null)
        => new(ticker, nome, tipoAtivoId ?? Guid.NewGuid());

    public static Ativo CriarFII(string ticker = "MXRF11", string nome = "Maxi Renda")
        => new(ticker, nome, Guid.NewGuid(), "Fundo Imobiliário", "Recebíveis");
}
