import { api } from './api';
import type { AtualizarTipoAtivoComando, CadastrarTipoAtivoComando, TipoAtivoDto } from '../types/tipoAtivo';

export const tiposAtivoService = {
  async listar(): Promise<TipoAtivoDto[]> {
    const { data } = await api.get<TipoAtivoDto[]>('/tipos-ativo');
    return data;
  },

  async obterPorId(id: string): Promise<TipoAtivoDto> {
    const { data } = await api.get<TipoAtivoDto>(`/tipos-ativo/${id}`);
    return data;
  },

  async cadastrar(comando: CadastrarTipoAtivoComando): Promise<TipoAtivoDto> {
    const { data } = await api.post<TipoAtivoDto>('/tipos-ativo', comando);
    return data;
  },

  async atualizar(id: string, comando: AtualizarTipoAtivoComando): Promise<TipoAtivoDto> {
    const { data } = await api.put<TipoAtivoDto>(`/tipos-ativo/${id}`, comando);
    return data;
  },

  async remover(id: string): Promise<void> {
    await api.delete(`/tipos-ativo/${id}`);
  },
};
