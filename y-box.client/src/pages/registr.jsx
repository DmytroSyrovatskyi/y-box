import React, { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import './stylesCss/login.css'; 
import { useLanguage } from '../locales/LanguageContext';
import { translations } from '../locales/Language';
import { api } from '../api/api'; 

function Registr() {
    const navigate = useNavigate();

    // --- Localization ---
    const { language } = useLanguage();
    const translateLabel = (key) => translations[language]?.[key] ?? key;

    // --- State Management ---
    const [formData, setFormData] = useState({
        username: '',
        email: '',
        phoneNumber: '',
        password: '',
        acceptTerms: false
    });
    
    const [error, setError] = useState('');
    const [isLoading, setIsLoading] = useState(false);

    // --- Input Handler ---
    const handleChange = (e) => {
        const { name, value, type, checked } = e.target;

        // Logic to allow only digits for the phone number field
        if (name === 'phoneNumber') {
            const numericValue = value.replace(/\D/g, ''); // Removes any non-digit character
            setFormData(prev => ({
                ...prev,
                [name]: numericValue
            }));
        } else {
            // Standard logic for other fields
            setFormData(prev => ({
                ...prev,
                [name]: type === 'checkbox' ? checked : value
            }));
        }
        
        setError(''); // Clear error message when user types
    };

    // --- Submit Handler ---
    const handleSubmit = async (e) => {
        e.preventDefault();

        // 1. Validation
        if (!formData.username || !formData.email || !formData.password || !formData.phoneNumber) {
            setError(translateLabel('empty_fields_err_msg'));
            return;
        }

        if (formData.password.length < 6) {
            setError(translateLabel('password_err_msg'));
            return;
        }

        if (!formData.acceptTerms) {
            setError(translateLabel('terms_and_conditions_err_msg'));
            return;
        }

        setIsLoading(true);
        setError('');

        const userData = {
            username: formData.username,
            password: formData.password,
            email: formData.email,
            phoneNumber: formData.phoneNumber
        };

        try {
            // 2. API Request
            await api.register(userData);

            // 3. Success Handling
            console.log("Registration successful");
            navigate('/pages/login'); 

        } catch (err) {
            console.error("Registration error:", err);
            setError(err.message || 'Registration failed.');
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <div className="login-page-wrapper">
            <div className="login-card">
                
                <div className="login-header">
                    <h1>{translateLabel('register')}</h1>
                    <p>{translateLabel('register_p')}</p>
                </div>

                <form className="login-form" onSubmit={handleSubmit}>
                    
                    {/* Username Input */}
                    <div className="input-group">
                        <input 
                            type="text" 
                            name="username"
                            placeholder={translateLabel('first_name_req')}
                            value={formData.username}
                            onChange={handleChange}
                            className={error ? 'input-error' : ''}
                            disabled={isLoading}
                        />
                    </div>

                    {/* Email Input */}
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

                    {/* Phone Number Input (Digits Only) */}
                    <div className="input-group">
                        <input 
                            type="tel" 
                            name="phoneNumber"
                            placeholder={translateLabel('phone_req') || "Phone number"} 
                            value={formData.phoneNumber}
                            onChange={handleChange}
                            className={error ? 'input-error' : ''}
                            disabled={isLoading}
                            maxLength={15} // Limit input length
                        />
                    </div>

                    {/* Password Input */}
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

                    {/* Checkbox Section with Link to Terms */}
                    <div className="checkbox-group">
                        <label className="checkbox-label">
                            <input 
                                type="checkbox" 
                                name="acceptTerms"
                                checked={formData.acceptTerms}
                                onChange={handleChange}
                            />
                            <span>
                                {translateLabel('accept')} 
                                {/* Link opens in a new tab to preserve form data */}
                                <Link 
                                    to="/pages/terms" 
                                    target="_blank" 
                                    rel="noopener noreferrer"
                                    style={{ color: '#3b82f6', textDecoration: 'underline', margin: '0 5px' }}
                                >
                                    {translateLabel('terms_and_conditions')}
                                </Link> 
                                ({translateLabel('required')})
                            </span>
                        </label>
                    </div>

                    {/* Error Banner */}
                    {error && <div className="error-banner">{error}</div>}

                    {/* Submit Button */}
                    <button type="submit" className="login-btn" disabled={isLoading}>
                        {isLoading ? translateLabel('registration___') : translateLabel('sign_up')}
                    </button>

                    {/* Link to Login */}
                    <div className="register-link">
                        <p>{translateLabel('have_account')} <Link to="/pages/login">{translateLabel('sign_in')}</Link></p>
                    </div>

                </form>
            </div>
        </div>
    );
}

export default Registr;