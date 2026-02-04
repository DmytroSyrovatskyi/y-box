import React, { useState, useEffect } from 'react';
import '../stylesCss/admin.css';
import { useLanguage } from '../../locales/LanguageContext';
import { translations } from '../../locales/Language';
import { api } from '../../api/apiAdmin.js';

const AdminOrders = () => {
    const { language } = useLanguage();
    const t = translations[language];

    const [orders, setOrders] = useState([]);
    const [loading, setLoading] = useState(true);
    const [selectedOrder, setSelectedOrder] = useState(null);
    const [showModal, setShowModal] = useState(false);

    useEffect(() => {
        fetchOrders();
    }, []);

    const fetchOrders = async () => {
        try {
            setLoading(true);
            const response = await api.getAllOrders();
            // Since the backend returns StatusResult, data is located in response.data
            // If the controller returns Ok(result.Data), then the data is the response array itself
            const data = response.success ? response.data : response;
            setOrders(Array.isArray(data) ? data : []);
        } catch (error) {
            console.error("Error fetching orders:", error);
        } finally {
            setLoading(false);
        }
    };

    const handleStatusChange = async (orderId, newStatus) => {
        try {
            const statusInt = parseInt(newStatus);
            // Calling PATCH api/Admin/orders/{id}/status
            await api.updateOrderStatus(orderId, statusInt);

            // Update state locally
            setOrders(prev => prev.map(o =>
                o.id === orderId ? { ...o, status: newStatus.toString() } : o
            ));
        } catch (error) {
            alert(t.server_error + error.message);
        }
    };

    const handleViewDetails = (order) => {
        let items = [];
        try {
            // Parsing JSON string with products
            items = JSON.parse(order.userCart);
        } catch (e) {
            console.error("Parse error", e);
        }
        setSelectedOrder({ ...order, items });
        setShowModal(true);
    };

    // Styles for selects based on status
    const getStatusStyle = (status) => {
        switch (status?.toString()) {
            case "0": return { backgroundColor: '#fff8dd', color: '#ff9900', border: '1px solid #ffcc00' }; // Pending
            case "1": return { backgroundColor: '#e8fff3', color: '#50cd89', border: '1px solid #50cd89' }; // Shipped
            case "2": return { backgroundColor: '#f1faff', color: '#009ef7', border: '1px solid #009ef7' }; // Delivered
            default: return { backgroundColor: '#f5f8fa', color: '#7e8299' };
        }
    };

    if (loading) return <div style={{color: 'white', padding: '20px'}}>{t.loading}</div>;

    return (
        <div className="admin-orders-page">
            <h1 style={{ marginBottom: '20px', color: 'black' }}>{t.admin_orders}</h1>

            <div className="admin-table-container">
                <table className="admin-table">
                    <thead>
                    <tr>
                        <th style={{ width: '50px' }}>#</th>
                        <th>USER ID</th>
                        <th>{t.admin_date}</th>
                        <th>{t.admin_price}</th>
                        <th>{t.admin_status}</th>
                        <th style={{ textAlign: 'right' }}>{t.admin_actions}</th>
                    </tr>
                    </thead>
                    <tbody>
                    {orders.map((order) => (
                        <tr key={order.id}>
                            <td style={{ fontWeight: 'bold' }}>#{order.id}</td>
                            <td style={{ color: '#7e8299' }}>ID: {order.userId}</td>
                            <td style={{ color: '#7e8299' }}>
                                {new Date(order.createdAt).toLocaleDateString()}
                            </td>
                            <td style={{ fontWeight: '700' }}>{order.summCart} zł</td>
                            <td>
                                <select
                                    value={order.status}
                                    onChange={(e) => handleStatusChange(order.id, e.target.value)}
                                    style={getStatusStyle(order.status)}
                                    className="status-select-admin"
                                >
                                    <option value="0">{t.status_pending}</option>
                                    <option value="1">{t.status_shipped}</option>
                                    <option value="2">{t.status_delivered}</option>
                                    <option value="3">{t.status_cancelled}</option>
                                </select>
                            </td>
                            <td style={{ textAlign: 'right' }}>
                                <button
                                    onClick={() => handleViewDetails(order)}
                                    style={{ background: 'none', border: 'none', cursor: 'pointer', fontSize: '18px' }}
                                >
                                    👁️
                                </button>
                            </td>
                        </tr>
                    ))}
                    </tbody>
                </table>
            </div>

            {showModal && selectedOrder && (
                <div className="admin-modal-overlay">
                    <div className="admin-modal-content">
                        <h3>{t.admin_order_details} #{selectedOrder.id}</h3>
                        <div className="order-info-grid">
                            <p><strong>{t.city}:</strong> {selectedOrder.city}</p>
                            <p><strong>{t.street_address}:</strong> {selectedOrder.street}</p>
                            <p><strong>{t.zip_code}:</strong> {selectedOrder.zip}</p>
                        </div>

                        <div className="order-items-list">
                            <h4>{t.admin_items_purchased}:</h4>
                            {selectedOrder.items.map((item, idx) => (
                                <div key={idx} className="order-item-row">
                                    <span>{item.name} x{item.quantity || 1}</span>
                                    <span>{item.price} zł</span>
                                </div>
                            ))}
                        </div>

                        <div className="order-total-modal">
                            {t.admin_price}: {selectedOrder.summCart} zł
                        </div>

                        <button onClick={() => setShowModal(false)} className="close-modal-btn">
                            {t.admin_close_details || t.cancel}
                        </button>
                    </div>
                </div>
            )}
        </div>
    );
};

export default AdminOrders;