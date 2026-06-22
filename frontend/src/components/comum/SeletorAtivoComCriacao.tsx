import { useState } from 'react';
import Button from '@mui/material/Button';
import Dialog from '@mui/material/Dialog';
import DialogActions from '@mui/material/DialogActions';
import DialogContent from '@mui/material/DialogContent';
import DialogContentText from '@mui/material/DialogContentText';
import DialogTitle from '@mui/material/DialogTitle';
import Stack from '@mui/material/Stack';
import TextField from '@mui/material/TextField';
import { ativosService } from '../../services/ativosService';
import { obterMensagemErro } from '../../services/api';
import { tiposAtivoService } from '../../services/tiposAtivoService';
import type { AtivoDto } from '../../types/ativo';
import type { TipoAtivoDto } from '../../types/tipoAtivo';
import { AutocompleteCriavel } from './AutocompleteCriavel';

interface FormularioNovoAtivo {
  ticker: string;
  nome: string;
  tipoAtivo: TipoAtivoDto | null;
  setor: string;
  segmento: string;
}

const NOVO_ATIVO_VAZIO: FormularioNovoAtivo = { ticker: '', nome: '', tipoAtivo: null, setor: '', segmento: '' };

interface SeletorAtivoComCriacaoProps {
  rotulo: string;
  ativos: AtivoDto[];
  tipos: TipoAtivoDto[];
  valor: AtivoDto | null;
  aoSelecionar: (ativo: AtivoDto | null) => void;
  aoCriarAtivo: (ativo: AtivoDto) => void;
  aoCriarTipo: (tipo: TipoAtivoDto) => void;
  aoErro: (mensagem: string) => void;
}

/**
 * Campo de busca de ativo (por ticker) que permite cadastrar o ativo — e, se
 * preciso, o tipo de ativo — na hora, sem o usuário precisar sair da tela.
 */
export function SeletorAtivoComCriacao({
  rotulo,
  ativos,
  tipos,
  valor,
  aoSelecionar,
  aoCriarAtivo,
  aoCriarTipo,
  aoErro,
}: SeletorAtivoComCriacaoProps) {
  const [novoAtivoTexto, setNovoAtivoTexto] = useState<string | null>(null);
  const [novoAtivo, setNovoAtivo] = useState<FormularioNovoAtivo>(NOVO_ATIVO_VAZIO);
  const [novoTipoNome, setNovoTipoNome] = useState<string | null>(null);
  const [novoTipoDescricao, setNovoTipoDescricao] = useState('');
  const [salvando, setSalvando] = useState(false);

  function abrirCriacaoAtivo(textoDigitado: string) {
    setNovoAtivo({ ...NOVO_ATIVO_VAZIO, ticker: textoDigitado.toUpperCase() });
    setNovoAtivoTexto(textoDigitado);
  }

  async function confirmarNovoAtivo() {
    if (!novoAtivo.tipoAtivo) {
      aoErro('Selecione o tipo do novo ativo.');
      return;
    }
    setSalvando(true);
    try {
      const ativoCriado = await ativosService.cadastrar({
        ticker: novoAtivo.ticker,
        nome: novoAtivo.nome,
        tipoAtivoId: novoAtivo.tipoAtivo.id,
        setor: novoAtivo.setor || null,
        segmento: novoAtivo.segmento || null,
      });
      aoCriarAtivo(ativoCriado);
      aoSelecionar(ativoCriado);
      setNovoAtivoTexto(null);
    } catch (e) {
      aoErro(obterMensagemErro(e));
    } finally {
      setSalvando(false);
    }
  }

  async function confirmarNovoTipo() {
    if (!novoTipoNome) return;
    setSalvando(true);
    try {
      const tipoCriado = await tiposAtivoService.cadastrar({ nome: novoTipoNome, descricao: novoTipoDescricao });
      aoCriarTipo(tipoCriado);
      setNovoAtivo((atual) => ({ ...atual, tipoAtivo: tipoCriado }));
      setNovoTipoNome(null);
      setNovoTipoDescricao('');
    } catch (e) {
      aoErro(obterMensagemErro(e));
    } finally {
      setSalvando(false);
    }
  }

  return (
    <>
      <AutocompleteCriavel
        rotulo={rotulo}
        opcoes={ativos}
        valor={valor}
        obterRotuloOpcao={(a) => `${a.ticker} — ${a.nome}`}
        aoSelecionar={aoSelecionar}
        aoSolicitarCriacao={abrirCriacaoAtivo}
      />

      <Dialog open={!!novoAtivoTexto} onClose={() => setNovoAtivoTexto(null)} fullWidth maxWidth="sm">
        <DialogTitle>Cadastrar Novo Ativo</DialogTitle>
        <DialogContent>
          <DialogContentText sx={{ mb: 2 }}>
            O ticker "{novoAtivoTexto}" ainda não está cadastrado. Preencha os dados para cadastrá-lo agora.
          </DialogContentText>
          <Stack spacing={2}>
            <TextField
              label="Ticker"
              value={novoAtivo.ticker}
              onChange={(e) => setNovoAtivo({ ...novoAtivo, ticker: e.target.value.toUpperCase() })}
              fullWidth
              autoFocus
            />
            <TextField
              label="Nome"
              value={novoAtivo.nome}
              onChange={(e) => setNovoAtivo({ ...novoAtivo, nome: e.target.value })}
              fullWidth
            />
            <AutocompleteCriavel
              rotulo="Tipo de Ativo"
              opcoes={tipos}
              valor={novoAtivo.tipoAtivo}
              obterRotuloOpcao={(t) => t.nome}
              aoSelecionar={(t) => setNovoAtivo({ ...novoAtivo, tipoAtivo: t })}
              aoSolicitarCriacao={(texto) => setNovoTipoNome(texto)}
            />
            <TextField
              label="Setor"
              value={novoAtivo.setor}
              onChange={(e) => setNovoAtivo({ ...novoAtivo, setor: e.target.value })}
              fullWidth
            />
            <TextField
              label="Segmento"
              value={novoAtivo.segmento}
              onChange={(e) => setNovoAtivo({ ...novoAtivo, segmento: e.target.value })}
              fullWidth
            />
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setNovoAtivoTexto(null)}>Cancelar</Button>
          <Button
            variant="contained"
            onClick={confirmarNovoAtivo}
            disabled={salvando || !novoAtivo.ticker.trim() || !novoAtivo.nome.trim() || !novoAtivo.tipoAtivo}
          >
            Cadastrar Ativo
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
          <Button variant="contained" onClick={confirmarNovoTipo} disabled={salvando || !novoTipoDescricao.trim()}>
            Cadastrar
          </Button>
        </DialogActions>
      </Dialog>
    </>
  );
}
