namespace GestaoAtivos.Dominio.Servicos;

public interface IServicoCalculoCustoMedio
{
    decimal Calcular(decimal quantidadeAtual, decimal custoMedioAtual, decimal quantidadeNova, decimal precoUnitarioNovo);
}
