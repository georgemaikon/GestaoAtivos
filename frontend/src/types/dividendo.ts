export type TipoProvento = 'Dividendo' | 'JCP' | 'Rendimento' | 'Liquidacao';

export const TIPOS_PROVENTO: TipoProvento[] = ['Dividendo', 'JCP', 'Rendimento', 'Liquidacao'];

export const RUTULO_TIPO_PROVENTO: Record<TipoProvento, string> = {
  Dividendo: 'Dividendo',
  JCP: 'JCP (Juros sobre Capital Próprio)',
  Rendimento: 'Rendimento',
  Liquidacao: 'Liquidação',
};

export interface DividendoDto {
  id: string;
  ativoId: string;
  ticker: string;
  dataEx: string;
  dataPagamento: string;
  tipoProvento: TipoProvento;
  valorPorCota: number;
  quantidadeNaData: number;
  valorTotal: number;
  criadoEm: string;
}

export interface LancarDividendoComando {
  ativoId: string;
  dataEx: string;
  dataPagamento: string;
  tipoProvento: TipoProvento;
  valorPorCota: number;
  quantidadeNaData?: number | null;
}

export interface ResumoDividendosPorAtivoDto {
  ticker: string;
  totalRecebido: number;
}

export interface ResumoDividendosDto {
  ano: number;
  totalRecebido: number;
  porAtivo: ResumoDividendosPorAtivoDto[];
}
