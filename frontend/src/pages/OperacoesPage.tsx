import { useEffect, useState } from 'react';
import Box from '@mui/material/Box';
import Button from '@mui/material/Button';
import Grid from '@mui/material/Grid';
import Paper from '@mui/material/Paper';
import Stack from '@mui/material/Stack';
import Table from '@mui/material/Table';
import TableBody from '@mui/material/TableBody';
import TableCell from '@mui/material/TableCell';
import TableContainer from '@mui/material/TableContainer';
import TableHead from '@mui/material/TableHead';
import TableRow from '@mui/material/TableRow';
import TextField from '@mui/material/TextField';
import ToggleButton from '@mui/material/ToggleButton';
import ToggleButtonGroup from '@mui/material/ToggleButtonGroup';
import Typography from '@mui/material/Typography';
import { AlertaErro } from '../components/comum/AlertaErro';
import { SeletorAtivoComCriacao } from '../components/comum/SeletorAtivoComCriacao';
import { obterMensagemErro } from '../services/api';
import { ativosService } from '../services/ativosService';
import { operacoesService } from '../services/operacoesService';
import { tiposAtivoService } from '../services/tiposAtivoService';
import type { AtivoDto } from '../types/ativo';
import type { OperacaoDto, TipoOperacao } from '../types/operacao';
import type { TipoAtivoDto } from '../types/tipoAtivo';
import { dataDeHojeIso, formatarData, formatarMoeda, formatarNumero } from '../utils/formatadores';

export function OperacoesPage() {
  const [ativos, setAtivos] = useState<AtivoDto[]>([]);
  const [tipos, setTipos] = useState<TipoAtivoDto[]>([]);
  const [erro, setErro] = useState<string | null>(null);
  const [sucesso, setSucesso] = useState<string | null>(null);

  const [tipoOperacao, setTipoOperacao] = useState<TipoOperacao>('Compra');
  const [ativoSelecionado, setAtivoSelecionado] = useState<AtivoDto | null>(null);
  const [data, setData] = useState(dataDeHojeIso());
  const [quantidade, setQuantidade] = useState('');
  const [precoUnitario, setPrecoUnitario] = useState('');
  const [registrando, setRegistrando] = useState(false);

  const [historico, setHistorico] = useState<OperacaoDto[] | null>(null);

  useEffect(() => {
    ativosService.listar().then(setAtivos).catch((e) => setErro(obterMensagemErro(e)));
    tiposAtivoService.listar().then(setTipos).catch((e) => setErro(obterMensagemErro(e)));
  }, []);

  useEffect(() => {
    if (!ativoSelecionado) {
      setHistorico(null);
      return;
    }
    operacoesService
      .listarPorAtivo(ativoSelecionado.id)
      .then(setHistorico)
      .catch((e) => setErro(obterMensagemErro(e)));
  }, [ativoSelecionado]);

  async function registrarOperacao() {
    if (!ativoSelecionado) {
      setErro('Selecione o ativo.');
      return;
    }
    const comando = {
      ativoId: ativoSelecionado.id,
      data,
      quantidade: Number(quantidade),
      precoUnitario: Number(precoUnitario),
    };
    setRegistrando(true);
    try {
      if (tipoOperacao === 'Compra') {
        await operacoesService.registrarCompra(comando);
        setSucesso('Compra registrada com sucesso.');
      } else {
        await operacoesService.registrarVenda(comando);
        setSucesso('Venda registrada com sucesso.');
      }
      setQuantidade('');
      setPrecoUnitario('');
      const atualizado = await operacoesService.listarPorAtivo(ativoSelecionado.id);
      setHistorico(atualizado);
    } catch (e) {
      setErro(obterMensagemErro(e));
    } finally {
      setRegistrando(false);
    }
  }

  return (
    <Box>
      <Typography variant="h5" gutterBottom>
        Operações
      </Typography>

      <Paper sx={{ p: 3, mb: 3 }}>
        <Stack spacing={2}>
          <ToggleButtonGroup
            value={tipoOperacao}
            exclusive
            onChange={(_e, valor: TipoOperacao | null) => valor && setTipoOperacao(valor)}
            color="primary"
          >
            <ToggleButton value="Compra">Compra</ToggleButton>
            <ToggleButton value="Venda">Venda</ToggleButton>
          </ToggleButtonGroup>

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
                label="Data"
                type="date"
                value={data}
                onChange={(e) => setData(e.target.value)}
                fullWidth
                slotProps={{ inputLabel: { shrink: true } }}
              />
            </Grid>
            <Grid size={{ xs: 12, md: 3 }}>
              <TextField
                label="Quantidade"
                type="number"
                value={quantidade}
                onChange={(e) => setQuantidade(e.target.value)}
                fullWidth
              />
            </Grid>
            <Grid size={{ xs: 12, md: 3 }}>
              <TextField
                label="Preço Unitário (R$)"
                type="number"
                value={precoUnitario}
                onChange={(e) => setPrecoUnitario(e.target.value)}
                fullWidth
              />
            </Grid>
          </Grid>

          <Box>
            <Button
              variant="contained"
              color={tipoOperacao === 'Compra' ? 'primary' : 'error'}
              onClick={registrarOperacao}
              disabled={registrando || !ativoSelecionado || !quantidade || !precoUnitario}
            >
              Registrar {tipoOperacao === 'Compra' ? 'Compra' : 'Venda'}
            </Button>
          </Box>
        </Stack>
      </Paper>

      {ativoSelecionado && (
        <Box>
          <Typography variant="h6" gutterBottom>
            Histórico de {ativoSelecionado.ticker}
          </Typography>
          <TableContainer component={Paper}>
            <Table size="small">
              <TableHead>
                <TableRow>
                  <TableCell>Data</TableCell>
                  <TableCell>Tipo</TableCell>
                  <TableCell align="right">Quantidade</TableCell>
                  <TableCell align="right">Preço Unitário</TableCell>
                  <TableCell align="right">Valor Total</TableCell>
                  <TableCell align="right">Custo Médio na Venda</TableCell>
                  <TableCell align="right">Lucro/Prejuízo Realizado</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {historico?.map((op) => (
                  <TableRow key={op.id} hover>
                    <TableCell>{formatarData(op.data)}</TableCell>
                    <TableCell>{op.tipoOperacao === 'Compra' ? 'Compra' : 'Venda'}</TableCell>
                    <TableCell align="right">{formatarNumero(op.quantidade)}</TableCell>
                    <TableCell align="right">{formatarMoeda(op.precoUnitario)}</TableCell>
                    <TableCell align="right">{formatarMoeda(op.valorTotal)}</TableCell>
                    <TableCell align="right">{formatarMoeda(op.custoMedioNaVenda)}</TableCell>
                    <TableCell
                      align="right"
                      sx={{
                        color:
                          op.lucroPrejuizoRealizado === null
                            ? 'inherit'
                            : op.lucroPrejuizoRealizado >= 0
                              ? 'success.main'
                              : 'error.main',
                      }}
                    >
                      {formatarMoeda(op.lucroPrejuizoRealizado)}
                    </TableCell>
                  </TableRow>
                ))}
                {historico?.length === 0 && (
                  <TableRow>
                    <TableCell colSpan={7} align="center">
                      <Typography color="text.secondary" sx={{ py: 2 }}>
                        Nenhuma operação registrada para este ativo ainda.
                      </Typography>
                    </TableCell>
                  </TableRow>
                )}
              </TableBody>
            </Table>
          </TableContainer>
        </Box>
      )}

      <AlertaErro mensagem={erro} aoFechar={() => setErro(null)} />
      <AlertaErro mensagem={sucesso} severidade="success" aoFechar={() => setSucesso(null)} />
    </Box>
  );
}
