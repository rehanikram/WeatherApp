import { useState } from 'react';
import { authService } from '../services/authService';
import './Auth.css';

interface LoginProps {
    onLoginSuccess: () => void;
    onSwitchToRegister: () => void;
}

function Login({ onLoginSuccess, onSwitchToRegister }: LoginProps) {
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError(null);
        setLoading(true);

        try {
            await authService.login({ email, password });
            onLoginSuccess();
        } catch (err) {
            setError(err instanceof Error ? err.message : 'Login failed');
        } finally {
            setLoading(false);
        }
    };

    const fillDemoCredentials = () => {
        setEmail('admin@letsreg.com');
        setPassword('Admin@123');
    };

    return (
        <div className="auth-container">
            <div className="auth-card">
                <h2>&#9925; Welcome Back!</h2>
                <p className="auth-subtitle">Sign in to view weather data</p>

                {error && (
                    <div className="error-banner">
                        &#9888; {error}
                    </div>
                )}

                <form onSubmit={handleSubmit} className="auth-form">
                    <div className="form-group">
                        <label htmlFor="email">Email</label>
                        <input
                            type="email"
                            id="email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            placeholder="Enter your email"
                            required
                            disabled={loading}
                        />
                    </div>

                    <div className="form-group">
                        <label htmlFor="password">Password</label>
                        <input
                            type="password"
                            id="password"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            placeholder="Enter your password"
                            required
                            disabled={loading}
                        />
                    </div>

                    <button
                        type="submit"
                        className="btn-full"
                        disabled={loading}
                    >
                        {loading ? 'Signing in...' : 'Sign In'}
                    </button>
                </form>

                <div className="demo-credentials">
                    <strong>Demo Admin Account:</strong>
                    Email: admin@letsreg.com<br />
                    Password: Admin@123<br />
                    <button
                        type="button"
                        className="link-button"
                        onClick={fillDemoCredentials}
                        style={{ marginTop: '8px' }}
                    >
                        Fill demo credentials
                    </button>
                </div>

                <div className="auth-footer">
                    <p>Don&apos;t have an account?{' '}
                        <button
                            type="button"
                            className="link-button"
                            onClick={onSwitchToRegister}
                        >
                            Sign up here
                        </button>
                    </p>
                </div>
            </div>
        </div>
    );
}

export default Login;
