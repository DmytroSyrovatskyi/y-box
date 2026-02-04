import { useEffect, useState } from 'react';
import './stylesCss/kosh.css';
import { useNavigate } from 'react-router-dom';
import { useLanguage } from '../locales/LanguageContext';
import { translations } from '../locales/Language';

function Cart() {
  const [products, setProducts] = useState([]); 
  const [totalCurrent, setTotalCurrent] = useState(0);
  const [loading, setLoading] = useState(true);
  const [cartCount, setCartCount] = useState(0);

  const navigate = useNavigate();
  const { language } = useLanguage();
  const translateLabel = (key) => translations[language]?.[key] ?? key;

  // --- HELPER: Group Items & Calculate Correct Quantity ---
  const groupCartItems = (flatItems) => {
    const groupedMap = {};
    
    flatItems.forEach(item => {
      const key = String(item.productId);
      
      // FIX: Check if server already sent a quantity (e.g. "Quantity": 3)
      // If not, assume it's a single flat item (1)
      const incomingQty = item.quantity || item.Quantity || 1; 
      
      if (groupedMap[key]) {
        groupedMap[key].quantity += incomingQty;
      } else {
        groupedMap[key] = { 
            ...item, 
            quantity: incomingQty,
            price: parseFloat(item.price) || 0 
        };
      }
    });

    return Object.values(groupedMap);
  };

  // --- 1. Fetch Cart Data ---
  const fetchCart = () => {
    const userStr = localStorage.getItem('user');
    if (!userStr) {
      setLoading(false);
      return;
    }

    const user = JSON.parse(userStr);
    
    fetch('http://localhost:5023/api/cart/get-cart', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        username: user.userName,
        token: user.token
      })
    })
      .then(res => res.json())
      .then(productsData => {
        // Debugging: See what server returns in browser console (F12)
        console.log("Server Cart Response:", productsData);

        if (!productsData || !Array.isArray(productsData)) {
          setProducts([]);
          setCartCount(0);
          setTotalCurrent(0);
          setLoading(false);
          window.dispatchEvent(new CustomEvent("cart-updated", { detail: 0 }));
          return;
        }

        const parsedFlatList = productsData.map(p => {
          let photos = [];
          try {
            const imgObj = p.imgPath ? JSON.parse(p.imgPath) : {};
            photos = imgObj.PhotosProduct || [];
          } catch { photos = []; }
          
          return {
            ...p,
            productId: p.productId,
            title: p.productName,
            imageUrl: photos.length > 0 ? `http://localhost:5023${photos[0]}` : null,
            price: parseFloat(p.price) || 0,
            // Keep original quantity if present
            quantity: p.quantity || p.Quantity || 1 
          };
        });

        // Group items correctly
        const groupedProducts = groupCartItems(parsedFlatList);
        
        // Calculate total items (sum of all quantities)
        const totalItemsCount = groupedProducts.reduce((sum, item) => sum + item.quantity, 0);

        setProducts(groupedProducts);
        setCartCount(totalItemsCount);
        calculateTotal(groupedProducts);
        
        window.dispatchEvent(new CustomEvent("cart-updated", { detail: totalItemsCount }));
        
        setLoading(false);
      })
      .catch(err => {
        console.error('Error fetching cart:', err);
        setLoading(false);
      });
  };

  useEffect(() => {
    fetchCart();
  }, []);

  // --- 2. Calculate Total ---
  const calculateTotal = (groupedItems) => {
    let tCurrent = 0;
    groupedItems.forEach(item => {
      tCurrent += item.price * item.quantity;
    });
    setTotalCurrent(tCurrent);
  };

  // --- 3. Delete Product ---
  const deleteProduct = async (productId) => {
    const user = JSON.parse(localStorage.getItem('user'));
    try {
      const response = await fetch('http://localhost:5023/api/Cart/remove', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ token: user.token, IdProduct: productId })
      });

      if (response.ok) {
        fetchCart();
      }
    } catch (err) {
      console.error(err);
    }
  };

  // --- 4. Clear Cart ---
  const clearCart = () => {
    if (!window.confirm("Are you sure?")) return;
    const user = JSON.parse(localStorage.getItem('user'));
    
    fetch('http://localhost:5023/api/cart/clear', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ username: user.userName, token: user.token })
    }).then(res => {
        if (res.ok) {
            setProducts([]);
            setTotalCurrent(0);
            setCartCount(0);
            window.dispatchEvent(new CustomEvent("cart-updated", { detail: 0 }));
        }
    });
  };

  if (loading) return <div className="loading-state">{translateLabel('cart_loading')}</div>;

  return (
    <div className="cart-page-wrapper">
      
      <div className="cart-items-section">
        <div className="cart-header">
          <h2 className="cart-title">
            {translateLabel('your_cart')} 
            {cartCount > 0 && <span className="cart-count"> ({cartCount})</span>}
          </h2>
          {products.length > 0 && (
            <button className="clear-cart-btn" onClick={clearCart}>
              {translateLabel('clear_all')}
            </button>
          )}
        </div>

        {products.length === 0 ? (
          <div className="empty-cart">
            <h3>{translateLabel('cart_empty')}</h3>
            <p>{translateLabel('cart_empty_p')}</p>
          </div>
        ) : (
          products.map((product) => (
            <div className="cart-item-card" key={product.productId}>
              
              {/* Left: Image & Info */}
              <div className="cart-item-left">
                  <div className="cart-item-img-wrapper">
                    <img 
                        src={product.imageUrl || 'https://via.placeholder.com/100'} 
                        alt={product.title} 
                        className="cart-item-img"
                        onError={(e) => e.target.src = 'https://via.placeholder.com/100?text=No+Img'}
                    />
                  </div>
                  
                  <div className="cart-item-info">
                    <div className="cart-item-title">
                        {product.title}
                        {/* Display x3 only if greater than 1 */}
                        {product.quantity > 1 && (
                            <span style={{
                                color: '#3b82f6', 
                                marginLeft: '8px', 
                                backgroundColor: '#eff6ff',
                                padding: '2px 8px',
                                borderRadius: '12px',
                                fontSize: '0.9em',
                                fontWeight: 'bold'
                            }}>
                                x{product.quantity}
                            </span>
                        )}
                    </div>
                    <div className="unit-price-label">
                        {product.price} zł / {translateLabel('pc') || 'szt.'}
                    </div>
                  </div>
              </div>

              {/* Right: Total Price & Delete */}
              <div className="cart-item-right">
                  
                  <div className="current-price">
                    {(product.price * product.quantity).toFixed(2)} zł
                  </div>

                  <button className="delete-icon-btn" onClick={() => deleteProduct(product.productId)}>
                    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                        <polyline points="3 6 5 6 21 6"></polyline>
                        <path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path>
                    </svg>
                  </button>
              </div>

            </div>
          ))
        )}
      </div>

      {/* Summary Sidebar */}
      {products.length > 0 && (
        <aside className="cart-summary-sidebar">
          <div className="summary-title">{translateLabel('cart_summary')}</div>
          
          <div className="summary-row">
            <span>{translateLabel('cart_subtotal')}</span>
            <span>{totalCurrent.toFixed(2)} zł</span>
          </div>
          <div className="summary-row">
            <span>{translateLabel('cart_shipping')}</span>
            <span style={{ color: '#16a34a' }}>{translateLabel('free')}</span>
          </div>

          <div className="summary-total">
            <span>{translateLabel('cart_total')}</span>
            <span>{totalCurrent.toFixed(2)} zł</span>
          </div>

          <button className="checkout-btn" onClick={() => navigate('/pages/checkout')}>
            {translateLabel('continue_to_shopping')}
          </button>
        </aside>
      )}
    </div>
  );
}

export default Cart;