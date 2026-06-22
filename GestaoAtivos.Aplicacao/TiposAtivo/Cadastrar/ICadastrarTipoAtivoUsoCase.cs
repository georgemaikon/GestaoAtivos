using GestaoAtivos.Aplicacao.Comum;
using GestaoAtivos.Aplicacao.TiposAtivo.Dtos;

namespace GestaoAtivos.Aplicacao.TiposAtivo.Cadastrar;

public interface ICadastrarTipoAtivoUsoCase : ICasoDeUso<CadastrarTipoAtivoComando, TipoAtivoDto> { }
