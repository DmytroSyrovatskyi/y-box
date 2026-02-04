import React, { useState } from 'react';
import '../../pages/stylesCss/AccountPage.css';
import { useLanguage } from '../../locales/LanguageContext';
import { translations } from '../../locales/Language';

const ReturnsTab = () => {
    // --- Localization ---
    const { language } = useLanguage();
    const t = translations[language];

    const [step, setStep] = useState(1);
    const [selectedItem, setSelectedItem] = useState(null);
    const [reason, setReason] = useState('');

    // Mock data: In a real app, you would filter this from 'orders' via props or API
    const returnableItems = [
        { id: 101, name: "Patriot Viper Venom 32GB DDR5", orderId: "#12", date: "10.01.2025", price: 549 },
        { id: 102, name: "Logitech G Pro X Superlight", orderId: "#15", date: "05.01.2025", price: 499 },
    ];

    const handleSubmitReturn = (e) => {
        e.preventDefault();
        // Here you would send a POST request to your API
        console.log("Return submitted for:", selectedItem?.name, "Reason:", reason);
        setStep(3); // Move to Success view
    };

    return (
        <div className="returns-section">
            <h1>{t.returns_and_complains_title}</h1>
            
            {/* --- STEP 1: Select Item --- */}
            {step === 1 && (
                <div className="fade-in">
                    <p className="section-desc">{t.return_select_product}</p>
                    <div className="returnable-list">
                        {returnableItems.map(item => (
                            <div key={item.id} className="return-item-card">
                                <div className="return-item-info">
                                    <span className="item-name">{item.name}</span>
                                    <span className="item-meta">
                                        {/* Shows "Order #12 • 10.01.2025" localized */}
                                        {t.order_prefix}{item.orderId.replace('#', '')} • {item.date}
                                    </span>
                                </div>
                                <button 
                                    className="btn btn-secondary btn-sm"
                                    onClick={() => { setSelectedItem(item); setStep(2); }}
                                >
                                    {t.return_item_button}
                                </button>
                            </div>
                        ))}
                    </div>
                    
                    <div className="policy-note">
                        <small>{t.return_policy_note}</small>
                    </div>
                </div>
            )}

            {/* --- STEP 2: Return Form --- */}
            {step === 2 && selectedItem && (
                <div className="return-form-container fade-in">
                    <button className="btn-link" onClick={() => setStep(1)} style={{marginBottom: '15px'}}>
                        {t.back_to_list}
                    </button>
                    <h3>{selectedItem.name}</h3>
                    
                    <form onSubmit={handleSubmitReturn}>
                        <div className="form-group">
                            <label>{t.return_reason_label}</label>
                            <select 
                                className="form-control"
                                value={reason} 
                                onChange={(e) => setReason(e.target.value)}
                                required
                            >
                                <option value="">{t.return_reason_placeholder}</option>
                                <option value="wrong_item">{t.return_reason_wrong}</option>
                                <option value="damaged">{t.return_reason_damaged}</option>
                                <option value="mind_changed">{t.return_reason_mind}</option>
                                <option value="other">{t.return_reason_other}</option>
                            </select>
                        </div>

                        <div className="form-group">
                            <label>{t.return_desc_label}</label>
                            <textarea 
                                className="form-control" 
                                rows="3" 
                                placeholder={t.return_desc_placeholder}
                            ></textarea>
                        </div>

                        <div className="form-group">
                            <label>{t.return_method_label}</label>
                            <div className="radio-group">
                                <label>
                                    <input type="radio" name="refund" defaultChecked /> 
                                    {t.return_method_bank}
                                </label>
                                <label>
                                    <input type="radio" name="refund" /> 
                                    {t.return_method_store}
                                </label>
                            </div>
                        </div>

                        <button type="submit" className="btn btn-primary">{t.return_submit_button}</button>
                    </form>
                </div>
            )}

            {/* --- STEP 3: Success --- */}
            {step === 3 && (
                <div className="success-state fade-in" style={{textAlign: 'center', padding: '40px'}}>
                    <div className="icon-success-animate" style={{margin: '0 auto 20px'}}>
                        <div className="checkmark">✔</div>
                    </div>
                    <h3>{t.return_success_title}</h3>
                    <p>{t.return_success_msg}</p>
                    <button className="btn btn-light" onClick={() => setStep(1)}>
                        {t.back_to_list}
                    </button>
                </div>
            )}
        </div>
    );
};

export default ReturnsTab;