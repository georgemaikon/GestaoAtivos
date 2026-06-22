import { api } from './api';
import type { PosicaoAtivoDto } from '../types/posicao';

export const posicoesService = {
  async obterCarteira(): Promise<PosicaoAtivoDto[]> {
    const { data } = await api.get<PosicaoAtivoDto[]>('/posicoes');
    return data;
  },

  async obterPorAtivo(ativoId: string): Promise<PosicaoAtivoDto> {
    const { data } = await api.get<PosicaoAtivoDto>(`/posicoes/ativo/${ativoId}`);
    return data;
  },
};
