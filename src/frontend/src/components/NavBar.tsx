import { NavLink } from 'react-router-dom';

function NavBar() {
  return (
    <nav>
      <h1>GenAI .NET Bootcamp</h1>
      <NavLink to="/">Dashboard</NavLink>
      <NavLink to="/modules">Modules</NavLink>
      <NavLink to="/prompt-lab">Prompt Lab</NavLink>
      <NavLink to="/capstone">Capstone</NavLink>
      <NavLink to="/admin">Admin</NavLink>
    </nav>
  );
}

export default NavBar;
