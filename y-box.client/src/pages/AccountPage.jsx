import React, { useState, useEffect } from 'react';
import { api } from '../api/api';
import './stylesCss/AccountPage.css';

// --- Localization Imports ---
import { useLanguage } from '../locales/LanguageContext';
import { translations } from '../locales/Language';

// --- Import Sub-Components ---
import OrdersTab from '../components/account/OrdersTab';
import AddressTab from '../components/account/AddressTab';
import SettingsTab from '../components/account/SettingsTab';
import ReturnsTab from '../components/account/ReturnsTab';

const AccountPage = () => {
    // --- Localization Hook ---
    const { language } = useLanguage();
    const t = translations[language];

    const [activeTab, setActiveTab] = useState('orders');
    const [loading, setLoading] = useState(false);

    // --- Data States ---
    const [orders, setOrders] = useState([]);
    const [userAddress, setUserAddress] = useState(null);
    const [userDetails, setUserDetails] = useState({
        name: "", phone: "", email: "", passwordChanged: null
    });

    // --- UI States ---
    const [isEditingAddress, setIsEditingAddress] = useState(false);
    const [isEditingDetails, setIsEditingDetails] = useState(false);
    const [isEditingEmail, setIsEditingEmail] = useState(false);
    const [isEditingPassword, setIsEditingPassword] = useState(false);

    // --- Load Data ---
    useEffect(() => {
        const loadAllData = async () => {
            setLoading(true);
            try {
                // 1. Fetch User Profile
                const request_profile = await api.getUserProfile();
                const profile = request_profile.data;
                setUserDetails({
                    name: profile.username || profile.name || t.guest_profile,
                    email: profile.email || "",
                    phone: profile.phoneNumber || "",
                    passwordChanged: profile.passwordChangedDate || null
                });

                // 2. Load Address
                const savedAddress = localStorage.getItem('user_saved_address');
                if (savedAddress) {
                    setUserAddress(JSON.parse(savedAddress));
                } else if (profile.address) {
                    setUserAddress(profile.address);
                }

                // 3. Fetch Orders
                const ordersData = await api.getOrders();
                console.log(ordersData);
                setOrders(ordersData);

            } catch (error) {
                console.error("Error loading account data:", error);
            } finally {
                setLoading(false);
            }
        };
        loadAllData();
    }, [t.guest_profile]);

    // --- Handlers ---
    const handleSaveAddress = async (newAddressData) => {
        try {
            setUserAddress(newAddressData);
            localStorage.setItem('user_saved_address', JSON.stringify(newAddressData));
            setIsEditingAddress(false);
        } catch (err) { alert(err.message); }
    };

    const handleSaveDetails = async (newData) => {
        try {
            await api.updateUserInfo(newData.name, newData.phone);
            setUserDetails(prev => ({ ...prev, name: newData.name, phone: newData.phone }));
            setIsEditingDetails(false);
            alert(t.profile_updated || "Profile updated!");
        } catch (err) { alert(err.message); }
    };

    const handleSaveEmail = async (newData) => {
        try {
            await api.changeEmail(newData.email);
            setUserDetails(prev => ({ ...prev, email: newData.email }));
            setIsEditingEmail(false);
            alert(t.email_updated || "Email updated!");
        } catch (err) { alert(err.message); }
    };

    const handleSavePassword = async (passwordData) => {
        try {
            await api.changePassword(passwordData);
            setUserDetails(prev => ({ ...prev, passwordChanged: new Date().toLocaleDateString() }));
            setIsEditingPassword(false);
            alert(t.password_change_successful_alert);
        } catch (err) { alert(err.message); }
    };

    const handleDeleteAccount = async () => {
        if (window.confirm(t.delete_account_confirmation_alert)) {
            try {
                await api.deleteAccount();
                localStorage.removeItem('user');
                localStorage.removeItem('user_saved_address');
                window.location.href = '/';
            } catch (err) { alert(err.message); }
        }
    };

    const handleTabClick = (tabName) => {
        setIsEditingAddress(false);
        setIsEditingDetails(false);
        setIsEditingEmail(false);
        setIsEditingPassword(false);
        setActiveTab(tabName);
    };

    const renderContent = () => {
        if (loading) return <div className="loader-container"><div className="loader"></div><p>{t.loading}</p></div>;

        switch (activeTab) {
            case 'orders': return <OrdersTab orders={orders} />;
            case 'returns': return <ReturnsTab />;
            case 'data': return (
                <AddressTab
                    address={userAddress}
                    isEditing={isEditingAddress}
                    onAdd={() => setIsEditingAddress(true)}
                    onEdit={() => setIsEditingAddress(true)}
                    onDelete={() => { 
                        if(window.confirm(t.delete_address_alert)) {
                            setUserAddress(null);
                            localStorage.removeItem('user_saved_address');
                        }
                    }}
                    onSave={handleSaveAddress}
                    onCancel={() => setIsEditingAddress(false)}
                />
            );
            case 'settings': return (
                <SettingsTab
                    details={userDetails}
                    isEditingDetails={isEditingDetails}
                    isEditingEmail={isEditingEmail}
                    isEditingPassword={isEditingPassword}
                    onEditDetails={() => setIsEditingDetails(true)}
                    onSaveDetails={handleSaveDetails}
                    onCancelDetails={() => setIsEditingDetails(false)}
                    onEditEmail={() => setIsEditingEmail(true)}
                    onSaveEmail={handleSaveEmail}
                    onCancelEmail={() => setIsEditingEmail(false)}
                    onChangePassword={() => setIsEditingPassword(true)}
                    onSavePassword={handleSavePassword}
                    onCancelPassword={() => setIsEditingPassword(false)}
                    onDeleteAccount={handleDeleteAccount}
                />
            );
            default: return <OrdersTab orders={orders} />;
        }
    };

    return (
        <div className="account-container">
            <aside className="account-sidebar">
                <div className="sidebar-header">
                    <div className="avatar-placeholder">{userDetails.name?.charAt(0) || "U"}</div>
                    <h3>{userDetails.name}</h3>
                </div>
                <nav className="account-nav">
                    <ul>
                        <li className={activeTab === 'orders' ? 'active' : ''} onClick={() => handleTabClick('orders')}>
                            {t.orders}
                        </li>
                        <li className={activeTab === 'returns' ? 'active' : ''} onClick={() => handleTabClick('returns')}>
                            {t.returns_and_complains}
                        </li>
                        <li className={activeTab === 'data' ? 'active' : ''} onClick={() => handleTabClick('data')}>
                            {t.order_data}
                        </li>
                        <li className={activeTab === 'settings' ? 'active' : ''} onClick={() => handleTabClick('settings')}>
                            {t.account_settings}
                        </li>
                    </ul>
                </nav>
            </aside>
            <main className="account-content">
                <div className="content-wrapper">
                    {renderContent()}
                </div>
            </main>
        </div>
    );
};

export default AccountPage;