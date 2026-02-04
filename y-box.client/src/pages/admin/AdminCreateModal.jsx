import React, { useState, useEffect } from 'react';
import { templates } from '../../config/AddProductsTemplates.js';
import '../stylesCss/adminModal.css';
import { useLanguage } from '../../locales/LanguageContext';
import { translations } from '../../locales/Language';

const AdminCreateModal = ({ onClose, onSubmit, categories }) => {
    const { language } = useLanguage();
    const t = translations[language];

    const [category, setCategory] = useState('');
    const [baseData, setBaseData] = useState({ productName: '', price: '', stock: '' });
    const [specData, setSpecData] = useState({});
    const [selectedFiles, setSelectedFiles] = useState([]);
    const [previews, setPreviews] = useState([]);

    // Fix for background scrolling when modal is open
    useEffect(() => {
        document.body.style.overflow = 'hidden';
        return () => {
            document.body.style.overflow = 'unset';
        };
    }, []);

    const handleBaseChange = (e) => setBaseData({ ...baseData, [e.target.name]: e.target.value });
    const handleSpecChange = (e) => setSpecData({ ...specData, [e.target.name]: e.target.value });

    const handleCategoryChange = (e) => {
        setCategory(e.target.value);
        setSpecData({});
    };

    const handleFileSelection = (files) => {
        const filesArray = Array.from(files);
        setSelectedFiles(prev => [...prev, ...filesArray]);
        const newPreviews = filesArray.map(file => URL.createObjectURL(file));
        setPreviews(prev => [...prev, ...newPreviews]);
    };

    const removeImage = (index, e) => {
        e.stopPropagation();
        setSelectedFiles(prev => prev.filter((_, i) => i !== index));
        setPreviews(prev => prev.filter((_, i) => i !== index));
    };

    const handleSubmit = (e) => {
        e.preventDefault();

        // Ensure description is never null or empty to fix 400 Validation Error
        const finalData = {
            ...baseData,
            category,
            specifications: specData,
            images: selectedFiles,
            description: "-" // Default value for server validation
        };

        console.log("Submitting to server:", finalData);
        onSubmit(finalData);
    };

    return (
        <div className="modal-overlay" onClick={onClose}>
            <div className="modal-content fade-in" onClick={(e) => e.stopPropagation()}>
                <div className="modal-header">
                    <h2>{t.admin_add_product}</h2>
                    <button className="close-btn" onClick={onClose}>&times;</button>
                </div>

                <form onSubmit={handleSubmit} className="modal-form-wrapper">
                    <div className="modal-scroll-area">

                        {/* PHOTOS SECTION */}
                        <div className="form-section">
                            <h3>{t.admin_img}</h3>
                            <div
                                className="drag-drop-zone"
                                onDragOver={(e) => e.preventDefault()}
                                onDrop={(e) => { e.preventDefault(); handleFileSelection(e.dataTransfer.files); }}
                                onClick={() => document.getElementById('fileInput').click()}
                            >
                                {previews.length === 0 ? (
                                    <p className="upload-hint">
                                        Drag photos here or click to select
                                    </p>
                                ) : (
                                    <div className="previews-container">
                                        {previews.map((url, index) => (
                                            <div key={index} className="preview-item">
                                                <img src={url} alt="preview" />
                                                <button type="button" onClick={(e) => removeImage(index, e)} className="remove-img-btn">&times;</button>
                                            </div>
                                        ))}
                                        <div className="preview-item add-more-box">+</div>
                                    </div>
                                )}
                                <input
                                    type="file"
                                    id="fileInput"
                                    multiple hidden
                                    accept="image/*"
                                    onChange={(e) => e.target.files.length > 0 && handleFileSelection(e.target.files)}
                                />
                            </div>
                        </div>

                        {/* BASIC INFORMATION SECTION */}
                        <div className="form-section">
                            <h3>Basic Information</h3>
                            <div className="form-group">
                                <label>{t.admin_name}</label>
                                <input type="text" name="productName" placeholder="..." required onChange={handleBaseChange} />
                            </div>

                            {/* Hidden field to ensure 'description' exists in DOM if needed */}
                            <input type="hidden" name="description" value="-" />

                            <div className="form-row">
                                <div className="form-group">
                                    <label>{t.admin_price} (zł)</label>
                                    <input type="number" name="price" step="0.01" placeholder="0.00" required onChange={handleBaseChange} />
                                </div>
                                <div className="form-group">
                                    <label>{t.admin_stock || 'Quantity'}</label>
                                    <input type="number" name="stock" placeholder="0" required onChange={handleBaseChange} />
                                </div>
                            </div>
                        </div>

                        {/* CATEGORY SECTION */}
                        <div className="form-section">
                            <h3>{t.admin_product_categories}</h3>
                            <div className="category-select-wrapper">
                                <div className="form-group">
                                    <select value={category} onChange={handleCategoryChange} required>
                                        <option value="">Select category...</option>
                                        {categories.map(cat => (
                                            <option key={cat.key} value={cat.key.toLowerCase()}>{cat.label}</option>
                                        ))}
                                    </select>
                                </div>
                            </div>
                        </div>

                        {/* TECHNICAL SPECIFICATIONS SECTION */}
                        {category && templates[category] && (
                            <div className="form-section fade-in">
                                <h3>Technical Specifications ({category.toUpperCase()})</h3>
                                <div className="dynamic-fields-grid">
                                    {templates[category].Enters.map(field => (
                                        <div key={field} className="form-group">
                                            <label>{t[field] || field.replace(/_/g, ' ')}</label>
                                            <input
                                                type="text"
                                                name={field}
                                                onChange={handleSpecChange}
                                                placeholder="..."
                                            />
                                        </div>
                                    ))}
                                </div>
                            </div>
                        )}
                    </div>

                    <div className="modal-footer">
                        <button type="button" className="btn-cancel" onClick={onClose}>{t.cancel}</button>
                        <button type="submit" className="btn-save-new" disabled={!category}>
                            {t.save}
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
};

export default AdminCreateModal;