import React, { useEffect, useState } from 'react';
import { Navigate, Outlet } from 'react-router-dom';
import { api } from '../api/apiAdmin.js';

const ProtectedRoute = () => {
    const [isAdmin, setIsAdmin] = useState(null);

    useEffect(() => {
        const checkAdmin = async () => {
            try {
                const data = await api.verifyAdmin();
                setIsAdmin(data.isAdmin);
            } catch (error) {
                console.error("Verification error:", error);

                localStorage.removeItem("user");
                setIsAdmin(false);
            }
        };

        checkAdmin();
    }, []);

    if (isAdmin === null) {
        return (
            <div style={{ textAlign: 'center', marginTop: '50px' }}>
                <h2>Access control...</h2>
            </div>
        );
    }

    // If admin — let them in (Outlet), if not — redirect to login
    return isAdmin ? <Outlet /> : <Navigate to="/pages/login" replace />;
};

export default ProtectedRoute;