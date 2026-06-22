import axios from 'axios';

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'http://localhost:5276/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

export interface ErroApi {
  erro: string;
  statusCode: number;
}

export function obterMensagemErro(erro: unknown): string {
  if (axios.isAxiosError(erro)) {
    const dados = erro.response?.data as ErroApi | undefined;
    if (dados?.erro) return dados.erro;
    if (erro.message === 'Network Error') return 'Não foi possível conectar à API. Verifique se o backend está em execução.';
  }
  return 'Ocorreu um erro inesperado. Tente novamente.';
}
