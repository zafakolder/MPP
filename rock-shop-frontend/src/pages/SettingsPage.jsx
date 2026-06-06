import React, { useState } from 'react';
import { useAuth } from '../context/AuthContext';
import apiClient from '../api/apiClient';

const SettingsPage = () => {
  const [qrCodeUrl, setQrCodeUrl] = useState('');
  const [secretKey, setSecretKey] = useState('');
  const [code, setCode] = useState('');
  const [message, setMessage] = useState('');
  const [loading, setLoading] = useState(false);

  const handleEnable2FA = async () => {
    setLoading(true);
    try {
      const data = await apiClient.post('/auth/enable-2fa');
      setQrCodeUrl(data.data.qrCodeUrl);
      setSecretKey(data.data.key);
    } catch (err) {
      setMessage('Ошибка при включении 2FA');
    } finally {
      setLoading(false);
    }
  };

  const handleConfirm2FA = async () => {
    setLoading(true);
    try {
      await apiClient.post('/auth/confirm-2fa', { code });
      setMessage('2FA успешно включена!');
      setQrCodeUrl('');
    } catch (err) {
      setMessage('Неверный код');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div style={{ maxWidth: '600px', margin: '2rem auto', padding: '1rem' }}>
      <h2>Настройки безопасности</h2>
      {!qrCodeUrl ? (
        <button onClick={handleEnable2FA} disabled={loading}>
          {loading ? 'Загрузка...' : 'Включить двухфакторную аутентификацию'}
        </button>
      ) : (
        <div>
          <p>Отсканируйте QR-код в приложении Google Authenticator:</p>
          <img src={`https://api.qrserver.com/v1/create-qr-code/?size=200x200&data=${encodeURIComponent(qrCodeUrl)}`} alt="QR" />
          <p>Или введите код вручную: <strong>{secretKey}</strong></p>
          <input value={code} onChange={e => setCode(e.target.value)} placeholder="6-значный код" />
          <button onClick={handleConfirm2FA} disabled={loading}>Подтвердить</button>
        </div>
      )}
      {message && <p>{message}</p>}
    </div>
  );
};

export default SettingsPage;