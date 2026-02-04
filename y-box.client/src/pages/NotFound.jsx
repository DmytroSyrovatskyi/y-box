import { Link } from 'react-router-dom';
import './stylesCss/NotFound.css';

function NotFound() {
    return (
        <div className="not-found-container">
            <h1>404</h1>
            <h2>Oops! Strona nie została znaleziona</h2>
            <p>Przepraszamy, ale strona, której szukasz, nie istnieje.</p>
            <Link to="/" className="home-button">Wróć do strony głównej</Link>
        </div>
    );
}

export default NotFound; 