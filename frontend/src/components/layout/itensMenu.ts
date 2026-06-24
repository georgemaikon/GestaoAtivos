import AccountBalanceWalletIcon from '@mui/icons-material/AccountBalanceWallet';
import CategoryIcon from '@mui/icons-material/Category';
import DashboardIcon from '@mui/icons-material/Dashboard';
import PaidIcon from '@mui/icons-material/Paid';
import ShowChartIcon from '@mui/icons-material/ShowChart';
import SwapHorizIcon from '@mui/icons-material/SwapHoriz';
import type { SvgIconComponent } from '@mui/icons-material';

export interface ItemMenu {
  rotulo: string;
  caminho: string;
  Icone: SvgIconComponent;
}

export const itensMenu: ItemMenu[] = [
  { rotulo: 'Carteira', caminho: '/', Icone: AccountBalanceWalletIcon },
  { rotulo: 'Painel', caminho: '/painel', Icone: DashboardIcon },
  { rotulo: 'Ativos', caminho: '/ativos', Icone: ShowChartIcon },
  { rotulo: 'Operações', caminho: '/operacoes', Icone: SwapHorizIcon },
  { rotulo: 'Dividendos', caminho: '/dividendos', Icone: PaidIcon },
  { rotulo: 'Tipos de Ativo', caminho: '/tipos-ativo', Icone: CategoryIcon },
];
