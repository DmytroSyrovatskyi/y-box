import { Link, useNavigate } from 'react-router-dom';
import { useLanguage } from '../locales/LanguageContext';
import './main.css';
import { useState, useEffect } from 'react';
import { translations } from '../locales/Language';

const Header = () => {
    const [isLoggedIn, setIsLoggedIn] = useState(false);
    const { language, setLanguage } = useLanguage();
    const navigate = useNavigate();

    const t = translations[language];

    // --- Cart State ---
    const [cartCount, setCartCount] = useState(0);
    const [isCartAnimating, setIsCartAnimating] = useState(false);

    // --- Check login status and Listen for changes ---
    useEffect(() => {
        const checkLoginStatus = () => {
            const userData = localStorage.getItem('user');
            const hasUser = !!userData;
            setIsLoggedIn(hasUser);
            if (!hasUser) {
                setCartCount(0);
            }
        };

        const handleCartUpdate = (event) => {
            setIsCartAnimating(true);
            setTimeout(() => setIsCartAnimating(false), 500);

            if (event.detail !== undefined && typeof event.detail === 'number') {
                setCartCount(event.detail);
            } else {
                setCartCount(prev => prev + 1);
            }
        };

        checkLoginStatus();
        window.addEventListener('auth-change', checkLoginStatus);
        window.addEventListener('cart-updated', handleCartUpdate);

        return () => {
            window.removeEventListener('auth-change', checkLoginStatus);
            window.removeEventListener('cart-updated', handleCartUpdate);
        };
    }, []);

    const handleLogout = () => {
        localStorage.removeItem('user');
        window.dispatchEvent(new Event("auth-change"));
        navigate('/');
    };

    return (
        <header className="site-header">
            <div className="header-wrapper">

                {/* 1. LEFT SIDE: LOGO */}
                <div className="header-left">
                    <Link to="/" className="logo-link">
                        <img src="/src/assets/Ybox_Logo.png" alt="YBox Logo" />
                    </Link>
                </div>

                {/* 2. CENTER: SEARCH BAR */}
                <div className="header-center">
                    <div className="search-bar">
                        {/* Placeholder dynamically changes with 3 languages */}
                        <input
                            type="text"
                            placeholder={
                                language === 'pl' ? "Szukaj..." :
                                    language === 'ua' ? "Пошук..." :
                                        "Search..."
                            }
                        />
                        <button className="search-btn">
                            🔍
                        </button>
                    </div>
                </div>

                {/* 3. RIGHT SIDE: ICONS & LANGUAGE */}
                <div className="header-right">

                    <div className="language-switcher">
                        <select
                            value={language}
                            onChange={(e) => setLanguage(e.target.value)}
                            className="lang-select"
                        >
                            <option value="pl">🇵🇱 PL</option>
                            <option value="en">🇬🇧 EN</option>
                            <option value="ua">🇺🇦 UA</option>
                        </select>
                    </div>

                    <div className="actions-divider"></div>

                    {!isLoggedIn ? (
                        <Link to="../pages/login" className="icon-btn" title="Login">
                            <img src="/src/assets/User_Icon.png" alt="Login" />
                        </Link>
                    ) : (
                        <>
                            <Link
                                to="../pages/kosh"
                                className={`icon-btn cart-btn-wrapper ${isCartAnimating ? 'cart-shake' : ''}`}
                                title="Cart"
                            >
                                <img src="/src/assets/Cart.png" alt="Cart" />

                                {cartCount > 0 && (
                                    <span className="cart-badge">{cartCount}</span>
                                )}
                            </Link>

                            <Link to="/account" className="icon-btn" title="My Profile">
                                <img src="/src/assets/User_Icon.png" alt="Profile" />
                            </Link>

                            <button onClick={handleLogout} className="icon-btn logout-btn" title="Logout">
                                <img src="/src/assets/exit.png" alt="Logout" />
                            </button>
                        </>
                    )}
                </div>
            </div>
        </header>
    );
}

export default Header;