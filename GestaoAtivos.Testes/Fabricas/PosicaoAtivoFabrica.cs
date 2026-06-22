using GestaoAtivos.Dominio.Entidades;

namespace GestaoAtivos.Testes.Fabricas;

public static class PosicaoAtivoFabrica
{
    public static PosicaoAtivo CriarValida(Guid? ativoId = null, decimal quantidade = 100, decimal custoMedio = 25.00m)
        => new(ativoId ?? Guid.NewGuid(), quantidade, custoMedio);
}
