import { useEffect, useMemo, useState } from 'react';
import Box from '@mui/material/Box';
import Card from '@mui/material/Card';
import CardContent from '@mui/material/CardContent';
import Chip from '@mui/material/Chip';
import Grid from '@mui/material/Grid';
import Paper from '@mui/material/Paper';
import Table from '@mui/material/Table';
import TableBody from '@mui/material/TableBody';
import TableCell from '@mui/material/TableCell';
import TableContainer from '@mui/material/TableContainer';
import TableHead from '@mui/material/TableHead';
import TableRow from '@mui/material/TableRow';
import Typography from '@mui/material/Typography';
import { AlertaErro } from '../components/comum/AlertaErro';
import { EstadoCarregando } from '../components/comum/EstadoCarregando';
import { obterMensagemErro } from '../services/api';
import { posicoesService } from '../services/posicoesService';
import type { PosicaoAtivoDto } from '../types/posicao';
import { formatarMoeda, formatarNumero, formatarPercentual } from '../utils/formatadores';

export function CarteiraPage() {
  const [posicoes, setPosicoes] = useState<PosicaoAtivoDto[] | null>(null);
  const [erro, setErro] = useState<string | null>(null);

  useEffect(() => {
    posicoesService
      .obterCarteira()
      .then(setPosicoes)
      .catch((e) => setErro(obterMensagemErro(e)));
  }, []);

  const totais = useMemo(() => {
    if (!posicoes) return null;
    const totalInvestido = posicoes.reduce((soma, p) => soma + p.valorInvestido, 0);
    const temCotacoes = posicoes.some((p) => p.valorAtual !== null);
    const totalAtual = posicoes.reduce((soma, p) => soma + (p.valorAtual ?? p.valorInvestido), 0);
    const ganhoPerda = temCotacoes ? totalAtual - totalInvestido : null;
    const ganhoPerdaPercent = ganhoPerda !== null && totalInvestido > 0 ? (ganhoPerda / totalInvestido) * 100 : null;
    return { totalInvestido, totalAtual, ganhoPerda, ganhoPerdaPercent, temCotacoes };
  }, [posicoes]);

  if (!posicoes) {
    return (
      <>
        <EstadoCarregando mensagem="Carregando carteira..." />
        <AlertaErro mensagem={erro} aoFechar={() => setErro(null)} />
      </>
    );
  }

  return (
    <Box>
      <Typography variant="h5" gutterBottom>
        Carteira
      </Typography>

      <Grid container spacing={2} sx={{ mb: 3 }}>
        <Grid size={{ xs: 12, md: 4 }}>
          <Card>
            <CardContent>
              <Typography color="text.secondary" variant="body2">
                Valor Investido
              </Typography>
              <Typography variant="h5">{formatarMoeda(totais?.totalInvestido)}</Typography>
            </CardContent>
          </Card>
        </Grid>
        <Grid size={{ xs: 12, md: 4 }}>
          <Card>
            <CardContent>
              <Typography color="text.secondary" variant="body2">
                Valor Atual
              </Typography>
              <Typography variant="h5">
                {totais?.temCotacoes ? formatarMoeda(totais?.totalAtual) : 'Cotações indisponíveis'}
              </Typography>
            </CardContent>
          </Card>
        </Grid>
        <Grid size={{ xs: 12, md: 4 }}>
          <Card>
            <CardContent>
              <Typography color="text.secondary" variant="body2">
                Ganho / Perda
              </Typography>
              <Typography
                variant="h5"
                color={
                  totais?.ganhoPerda === null || totais?.ganhoPerda === undefined
                    ? 'text.primary'
                    : totais.ganhoPerda >= 0
                      ? 'success.main'
                      : 'error.main'
                }
              >
                {totais?.ganhoPerda === null ? '—' : formatarMoeda(totais?.ganhoPerda)}
                {totais?.ganhoPerdaPercent !== null && totais?.ganhoPerdaPercent !== undefined
                  ? ` (${formatarPercentual(totais.ganhoPerdaPercent)})`
                  : ''}
              </Typography>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      {posicoes.length === 0 ? (
        <Paper sx={{ p: 4, textAlign: 'center' }}>
          <Typography color="text.secondary">
            Nenhuma posição na carteira ainda. Registre uma compra na tela de Operações para começar.
          </Typography>
        </Paper>
      ) : (
        <TableContainer component={Paper}>
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>Ticker</TableCell>
                <TableCell>Nome</TableCell>
                <TableCell>Tipo</TableCell>
                <TableCell align="right">Quantidade</TableCell>
                <TableCell align="right">Custo Médio</TableCell>
                <TableCell align="right">Valor Investido</TableCell>
                <TableCell align="right">Cotação Atual</TableCell>
                <TableCell align="right">Valor Atual</TableCell>
                <TableCell align="right">Ganho/Perda</TableCell>
                <TableCell align="right">% Carteira</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {posicoes.map((posicao) => (
                <TableRow key={posicao.id} hover>
                  <TableCell>
                    <Typography sx={{ fontWeight: 600 }}>{posicao.ticker}</Typography>
                  </TableCell>
                  <TableCell>{posicao.nomeAtivo}</TableCell>
                  <TableCell>{posicao.tipoAtivo}</TableCell>
                  <TableCell align="right">{formatarNumero(posicao.quantidadeTotal)}</TableCell>
                  <TableCell align="right">{formatarMoeda(posicao.custoMedio)}</TableCell>
                  <TableCell align="right">{formatarMoeda(posicao.valorInvestido)}</TableCell>
                  <TableCell align="right">{formatarMoeda(posicao.cotacaoAtual)}</TableCell>
                  <TableCell align="right">{formatarMoeda(posicao.valorAtual)}</TableCell>
                  <TableCell align="right">
                    {posicao.ganhoPerda === null ? (
                      '—'
                    ) : (
                      <Chip
                        size="small"
                        label={`${formatarMoeda(posicao.ganhoPerda)} (${formatarPercentual(posicao.ganhoPerdaPercent)})`}
                        color={posicao.ganhoPerda >= 0 ? 'success' : 'error'}
                        variant="outlined"
                      />
                    )}
                  </TableCell>
                  <TableCell align="right">{formatarPercentual(posicao.percCarteira)}</TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </TableContainer>
      )}

      <AlertaErro mensagem={erro} aoFechar={() => setErro(null)} />
    </Box>
  );
}
