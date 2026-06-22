import { api } from './api';
import type { DividendoDto, LancarDividendoComando, ResumoDividendosDto } from '../types/dividendo';

export interface FiltroDividendos {
  ativoId?: string;
  dataInicio?: string;
  dataFim?: string;
}

export const dividendosService = {
  async listar(filtro: FiltroDividendos = {}): Promise<DividendoDto[]> {
    const { data } = await api.get<DividendoDto[]>('/dividendos', { params: filtro });
    return data;
  },

  async obterResumo(ano: number): Promise<ResumoDividendosDto> {
    const { data } = await api.get<ResumoDividendosDto>(`/dividendos/resumo/${ano}`);
    return data;
  },

  async lancar(comando: LancarDividendoComando): Promise<DividendoDto> {
    const { data } = await api.post<DividendoDto>('/dividendos', comando);
    return data;
  },
};
