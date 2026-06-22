import { useMemo } from 'react';
import Autocomplete, { createFilterOptions } from '@mui/material/Autocomplete';
import CircularProgress from '@mui/material/CircularProgress';
import TextField from '@mui/material/TextField';

interface OpcaoComId {
  id: string;
}

interface OpcaoCriarNova {
  criarNovo: true;
  inputValue: string;
}

type OpcaoSelecionavel<T> = T | OpcaoCriarNova;

function ehOpcaoCriarNova<T>(opcao: OpcaoSelecionavel<T>): opcao is OpcaoCriarNova {
  return typeof opcao === 'object' && opcao !== null && (opcao as OpcaoCriarNova).criarNovo === true;
}

interface AutocompleteCriavelProps<T extends OpcaoComId> {
  rotulo: string;
  opcoes: T[];
  valor: T | null;
  carregando?: boolean;
  erro?: string;
  obterRotuloOpcao: (opcao: T) => string;
  aoSelecionar: (opcao: T | null) => void;
  aoSolicitarCriacao: (textoDigitado: string) => void;
}

/**
 * Campo de busca com a opção "+ Cadastrar ..." quando o usuário digita
 * algo que não existe ainda na lista (ex.: ticker novo, tipo de ativo novo).
 */
export function AutocompleteCriavel<T extends OpcaoComId>({
  rotulo,
  opcoes,
  valor,
  carregando,
  erro,
  obterRotuloOpcao,
  aoSelecionar,
  aoSolicitarCriacao,
}: AutocompleteCriavelProps<T>) {
  const filtro = useMemo(() => createFilterOptions<OpcaoSelecionavel<T>>(), []);

  return (
    <Autocomplete<OpcaoSelecionavel<T>, false, false, false>
      value={valor}
      options={opcoes}
      loading={carregando}
      autoHighlight
      getOptionLabel={(opcao) => (ehOpcaoCriarNova(opcao) ? opcao.inputValue : obterRotuloOpcao(opcao))}
      isOptionEqualToValue={(opcao, selecionado) =>
        !ehOpcaoCriarNova(opcao) && !ehOpcaoCriarNova(selecionado) && opcao.id === selecionado.id
      }
      filterOptions={(opcoesDisponiveis, parametros) => {
        const filtradas = filtro(opcoesDisponiveis, parametros);
        const textoDigitado = parametros.inputValue.trim();
        const jaExiste = opcoesDisponiveis.some(
          (opcao) => !ehOpcaoCriarNova(opcao) && obterRotuloOpcao(opcao).toLowerCase() === textoDigitado.toLowerCase(),
        );
        if (textoDigitado !== '' && !jaExiste) {
          filtradas.push({ criarNovo: true, inputValue: textoDigitado });
        }
        return filtradas;
      }}
      onChange={(_evento, novaOpcao) => {
        if (!novaOpcao) {
          aoSelecionar(null);
          return;
        }
        if (ehOpcaoCriarNova(novaOpcao)) {
          aoSolicitarCriacao(novaOpcao.inputValue);
          return;
        }
        aoSelecionar(novaOpcao);
      }}
      renderOption={(props, opcao) => (
        <li {...props} key={ehOpcaoCriarNova(opcao) ? '__criar-novo__' : opcao.id}>
          {ehOpcaoCriarNova(opcao) ? `+ Cadastrar "${opcao.inputValue}"` : obterRotuloOpcao(opcao)}
        </li>
      )}
      renderInput={(parametros) => (
        <TextField
          {...parametros}
          label={rotulo}
          error={!!erro}
          helperText={erro}
          slotProps={{
            ...parametros.slotProps,
            input: {
              ...parametros.slotProps.input,
              endAdornment: (
                <>
                  {carregando ? <CircularProgress color="inherit" size={18} /> : null}
                  {parametros.slotProps.input.endAdornment}
                </>
              ),
            },
          }}
        />
      )}
    />
  );
}
