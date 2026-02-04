import React, { useState, useEffect } from 'react';
import '../stylesCss/admin.css';
import { useLanguage } from '../../locales/LanguageContext';
import { translations } from '../../locales/Language';
import { api } from '../../api/apiAdmin.js';
import AdminCreateModal from './AdminCreateModal';

const AdminProducts = () => {
    const { language } = useLanguage();
    const t = translations[language];

    const categories = [
        { key: 'PersonalComputer', label: t.cat_pc || 'Computers', img: 'PC.png' },
        { key: 'Processor', label: t.cat_cpu || 'Processors', img: 'Proc.png' },
        { key: 'VideoCard', label: t.cat_gpu || 'Graphics Cards', img: 'videoCard.png' },
        { key: 'RAM', label: t.ram || 'RAM', img: 'RAM.png' },
        { key: 'Case', label: t.korpus || 'Cases', img: 'Case.png' },
        { key: 'Disk', label: t.cat_disk || 'Storage', img: 'Disk.png' },

        { key: 'Motherboard', label: t.motherboard || 'Motherboard', img: 'motherboard.png' },
        { key: 'Cooling', label: t.cooling_type || 'Cooling', img: 'CPUCooler.png' },
        { key: 'PowerSupply', label: t.power_supply || 'PowerSupply', img: 'powersupply.png' },
    ];

    const [loading, setLoading] = useState(false);
    const [products, setProducts] = useState([]);
    const [selectedCategory, setSelectedCategory] = useState(null);
    const [editingId, setEditingId] = useState(null);
    const [editFormData, setEditFormData] = useState({});
    const [showModal, setShowModal] = useState(false);

    const getFirstImage = (item) => {
        if (!item.imgPath) return '/images/Home/PC.png';
        try {
            const parsed = JSON.parse(item.imgPath);
            if (parsed?.PhotosProduct?.length > 0) {
                return parsed.PhotosProduct[0];
            }
        } catch (e) {
            console.error("Error parsing image path:", e);
        }
        return '/images/Home/PC.png';
    };

    const fetchProductsByCategory = async (categoryKey) => {
        setProducts([]);
        setLoading(true);
        try {
            const response = await api.getAdminProducts(categoryKey);
            if (response?.success && Array.isArray(response.data)) {
                console.log(response.data);
                setProducts(response.data);
            }
        } catch (err) {
            console.error("Fetch error:", err.message);
        } finally {
            setLoading(false);
        }
    };

    const handleCategoryClick = (categoryKey) => {
        setSelectedCategory(categoryKey);
        setEditingId(null);
        fetchProductsByCategory(categoryKey);
    };

    const handleBackToGrid = () => {
        setSelectedCategory(null);
        setProducts([]);
    };

    const handleDeleteClick = async (productId) => {
        if (window.confirm("Are you sure you want to delete this product and all its features?")) {
            try {
                const result = await api.deleteProduct(productId, selectedCategory);
                if (result.success) {
                    setProducts(products.filter(p => p.productId !== productId));
                    alert("Product deleted successfully.");
                }
            } catch (err) {
                console.error("Error deleting:", err.message);
                alert("Error: " + err.message);
            }
        }
    };

    const handleEditClick = (product) => {
        setEditingId(product.productId);
        setEditFormData({ ...product });
    };

    const handleSaveClick = async () => {
        const productToSave = {
            Id: editFormData.productId,
            Title: editFormData.productName,
            ProductName: editFormData.productName,
            Price: Number(editFormData.price),
            Quantity: Number(editFormData.quantity),
            ImgPath: editFormData.imgPath,
            Description: editFormData.description || ""
        };

        try {
            const result = await api.updateProduct(editingId, productToSave);
            if (result.success) {
                setProducts(products.map(p =>
                    p.productId === editingId ? { ...editFormData } : p
                ));
                setEditingId(null);
                alert("Saved successfully!");
            }
        } catch (err) {
            alert("Error saving: " + err.message);
        }
    };

    const handleCreateProduct = async (data) => {
        setLoading(true);
        try {
            const result = await api.addProduct(data);
            if (result.success) {
                alert("Product added successfully.");
                setShowModal(false);
                if (selectedCategory && selectedCategory.toLowerCase() === data.category.toLowerCase()) {
                    await fetchProductsByCategory(selectedCategory);
                }
            } else {
                alert("Error: " + (result.message || "Unknown error"));
            }
        } catch (err) {
            console.error("Error creating product:", err);
            alert("Critical error: " + err.message);
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="admin-page-content">
            <div className="admin-header-title">
                <div style={{ display: 'flex', alignItems: 'center' }}>
                    {selectedCategory && (
                        <button className="btn-back" onClick={handleBackToGrid}>← {t.back}</button>
                    )}
                    <h2>
                        {selectedCategory
                            ? `${t.admin_manage} ${categories.find(c => c.key === selectedCategory)?.label}`
                            : t.admin_product_categories}
                    </h2>
                </div>
                <button className="btn-create" onClick={() => setShowModal(true)}>
                    + {t.admin_add_product}
                </button>
            </div>

            {!selectedCategory ? (
                <div className="admin-grid-container">
                    {categories.map((cat) => (
                        <div key={cat.key} className="admin-cat-card" onClick={() => handleCategoryClick(cat.key)}>
                            <div className="admin-card-img-wrapper">
                                <img
                                    src={`http://localhost:5023/images/Home/${cat.img}`}
                                    alt={cat.label}
                                    className="admin-card-img"
                                />
                            </div>
                            <div className="admin-card-content">
                                <h3>{cat.label}</h3>
                                <span className="admin-arrow">→</span>
                            </div>
                        </div>
                    ))}
                </div>
            ) : (
                <div className="admin-card">
                    {loading ? (
                        <div className="loading-spinner">{t.loading}...</div>
                    ) : (
                        <table className="admin-table">
                            <thead>
                            <tr>
                                <th>ID</th>
                                <th>{t.admin_img}</th>
                                <th>{t.admin_name}</th>
                                <th>{t.admin_price} (zł)</th>
                                <th>{t.admin_stock || 'Quantity'}</th>
                                <th>{t.admin_actions}</th>
                            </tr>
                            </thead>
                            <tbody>
                            {products.length > 0 ? products.map((item) => {
                                const isEditing = editingId === item.productId;
                                const firstPhoto = getFirstImage(item);

                                return (
                                    <tr key={`${selectedCategory}-${item.productId}`}>
                                        <td>#{item.productId}</td>
                                        <td className="admin-table-photo">
                                            <img
                                                src={`http://localhost:5023${firstPhoto}`}
                                                alt={item.productName}
                                                style={{ width: '45px', height: '45px', objectFit: 'cover', borderRadius: '4px' }}
                                                onError={(e) => { e.target.src = 'http://localhost:5023/images/Home/PC.png'; }}
                                            />
                                        </td>
                                        <td>
                                            {isEditing ? (
                                                <input
                                                    className="input-edit"
                                                    value={editFormData.productName}
                                                    onChange={(e) => setEditFormData({...editFormData, productName: e.target.value})}
                                                />
                                            ) : item.productName}
                                        </td>
                                        <td>
                                            {isEditing ? (
                                                <input
                                                    type="number"
                                                    className="input-edit"
                                                    value={editFormData.price}
                                                    onChange={(e) => setEditFormData({...editFormData, price: e.target.value})}
                                                />
                                            ) : item.price}
                                        </td>
                                        <td>
                                            {isEditing ? (
                                                <input
                                                    type="number"
                                                    className="input-edit"
                                                    style={{ width: '60px' }}
                                                    value={editFormData.quantity}
                                                    onChange={(e) => setEditFormData({...editFormData, quantity: e.target.value})}
                                                />
                                            ) : (item.quantity ?? 0)}
                                        </td>
                                        <td>
                                            {isEditing ? (
                                                <div className="admin-actions-btns">
                                                    <button className="btn-action" title="Save" onClick={handleSaveClick}>💾</button>
                                                    <button className="btn-action" title="Cancel" onClick={() => setEditingId(null)}>❌</button>
                                                </div>
                                            ) : (
                                                <div className="admin-actions-btns">
                                                    <button className="btn-action" title="Edit" onClick={() => handleEditClick(item)}>✏️</button>
                                                    <button className="btn-action" title="Delete" onClick={() => handleDeleteClick(item.productId)}>🗑️</button>
                                                </div>
                                            )}
                                        </td>
                                    </tr>
                                );
                            }) : (
                                <tr>
                                    <td colSpan="6" style={{ textAlign: 'center', padding: '30px' }}>
                                        {t.admin_no_products}
                                    </td>
                                </tr>
                            )}
                            </tbody>
                        </table>
                    )}
                </div>
            )}

            {showModal && (
                <AdminCreateModal
                    onClose={() => setShowModal(false)}
                    onSubmit={handleCreateProduct}
                    categories={categories}
                />
            )}
        </div>
    );
};

export default AdminProducts;