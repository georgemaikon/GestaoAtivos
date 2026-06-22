export interface AtivoDto {
  id: string;
  ticker: string;
  nome: string;
  tipoAtivoId: string;
  tipoAtivoNome: string;
  setor?: string | null;
  segmento?: string | null;
  criadoEm: string;
}

export interface CadastrarAtivoComando {
  ticker: string;
  nome: string;
  tipoAtivoId: string;
  setor?: string | null;
  segmento?: string | null;
}

export interface AtualizarAtivoComando {
  nome: string;
  tipoAtivoId: string;
  setor?: string | null;
  segmento?: string | null;
}
