import apiClient from './apiClient';

const authService = {
  async register(userData) {
    const response = await apiClient.post('/auth/register', {
      email: userData.email,
      fullName: userData.fullName,
      password: userData.password,
    });
    if (response.data.accessToken) {
      localStorage.setItem('accessToken', response.data.accessToken);
    }
    return response.data;
  },

  async login(credentials, rememberMe) {
    const response = await apiClient.post('/auth/login', {
      email: credentials.email,
      password: credentials.password,
      rememberMe: rememberMe
    });
    if (response.data.requiresTwoFactor) {
      return { requiresTwoFactor: true, userId: response.data.userId };
    }
    if (response.data.accessToken) {
      localStorage.setItem('accessToken', response.data.accessToken);
    }
    return response.data;
  },

  async loginWith2FA(userId, code, rememberMe) {
    const response = await apiClient.post('/auth/login-2fa', { userId, code, rememberMe });
    if (response.data.accessToken) {
      localStorage.setItem('accessToken', response.data.accessToken);
    }
    return response.data;
  },

  async enable2FA() {
    const response = await apiClient.post('/auth/enable-2fa');
    return response.data; // { qrCodeUrl, key }
  },

  async confirm2FA(code) {
    const response = await apiClient.post('/auth/confirm-2fa', { code });
    return response.data;
  },

  async logout() {
    try {
      await apiClient.post('/auth/logout');
    } finally {
      localStorage.removeItem('accessToken');
    }
  },

  getCurrentUser() {
    const token = localStorage.getItem('accessToken');
    if (!token) return null;
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return { id: payload.sub, email: payload.email, exp: payload.exp };
    } catch { return null; }
  },

  isAuthenticated() {
    const token = localStorage.getItem('accessToken');
    if (!token) return false;
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return payload.exp * 1000 > Date.now();
    } catch { return false; }
  }
};

export default authService;