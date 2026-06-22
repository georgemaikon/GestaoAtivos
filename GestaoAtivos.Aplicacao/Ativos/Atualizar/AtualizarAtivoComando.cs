namespace GestaoAtivos.Aplicacao.Ativos.Atualizar;

public record AtualizarAtivoComando(Guid Id, string Nome, Guid TipoAtivoId, string? Setor, string? Segmento);
