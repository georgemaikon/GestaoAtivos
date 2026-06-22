import { useEffect, useState } from 'react';
import AddIcon from '@mui/icons-material/Add';
import DeleteIcon from '@mui/icons-material/Delete';
import EditIcon from '@mui/icons-material/Edit';
import Box from '@mui/material/Box';
import Button from '@mui/material/Button';
import Dialog from '@mui/material/Dialog';
import DialogActions from '@mui/material/DialogActions';
import DialogContent from '@mui/material/DialogContent';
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
import { EstadoCarregando } from '../components/comum/EstadoCarregando';
import { obterMensagemErro } from '../services/api';
import { tiposAtivoService } from '../services/tiposAtivoService';
import type { TipoAtivoDto } from '../types/tipoAtivo';

interface FormularioTipoAtivo {
  id: string | null;
  nome: string;
  descricao: string;
}

const FORMULARIO_VAZIO: FormularioTipoAtivo = { id: null, nome: '', descricao: '' };

export function TiposAtivoPage() {
  const [tipos, setTipos] = useState<TipoAtivoDto[] | null>(null);
  const [erro, setErro] = useState<string | null>(null);
  const [sucesso, setSucesso] = useState<string | null>(null);
  const [dialogoAberto, setDialogoAberto] = useState(false);
  const [formulario, setFormulario] = useState<FormularioTipoAtivo>(FORMULARIO_VAZIO);
  const [salvando, setSalvando] = useState(false);

  function carregarTipos() {
    tiposAtivoService
      .listar()
      .then(setTipos)
      .catch((e) => setErro(obterMensagemErro(e)));
  }

  useEffect(carregarTipos, []);

  function abrirNovo() {
    setFormulario(FORMULARIO_VAZIO);
    setDialogoAberto(true);
  }

  function abrirEdicao(tipo: TipoAtivoDto) {
    setFormulario({ id: tipo.id, nome: tipo.nome, descricao: tipo.descricao });
    setDialogoAberto(true);
  }

  async function salvar() {
    setSalvando(true);
    try {
      if (formulario.id) {
        await tiposAtivoService.atualizar(formulario.id, { nome: formulario.nome, descricao: formulario.descricao });
        setSucesso('Tipo de ativo atualizado com sucesso.');
      } else {
        await tiposAtivoService.cadastrar({ nome: formulario.nome, descricao: formulario.descricao });
        setSucesso('Tipo de ativo cadastrado com sucesso.');
      }
      setDialogoAberto(false);
      carregarTipos();
    } catch (e) {
      setErro(obterMensagemErro(e));
    } finally {
      setSalvando(false);
    }
  }

  async function remover(tipo: TipoAtivoDto) {
    if (!window.confirm(`Remover o tipo de ativo "${tipo.nome}"?`)) return;
    try {
      await tiposAtivoService.remover(tipo.id);
      setSucesso('Tipo de ativo removido com sucesso.');
      carregarTipos();
    } catch (e) {
      setErro(obterMensagemErro(e));
    }
  }

  if (!tipos) {
    return (
      <>
        <EstadoCarregando mensagem="Carregando tipos de ativo..." />
        <AlertaErro mensagem={erro} aoFechar={() => setErro(null)} />
      </>
    );
  }

  return (
    <Box>
      <Stack direction="row" sx={{ mb: 2, justifyContent: 'space-between', alignItems: 'center' }}>
        <Typography variant="h5">Tipos de Ativo</Typography>
        <Button variant="contained" startIcon={<AddIcon />} onClick={abrirNovo}>
          Novo Tipo de Ativo
        </Button>
      </Stack>

      <TableContainer component={Paper}>
        <Table size="small">
          <TableHead>
            <TableRow>
              <TableCell>Nome</TableCell>
              <TableCell>Descrição</TableCell>
              <TableCell align="right">Ações</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {tipos.map((tipo) => (
              <TableRow key={tipo.id} hover>
                <TableCell>{tipo.nome}</TableCell>
                <TableCell>{tipo.descricao}</TableCell>
                <TableCell align="right">
                  <IconButton size="small" onClick={() => abrirEdicao(tipo)} aria-label="Editar">
                    <EditIcon fontSize="small" />
                  </IconButton>
                  <IconButton size="small" onClick={() => remover(tipo)} aria-label="Remover">
                    <DeleteIcon fontSize="small" />
                  </IconButton>
                </TableCell>
              </TableRow>
            ))}
            {tipos.length === 0 && (
              <TableRow>
                <TableCell colSpan={3} align="center">
                  <Typography color="text.secondary" sx={{ py: 2 }}>
                    Nenhum tipo de ativo cadastrado ainda.
                  </Typography>
                </TableCell>
              </TableRow>
            )}
          </TableBody>
        </Table>
      </TableContainer>

      <Dialog open={dialogoAberto} onClose={() => setDialogoAberto(false)} fullWidth maxWidth="sm">
        <DialogTitle>{formulario.id ? 'Editar Tipo de Ativo' : 'Novo Tipo de Ativo'}</DialogTitle>
        <DialogContent>
          <Stack spacing={2} sx={{ mt: 1 }}>
            <TextField
              label="Nome"
              value={formulario.nome}
              onChange={(e) => setFormulario({ ...formulario, nome: e.target.value })}
              autoFocus
              fullWidth
            />
            <TextField
              label="Descrição"
              value={formulario.descricao}
              onChange={(e) => setFormulario({ ...formulario, descricao: e.target.value })}
              fullWidth
              multiline
              minRows={2}
            />
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDialogoAberto(false)}>Cancelar</Button>
          <Button
            variant="contained"
            onClick={salvar}
            disabled={salvando || !formulario.nome.trim() || !formulario.descricao.trim()}
          >
            Salvar
          </Button>
        </DialogActions>
      </Dialog>

      <AlertaErro mensagem={erro} aoFechar={() => setErro(null)} />
      <AlertaErro mensagem={sucesso} severidade="success" aoFechar={() => setSucesso(null)} />
    </Box>
  );
}
