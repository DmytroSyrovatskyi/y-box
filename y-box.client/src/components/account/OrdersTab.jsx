import React, { useState } from 'react';
import '../../pages/stylesCss/AccountPage.css';
import { useLanguage } from '../../locales/LanguageContext';
import { translations } from '../../locales/Language';

const OrdersContent = ({ orders }) => {
    const { language } = useLanguage();
    const t = translations[language];

    const [expandedOrderId, setExpandedOrderId] = useState(null);

    const toggleDetails = (id) => {
        setExpandedOrderId(prev => prev === id ? null : id);
    };

    const formatDate = (dateString) => {
        if (!dateString) return 'Date unknown';
        const options = { year: 'numeric', month: 'long', day: 'numeric', hour: '2-digit', minute: '2-digit' };
        return new Date(dateString).toLocaleDateString(language === 'pl' ? 'pl-PL' : (language === 'ua' ? 'uk-UA' : 'en-US'), options);
    };

    const getPaymentMethodName = (payType) => {
        switch (payType) {
            case 0: return t.order_pay_card;
            case 1: return t.order_pay_card;
            case 2: return t.order_pay_blik;
            case 3: return t.order_pay_transfer;
            default: return t.order_pay_online;
        }
    };

    const getOrderStatus = (status) => {
        const s = String(status);
        switch (s) {
            case '1':
                return { text: t.status_shipped, class: 'status-sent' };
            case '2':
                return { text: t.status_delivered, class: 'status-completed' };
            case '3':
                return { text: t.status_cancelled, class: 'status-cancelled' };
            case '0':
            default:
                return { text: t.status_pending, class: 'status-pending' };
        }
    };

    const groupOrderProducts = (productsList) => {
        if (!productsList) return [];
        const grouped = {};
        productsList.forEach(p => {
            const id = p.id || p.productId;
            if (grouped[id]) {
                grouped[id].quantity += 1;
            } else {
                grouped[id] = { ...p, quantity: 1 };
            }
        });
        return Object.values(grouped);
    };

    return (
        <div className="orders-section">
            <h1>{t.orders_title}</h1>

            {orders && orders.length > 0 ? (
                <div className="orders-list">
                    {orders.map(order => {
                        const statusData = getOrderStatus(order.status);

                        return (
                            <div key={order.id} className="order-item-card">

                                <div className="order-header">
                                    <span className="order-id">#{order.id}</span>
                                    <span className="order-date">{formatDate(order.createdAt)}</span>
                                </div>

                                <div className="order-divider"></div>

                                <div className="order-body">
                                    <div className="order-col">
                                        <span className="label">{t.status_label}</span>
                                        <span className={`status-badge ${statusData.class}`}>
                                            {statusData.text}
                                        </span>
                                    </div>
                                    <div className="order-col">
                                        <span className="label">{t.s2_payment}</span>
                                        <span className="value">{getPaymentMethodName(order.payType)}</span>
                                    </div>
                                    <div className="order-col">
                                        <span className="label">{t.total_label}</span>
                                        <span className="total-price">
                                            {order.summCart ? `${order.summCart} zł` : "0.00 zł"}
                                        </span>
                                    </div>
                                </div>

                                {expandedOrderId === order.id && (
                                    <div className="order-items-list fade-in">
                                        <h4 className="items-list-title">{t.products_label}</h4>

                                        {order.products && order.products.length > 0 ? (
                                            groupOrderProducts(order.products).map((item, idx) => (
                                                <div key={idx} className="order-product-row">
                                                    <div className="prod-img-mini">
                                                        <img
                                                            src={item.imgPath ? `http://localhost:5023${JSON.parse(item.imgPath)?.PhotosProduct?.[0]}` : ""}
                                                            alt="product"
                                                            onError={(e) => {
                                                                e.target.onerror = null;
                                                                e.target.src = "https://via.placeholder.com/50";
                                                            }}
                                                        />
                                                    </div>
                                                    <span className="prod-name">{item.productName || item.title}</span>
                                                    <span className="prod-qty">x{item.quantity}</span>
                                                    <span className="prod-price">
                                                        {(item.price * item.quantity).toFixed(2)} zł
                                                    </span>
                                                </div>
                                            ))
                                        ) : (
                                            <p className="no-details">{t.no_product_details}</p>
                                        )}
                                    </div>
                                )}

                                <div className="order-footer">
                                    <button className="btn-details" onClick={() => toggleDetails(order.id)}>
                                        {expandedOrderId === order.id ? t.hide_details : t.view_details}
                                    </button>
                                </div>
                            </div>
                        );
                    })}
                </div>
            ) : (
                <div className="empty-state">
                    <h3>{t.no_orders_title}</h3>
                    <p>{t.no_orders_under_title}</p>
                </div>
            )}
        </div>
    );
};

export default OrdersContent;