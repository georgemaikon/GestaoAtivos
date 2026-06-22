namespace GestaoAtivos.Aplicacao.Comum;

public interface ICasoDeUso<TEntrada, TSaida>
{
    Task<TSaida> ExecutarAsync(TEntrada entrada, CancellationToken cancellationToken = default);
}

public interface ICasoDeUso<TEntrada>
{
    Task ExecutarAsync(TEntrada entrada, CancellationToken cancellationToken = default);
}
