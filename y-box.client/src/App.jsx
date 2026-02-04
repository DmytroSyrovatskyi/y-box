/* eslint-disable no-unused-vars */
import React from 'react';
import { BrowserRouter as Router, Route, Routes } from 'react-router-dom';
import './App.css';

// --- Components & Layouts ---
import Layout from "./components/Layout";
import AdminLayout from './pages/admin/AdminLayout';
import ProtectedRoute from './components/ProtectedRoute';

// --- Page Imports (Public) ---
import Home from './pages/Home';
import Login from './pages/login';
import Registr from './pages/registr';
import ForgotPassword from './pages/ForgotPassword';
import Products from './pages/Products';
import Cart from './pages/kosh';
import ProductPage from './pages/ProductPage';
import CheckoutForm from './pages/CheckoutForm';
import AccountPage from './pages/AccountPage';
import TermsPage from './pages/TermsPage';
import NotFound from './pages/NotFound';

// --- Admin Page Imports ---
import AdminProducts from './pages/admin/AdminProducts';
import AdminOrders from './pages/admin/AdminOrders';

function App() {
    return (
        <Router>
            <Routes>

                {/* ADMIN PANEL ROUTES з перевіркою */}
                <Route element={<ProtectedRoute />}>
                    <Route path="/admin" element={<AdminLayout />}>
                        <Route index element={<AdminProducts />} />
                        <Route path="products" element={<AdminProducts />} />
                        <Route path="orders" element={<AdminOrders />} />
                    </Route>
                </Route>

                {/* PUBLIC WEBSITE ROUTES */}
                <Route element={<Layout />}>
                    <Route path="/" element={<Home />} />
                    <Route path="/pages/login" element={<Login />} />
                    <Route path="/pages/registr" element={<Registr />} />
                    <Route path="/pages/forgot-password" element={<ForgotPassword />} />
                    <Route path="/pages/Products" element={<Products />} />
                    <Route path="/pages/ProductPage" element={<ProductPage />} />
                    <Route path="/pages/kosh" element={<Cart />} />
                    <Route path="/pages/checkout" element={<CheckoutForm />} />
                    <Route path="/account" element={<AccountPage />} />
                    <Route path="/pages/terms" element={<TermsPage />} />
                    <Route path="*" element={<NotFound />} />
                </Route>

            </Routes>
        </Router>
    );
}

export default App;