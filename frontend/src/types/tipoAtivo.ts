export interface TipoAtivoDto {
  id: string;
  nome: string;
  descricao: string;
  criadoEm: string;
}

export interface CadastrarTipoAtivoComando {
  nome: string;
  descricao: string;
}

export interface AtualizarTipoAtivoComando {
  nome: string;
  descricao: string;
}
