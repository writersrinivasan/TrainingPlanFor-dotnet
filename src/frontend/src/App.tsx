import { Route, Routes, Navigate } from 'react-router-dom';
import Dashboard from './pages/Dashboard';
import Modules from './pages/Modules';
import PromptLab from './pages/PromptLab';
import CapstoneWorkspace from './pages/CapstoneWorkspace';
import AdminPanel from './pages/AdminPanel';
import NavBar from './components/NavBar';

function App() {
  return (
    <div className="app-shell">
      <NavBar />
      <main className="content">
        <Routes>
          <Route path="/" element={<Dashboard />} />
          <Route path="/modules" element={<Modules />} />
          <Route path="/prompt-lab" element={<PromptLab />} />
          <Route path="/capstone" element={<CapstoneWorkspace />} />
          <Route path="/admin" element={<AdminPanel />} />
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </main>
    </div>
  );
}

export default App;
