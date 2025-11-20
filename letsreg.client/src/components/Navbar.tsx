import { authService } from '../services/authService';
import './Auth.css';

interface NavbarProps {
    onLogout: () => void;
}

function Navbar({ onLogout }: NavbarProps) {
    const email = authService.getUserEmail();
    const isAdmin = authService.isAdmin();

    const handleLogout = () => {
        authService.logout();
        onLogout();
    };

    return (
        <nav className="navbar">
            <div className="navbar-brand">
                &#9925; Weather Dashboard
            </div>
            <div className="navbar-user">
                <div className="user-info">
                    <span>&#128100; {email}</span>
                    {isAdmin && (
                        <span className="user-badge">Admin</span>
                    )}
                </div>
                <button
                    className="btn-logout"
                    onClick={handleLogout}
                >
                    Logout
                </button>
            </div>
        </nav>
    );
}

export default Navbar;
