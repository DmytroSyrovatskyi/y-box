import React, { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import './stylesCss/login.css';
import { useLanguage } from '../locales/LanguageContext';
import { translations } from '../locales/Language';
import { api } from '../api/api';

function Login() {
    const navigate = useNavigate();
    const { language } = useLanguage();
    const translateLabel = (key) => translations[language]?.[key] ?? key;

    const [formData, setFormData] = useState({ email: '', password: '' });
    const [error, setError] = useState('');
    const [isLoading, setIsLoading] = useState(false);

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData(prev => ({ ...prev, [name]: value }));
        setError('');
    };

    const handleSubmit = async (e) => {
        e.preventDefault();

        // 1. Client-side validation
        if (!formData.email || !formData.password) {
            setError(translateLabel('empty_fields_err_msg'));
            return;
        }

        setIsLoading(true);
        setError('');

        try {
            // 2. Call the API
            const result = await api.login(formData);

            // 3. Check the success flag from your AuthResult class
            if (result.success && result.token) {
                // Store user data and token if login is successful
                localStorage.setItem('user', JSON.stringify(result));

                // Trigger event for components like Header to update UI
                window.dispatchEvent(new Event("auth-change"));

                // Redirect to Home Page
                navigate('/');
            } else {
                // 4. Handle logical errors (e.g., "Invalid credentials")
                // Extract error message from the 'errors' array or use default
                const backendError = result.errors && result.errors.length > 0
                    ? result.errors[0]
                    : 'invalid_credentials';

                setError(translateLabel(backendError));
            }

        } catch (err) {
            // 5. Handle network errors or server crashes (HTTP 500/Connection refused)
            console.error("Critical login error:", err);
            setError(translateLabel('server_error') || 'Server is unavailable. Try again later.');
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <div className="login-page-wrapper">
            <div className="login-card">
                <div className="login-header">
                    <h1>{translateLabel('login_welcome')}</h1>
                    <p>{translateLabel('login_welcome_p')}</p>
                </div>

                <form className="login-form" onSubmit={handleSubmit}>
                    <div className="input-group">
                        <input
                            type="email"
                            name="email"
                            placeholder={translateLabel('email_req')}
                            value={formData.email}
                            onChange={handleChange}
                            className={error ? 'input-error' : ''}
                            disabled={isLoading}
                        />
                    </div>

                    <div className="input-group">
                        <input
                            type="password"
                            name="password"
                            placeholder={translateLabel('password_req')}
                            value={formData.password}
                            onChange={handleChange}
                            className={error ? 'input-error' : ''}
                            disabled={isLoading}
                        />
                    </div>

                    <div style={{ textAlign: 'right', marginBottom: '20px', marginTop: '-10px' }}>
                        <Link
                            to="/pages/forgot-password"
                            style={{ fontSize: '0.9rem', color: '#3b82f6', textDecoration: 'none' }}
                        >
                            {translateLabel('forgot_password') || "Forgot password?"}
                        </Link>
                    </div>

                    {error && <div className="error-banner">{error}</div>}

                    <button type="submit" className="login-btn" disabled={isLoading}>
                        {isLoading ? translateLabel('loging_in___') : translateLabel('sign_in')}
                    </button>

                    <div className="register-link">
                        <p>{translateLabel('dont_have_account')} <Link to="/pages/registr">{translateLabel('sign_up')}</Link></p>
                    </div>
                </form>
            </div>
        </div>
    );
}

export default Login;