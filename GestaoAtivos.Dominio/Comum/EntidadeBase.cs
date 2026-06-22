namespace GestaoAtivos.Dominio.Comum;

public abstract class EntidadeBase
{
    public Guid Id { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime? AtualizadoEm { get; private set; }

    protected EntidadeBase()
    {
        Id = Guid.NewGuid();
        CriadoEm = DateTime.UtcNow;
    }

    public void MarcarComoAtualizado() => AtualizadoEm = DateTime.UtcNow;
}
