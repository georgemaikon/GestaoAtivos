import Snackbar from '@mui/material/Snackbar';
import Alert from '@mui/material/Alert';
import type { AlertColor } from '@mui/material/Alert';

interface AlertaErroProps {
  mensagem: string | null;
  severidade?: AlertColor;
  aoFechar: () => void;
}

export function AlertaErro({ mensagem, severidade = 'error', aoFechar }: AlertaErroProps) {
  return (
    <Snackbar
      open={!!mensagem}
      autoHideDuration={5000}
      onClose={aoFechar}
      anchorOrigin={{ vertical: 'bottom', horizontal: 'center' }}
    >
      <Alert onClose={aoFechar} severity={severidade} variant="filled" sx={{ width: '100%' }}>
        {mensagem}
      </Alert>
    </Snackbar>
  );
}
