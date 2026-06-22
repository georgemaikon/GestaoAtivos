import AppBar from '@mui/material/AppBar';
import Box from '@mui/material/Box';
import Divider from '@mui/material/Divider';
import Drawer from '@mui/material/Drawer';
import List from '@mui/material/List';
import ListItem from '@mui/material/ListItem';
import ListItemButton from '@mui/material/ListItemButton';
import ListItemIcon from '@mui/material/ListItemIcon';
import ListItemText from '@mui/material/ListItemText';
import Toolbar from '@mui/material/Toolbar';
import Typography from '@mui/material/Typography';
import { Outlet, useLocation, useNavigate } from 'react-router-dom';
import { itensMenu } from './itensMenu';

const LARGURA_MENU = 240;

export function LayoutPrincipal() {
  const navegar = useNavigate();
  const localizacao = useLocation();

  return (
    <Box sx={{ display: 'flex' }}>
      <AppBar position="fixed" sx={{ zIndex: (t) => t.zIndex.drawer + 1 }}>
        <Toolbar>
          <Typography variant="h6" noWrap component="div">
            Gestão de Ativos de Bolsa
          </Typography>
        </Toolbar>
      </AppBar>

      <Drawer
        variant="permanent"
        sx={{
          width: LARGURA_MENU,
          flexShrink: 0,
          [`& .MuiDrawer-paper`]: { width: LARGURA_MENU, boxSizing: 'border-box' },
        }}
      >
        <Toolbar />
        <Divider />
        <List>
          {itensMenu.map(({ rotulo, caminho, Icone }) => (
            <ListItem key={caminho} disablePadding>
              <ListItemButton
                selected={localizacao.pathname === caminho}
                onClick={() => navegar(caminho)}
              >
                <ListItemIcon>
                  <Icone color={localizacao.pathname === caminho ? 'primary' : 'inherit'} />
                </ListItemIcon>
                <ListItemText primary={rotulo} />
              </ListItemButton>
            </ListItem>
          ))}
        </List>
      </Drawer>

      <Box component="main" sx={{ flexGrow: 1, bgcolor: 'background.default', minHeight: '100vh', p: 3 }}>
        <Toolbar />
        <Outlet />
      </Box>
    </Box>
  );
}
