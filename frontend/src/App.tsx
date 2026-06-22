import { Route, Routes } from 'react-router-dom';
import { LayoutPrincipal } from './components/layout/LayoutPrincipal';
import { AtivosPage } from './pages/AtivosPage';
import { CarteiraPage } from './pages/CarteiraPage';
import { DividendosPage } from './pages/DividendosPage';
import { OperacoesPage } from './pages/OperacoesPage';
import { TiposAtivoPage } from './pages/TiposAtivoPage';

function App() {
  return (
    <Routes>
      <Route element={<LayoutPrincipal />}>
        <Route path="/" element={<CarteiraPage />} />
        <Route path="/ativos" element={<AtivosPage />} />
        <Route path="/operacoes" element={<OperacoesPage />} />
        <Route path="/dividendos" element={<DividendosPage />} />
        <Route path="/tipos-ativo" element={<TiposAtivoPage />} />
      </Route>
    </Routes>
  );
}

export default App;
