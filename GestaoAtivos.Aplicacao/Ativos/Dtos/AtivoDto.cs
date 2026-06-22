namespace GestaoAtivos.Aplicacao.Ativos.Dtos;

public record AtivoDto(
    Guid Id,
    string Ticker,
    string Nome,
    Guid TipoAtivoId,
    string TipoAtivoNome,
    string? Setor,
    string? Segmento,
    DateTime CriadoEm);
