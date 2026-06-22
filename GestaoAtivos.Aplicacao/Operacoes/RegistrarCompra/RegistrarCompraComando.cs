namespace GestaoAtivos.Aplicacao.Operacoes.RegistrarCompra;

public record RegistrarCompraComando(Guid AtivoId, DateOnly Data, decimal Quantidade, decimal PrecoUnitario);
