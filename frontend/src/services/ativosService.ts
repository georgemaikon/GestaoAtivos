import { api } from './api';
import type { AtivoDto, AtualizarAtivoComando, CadastrarAtivoComando } from '../types/ativo';

export const ativosService = {
  async listar(): Promise<AtivoDto[]> {
    const { data } = await api.get<AtivoDto[]>('/ativos');
    return data;
  },

  async obterPorId(id: string): Promise<AtivoDto> {
    const { data } = await api.get<AtivoDto>(`/ativos/${id}`);
    return data;
  },

  async cadastrar(comando: CadastrarAtivoComando): Promise<AtivoDto> {
    const { data } = await api.post<AtivoDto>('/ativos', comando);
    return data;
  },

  async atualizar(id: string, comando: AtualizarAtivoComando): Promise<AtivoDto> {
    const { data } = await api.put<AtivoDto>(`/ativos/${id}`, comando);
    return data;
  },

  async remover(id: string): Promise<void> {
    await api.delete(`/ativos/${id}`);
  },
};
