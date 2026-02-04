import React, { useState } from 'react';
import '../../pages/stylesCss/AccountPage.css';
import { useLanguage } from '../../locales/LanguageContext';
import { translations } from '../../locales/Language';

// --- Internal Forms ---
const DetailsForm = ({ initialData, onSave, onCancel }) => {
    const { language } = useLanguage();
    const t = translations[language];
    
    const [formData, setFormData] = useState({
        name: initialData.name,
        phone: initialData.phone
    });

    return (
        <div className="form-container">
            <h3>{t.edit_account_details}</h3>
            <form onSubmit={(e) => { e.preventDefault(); onSave(formData); }}>
                <div className="form-group">
                    <label>{t.full_name}</label>
                    <input type="text" value={formData.name} onChange={e => setFormData({...formData, name: e.target.value})} required />
                </div>
                <div className="form-group">
                    <label>{t.phone_number}</label>
                    <input type="text" value={formData.phone} onChange={e => setFormData({...formData, phone: e.target.value})} required />
                </div>
                <div className="form-actions">
                    <button type="submit" className="btn btn-primary">{t.save}</button>
                    <button type="button" className="btn btn-light" onClick={onCancel}>{t.cancel}</button>
                </div>
            </form>
        </div>
    );
};

const EmailForm = ({ initialData, onSave, onCancel }) => {
    const { language } = useLanguage();
    const t = translations[language];
    
    const [email, setEmail] = useState(initialData.email);

    return (
        <div className="form-container">
            <h3>{t.change_email_address_title}</h3>
            <form onSubmit={(e) => { e.preventDefault(); onSave({ email }); }}>
                <div className="form-group">
                    <label>{t.email_address}</label>
                    <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
                </div>
                <div className="form-actions">
                    <button type="submit" className="btn btn-primary">{t.save}</button>
                    <button type="button" className="btn btn-light" onClick={onCancel}>{t.cancel}</button>
                </div>
            </form>
        </div>
    );
};

const PasswordForm = ({ onSave, onCancel }) => {
    const { language } = useLanguage();
    const t = translations[language];
    
    const [formData, setFormData] = useState({ oldPassword: '', newPassword: '', confirmPassword: '' });

    const handleSubmit = (e) => {
        e.preventDefault();
        if (formData.newPassword !== formData.confirmPassword) {
            alert(t.passwords_do_not_match_alert);
            return;
        }
        onSave(formData);
    };

    return (
        <div className="form-container">
            <h3>{t.change_password_title}</h3>
            <form onSubmit={handleSubmit}>
                <div className="form-group">
                    <label>{t.current_password}</label>
                    <input type="password" required onChange={e => setFormData({...formData, oldPassword: e.target.value})} />
                </div>
                <div className="form-group">
                    <label>{t.new_password}</label>
                    <input type="password" required onChange={e => setFormData({...formData, newPassword: e.target.value})} />
                </div>
                <div className="form-group">
                    <label>{t.confirm_new_password}</label>
                    <input type="password" required onChange={e => setFormData({...formData, confirmPassword: e.target.value})} />
                </div>
                <div className="form-actions">
                    <button type="submit" className="btn btn-primary">{t.save}</button>
                    <button type="button" className="btn btn-light" onClick={onCancel}>{t.cancel}</button>
                </div>
            </form>
        </div>
    );
};

// --- Main Export: Settings Tab Content ---
const SettingsTab = ({ details, isEditingDetails, isEditingEmail, isEditingPassword, onEditDetails, onSaveDetails, onCancelDetails, onEditEmail, onSaveEmail, onCancelEmail, onChangePassword, onSavePassword, onCancelPassword, onDeleteAccount }) => {
    const { language } = useLanguage();
    const t = translations[language];

    return (
        <>
            <h1>{t.account_settings_title}</h1>
            <h2>{t.account_data}</h2>
            
            {/* Details Section */}
            {isEditingDetails ? (
                <DetailsForm initialData={details} onSave={onSaveDetails} onCancel={onCancelDetails} />
            ) : (
                <div className="settings-card">
                    <div className="settings-card-info">
                        <strong>{t.your_data}</strong>
                        <span>{details.name || t.your_name_not_provided}</span>
                        <span>{details.phone ? `tel. ${details.phone}` : t.your_phone_not_provided}</span>
                    </div>
                    <button className="btn btn-secondary" onClick={onEditDetails}>{t.edit}</button>
                </div>
            )}

            {/* Email Section */}
            {isEditingEmail ? (
                <EmailForm initialData={details} onSave={onSaveEmail} onCancel={onCancelEmail} />
            ) : (
                <div className="settings-card">
                    <div className="settings-card-info">
                        <strong>{t.email_address}</strong>
                        <span>{details.email || t.email_not_provided}</span>
                    </div>
                    <button className="btn btn-secondary" onClick={onEditEmail}>{t.change}</button>
                </div>
            )}

            {/* Password Section */}
            {isEditingPassword ? (
                <PasswordForm onSave={onSavePassword} onCancel={onCancelPassword} />
            ) : (
                <div className="settings-card">
                    <div className="settings-card-info">
                        <strong>{t.account_password}</strong>
                        <span>••••••••</span>
                        <small>
                            {details.passwordChanged 
                                ? `${t.last_passw_change_wdate} ${details.passwordChanged}` 
                                : t.passw_not_changed_msg}
                        </small>
                    </div>
                    <button className="btn btn-secondary" onClick={onChangePassword}>{t.change}</button>
                </div>
            )}

            <h2 className="danger-zone-title">{t.danger_zone_title}</h2>
            <div className="danger-card">
                <p>{t.delete_account_p}</p>
                <button className="btn btn-danger" onClick={onDeleteAccount}>{t.delete_account_button}</button>
            </div>
        </>
    );
};

export default SettingsTab;