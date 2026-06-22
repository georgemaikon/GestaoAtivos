using GestaoAtivos.Aplicacao.Comum;
using GestaoAtivos.Aplicacao.Dividendos.Dtos;

namespace GestaoAtivos.Aplicacao.Dividendos.Lancar;

public interface ILancarDividendoUsoCase : ICasoDeUso<LancarDividendoComando, DividendoDto> { }
