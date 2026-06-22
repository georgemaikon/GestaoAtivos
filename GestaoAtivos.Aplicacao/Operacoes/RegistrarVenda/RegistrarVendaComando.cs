namespace GestaoAtivos.Aplicacao.Operacoes.RegistrarVenda;

public record RegistrarVendaComando(Guid AtivoId, DateOnly Data, decimal Quantidade, decimal PrecoUnitario);
