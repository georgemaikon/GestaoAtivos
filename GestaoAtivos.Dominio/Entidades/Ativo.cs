using GestaoAtivos.Dominio.Comum;
using GestaoAtivos.Dominio.Excecoes;

namespace GestaoAtivos.Dominio.Entidades;

public class Ativo : EntidadeBase
{
    public string Ticker { get; private set; } = string.Empty;
    public string Nome { get; private set; } = string.Empty;
    public Guid TipoAtivoId { get; private set; }
    public TipoAtivo TipoAtivo { get; private set; } = null!;
    public string? Setor { get; private set; }
    public string? Segmento { get; private set; }

    private Ativo() { }

    public Ativo(string ticker, string nome, Guid tipoAtivoId, string? setor = null, string? segmento = null)
    {
        ValidarTicker(ticker);
        ValidarNome(nome);
        ValidarTipoAtivoId(tipoAtivoId);
        Ticker = ticker.ToUpper().Trim();
        Nome = nome.Trim();
        TipoAtivoId = tipoAtivoId;
        Setor = setor?.Trim();
        Segmento = segmento?.Trim();
    }

    public void Atualizar(string nome, Guid tipoAtivoId, string? setor, string? segmento)
    {
        ValidarNome(nome);
        ValidarTipoAtivoId(tipoAtivoId);
        Nome = nome.Trim();
        TipoAtivoId = tipoAtivoId;
        Setor = setor?.Trim();
        Segmento = segmento?.Trim();
        MarcarComoAtualizado();
    }

    private static void ValidarTicker(string ticker)
    {
        if (string.IsNullOrWhiteSpace(ticker))
            throw new DominioExcecao("O ticker do ativo não pode ser vazio.");
        if (ticker.Length > 10)
            throw new DominioExcecao("O ticker do ativo não pode ultrapassar 10 caracteres.");
    }

    private static void ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DominioExcecao("O nome do ativo não pode ser vazio.");
        if (nome.Length > 200)
            throw new DominioExcecao("O nome do ativo não pode ultrapassar 200 caracteres.");
    }

    private static void ValidarTipoAtivoId(Guid tipoAtivoId)
    {
        if (tipoAtivoId == Guid.Empty)
            throw new DominioExcecao("O tipo de ativo deve ser informado.");
    }
}
