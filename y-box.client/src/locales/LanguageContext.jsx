import React, { createContext, useContext, useState } from 'react';

// Creating context
const LanguageContext = createContext();

// for easy use
export const useLanguage = () => useContext(LanguageContext);

// Provider
export const LanguageProvider = ({ children }) => {
  const [language, setLanguage] = useState('pl'); // Initial language

  return (
    <LanguageContext.Provider value={{ language, setLanguage }}>
      {children}
    </LanguageContext.Provider>
  );
};
