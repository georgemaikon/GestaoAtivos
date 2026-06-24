import { useEffect, useMemo, useState } from 'react';
import Box from '@mui/material/Box';
import Grid from '@mui/material/Grid';
import MenuItem from '@mui/material/MenuItem';
import Paper from '@mui/material/Paper';
import Stack from '@mui/material/Stack';
import Table from '@mui/material/Table';
import TableBody from '@mui/material/TableBody';
import TableCell from '@mui/material/TableCell';
import TableContainer from '@mui/material/TableContainer';
import TableHead from '@mui/material/TableHead';
import TableRow from '@mui/material/TableRow';
import TextField from '@mui/material/TextField';
import Typography from '@mui/material/Typography';
import { BarChart } from '@mui/x-charts/BarChart';
import { PieChart } from '@mui/x-charts/PieChart';
import { AlertaErro } from '../components/comum/AlertaErro';
import { EstadoCarregando } from '../components/comum/EstadoCarregando';
import { obterMensagemErro } from '../services/api';
import { ativosService } from '../services/ativosService';
import { dividendosService } from '../services/dividendosService';
import { posicoesService } from '../services/posicoesService';
import type { AtivoDto } from '../types/ativo';
import { RUTULO_TIPO_PROVENTO } from '../types/dividendo';
import type { DividendoDto } from '../types/dividendo';
import type { PosicaoAtivoDto } from '../types/posicao';
import { formatarMoeda } from '../utils/formatadores';

const ANO_ATUAL = new Date().getFullYear();
const NOMES_MESES = ['Jan', 'Fev', 'Mar', 'Abr', 'Mai', 'Jun', 'Jul', 'Ago', 'Set', 'Out', 'Nov', 'Dez'];
const TOTAL_COLUNAS = 1 + NOMES_MESES.length + 1;
const SETOR_NAO_INFORMADO = 'Não informado';

function extrairMes(dataIso: string): number {
  return Number(dataIso.split('T')[0].split('-')[1]) - 1;
}

function agruparValorPorChave<T>(itens: T[], obterChave: (item: T) => string, obterValor: (item: T) => number) {
  const mapa = new Map<string, number>();
  for (const item of itens) {
    const chave = obterChave(item);
    mapa.set(chave, (mapa.get(chave) ?? 0) + obterValor(item));
  }
  return Array.from(mapa, ([label, value], id) => ({ id, label, value }));
}

export function PainelPage() {
  const [posicoes, setPosicoes] = useState<PosicaoAtivoDto[] | null>(null);
  const [ativos, setAtivos] = useState<AtivoDto[] | null>(null);
  const [dividendos, setDividendos] = useState<DividendoDto[] | null>(null);
  const [ano, setAno] = useState(ANO_ATUAL);
  const [erro, setErro] = useState<string | null>(null);

  useEffect(() => {
    posicoesService
      .obterCarteira()
      .then(setPosicoes)
      .catch((e) => setErro(obterMensagemErro(e)));
    ativosService
      .listar()
      .then(setAtivos)
      .catch((e) => setErro(obterMensagemErro(e)));
  }, []);

  useEffect(() => {
    setDividendos(null);
    dividendosService
      .listar({ dataInicio: `${ano}-01-01`, dataFim: `${ano}-12-31` })
      .then(setDividendos)
      .catch((e) => setErro(obterMensagemErro(e)));
  }, [ano]);

  const dadosPorTipoAtivo = useMemo(
    () => agruparValorPorChave(posicoes ?? [], (p) => p.tipoAtivo, (p) => p.valorInvestido),
    [posicoes],
  );

  const dadosPorSetor = useMemo(() => {
    if (!posicoes || !ativos) return [];
    const setorPorAtivoId = new Map(ativos.map((a) => [a.id, a.setor?.trim() || SETOR_NAO_INFORMADO]));
    return agruparValorPorChave(
      posicoes,
      (p) => setorPorAtivoId.get(p.ativoId) ?? SETOR_NAO_INFORMADO,
      (p) => p.valorInvestido,
    );
  }, [posicoes, ativos]);

  const dadosPorTipoProvento = useMemo(
    () =>
      agruparValorPorChave(
        dividendos ?? [],
        (d) => RUTULO_TIPO_PROVENTO[d.tipoProvento],
        (d) => d.valorTotal,
      ),
    [dividendos],
  );

  const dividendosPorAtivoEMes = useMemo(() => {
    if (!dividendos) return [];
    const porTicker = new Map<string, number[]>();
    for (const dividendo of dividendos) {
      const valores = porTicker.get(dividendo.ticker) ?? new Array(12).fill(0);
      valores[extrairMes(dividendo.dataPagamento)] += dividendo.valorTotal;
      porTicker.set(dividendo.ticker, valores);
    }
    return Array.from(porTicker, ([ticker, valoresPorMes]) => ({
      ticker,
      valoresPorMes,
      total: valoresPorMes.reduce((soma, valor) => soma + valor, 0),
    })).sort((a, b) => a.ticker.localeCompare(b.ticker));
  }, [dividendos]);

  const totaisPorMes = useMemo(() => {
    const totais = new Array(12).fill(0);
    for (const linha of dividendosPorAtivoEMes) {
      linha.valoresPorMes.forEach((valor, indice) => {
        totais[indice] += valor;
      });
    }
    return totais;
  }, [dividendosPorAtivoEMes]);

  if (!posicoes || !ativos) {
    return (
      <>
        <EstadoCarregando mensagem="Carregando painel..." />
        <AlertaErro mensagem={erro} aoFechar={() => setErro(null)} />
      </>
    );
  }

  return (
    <Box>
      <Typography variant="h5" gutterBottom>
        Painel
      </Typography>

      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid size={{ xs: 12, md: 6 }}>
          <Paper sx={{ p: 3, height: '100%' }}>
            <Typography variant="h6" gutterBottom>
              Valor Investido por Tipo de Ativo
            </Typography>
            {dadosPorTipoAtivo.length === 0 ? (
              <Typography color="text.secondary" sx={{ py: 4, textAlign: 'center' }}>
                Nenhuma posição na carteira ainda.
              </Typography>
            ) : (
              <PieChart
                series={[{ data: dadosPorTipoAtivo, innerRadius: 50, paddingAngle: 1, valueFormatter: (item) => formatarMoeda(item.value) }]}
                height={280}
              />
            )}
          </Paper>
        </Grid>
        <Grid size={{ xs: 12, md: 6 }}>
          <Paper sx={{ p: 3, height: '100%' }}>
            <Typography variant="h6" gutterBottom>
              Valor Investido por Setor
            </Typography>
            {dadosPorSetor.length === 0 ? (
              <Typography color="text.secondary" sx={{ py: 4, textAlign: 'center' }}>
                Nenhuma posição na carteira ainda.
              </Typography>
            ) : (
              <PieChart
                series={[{ data: dadosPorSetor, innerRadius: 50, paddingAngle: 1, valueFormatter: (item) => formatarMoeda(item.value) }]}
                height={280}
              />
            )}
          </Paper>
        </Grid>
      </Grid>

      <Stack direction="row" sx={{ mb: 2, justifyContent: 'space-between', alignItems: 'center' }}>
        <Typography variant="h6">Dividendos em {ano}</Typography>
        <TextField select size="small" value={ano} onChange={(e) => setAno(Number(e.target.value))} sx={{ width: 120 }}>
          {Array.from({ length: 6 }, (_, i) => ANO_ATUAL - i).map((opcaoAno) => (
            <MenuItem key={opcaoAno} value={opcaoAno}>
              {opcaoAno}
            </MenuItem>
          ))}
        </TextField>
      </Stack>

      {!dividendos ? (
        <EstadoCarregando mensagem="Carregando dividendos..." />
      ) : (
        <>
          <Grid container spacing={3} sx={{ mb: 4 }}>
            <Grid size={{ xs: 12, md: 6 }}>
              <Paper sx={{ p: 3, height: '100%' }}>
                <Typography variant="subtitle1" gutterBottom>
                  Recebido por Mês
                </Typography>
                {dividendosPorAtivoEMes.length === 0 ? (
                  <Typography color="text.secondary" sx={{ py: 4, textAlign: 'center' }}>
                    Nenhum provento recebido em {ano}.
                  </Typography>
                ) : (
                  <BarChart
                    xAxis={[{ data: NOMES_MESES, scaleType: 'band' }]}
                    series={[{ data: totaisPorMes, valueFormatter: (valor) => formatarMoeda(valor) }]}
                    height={280}
                  />
                )}
              </Paper>
            </Grid>
            <Grid size={{ xs: 12, md: 6 }}>
              <Paper sx={{ p: 3, height: '100%' }}>
                <Typography variant="subtitle1" gutterBottom>
                  Por Tipo de Provento
                </Typography>
                {dadosPorTipoProvento.length === 0 ? (
                  <Typography color="text.secondary" sx={{ py: 4, textAlign: 'center' }}>
                    Nenhum provento recebido em {ano}.
                  </Typography>
                ) : (
                  <PieChart
                    series={[{ data: dadosPorTipoProvento, innerRadius: 50, paddingAngle: 1, valueFormatter: (item) => formatarMoeda(item.value) }]}
                    height={280}
                  />
                )}
              </Paper>
            </Grid>
          </Grid>

          <Paper sx={{ p: 3 }}>
            <Typography variant="subtitle1" gutterBottom>
              Detalhamento por Ativo e Mês
            </Typography>
            <TableContainer>
              <Table size="small">
                <TableHead>
                  <TableRow>
                    <TableCell>Ativo</TableCell>
                    {NOMES_MESES.map((nomeMes) => (
                      <TableCell key={nomeMes} align="right">
                        {nomeMes}
                      </TableCell>
                    ))}
                    <TableCell align="right">Total</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {dividendosPorAtivoEMes.map((linha) => (
                    <TableRow key={linha.ticker} hover>
                      <TableCell>
                        <Typography sx={{ fontWeight: 600 }}>{linha.ticker}</Typography>
                      </TableCell>
                      {linha.valoresPorMes.map((valor, indice) => (
                        <TableCell key={indice} align="right">
                          {valor === 0 ? '—' : formatarMoeda(valor)}
                        </TableCell>
                      ))}
                      <TableCell align="right">
                        <Typography sx={{ fontWeight: 600 }}>{formatarMoeda(linha.total)}</Typography>
                      </TableCell>
                    </TableRow>
                  ))}
                  {dividendosPorAtivoEMes.length === 0 && (
                    <TableRow>
                      <TableCell colSpan={TOTAL_COLUNAS} align="center">
                        <Typography color="text.secondary" sx={{ py: 2 }}>
                          Nenhum provento recebido em {ano}.
                        </Typography>
                      </TableCell>
                    </TableRow>
                  )}
                  {dividendosPorAtivoEMes.length > 0 && (
                    <TableRow>
                      <TableCell>
                        <Typography sx={{ fontWeight: 600 }}>Total</Typography>
                      </TableCell>
                      {totaisPorMes.map((valor, indice) => (
                        <TableCell key={indice} align="right">
                          <Typography sx={{ fontWeight: 600 }}>{valor === 0 ? '—' : formatarMoeda(valor)}</Typography>
                        </TableCell>
                      ))}
                      <TableCell align="right">
                        <Typography sx={{ fontWeight: 600 }}>
                          {formatarMoeda(totaisPorMes.reduce((soma, valor) => soma + valor, 0))}
                        </Typography>
                      </TableCell>
                    </TableRow>
                  )}
                </TableBody>
              </Table>
            </TableContainer>
          </Paper>
        </>
      )}

      <AlertaErro mensagem={erro} aoFechar={() => setErro(null)} />
    </Box>
  );
}
