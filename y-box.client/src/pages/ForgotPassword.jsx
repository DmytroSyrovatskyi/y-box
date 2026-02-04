import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import './stylesCss/ForgotPassword.css'; // Importing the strictly formatted CSS
import { useLanguage } from '../locales/LanguageContext';
import { translations } from '../locales/Language';
import { api } from '../api/api';

function ForgotPassword() {
    // --- Localization ---
    const { language } = useLanguage();
    const translateLabel = (key) => translations[language]?.[key] ?? key;

    // --- State Management ---
    const [email, setEmail] = useState('');
    const [message, setMessage] = useState(''); // Stores success message
    const [error, setError] = useState('');     // Stores error message
    const [isLoading, setIsLoading] = useState(false);

    // --- Input Handler ---
    const handleChange = (e) => {
        setEmail(e.target.value);
        setError('');   // Clear error on type
        setMessage(''); // Clear success message on type
    };

    // --- Submit Handler ---
    const handleSubmit = async (e) => {
        e.preventDefault();
        
        // 1. Validation
        if (!email) {
            setError(translateLabel('empty_fields_err_msg'));
            return;
        }

        setIsLoading(true);
        setError('');
        setMessage('');

        try {
            // 2. API Call
            await api.forgotPassword({ email });

            // 3. Success Handling
            setMessage(translateLabel('reset_link_sent') || "Reset link has been sent to your email.");
            setEmail(''); // Clear the input field

        } catch (err) {
            console.error("Forgot password error:", err);
            setError(translateLabel('user_not_found') || "User with this email not found or error occurred.");
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <div className="forgot-password-page-wrapper">
            <div className="forgot-password-card">
                
                <div className="forgot-password-header">
                    <h1>{translateLabel('forgot_password') || "Forgot Password?"}</h1>
                    <p>{translateLabel('forgot_password_desc') || "Enter your email to receive a reset link."}</p>
                </div>

                <form className="forgot-password-form" onSubmit={handleSubmit}>
                    
                    {/* Email Input */}
                    <div className="input-group">
                        <input 
                            type="email" 
                            name="email"
                            placeholder={translateLabel('email_req')}
                            value={email}
                            onChange={handleChange}
                            className={error ? 'input-error' : ''}
                            disabled={isLoading}
                        />
                    </div>

                    {/* Error Banner (Red) */}
                    {error && <div className="error-banner">{error}</div>}
                    
                    {/* Success Banner (Green) - Unique to this page */}
                    {message && <div className="success-banner">{message}</div>}

                    {/* Submit Button */}
                    <button type="submit" className="auth-btn" disabled={isLoading}>
                        {isLoading ? (translateLabel('sending___') || "Sending...") : (translateLabel('send_link') || "Send Link")}
                    </button>

                    {/* Back to Login Link */}
                    <div className="back-to-login">
                        <p>
                            <Link to="/pages/login">
                                &larr; {translateLabel('back_to_login') || "Back to Login"}
                            </Link>
                        </p>
                    </div>

                </form>
            </div>
        </div>
    );
}

export default ForgotPassword;