import React from "react";
// Import Outlet from react-router-dom to handle nested routes in App.jsx
import { Outlet } from "react-router-dom"; 
import Header from "./Header";
// If you have a Footer, import it here
// import Footer from "./Footer"; 

const Layout = ({ children }) => {
  return (
    <>
      <Header />
      
      {/* Main content container */}
      <main style={{ padding: "20px", minHeight: "80vh" }}>
        {/* CRITICAL CHANGE:
            Check if 'children' are passed directly (legacy usage).
            If not, render <Outlet /> which displays the active child route 
            (Home, Products, Login, etc.) configured in App.jsx.
        */}
        {children ? children : <Outlet />}
      </main>

      {/* <Footer /> */}
    </>
  );
};

export default Layout;