import { useEffect, useState } from 'react';
import AddIcon from '@mui/icons-material/Add';
import DeleteIcon from '@mui/icons-material/Delete';
import EditIcon from '@mui/icons-material/Edit';
import Box from '@mui/material/Box';
import Button from '@mui/material/Button';
import Dialog from '@mui/material/Dialog';
import DialogActions from '@mui/material/DialogActions';
import DialogContent from '@mui/material/DialogContent';
import DialogContentText from '@mui/material/DialogContentText';
import DialogTitle from '@mui/material/DialogTitle';
import IconButton from '@mui/material/IconButton';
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
import { AutocompleteCriavel } from '../components/comum/AutocompleteCriavel';
import { EstadoCarregando } from '../components/comum/EstadoCarregando';
import { ativosService } from '../services/ativosService';
import { obterMensagemErro } from '../services/api';
import { tiposAtivoService } from '../services/tiposAtivoService';
import type { AtivoDto } from '../types/ativo';
import type { TipoAtivoDto } from '../types/tipoAtivo';

interface FormularioAtivo {
  id: string | null;
  ticker: string;
  nome: string;
  tipoAtivo: TipoAtivoDto | null;
  setor: string;
  segmento: string;
}

const FORMULARIO_VAZIO: FormularioAtivo = { id: null, ticker: '', nome: '', tipoAtivo: null, setor: '', segmento: '' };

export function AtivosPage() {
  const [ativos, setAtivos] = useState<AtivoDto[] | null>(null);
  const [tipos, setTipos] = useState<TipoAtivoDto[]>([]);
  const [erro, setErro] = useState<string | null>(null);
  const [sucesso, setSucesso] = useState<string | null>(null);
  const [dialogoAberto, setDialogoAberto] = useState(false);
  const [formulario, setFormulario] = useState<FormularioAtivo>(FORMULARIO_VAZIO);
  const [salvando, setSalvando] = useState(false);

  const [novoTipoNome, setNovoTipoNome] = useState<string | null>(null);
  const [novoTipoDescricao, setNovoTipoDescricao] = useState('');
  const [criandoTipo, setCriandoTipo] = useState(false);

  function carregarAtivos() {
    ativosService
      .listar()
      .then(setAtivos)
      .catch((e) => setErro(obterMensagemErro(e)));
  }

  function carregarTipos() {
    tiposAtivoService.listar().then(setTipos).catch((e) => setErro(obterMensagemErro(e)));
  }

  useEffect(() => {
    carregarAtivos();
    carregarTipos();
  }, []);

  function abrirNovo() {
    setFormulario(FORMULARIO_VAZIO);
    setDialogoAberto(true);
  }

  function abrirEdicao(ativo: AtivoDto) {
    setFormulario({
      id: ativo.id,
      ticker: ativo.ticker,
      nome: ativo.nome,
      tipoAtivo: tipos.find((t) => t.id === ativo.tipoAtivoId) ?? null,
      setor: ativo.setor ?? '',
      segmento: ativo.segmento ?? '',
    });
    setDialogoAberto(true);
  }

  async function salvar() {
    if (!formulario.tipoAtivo) {
      setErro('Selecione o tipo de ativo.');
      return;
    }
    setSalvando(true);
    try {
      if (formulario.id) {
        await ativosService.atualizar(formulario.id, {
          nome: formulario.nome,
          tipoAtivoId: formulario.tipoAtivo.id,
          setor: formulario.setor || null,
          segmento: formulario.segmento || null,
        });
        setSucesso('Ativo atualizado com sucesso.');
      } else {
        await ativosService.cadastrar({
          ticker: formulario.ticker,
          nome: formulario.nome,
          tipoAtivoId: formulario.tipoAtivo.id,
          setor: formulario.setor || null,
          segmento: formulario.segmento || null,
        });
        setSucesso('Ativo cadastrado com sucesso.');
      }
      setDialogoAberto(false);
      carregarAtivos();
    } catch (e) {
      setErro(obterMensagemErro(e));
    } finally {
      setSalvando(false);
    }
  }

  async function remover(ativo: AtivoDto) {
    if (!window.confirm(`Remover o ativo "${ativo.ticker}"?`)) return;
    try {
      await ativosService.remover(ativo.id);
      setSucesso('Ativo removido com sucesso.');
      carregarAtivos();
    } catch (e) {
      setErro(obterMensagemErro(e));
    }
  }

  async function confirmarNovoTipo() {
    if (!novoTipoNome) return;
    setCriandoTipo(true);
    try {
      const tipoCriado = await tiposAtivoService.cadastrar({ nome: novoTipoNome, descricao: novoTipoDescricao });
      setTipos((atual) => [...atual, tipoCriado]);
      setFormulario((atual) => ({ ...atual, tipoAtivo: tipoCriado }));
      setNovoTipoNome(null);
      setNovoTipoDescricao('');
    } catch (e) {
      setErro(obterMensagemErro(e));
    } finally {
      setCriandoTipo(false);
    }
  }

  if (!ativos) {
    return (
      <>
        <EstadoCarregando mensagem="Carregando ativos..." />
        <AlertaErro mensagem={erro} aoFechar={() => setErro(null)} />
      </>
    );
  }

  return (
    <Box>
      <Stack direction="row" sx={{ mb: 2, justifyContent: 'space-between', alignItems: 'center' }}>
        <Typography variant="h5">Ativos</Typography>
        <Button variant="contained" startIcon={<AddIcon />} onClick={abrirNovo}>
          Novo Ativo
        </Button>
      </Stack>

      <TableContainer component={Paper}>
        <Table size="small">
          <TableHead>
            <TableRow>
              <TableCell>Ticker</TableCell>
              <TableCell>Nome</TableCell>
              <TableCell>Tipo</TableCell>
              <TableCell>Setor</TableCell>
              <TableCell>Segmento</TableCell>
              <TableCell align="right">Ações</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {ativos.map((ativo) => (
              <TableRow key={ativo.id} hover>
                <TableCell>
                  <Typography sx={{ fontWeight: 600 }}>{ativo.ticker}</Typography>
                </TableCell>
                <TableCell>{ativo.nome}</TableCell>
                <TableCell>{ativo.tipoAtivoNome}</TableCell>
                <TableCell>{ativo.setor ?? '—'}</TableCell>
                <TableCell>{ativo.segmento ?? '—'}</TableCell>
                <TableCell align="right">
                  <IconButton size="small" onClick={() => abrirEdicao(ativo)} aria-label="Editar">
                    <EditIcon fontSize="small" />
                  </IconButton>
                  <IconButton size="small" onClick={() => remover(ativo)} aria-label="Remover">
                    <DeleteIcon fontSize="small" />
                  </IconButton>
                </TableCell>
              </TableRow>
            ))}
            {ativos.length === 0 && (
              <TableRow>
                <TableCell colSpan={6} align="center">
                  <Typography color="text.secondary" sx={{ py: 2 }}>
                    Nenhum ativo cadastrado ainda.
                  </Typography>
                </TableCell>
              </TableRow>
            )}
          </TableBody>
        </Table>
      </TableContainer>

      <Dialog open={dialogoAberto} onClose={() => setDialogoAberto(false)} fullWidth maxWidth="sm">
        <DialogTitle>{formulario.id ? 'Editar Ativo' : 'Novo Ativo'}</DialogTitle>
        <DialogContent>
          <Stack spacing={2} sx={{ mt: 1 }}>
            <TextField
              label="Ticker"
              value={formulario.ticker}
              onChange={(e) => setFormulario({ ...formulario, ticker: e.target.value.toUpperCase() })}
              disabled={!!formulario.id}
              helperText={formulario.id ? 'O ticker não pode ser alterado após o cadastro.' : 'Ex.: PETR4'}
              autoFocus
              fullWidth
            />
            <TextField
              label="Nome"
              value={formulario.nome}
              onChange={(e) => setFormulario({ ...formulario, nome: e.target.value })}
              fullWidth
            />
            <AutocompleteCriavel
              rotulo="Tipo de Ativo"
              opcoes={tipos}
              valor={formulario.tipoAtivo}
              obterRotuloOpcao={(t) => t.nome}
              aoSelecionar={(t) => setFormulario({ ...formulario, tipoAtivo: t })}
              aoSolicitarCriacao={(texto) => setNovoTipoNome(texto)}
            />
            <TextField
              label="Setor"
              value={formulario.setor}
              onChange={(e) => setFormulario({ ...formulario, setor: e.target.value })}
              fullWidth
            />
            <TextField
              label="Segmento"
              value={formulario.segmento}
              onChange={(e) => setFormulario({ ...formulario, segmento: e.target.value })}
              fullWidth
            />
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDialogoAberto(false)}>Cancelar</Button>
          <Button
            variant="contained"
            onClick={salvar}
            disabled={salvando || !formulario.ticker.trim() || !formulario.nome.trim() || !formulario.tipoAtivo}
          >
            Salvar
          </Button>
        </DialogActions>
      </Dialog>

      <Dialog open={!!novoTipoNome} onClose={() => setNovoTipoNome(null)} fullWidth maxWidth="sm">
        <DialogTitle>Cadastrar Tipo de Ativo "{novoTipoNome}"</DialogTitle>
        <DialogContent>
          <DialogContentText sx={{ mb: 2 }}>
            Esse tipo de ativo ainda não existe. Informe uma descrição para cadastrá-lo agora.
          </DialogContentText>
          <TextField
            label="Descrição"
            value={novoTipoDescricao}
            onChange={(e) => setNovoTipoDescricao(e.target.value)}
            fullWidth
            multiline
            minRows={2}
            autoFocus
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setNovoTipoNome(null)}>Cancelar</Button>
          <Button variant="contained" onClick={confirmarNovoTipo} disabled={criandoTipo || !novoTipoDescricao.trim()}>
            Cadastrar
          </Button>
        </DialogActions>
      </Dialog>

      <AlertaErro mensagem={erro} aoFechar={() => setErro(null)} />
      <AlertaErro mensagem={sucesso} severidade="success" aoFechar={() => setSucesso(null)} />
    </Box>
  );
}
