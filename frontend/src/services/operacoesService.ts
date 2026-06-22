import { api } from './api';
import type { OperacaoDto, RegistrarCompraComando, RegistrarVendaComando } from '../types/operacao';

export const operacoesService = {
  async listarPorAtivo(ativoId: string): Promise<OperacaoDto[]> {
    const { data } = await api.get<OperacaoDto[]>(`/operacoes/ativo/${ativoId}`);
    return data;
  },

  async registrarCompra(comando: RegistrarCompraComando): Promise<OperacaoDto> {
    const { data } = await api.post<OperacaoDto>('/operacoes/compra', comando);
    return data;
  },

  async registrarVenda(comando: RegistrarVendaComando): Promise<OperacaoDto> {
    const { data } = await api.post<OperacaoDto>('/operacoes/venda', comando);
    return data;
  },
};
