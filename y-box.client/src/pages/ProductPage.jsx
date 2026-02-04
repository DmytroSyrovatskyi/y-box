import React, { useState, useEffect, useCallback } from 'react';
import { useSearchParams } from 'react-router-dom';
import { templates } from '../config/ProductTemplate';
import { useLanguage } from '../locales/LanguageContext';
import { translations } from '../locales/Language';
import './stylesCss/ProductPage.css';

function ProductPage() {
  const [productOfPage, setProducts] = useState(null);
  const [images, setImages] = useState([]);
  const [currentIndex, setCurrentIndex] = useState(0);
  const [isAdded, setIsAdded] = useState(false);
  const [isAdding, setIsAdding] = useState(false);

  const [searchParams] = useSearchParams();
  const { language } = useLanguage();

  // State for storing selected filters (usually managed by checkboxes)
  const [selectedFilters, setSelectedFilters] = useState({});

  const translateLabel = (key) => {
    const k = key?.toLowerCase();
    return translations[language]?.[k] ?? key;
  };

  /**
   * Universal parser for JSON data structures
   */
  const formatValue = (rawValue) => {
    if (rawValue === null || rawValue === undefined || rawValue === '-') return '-';
    if (typeof rawValue !== 'string') return rawValue.toString();

    const trimmed = rawValue.trim();
    if (trimmed.startsWith('{') || trimmed.startsWith('[')) {
      try {
        const parsed = JSON.parse(trimmed);
        const extractValues = (data) => {
          if (Array.isArray(data)) return data.map(extractValues).flat();
          if (data !== null && typeof data === 'object') return Object.values(data).map(extractValues).flat();
          return data;
        };
        const result = extractValues(parsed).filter(val => val).join(', ');
        return result || '-';
      } catch (e) {
        return rawValue;
      }
    }
    return rawValue;
  };

  const IdProduct = searchParams.get('IdPage');
  const categoryPage = searchParams.get('category') ?? 'ALL';

  /**
   * Updates state with received product data
   */
  const updateProductData = (data) => {
    if (!data) return;
    const payload = data.product ? data : { product: data, object: data };
    payload.product.categoryName = categoryPage;
    setProducts(payload);

    const rawImgPath = payload.product.imgPath || payload.product.ImgPath;
    const parsed = rawImgPath ? JSON.parse(rawImgPath)?.PhotosProduct ?? [] : [];
    setImages(parsed.slice(0, 15));
  };

  /**
   * STANDARD FETCH (No filters)
   */
  const fetchStandard = useCallback(async () => {
    try {
      const response = await fetch(
          `http://localhost:5023/api/ProductPage?category=${encodeURIComponent(categoryPage)}&IdPage=${IdProduct}`,
          { method: 'GET', headers: { 'Content-Type': 'application/json' } }
      );
      if (!response.ok) return;
      const result = await response.json();
      if (result.success && result.data) {
        updateProductData(result.data);
      }
    } catch (err) {
      console.error('Fetch error:', err);
    }
  }, [categoryPage, IdProduct]);

  /**
   * SORTING BUTTON HANDLER
   * Checks for attributes and logs status to console
   */
  const handleSort = async () => {
    // Check if any category in the filters has at least one selected item
    const hasActiveAttributes = Object.values(selectedFilters).some(arr => arr && arr.length > 0);

    if (hasActiveAttributes) {
      // LOG: Sorting WITH attributes
      console.log("сортування з атрибутами");

      try {
        const response = await fetch('http://localhost:5023/api/Products/sort', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({
            category: categoryPage,
            filters: selectedFilters
          })
        });
        const result = await response.json();
        if (result.success) {
          // Process your sorted products list here
          // updateProductData(result.data[0]); 
        }
      } catch (err) {
        console.error('Sort API error:', err);
      }
    } else {
      // LOG: Sorting WITHOUT attributes
      console.log("сортування без атрибутів");

      // Re-trigger standard fetch
      await fetchStandard();
    }
  };

  useEffect(() => {
    if (IdProduct) fetchStandard();
  }, [fetchStandard, IdProduct]);

  // --- UI Components and Logic ---
  const handleAddToCart = async () => {
    const userData = localStorage.getItem('user');
    const user = userData ? JSON.parse(userData) : null;
    if (!user?.token) { alert(translateLabel('login_required_to_cart_alert')); return; }
    setIsAdding(true);
    try {
      const response = await fetch('http://localhost:5023/api/Cart/add', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ idPage: parseInt(IdProduct), token: user.token })
      });
      if ((await response.json()).success) {
        setIsAdded(true);
        window.dispatchEvent(new Event("cart-updated"));
        setTimeout(() => setIsAdded(false), 2000);
      }
    } catch (err) { console.error('Cart error:', err); } finally { setIsAdding(false); }
  };

  if (!productOfPage) return <div style={{ padding: '50px', textAlign: 'center' }}>{translateLabel('loading')}</div>;

  const { product, object } = productOfPage;
  const isOutOfStock = (product.quantity === 0 || product.Quantity === 0);

  let templateKey = categoryPage.toLowerCase();
  if (templateKey === 'disk') {
    const diskType = (object?.type || product?.type || "").toLowerCase();
    templateKey = diskType.includes('ssd') ? 'disk_ssd' : 'disk_hdd';
  }

  const template = templates[templateKey] ?? { topFields: [], tableFields: [] };
  const getValue = (key) => object?.[key] ?? product?.[key] ?? '-';
  const descriptionText = product.description || product.Description || "";

  return (
      <div className="product-page-wrapper">
        <div className="product-top-section">
          <div className="gallery-section">
            <div className="main-image-container">
              {images.length > 0 ? (
                  <img src={`http://localhost:5023${images[currentIndex]}`} className="main-image" alt="Product" />
              ) : <div className="no-image-placeholder">No Image</div>}
            </div>
            <div className="thumbnails-grid">
              {images.map((img, idx) => (
                  <img key={idx} src={`http://localhost:5023${img}`} alt="Thumb"
                       className={`thumb-img ${idx === currentIndex ? 'active' : ''}`}
                       onClick={() => setCurrentIndex(idx)} />
              ))}
            </div>
          </div>

          <div className="info-section">
            <h1 className="info-title">{product.productName || product.title}</h1>
            <div className="info-price">{product.price || product.Price} zł</div>

            <button className={`add-to-cart-btn ${isAdded ? 'btn-added' : ''} ${isOutOfStock ? 'btn-disabled' : ''}`}
                    onClick={handleAddToCart} disabled={isAdding || isAdded || isOutOfStock}>
              {isAdding ? '...' : isOutOfStock ? translateLabel('out_of_stock_label') : isAdded ? translateLabel('added_to_cart') : translateLabel('add_to_cart')}
            </button>

            <div className={`availability-badge ${isOutOfStock ? 'status-red' : 'status-green'}`}>
              {isOutOfStock ? translateLabel('product_unavailable') : translateLabel('product_available')}
            </div>

            <div className="short-specs">
              {template.topFields.map((key) => {
                const value = formatValue(getValue(key));
                return value !== "-" ? (
                    <p key={key}><strong>{translateLabel(key)}:</strong> {value}</p>
                ) : null;
              })}
            </div>
          </div>
        </div>

        {descriptionText && (
            <div className="description-section">
              <h2 className="description-title">{translateLabel('description')}</h2>
              <div className="description-content">{descriptionText}</div>
            </div>
        )}

        <div className="specs-section">
          <h2 className="specs-title">{translateLabel('specyfikacja_techniczna')}</h2>
          <table className="specs-table">
            <tbody>
            {template.tableFields.map(key => (
                <tr key={key}>
                  <td className="spec-label">{translateLabel(key)}</td>
                  <td className="spec-value">{formatValue(getValue(key))}</td>
                </tr>
            ))}
            </tbody>
          </table>
        </div>
      </div>
  );
}

export default ProductPage;