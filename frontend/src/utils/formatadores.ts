export function formatarMoeda(valor: number | null | undefined): string {
  if (valor === null || valor === undefined) return '—';
  return valor.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
}

export function formatarNumero(valor: number | null | undefined, casasDecimais = 2): string {
  if (valor === null || valor === undefined) return '—';
  return valor.toLocaleString('pt-BR', { minimumFractionDigits: casasDecimais, maximumFractionDigits: casasDecimais });
}

export function formatarPercentual(valor: number | null | undefined): string {
  if (valor === null || valor === undefined) return '—';
  return `${valor.toLocaleString('pt-BR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}%`;
}

export function formatarData(valor: string | null | undefined): string {
  if (!valor) return '—';
  const [ano, mes, dia] = valor.split('T')[0].split('-');
  return `${dia}/${mes}/${ano}`;
}

export function dataDeHojeIso(): string {
  return new Date().toISOString().split('T')[0];
}
