import { useEffect, useState } from 'react';
import Box from '@mui/material/Box';
import Button from '@mui/material/Button';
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
import { AlertaErro } from '../components/comum/AlertaErro';
import { SeletorAtivoComCriacao } from '../components/comum/SeletorAtivoComCriacao';
import { obterMensagemErro } from '../services/api';
import { ativosService } from '../services/ativosService';
import { dividendosService } from '../services/dividendosService';
import { tiposAtivoService } from '../services/tiposAtivoService';
import type { AtivoDto } from '../types/ativo';
import type { DividendoDto, ResumoDividendosDto, TipoProvento } from '../types/dividendo';
import { RUTULO_TIPO_PROVENTO, TIPOS_PROVENTO } from '../types/dividendo';
import type { TipoAtivoDto } from '../types/tipoAtivo';
import { dataDeHojeIso, formatarData, formatarMoeda, formatarNumero } from '../utils/formatadores';

const ANO_ATUAL = new Date().getFullYear();

export function DividendosPage() {
  const [ativos, setAtivos] = useState<AtivoDto[]>([]);
  const [tipos, setTipos] = useState<TipoAtivoDto[]>([]);
  const [dividendos, setDividendos] = useState<DividendoDto[] | null>(null);
  const [resumo, setResumo] = useState<ResumoDividendosDto | null>(null);
  const [ano, setAno] = useState(ANO_ATUAL);
  const [erro, setErro] = useState<string | null>(null);
  const [sucesso, setSucesso] = useState<string | null>(null);

  const [ativoSelecionado, setAtivoSelecionado] = useState<AtivoDto | null>(null);
  const [dataEx, setDataEx] = useState(dataDeHojeIso());
  const [dataPagamento, setDataPagamento] = useState(dataDeHojeIso());
  const [tipoProvento, setTipoProvento] = useState<TipoProvento>('Dividendo');
  const [valorPorCota, setValorPorCota] = useState('');
  const [quantidadeNaData, setQuantidadeNaData] = useState('');
  const [lancando, setLancando] = useState(false);

  function carregarDividendos() {
    dividendosService
      .listar()
      .then(setDividendos)
      .catch((e) => setErro(obterMensagemErro(e)));
  }

  function carregarResumo(anoConsultado: number) {
    dividendosService
      .obterResumo(anoConsultado)
      .then(setResumo)
      .catch((e) => setErro(obterMensagemErro(e)));
  }

  useEffect(() => {
    ativosService.listar().then(setAtivos).catch((e) => setErro(obterMensagemErro(e)));
    tiposAtivoService.listar().then(setTipos).catch((e) => setErro(obterMensagemErro(e)));
    carregarDividendos();
  }, []);

  useEffect(() => {
    carregarResumo(ano);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [ano]);

  async function lancarDividendo() {
    if (!ativoSelecionado) {
      setErro('Selecione o ativo.');
      return;
    }
    setLancando(true);
    try {
      await dividendosService.lancar({
        ativoId: ativoSelecionado.id,
        dataEx,
        dataPagamento,
        tipoProvento,
        valorPorCota: Number(valorPorCota),
        quantidadeNaData: quantidadeNaData ? Number(quantidadeNaData) : null,
      });
      setSucesso('Provento lançado com sucesso.');
      setValorPorCota('');
      setQuantidadeNaData('');
      carregarDividendos();
      carregarResumo(ano);
    } catch (e) {
      setErro(obterMensagemErro(e));
    } finally {
      setLancando(false);
    }
  }

  return (
    <Box>
      <Typography variant="h5" gutterBottom>
        Dividendos
      </Typography>

      <Paper sx={{ p: 3, mb: 3 }}>
        <Typography variant="h6" gutterBottom>
          Lançar Provento
        </Typography>
        <Stack spacing={2}>
          <Grid container spacing={2}>
            <Grid size={{ xs: 12, md: 4 }}>
              <SeletorAtivoComCriacao
                rotulo="Ativo (busque pelo ticker)"
                ativos={ativos}
                tipos={tipos}
                valor={ativoSelecionado}
                aoSelecionar={setAtivoSelecionado}
                aoCriarAtivo={(ativo) => setAtivos((atual) => [...atual, ativo])}
                aoCriarTipo={(tipo) => setTipos((atual) => [...atual, tipo])}
                aoErro={setErro}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 2 }}>
              <TextField
                select
                label="Tipo de Provento"
                value={tipoProvento}
                onChange={(e) => setTipoProvento(e.target.value as TipoProvento)}
                fullWidth
              >
                {TIPOS_PROVENTO.map((tipo) => (
                  <MenuItem key={tipo} value={tipo}>
                    {RUTULO_TIPO_PROVENTO[tipo]}
                  </MenuItem>
                ))}
              </TextField>
            </Grid>
            <Grid size={{ xs: 12, md: 3 }}>
              <TextField
                label="Data Ex"
                type="date"
                value={dataEx}
                onChange={(e) => setDataEx(e.target.value)}
                fullWidth
                slotProps={{ inputLabel: { shrink: true } }}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 3 }}>
              <TextField
                label="Data de Pagamento"
                type="date"
                value={dataPagamento}
                onChange={(e) => setDataPagamento(e.target.value)}
                fullWidth
                slotProps={{ inputLabel: { shrink: true } }}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 4 }}>
              <TextField
                label="Valor por Cota (R$)"
                type="number"
                value={valorPorCota}
                onChange={(e) => setValorPorCota(e.target.value)}
                fullWidth
              />
            </Grid>
            <Grid size={{ xs: 12, md: 4 }}>
              <TextField
                label="Quantidade na Data"
                type="number"
                value={quantidadeNaData}
                onChange={(e) => setQuantidadeNaData(e.target.value)}
                helperText="Opcional: deixe em branco para usar a quantidade atual em carteira"
                fullWidth
              />
            </Grid>
          </Grid>

          <Box>
            <Button
              variant="contained"
              onClick={lancarDividendo}
              disabled={lancando || !ativoSelecionado || !valorPorCota}
            >
              Lançar Provento
            </Button>
          </Box>
        </Stack>
      </Paper>

      <Grid container spacing={3} sx={{ mb: 3 }}>
        <Grid size={{ xs: 12, md: 5 }}>
          <Paper sx={{ p: 3 }}>
            <Stack direction="row" sx={{ mb: 2, justifyContent: 'space-between', alignItems: 'center' }}>
              <Typography variant="h6">Resumo do Ano</Typography>
              <TextField
                select
                size="small"
                value={ano}
                onChange={(e) => setAno(Number(e.target.value))}
                sx={{ width: 120 }}
              >
                {Array.from({ length: 6 }, (_, i) => ANO_ATUAL - i).map((opcaoAno) => (
                  <MenuItem key={opcaoAno} value={opcaoAno}>
                    {opcaoAno}
                  </MenuItem>
                ))}
              </TextField>
            </Stack>
            <Typography color="text.secondary" variant="body2">
              Total Recebido em {ano}
            </Typography>
            <Typography variant="h5" sx={{ mb: 2 }}>
              {formatarMoeda(resumo?.totalRecebido ?? 0)}
            </Typography>
            <Table size="small">
              <TableHead>
                <TableRow>
                  <TableCell>Ticker</TableCell>
                  <TableCell align="right">Total Recebido</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {resumo?.porAtivo.map((item) => (
                  <TableRow key={item.ticker}>
                    <TableCell>{item.ticker}</TableCell>
                    <TableCell align="right">{formatarMoeda(item.totalRecebido)}</TableCell>
                  </TableRow>
                ))}
                {resumo?.porAtivo.length === 0 && (
                  <TableRow>
                    <TableCell colSpan={2} align="center">
                      <Typography color="text.secondary" sx={{ py: 1 }}>
                        Nenhum provento recebido em {ano}.
                      </Typography>
                    </TableCell>
                  </TableRow>
                )}
              </TableBody>
            </Table>
          </Paper>
        </Grid>

        <Grid size={{ xs: 12, md: 7 }}>
          <Typography variant="h6" gutterBottom>
            Histórico de Lançamentos
          </Typography>
          <TableContainer component={Paper}>
            <Table size="small">
              <TableHead>
                <TableRow>
                  <TableCell>Ticker</TableCell>
                  <TableCell>Tipo</TableCell>
                  <TableCell>Data Ex</TableCell>
                  <TableCell>Pagamento</TableCell>
                  <TableCell align="right">Valor/Cota</TableCell>
                  <TableCell align="right">Quantidade</TableCell>
                  <TableCell align="right">Valor Total</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {dividendos?.map((dividendo) => (
                  <TableRow key={dividendo.id} hover>
                    <TableCell>{dividendo.ticker}</TableCell>
                    <TableCell>{RUTULO_TIPO_PROVENTO[dividendo.tipoProvento]}</TableCell>
                    <TableCell>{formatarData(dividendo.dataEx)}</TableCell>
                    <TableCell>{formatarData(dividendo.dataPagamento)}</TableCell>
                    <TableCell align="right">{formatarMoeda(dividendo.valorPorCota)}</TableCell>
                    <TableCell align="right">{formatarNumero(dividendo.quantidadeNaData)}</TableCell>
                    <TableCell align="right">{formatarMoeda(dividendo.valorTotal)}</TableCell>
                  </TableRow>
                ))}
                {dividendos?.length === 0 && (
                  <TableRow>
                    <TableCell colSpan={7} align="center">
                      <Typography color="text.secondary" sx={{ py: 2 }}>
                        Nenhum provento lançado ainda.
                      </Typography>
                    </TableCell>
                  </TableRow>
                )}
              </TableBody>
            </Table>
          </TableContainer>
        </Grid>
      </Grid>

      <AlertaErro mensagem={erro} aoFechar={() => setErro(null)} />
      <AlertaErro mensagem={sucesso} severidade="success" aoFechar={() => setSucesso(null)} />
    </Box>
  );
}
