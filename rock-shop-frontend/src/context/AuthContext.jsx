import React, { createContext, useState, useContext, useEffect } from 'react';
import authService from '../api/authService';

const AuthContext = createContext();

export const useAuth = () => useContext(AuthContext);

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    setUser(authService.getCurrentUser());
    setLoading(false);
  }, []);

  const login = async (email, password, rememberMe) => {
    const result = await authService.login({ email, password }, rememberMe);
    if (!result.requiresTwoFactor) {
      setUser(authService.getCurrentUser());
    }
    return result;
  };

  const loginWith2FA = async (userId, code, rememberMe) => {
    await authService.loginWith2FA(userId, code, rememberMe);
    setUser(authService.getCurrentUser());
  };

  const register = async (userData) => {
    await authService.register(userData);
    setUser(authService.getCurrentUser());
  };

  const logout = async () => {
    await authService.logout();
    setUser(null);
  };

  return (
    <AuthContext.Provider value={{ user, loading, login, loginWith2FA, register, logout, isAuthenticated: !!user }}>
      {children}
    </AuthContext.Provider>
  );
};