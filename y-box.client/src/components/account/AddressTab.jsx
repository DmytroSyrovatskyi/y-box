import React, { useState } from 'react';
import '../../pages/stylesCss/AccountPage.css';
import { useLanguage } from '../../locales/LanguageContext';
import { translations } from '../../locales/Language'; // Import translations

// --- Internal Component: Address Form ---
const AddressForm = ({ initialData, onSave, onCancel }) => {
    const { language } = useLanguage();
    const t = translations[language]; // Helper for easier access

    const [formData, setFormData] = useState(
        initialData || { name: '', street: '', zip: '', city: '', phone: '' }
    );

    const handleChange = (e) => {
        const { id, value } = e.target;
        setFormData(prev => ({ ...prev, [id]: value }));
    };

    return (
        <div className="form-container">
            <h3>{initialData ? t.edit_address : t.add_new_address}</h3>
            <form onSubmit={(e) => { e.preventDefault(); onSave(formData); }}>
                <div className="form-group">
                    <label htmlFor="name">{t.full_name}</label>
                    <input type="text" id="name" value={formData.name} onChange={handleChange} required />
                </div>
                <div className="form-group">
                    <label htmlFor="street">{t.street_address}</label>
                    <input type="text" id="street" value={formData.street} onChange={handleChange} required />
                </div>
                <div className="form-group-row">
                    <div className="form-group">
                        <label htmlFor="zip">{t.zip_code}</label>
                        <input type="text" id="zip" value={formData.zip} onChange={handleChange} required />
                    </div>
                    <div className="form-group">
                        <label htmlFor="city">{t.city}</label>
                        <input type="text" id="city" value={formData.city} onChange={handleChange} required />
                    </div>
                </div>
                <div className="form-group">
                    <label htmlFor="phone">{t.phone_number}</label>
                    <input type="text" id="phone" value={formData.phone} onChange={handleChange} required />
                </div>
                <div className="form-actions">
                    <button type="submit" className="btn btn-primary">{t.save}</button>
                    <button type="button" className="btn btn-light" onClick={onCancel}>{t.cancel}</button>
                </div>
            </form>
        </div>
    );
};

// --- Main Export: Address Tab Content ---
const AddressTab = ({ address, isEditing, onAdd, onEdit, onDelete, onSave, onCancel }) => {
    const { language } = useLanguage();
    const t = translations[language];

    return (
        <>
            <div className="content-header-split">
                <div className="content-header-text">
                    <h1>{t.order_data_title}</h1>
                    <p>{t.order_data_under_title}</p>
                </div>
                {!address && !isEditing && (
                    <button className="btn btn-primary" onClick={onAdd}>{t.add_delivery_address_button}</button>
                )}
            </div>
            {isEditing ? (
                <AddressForm initialData={address} onSave={onSave} onCancel={onCancel} />
            ) : address ? (
                <div className="address-card">
                    <h4>{address.name}</h4>
                    <p>{address.street}</p>
                    <p>{address.zip} {address.city}</p>
                    <p>{address.phone}</p>
                    <div className="card-actions">
                        <button className="btn-link danger" onClick={onDelete}>{t.delete}</button>
                        <button className="btn-link" onClick={onEdit}>{t.edit}</button>
                    </div>
                </div>
            ) : (
                <div className="empty-state">
                    <h3>{t.order_data_emptyState_title}</h3>
                    <p>{t.order_data_emptyState_under_title}</p>
                </div>
            )}
        </>
    );
};

export default AddressTab;