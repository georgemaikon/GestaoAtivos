export interface PosicaoAtivoDto {
  id: string;
  ativoId: string;
  ticker: string;
  nomeAtivo: string;
  tipoAtivo: string;
  quantidadeTotal: number;
  custoMedio: number;
  valorInvestido: number;
  cotacaoAtual: number | null;
  valorAtual: number | null;
  ganhoPerda: number | null;
  ganhoPerdaPercent: number | null;
  percCarteira: number | null;
}
