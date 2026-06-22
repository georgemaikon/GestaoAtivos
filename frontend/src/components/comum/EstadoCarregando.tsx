import Box from '@mui/material/Box';
import CircularProgress from '@mui/material/CircularProgress';
import Typography from '@mui/material/Typography';

interface EstadoCarregandoProps {
  mensagem?: string;
}

export function EstadoCarregando({ mensagem = 'Carregando...' }: EstadoCarregandoProps) {
  return (
    <Box sx={{ display: 'flex', flexDirection: 'column', alignItems: 'center', gap: 2, py: 8 }}>
      <CircularProgress />
      <Typography color="text.secondary">{mensagem}</Typography>
    </Box>
  );
}
