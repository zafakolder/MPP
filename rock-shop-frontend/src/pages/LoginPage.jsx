import React, { useState } from 'react';
import { useFormik } from 'formik';
import * as Yup from 'yup';
import { useNavigate, Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const validationSchema = Yup.object({
  email: Yup.string().email('Неверный email').required('Email обязателен'),
  password: Yup.string().min(3, 'Минимум 3 символа').required('Пароль обязателен'),
});

const LoginPage = () => {
  const navigate = useNavigate();
  const { login, loginWith2FA } = useAuth();
  const [loading, setLoading] = useState(false);
  const [requires2FA, setRequires2FA] = useState(false);
  const [tempUserId, setTempUserId] = useState('');
  const [networkError, setNetworkError] = useState('');

  const formik = useFormik({
    initialValues: { email: '', password: '', rememberMe: false },
    validationSchema,
    onSubmit: async (values, { setStatus }) => {
      setLoading(true);
      setNetworkError('');
      try {
        const result = await login(values.email, values.password, values.rememberMe);
        if (result.requiresTwoFactor) {
          setRequires2FA(true);
          setTempUserId(result.userId);
          setLoading(false);
        } else {
          navigate('/');
        }
      } catch (err) {
        if (err.response?.status === 401) setStatus('Неверный email или пароль');
        else if (err.message === 'Network Error') setNetworkError('Ошибка сети. Проверьте подключение.');
        else setStatus('Ошибка сервера. Попробуйте позже.');
        setLoading(false);
      }
    }
  });

  const handle2FASubmit = async (e) => {
    e.preventDefault();
    const code = e.target.code.value;
    setLoading(true);
    try {
      await loginWith2FA(tempUserId, code, formik.values.rememberMe);
      navigate('/');
    } catch (err) {
      alert('Неверный код 2FA');
    } finally {
      setLoading(false);
    }
  };

  if (requires2FA) {
    return (
      <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '100vh' }}>
        <div style={{ maxWidth: '400px', padding: '2rem', backgroundColor: 'white', borderRadius: '8px' }}>
          <h2>Код двухфакторной аутентификации</h2>
          <form onSubmit={handle2FASubmit}>
            <input name="code" placeholder="6-значный код" required style={{ width: '100%', padding: '0.5rem', margin: '1rem 0' }} />
            <button type="submit" disabled={loading} style={{ width: '100%', padding: '0.75rem' }}>
              {loading ? 'Проверка...' : 'Подтвердить'}
            </button>
          </form>
        </div>
      </div>
    );
  }

  return (
    <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '100vh', backgroundColor: '#f5f5f5' }}>
      <div style={{ maxWidth: '400px', padding: '2rem', backgroundColor: 'white', borderRadius: '8px', boxShadow: '0 2px 10px rgba(0,0,0,0.1)' }}>
        <h2 style={{ textAlign: 'center' }}>Вход в RockShop</h2>
        <form onSubmit={formik.handleSubmit}>
          <div>
            <label>Email</label>
            <input name="email" type="email" onChange={formik.handleChange} onBlur={formik.handleBlur} value={formik.values.email} style={{ width: '100%', padding: '0.5rem', marginTop: '0.25rem' }} />
            {formik.touched.email && formik.errors.email && <div style={{ color: 'red' }}>{formik.errors.email}</div>}
          </div>
          <div style={{ marginTop: '1rem' }}>
            <label>Пароль</label>
            <input name="password" type="password" onChange={formik.handleChange} onBlur={formik.handleBlur} value={formik.values.password} style={{ width: '100%', padding: '0.5rem' }} />
            {formik.touched.password && formik.errors.password && <div style={{ color: 'red' }}>{formik.errors.password}</div>}
          </div>
          <div style={{ margin: '1rem 0' }}>
            <input type="checkbox" name="rememberMe" onChange={formik.handleChange} checked={formik.values.rememberMe} />
            <label style={{ marginLeft: '0.5rem' }}>Запомнить меня</label>
          </div>
          {formik.status && <div style={{ color: 'red' }}>{formik.status}</div>}
          {networkError && <div style={{ color: 'orange' }}>{networkError}</div>}
          <button type="submit" disabled={loading} style={{ width: '100%', padding: '0.75rem', backgroundColor: '#007bff', color: 'white', border: 'none', borderRadius: '4px', cursor: 'pointer' }}>
            {loading ? 'Вход...' : 'Войти'}
          </button>
        </form>
        <div style={{ textAlign: 'center', marginTop: '1rem' }}>
          Нет аккаунта? <Link to="/register">Зарегистрироваться</Link>
        </div>
      </div>
    </div>
  );
};

export default LoginPage;