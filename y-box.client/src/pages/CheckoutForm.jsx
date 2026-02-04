import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { api } from '../api/api';
import './stylesCss/CheckoutForm.css';

// --- Localization Imports ---
import { useLanguage } from '../locales/LanguageContext';
import { translations } from '../locales/Language';

const CheckoutForm = () => {
    const navigate = useNavigate();
    
    // --- Localization Hook ---
    const { language } = useLanguage();
    const t = translations[language];

    // --- State Management ---
    const [step, setStep] = useState(1);
    const [deliveryMethod, setDeliveryMethod] = useState('address');
    const [isProcessing, setIsProcessing] = useState(false);
    
    // Tracks if address was auto-filled to show user a message
    const [isAutoFilled, setIsAutoFilled] = useState(false); 

    const [formData, setFormData] = useState({
        street: '',
        city: '',
        zip: '',
        cardName: '',
        cardNumber: '',
        cardExpiry: '',
        cardCvv: ''
    });

    const [errors, setErrors] = useState({});
    const [globalError, setGlobalError] = useState(null);

    // --- Load Address from LocalStorage (Saved in AccountPage) ---
    useEffect(() => {
        const loadSavedData = async () => {
            try {
                // 1. Try to get address from Account Page save
                const savedAddressJson = localStorage.getItem('user_saved_address');
                
                // 2. Fetch basic profile for name
                const profile = await api.getUserProfile();

                if (savedAddressJson) {
                    const savedAddr = JSON.parse(savedAddressJson);
                    setFormData(prev => ({
                        ...prev,
                        street: savedAddr.street || '',
                        city: savedAddr.city || '',
                        zip: savedAddr.zip || '',
                        cardName: profile.name || prev.cardName // Auto-fill card name too
                    }));
                    setIsAutoFilled(true);
                } else if (profile.address) {
                    // Fallback to API address if it existed
                    setFormData(prev => ({
                        ...prev,
                        street: profile.address.street || '',
                        city: profile.address.city || '',
                        zip: profile.address.zip || '',
                        cardName: profile.name || prev.cardName
                    }));
                    setIsAutoFilled(true);
                }
            } catch (error) {
                console.error("Auto-fill error", error);
            }
        };

        loadSavedData();
    }, []);

    // Scroll to top on step change
    useEffect(() => {
        window.scrollTo({ top: 0, behavior: 'smooth' });
    }, [step]);

    const handleChange = (e) => {
        let { id, value } = e.target;

        if (errors[id]) setErrors(prev => ({ ...prev, [id]: null }));
        if (globalError) setGlobalError(null);

        if (id === 'cardNumber') {
            const v = value.replace(/\s+/g, '').replace(/[^0-9]/gi, '');
            const parts = [];
            for (let i = 0; i < v.length; i += 4) {
                parts.push(v.substr(i, 4));
            }
            value = parts.join(' ').substring(0, 19);
        }

        if (id === 'cardExpiry') {
            value = value.replace(/\D/g, '');
            if (value.length >= 3) {
                value = value.substring(0, 2) + '/' + value.substring(2, 4);
            }
            value = value.substring(0, 5);
        }

        if (id === 'cardCvv') {
            value = value.replace(/\D/g, '').substring(0, 3);
        }

        setFormData(prev => ({ ...prev, [id]: value }));
    };

    const handleDeliveryChange = (e) => {
        setDeliveryMethod(e.target.value);
        setGlobalError(null);
    };

    const validateField = (fieldId) => {
        if (!formData[fieldId] || formData[fieldId].trim() === '') {
            setErrors(prev => ({ ...prev, [fieldId]: true }));
            return false;
        }
        return true;
    };

    const validateDeliveryStep = () => {
        setErrors({});
        if (deliveryMethod === 'address') {
            const isValid = [
                validateField('street'),
                validateField('city'),
                validateField('zip')
            ].every(Boolean);

            if (!isValid) setGlobalError(t.global_required_error);
            return isValid;
        }
        return true;
    };

    const validatePaymentStep = () => {
        setErrors({});
        const fieldsToValidate = ['cardName', 'cardNumber', 'cardExpiry', 'cardCvv'];
        let isValid = fieldsToValidate.map(validateField).every(Boolean);

        const cleanCardNum = formData.cardNumber.replace(/\s/g, '');
        if (cleanCardNum.length !== 16) {
            setErrors(prev => ({ ...prev, cardNumber: true }));
            isValid = false;
        }

        if (!/^(0[1-9]|1[0-2])\/\d{2}$/.test(formData.cardExpiry)) {
            setErrors(prev => ({ ...prev, cardExpiry: true }));
            isValid = false;
        }

        if (formData.cardCvv.length !== 3) {
            setErrors(prev => ({ ...prev, cardCvv: true }));
            isValid = false;
        }

        if (!isValid) setGlobalError(t.credit_card_error);
        return isValid;
    };

    const handleNextStep = () => {
        if (validateDeliveryStep()) {
            setStep(2);
            setGlobalError(null);
        }
    };

    const handleBackStep = () => {
        setStep(1);
        setGlobalError(null);
    };

    const handleSubmitPayment = async () => {
        if (validatePaymentStep()) {
            setIsProcessing(true);
            try {
                const orderPayload = {
                    token: "", 
                    street: deliveryMethod === 'address' ? formData.street : "Store Pickup",
                    city: deliveryMethod === 'address' ? formData.city : "Katowice",
                    zip: deliveryMethod === 'address' ? formData.zip : "40-001",
                    pickupPoint: deliveryMethod === 'store' ? "Y-Box Katowice" : null,
                    payType: 1, 
                    cardName: formData.cardName,
                    cardNumber: formData.cardNumber.replace(/\s/g, '')
                };

                await api.createOrder(orderPayload);

                setIsProcessing(false);
                setStep(3); 
                localStorage.removeItem("cart");

            } catch (error) {
                setIsProcessing(false);
                setGlobalError(`${t.server_error} ${error.message}`);
            }
        }
    };

    const errorClass = (fieldId) => errors[fieldId] ? 'error' : '';

    return (
        <div className="checkout-container">
            {isProcessing && (
                <div className="loading-overlay">
                    <div className="spinner"></div>
                    <p>{t.processing_payment}</p>
                </div>
            )}

            <div className="checkout-header">
                <h1>{t.checkout_form}</h1>
            </div>

            {step < 3 && (
                <div className="progress-bar">
                    <div className={`progress-step ${step === 1 ? 'active' : step > 1 ? 'completed' : ''}`}>
                        <div className="progress-indicator">1</div>
                        <span>{t.s1_shipping}</span>
                    </div>
                    <div className={`progress-step ${step === 2 ? 'active' : step > 2 ? 'completed' : ''}`}>
                        <div className="progress-indicator">2</div>
                        <span>{t.s2_payment}</span>
                    </div>
                    <div className={`progress-step ${step === 3 ? 'active' : ''}`}>
                        <div className="progress-indicator">3</div>
                        <span>{t.s3_success}</span>
                    </div>
                </div>
            )}

            <div className="checkout-body">
                {step === 1 && (
                    <div id="step-1" className="fade-in">
                        <h2>{t.step1_shipping_method}</h2>
                        
                        {/* Auto-fill notification */}
                        {isAutoFilled && deliveryMethod === 'address' && (
                            <div style={{
                                marginBottom: '20px', 
                                padding: '10px 15px', 
                                backgroundColor: '#f0fdf4', 
                                border: '1px solid #dcfce7', 
                                borderRadius: '8px',
                                color: '#166534', 
                                fontSize: '0.9rem', 
                                display: 'flex', 
                                alignItems: 'center'
                            }}>
                                <span style={{marginRight: '8px'}}></span> 
                                {t.address_auto_filled}
                            </div>
                        )}

                        <form id="delivery-form">
                            <label className={`delivery-option ${deliveryMethod === 'address' ? 'selected' : ''}`}>
                                <input
                                    type="radio"
                                    name="delivery_method"
                                    value="address"
                                    checked={deliveryMethod === 'address'}
                                    onChange={handleDeliveryChange}
                                />
                                <div className="option-content">
                                    <span className="option-name">{t.delivery_to_address}</span>
                                    <span className="price">17,99 zł</span>
                                </div>
                            </label>

                            {deliveryMethod === 'address' && (
                                <div className="delivery-details slide-down">
                                    <div className="form-group">
                                        <label htmlFor="street">{t.street_address}</label>
                                        <input
                                            type="text"
                                            id="street"
                                            className={`form-control ${errorClass('street')}`}
                                            placeholder="np. ul. Słoneczna 5/12"
                                            value={formData.street}
                                            onChange={handleChange}
                                        />
                                        {errors.street && <span className="error-message">{t.field_required}</span>}
                                    </div>
                                    <div className="form-group-row">
                                        <div className="form-group">
                                            <label htmlFor="zip">{t.zip_code}</label>
                                            <input
                                                type="text"
                                                id="zip"
                                                className={`form-control ${errorClass('zip')}`}
                                                placeholder="np. 00-123"
                                                value={formData.zip}
                                                onChange={handleChange}
                                            />
                                            {errors.zip && <span className="error-message">{t.required}</span>}
                                        </div>
                                        <div className="form-group">
                                            <label htmlFor="city">{t.city}</label>
                                            <input
                                                type="text"
                                                id="city"
                                                className={`form-control ${errorClass('city')}`}
                                                placeholder="np. Warszawa"
                                                value={formData.city}
                                                onChange={handleChange}
                                            />
                                            {errors.city && <span className="error-message">{t.required}</span>}
                                        </div>
                                    </div>
                                </div>
                            )}

                            <label className={`delivery-option ${deliveryMethod === 'store' ? 'selected' : ''}`}>
                                <input
                                    type="radio"
                                    name="delivery_method"
                                    value="store"
                                    checked={deliveryMethod === 'store'}
                                    onChange={handleDeliveryChange}
                                />
                                <div className="option-content">
                                    <span className="option-name">{t.in_store_pickup}</span>
                                    <span className="price">0 zł</span>
                                </div>
                            </label>

                            {deliveryMethod === 'store' && (
                                <div className="delivery-details slide-down">
                                    <div className="store-info">
                                        <h4>{t.selected_store}</h4>
                                        <p><strong>Y-Box Katowice</strong></p>
                                        <p>DH Supersam, ul. Księdza Piotra Skargi 6A</p>
                                        <div className="hours">
                                            <p>{t.date_format} 09:00 - 21:00</p>
                                        </div>
                                    </div>
                                </div>
                            )}

                            {globalError && <div className="global-error">{globalError}</div>}

                            <div className="form-actions">
                                <span></span>
                                <button type="button" className="btn btn-primary" onClick={handleNextStep}>
                                    {t.proceed_to_payment} →
                                </button>
                            </div>
                        </form>
                    </div>
                )}

                {step === 2 && (
                    <div id="step-2" className="fade-in">
                        <h2>{t.step2_payment_details}</h2>
                        <form id="payment-form">
                            <div className="form-group">
                                <label htmlFor="cardName">{t.cardholder_name}</label>
                                <input
                                    type="text"
                                    id="cardName"
                                    className={`form-control ${errorClass('cardName')}`}
                                    placeholder={t.cardholder_name_eng_placeholder}
                                    value={formData.cardName}
                                    onChange={handleChange}
                                />
                                {errors.cardName && <span className="error-message">{t.required}</span>}
                            </div>

                            <div className="form-group">
                                <label htmlFor="cardNumber">{t.card_number}</label>
                                <div className="input-with-icon">
                                    <input
                                        type="text"
                                        id="cardNumber"
                                        className={`form-control ${errorClass('cardNumber')}`}
                                        placeholder="0000 0000 0000 0000"
                                        value={formData.cardNumber}
                                        onChange={handleChange}
                                    />
                                    <span className="card-icon">💳</span>
                                </div>
                                {errors.cardNumber && <span className="error-message">{t.card_number_error}</span>}
                            </div>

                            <div className="form-group-row">
                                <div className="form-group">
                                    <label htmlFor="cardExpiry">{t.expiry_date}</label>
                                    <input
                                        type="text"
                                        id="cardExpiry"
                                        className={`form-control ${errorClass('cardExpiry')}`}
                                        placeholder={t.expiry_date_placeholder}
                                        value={formData.cardExpiry}
                                        onChange={handleChange}
                                    />
                                    {errors.cardExpiry && <span className="error-message">{t.invalid_date}</span>}
                                </div>
                                <div className="form-group">
                                    <label htmlFor="cardCvv">CVV</label>
                                    <input
                                        type="text"
                                        id="cardCvv"
                                        className={`form-control ${errorClass('cardCvv')}`}
                                        placeholder="123"
                                        value={formData.cardCvv}
                                        onChange={handleChange}
                                    />
                                    {errors.cardCvv && <span className="error-message">{t.cvv_error}</span>}
                                </div>
                            </div>

                            {globalError && <div className="global-error">{globalError}</div>}

                            <div className="form-actions">
                                <button type="button" className="btn btn-light" onClick={handleBackStep} disabled={isProcessing}>
                                    ← {t.back}
                                </button>
                                <button type="button" className="btn btn-primary" onClick={handleSubmitPayment} disabled={isProcessing}>
                                    {isProcessing ? t.processing_payment : t.pay_now}
                                </button>
                            </div>
                        </form>
                    </div>
                )}

                {step === 3 && (
                    <div id="step-3" className="fade-in">
                        <div id="success-message">
                            <div className="icon-success-animate">
                                <div className="checkmark">✔</div>
                            </div>
                            <h2>{t.success_msg}</h2>
                            <p>{t.success_msg_p}</p>
                            <button type="button" className="btn btn-primary" onClick={() => navigate('/')}>
                                {t.return_to_main}
                            </button>
                        </div>
                    </div>
                )}
            </div>
        </div>
    );
};

export default CheckoutForm;