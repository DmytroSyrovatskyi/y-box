import React, { useState, useEffect } from 'react';
import { useSearchParams, useNavigate } from 'react-router-dom';
import './stylesCss/products.css'; 

// --- Filter Configurations ---
import { PCSortBehavior } from '../config/PCsort';
import { ProcessorSortBehavior } from '../config/Processor';
import { VDSortBehavior } from '../config/VideoCardSort';
import { RAMSortBehavior } from '../config/RAMSort';
import { CaseSortBehavior } from '../config/CaseSort'; 
import { DiskSortBehavior } from '../config/DiskSort'; 
import { MotherboardSortBehavior } from '../config/MotherboardSort';
import { PowerSupplySortBehavior } from '../config/PowerSupplySort';
import { CoolingSortBehavior } from '../config/CoolingSort';

// --- Localization ---
import { useLanguage } from '../locales/LanguageContext'; 
import { translations } from '../locales/Language'; 

function Products() {
  const navigate = useNavigate();
  const [dropdowns, setDropdowns] = useState({ sort: true }); 
  const [selected, setSelected] = useState({});
  const [products, setProducts] = useState([]);

  // --- URL Params ---
  const [searchParams] = useSearchParams();
  const categoryPage = searchParams.get('category') ?? 'ALL';

  // --- Translation Hook ---
  const { language } = useLanguage(); 
  const translateLabel = (key) => translations[language]?.[key] ?? key; 

  // --- LOGIC FOR SELECTING FILTERS ---
  let filters = {};
  switch (categoryPage) {
    case "PersonalComputer": filters = PCSortBehavior; break;
    case "Processor": filters = ProcessorSortBehavior; break;
    case "VideoCard": filters = VDSortBehavior; break;
    case "RAM": filters = RAMSortBehavior; break;
    case "Case": filters = CaseSortBehavior; break; 
    case "Disk": filters = DiskSortBehavior; break; 
    case "Motherboard": filters = MotherboardSortBehavior; break;
    case "PowerSupply": filters = PowerSupplySortBehavior; break;
    case "cooling": filters = CoolingSortBehavior; break;
    default: filters = {};
  }

  // --- Fetching Products ---
  useEffect(() => {
    fetch(`http://localhost:5023/api/Product?category=${encodeURIComponent(categoryPage)}`)
        .then(async (res) => {
          if (!res.ok) throw new Error(await res.text());
          return res.json();
        })
        .then((result) => {
          // Check for success and valid data array
          if (result.success && Array.isArray(result.data)) {
            const parsedData = result.data.map(product => ({
              ...product,
              // Safely parse image path JSON
              ImgPath: product.imgPath ? JSON.parse(product.imgPath) : {}
            }));
            setProducts(parsedData);
          } else {
            console.error('Backend returned error:', result.errors);
            setProducts([]); // Clear list on error
          }
        })
        .catch((err) => console.error('Error fetching products:', err));
  }, [categoryPage]);

  // --- Handling Sort (Sending filters to API) ---
  const handleSort = async (newFilters) => {
    try {
      // Endpoint: /api/Sort?category=...
      console.log(newFilters);
      const response = await fetch(
          `http://localhost:5023/api/sort?category=${encodeURIComponent(categoryPage)}`,
          {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(newFilters) // Send only filter dictionary
          }
      );

      if (!response.ok) {
        console.error(`Server error: ${response.status}`);
        return;
      }

      const result = await response.json();

      if (result.success && Array.isArray(result.data)) {
        const parsedData = result.data.map(product => ({
          ...product,
          ImgPath: product.imgPath ? JSON.parse(product.imgPath) : {}
        }));
        setProducts(parsedData);
      }
    } catch (err) {
      console.error("Sorting error:", err);
    }
  };

  // --- UI Handlers ---
  const toggleDropdown = (category) => {
    setDropdowns((prev) => ({ ...prev, [category]: !prev[category] }));
  };

  const toggleCheckbox = (category, option) => {
    setSelected((prev) => {
      const current = prev[category] || [];
      const updated = current.includes(option)
        ? current.filter((item) => item !== option)
        : [...current, option];
      return { ...prev, [category]: updated };
    });
  };

  return (
    <div className="products-page-container">
      
      {/* LEFT SIDEBAR: FILTERS */}
      <aside className="filters-sidebar">
        <div className="filters-header">
           <h3>{translateLabel('filters')}</h3>
          <button className="sort-btn" onClick={() => handleSort(selected)}>
            {translateLabel('apply')}
          </button>
        </div>

        {Object.entries(filters).map(([category, options]) => (
          <div key={category} className="filter-group">
            <div 
                className="filter-group-title" 
                onClick={() => toggleDropdown(category)}
            >
              {/* Translate filter category name */}
              <span>{formatLabel(category, translateLabel)}</span> 
              <span>{dropdowns[category] ? '−' : '+'}</span>
            </div>
            
            {dropdowns[category] && (
              <div className="filter-options">
                {options.map((option) => (
                  <label key={option} className="filter-label">
                    <input
                      type="checkbox"
                      checked={selected[category]?.includes(option) || false}
                      onChange={() => toggleCheckbox(category, option)}
                    />
                    {option}
                  </label>
                ))}
              </div>
            )}
          </div>
        ))}
      </aside>

      {/* RIGHT SIDE: PRODUCTS GRID */}
      <main className="products-grid">
        {products.map((product, index) => (
          <div
            key={index}
            className="product-card"
            onClick={() => navigate(pathToProduct(product.productId, categoryPage))}
          >
            <div className="product-img-wrapper">
              <img
                src={pathToImg(product)}
                alt={product.productName}
                onError={(e) => e.target.src = 'https://via.placeholder.com/300?text=No+Image'}
              />
            </div>
            <div className="product-info-block">
              <h4 className="product-name">{product.productName}</h4>
              <div className="product-footer">
                <span className="product-price">{product.price} zł</span>
                <span className="view-btn">{translateLabel('view')} →</span>
              </div>
            </div>
          </div>
        ))}
      </main>

    </div>
  );
}

// --- Helper Functions ---

function pathToProduct(ID, categoryPage) {
  return `/pages/ProductPage?category=${categoryPage}&IdPage=${ID}`;
}

function pathToImg(product) {
  const images = product.ImgPath?.PhotosProduct;
  // Return first image or empty string if none
  if (!Array.isArray(images) || images.length === 0) return '';
  return `http://localhost:5023${images[0]}`;
}

// Helper to translate filter keys (e.g. 'memory_type' -> 'Typ pamięci')
function formatLabel(value, translateFunc) {
  const translated = translateFunc(value);
  if (translated !== value) return translated;

  // Fallback: Capitalize first letter, replace underscores
  return value.charAt(0).toUpperCase() + value.slice(1).replace('_', ' ');
}

export default Products;