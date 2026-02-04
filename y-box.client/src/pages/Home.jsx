import './stylesCss/home.css';
import { useNavigate } from 'react-router-dom';
import { useState } from 'react';
import { useLanguage } from '../locales/LanguageContext'; 
import { translations } from '../locales/Language'; 

function Home() {
    const navigate = useNavigate();
    const [imageError, setImageError] = useState({});
    const { language } = useLanguage();
    const translateLabel = (key) => translations[language]?.[key] ?? key; 

    // Helper to hide broken images if they fail to load
    const handleImageError = (imageName) => {
        setImageError(prev => ({
            ...prev,
            [imageName]: true
        }));
    };

    return (
        <div className="home-wrapper">
            {/* --- Hero Section --- */}
            <div className="hero-section">
                <h1 className="hero-title">{translateLabel('home_hero_title')}</h1>
                <p className="hero-subtitle">{translateLabel('home_hero_subtitle')}</p>
            </div>

            {/* --- Categories Grid (Logical Assembly Order) --- */}
            <div className="categories-grid">
                
                {/* 1. Desktop PCs (The finished product) */}
                <div 
                    className="category-card" 
                    onClick={() => navigate('/pages/Products?category=PersonalComputer&page=1')}
                >
                    <div className="card-image-wrapper">
                        <img 
                            src={'http://localhost:5023/images/Home/PC.png'}
                            alt="PC"
                            className="card-img"
                            onError={() => handleImageError('pc')}
                            style={{ display: imageError.pc ? 'none' : 'block' }}
                        />
                    </div>
                    <div className="card-content">
                        <h3>{translateLabel('cat_pc')}</h3>
                        <span className="btn-arrow">→</span>
                    </div>
                </div>

                {/* 2. Processors (The heart) */}
                <div 
                    className="category-card"
                    onClick={() => navigate('/pages/Products?category=Processor&page=1')}
                >
                    <div className="card-image-wrapper">
                        <img 
                            src={'http://localhost:5023/images/Home/Proc.png'}
                            alt="Processor"
                            className="card-img"
                            onError={() => handleImageError('processor')}
                            style={{ display: imageError.processor ? 'none' : 'block' }}
                        />
                    </div>
                    <div className="card-content">
                        <h3>{translateLabel('cat_cpu')}</h3>
                        <span className="btn-arrow">→</span>
                    </div>
                </div>

                {/* 3. Motherboards (The foundation) */}
                <div 
                    className="category-card"
                    onClick={() => navigate('/pages/Products?category=Motherboard&page=1')}
                >
                    <div className="card-image-wrapper">
                        <img 
                            src={'http://localhost:5023/images/Home/motherboard.png'}
                            alt="Motherboard"
                            className="card-img"
                            onError={() => handleImageError('motherboard')}
                            style={{ display: imageError.motherboard ? 'none' : 'block' }}
                        />
                    </div>
                    <div className="card-content">
                        <h3>{translateLabel('cat_motherboard')}</h3>
                        <span className="btn-arrow">→</span>
                    </div>
                </div>

                {/* 4. RAM (Memory) */}
                <div 
                    className="category-card"
                    onClick={() => navigate('/pages/Products?category=RAM&page=1')}
                >
                    <div className="card-image-wrapper">
                        <img 
                            src={'http://localhost:5023/images/Home/RAM.png'}
                            alt="RAM"
                            className="card-img"
                            onError={() => handleImageError('ram')}
                            style={{ display: imageError.ram ? 'none' : 'block' }}
                        />
                    </div>
                    <div className="card-content">
                        <h3>{translateLabel('ram')}</h3>
                        <span className="btn-arrow">→</span>
                    </div>
                </div>

                {/* 5. CPU Cooling */}
                <div 
                    className="category-card"
                    onClick={() => navigate('/pages/Products?category=cooling&page=1')}
                >
                    <div className="card-image-wrapper">
                        <img 
                            src={'http://localhost:5023/images/Home/CPUCooler.png'}
                            alt="Cooling"
                            className="card-img"
                            onError={() => handleImageError('cooling')}
                            style={{ display: imageError.cooling ? 'none' : 'block' }}
                        />
                    </div>
                    <div className="card-content">
                        <h3>{translateLabel('cat_cooling')}</h3>
                        <span className="btn-arrow">→</span>
                    </div>
                </div>

                {/* 6. Video Cards (Graphics) */}
                <div 
                    className="category-card"
                    onClick={() => navigate('/pages/Products?category=VideoCard&page=1')}
                >
                    <div className="card-image-wrapper">
                        <img 
                            src={'http://localhost:5023/images/Home/videoCard.png'}
                            alt="Video Card"
                            className="card-img"
                            onError={() => handleImageError('videocard')}
                            style={{ display: imageError.videocard ? 'none' : 'block' }}
                        />
                    </div>
                    <div className="card-content">
                        <h3>{translateLabel('cat_gpu')}</h3>
                        <span className="btn-arrow">→</span>
                    </div>
                </div>

                {/* 7. Storage / Disks */}
                <div 
                    className="category-card"
                    onClick={() => navigate('/pages/Products?category=Disk&page=1')}
                >
                    <div className="card-image-wrapper">
                        <img 
                            src={'http://localhost:5023/images/Home/Disk.png'}
                            alt="Disk"
                            className="card-img"
                            onError={() => handleImageError('disk')}
                            style={{ display: imageError.disk ? 'none' : 'block' }}
                        />
                    </div>
                    <div className="card-content">
                        <h3>{translateLabel('cat_disk') || "Dyski"}</h3>
                        <span className="btn-arrow">→</span>
                    </div>
                </div>

                {/* 8. Power Supply */}
                <div 
                    className="category-card"
                    onClick={() => navigate('/pages/Products?category=PowerSupply&page=1')}
                >
                    <div className="card-image-wrapper">
                        <img 
                            src={'http://localhost:5023/images/Home/powersupply.png'}
                            alt="Power Supply"
                            className="card-img"
                            onError={() => handleImageError('powersupply')}
                            style={{ display: imageError.powersupply ? 'none' : 'block' }}
                        />
                    </div>
                    <div className="card-content">
                        <h3>{translateLabel('cat_powersupply')}</h3>
                        <span className="btn-arrow">→</span>
                    </div>
                </div>

                {/* 9. Case (Chassis) - Put last as it contains everything */}
                <div 
                    className="category-card"
                    onClick={() => navigate('/pages/Products?category=Case&page=1')}
                >
                    <div className="card-image-wrapper">
                        <img 
                            src={'http://localhost:5023/images/Home/Case.png'} 
                            alt="PC Case"
                            className="card-img"
                            onError={() => handleImageError('case')}
                            style={{ display: imageError.case ? 'none' : 'block' }}
                        />
                    </div>
                    <div className="card-content">
                        <h3>{translateLabel('korpus')}</h3>
                        <span className="btn-arrow">→</span>
                    </div>
                </div>

            </div>
        </div>
    );
}

export default Home;