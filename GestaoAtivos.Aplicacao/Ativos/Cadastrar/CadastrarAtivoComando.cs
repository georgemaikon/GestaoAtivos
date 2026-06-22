namespace GestaoAtivos.Aplicacao.Ativos.Cadastrar;

public record CadastrarAtivoComando(string Ticker, string Nome, Guid TipoAtivoId, string? Setor, string? Segmento);
