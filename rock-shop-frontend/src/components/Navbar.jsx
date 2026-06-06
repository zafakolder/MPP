import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const Navbar = () => {
  const { user, logout, isAuthenticated } = useAuth();
  const navigate = useNavigate();

  const handleLogout = async () => {
    await logout();
    navigate('/login');
  };

  return (
    <nav className="navbar navbar-expand-lg navbar-dark bg-dark">
      <div className="container">
        <Link className="navbar-brand" to="/">RockShop</Link>
        {isAuthenticated && (
          <>
            <div className="navbar-nav me-auto">
              <Link className="nav-link" to="/">Главная</Link>
              <Link className="nav-link" to="/products">Товары</Link>
            </div>
            <div className="navbar-nav ms-auto">
              <span className="nav-link text-light">{user?.email}</span>
              <button className="btn btn-outline-light btn-sm" onClick={handleLogout}>
                Выйти
              </button>
            </div>
          </>
        )}
      </div>
    </nav>
  );
};

export default Navbar;