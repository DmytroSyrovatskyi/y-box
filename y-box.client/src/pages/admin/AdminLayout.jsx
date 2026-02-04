import React from 'react';
import { Outlet, Link, useLocation } from 'react-router-dom';
// CORRECT PATH: Go up 1 level to 'pages', then into 'stylesCss'
import '../stylesCss/admin.css';
// CORRECT PATH: Go up 2 levels to 'src', then into 'locales'
import { useLanguage } from '../../locales/LanguageContext';
import { translations } from '../../locales/Language';

const AdminLayout = () => {
    const location = useLocation();

    // 1. Get language and switcher function from context
    const { language, setLanguage } = useLanguage();
    const t = translations[language];

    // Helper to check active link
    const isActive = (path) => location.pathname.includes(path) ? 'active' : '';

    /**
     * Cyclic language toggle: PL -> EN -> UA -> PL
     */
    const toggleLanguage = () => {
        setLanguage(prev => {
            if (prev === 'pl') return 'en';
            if (prev === 'en') return 'ua';
            return 'pl';
        });
    };

    /**
     * Helper to display current language name on the button
     */
    const getLanguageDisplay = () => {
        switch (language) {
            case 'pl': return '🇵🇱 PL';
            case 'en': return '🇬🇧 EN';
            case 'ua': return '🇺🇦 UA';
            default: return '🌐';
        }
    };

    return (
        <div className="admin-container">
            {/* =========================================
              SIDEBAR SECTION
            ========================================= */}
            <aside className="admin-sidebar">

                {/* --- Logo Area --- */}
                <div className="admin-logo">
                    Y-BOX <span style={{color: '#009ef7', marginLeft: '5px'}}>ADMIN</span>
                </div>

                {/* --- Language Switcher --- */}
                <div style={{padding: '10px 25px', borderBottom: '1px solid rgba(255,255,255,0.05)'}}>
                    <button
                        onClick={toggleLanguage}
                        style={{
                            background: 'rgba(255, 255, 255, 0.05)',
                            border: '1px solid #323248',
                            color: '#fff',
                            padding: '10px',
                            borderRadius: '8px',
                            cursor: 'pointer',
                            fontSize: '13px',
                            fontWeight: 'bold',
                            width: '100%',
                            display: 'flex',
                            alignItems: 'center',
                            justifyContent: 'center',
                            gap: '8px',
                            transition: 'all 0.2s ease'
                        }}
                        onMouseOver={(e) => {
                            e.target.style.borderColor = '#009ef7';
                            e.target.style.background = 'rgba(0, 158, 247, 0.1)';
                        }}
                        onMouseOut={(e) => {
                            e.target.style.borderColor = '#323248';
                            e.target.style.background = 'rgba(255, 255, 255, 0.05)';
                        }}
                    >
                        <span style={{fontSize: '16px'}}>{getLanguageDisplay()}</span>
                        <span style={{color: '#a2a3b7', fontSize: '11px', fontWeight: 'normal'}}>(CHANGE)</span>
                    </button>
                </div>

                {/* --- Navigation Menu --- */}
                <nav className="admin-nav">
                    <ul>
                        <li>
                            <Link to="/admin/products" className={isActive('products')}>
                                <span className="admin-nav-icon"></span> {t.admin_products}
                            </Link>
                        </li>
                        <li>
                            <Link to="/admin/orders" className={isActive('orders')}>
                                <span className="admin-nav-icon"></span> {t.admin_orders}
                            </Link>
                        </li>
                    </ul>

                    {/* --- Sidebar Footer (Back to Shop) --- */}
                    <div className="admin-footer">
                        <Link to="/" className="btn-back-shop">
                            <span className="text">{t.admin_back_to_shop}</span>
                        </Link>
                    </div>
                </nav>
            </aside>

            {/* =========================================
              MAIN CONTENT AREA
            ========================================= */}
            <main className="admin-content">
                <Outlet />
            </main>
        </div>
    );
};

export default AdminLayout;