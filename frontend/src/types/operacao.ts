export type TipoOperacao = 'Compra' | 'Venda';

export interface OperacaoDto {
  id: string;
  ativoId: string;
  ticker: string;
  tipoOperacao: TipoOperacao;
  data: string;
  quantidade: number;
  precoUnitario: number;
  valorTotal: number;
  custoMedioNaVenda: number | null;
  lucroPrejuizoRealizado: number | null;
  criadoEm: string;
}

export interface RegistrarCompraComando {
  ativoId: string;
  data: string;
  quantidade: number;
  precoUnitario: number;
}

export interface RegistrarVendaComando {
  ativoId: string;
  data: string;
  quantidade: number;
  precoUnitario: number;
}
