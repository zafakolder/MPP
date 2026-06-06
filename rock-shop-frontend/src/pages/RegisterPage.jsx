import React from 'react';
import { useFormik } from 'formik';
import * as Yup from 'yup';
import { useNavigate, Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

const validationSchema = Yup.object({
  fullName: Yup.string().min(2, 'Минимум 2 символа').required('Имя обязательно'),
  email: Yup.string().email('Неверный email').required('Email обязателен'),
  password: Yup.string().min(6, 'Минимум 6 символов').required('Пароль обязателен'),
  confirmPassword: Yup.string()
    .oneOf([Yup.ref('password'), null], 'Пароли не совпадают')
    .required('Подтвердите пароль'),
});

const RegisterPage = () => {
  const navigate = useNavigate();
  const { register } = useAuth();

  const formik = useFormik({
    initialValues: { fullName: '', email: '', password: '', confirmPassword: '' },
    validationSchema,
    onSubmit: async (values, { setSubmitting, setStatus }) => {
      try {
        await register({ email: values.email, fullName: values.fullName, password: values.password });
        navigate('/');
      } catch (error) {
        setStatus(error.response?.data?.message || 'Ошибка регистрации');
      } finally {
        setSubmitting(false);
      }
    },
  });

  const centerStyle = {
    display: 'flex',
    justifyContent: 'center',
    alignItems: 'center',
    minHeight: '100vh',
    backgroundColor: '#f5f5f5',
    padding: '1rem',
  };

  const cardStyle = {
    width: '100%',
    maxWidth: '450px',
    padding: '2rem',
    backgroundColor: 'white',
    borderRadius: '8px',
    boxShadow: '0 2px 10px rgba(0,0,0,0.1)',
  };

  const inputStyle = {
    width: '100%',
    padding: '0.5rem',
    marginTop: '0.25rem',
    marginBottom: '1rem',
    border: '1px solid #ccc',
    borderRadius: '4px',
  };

  const errorStyle = {
    color: 'red',
    fontSize: '0.8rem',
    marginTop: '-0.8rem',
    marginBottom: '0.5rem',
  };

  return (
    <div style={centerStyle}>
      <div style={cardStyle}>
        <h2 style={{ textAlign: 'center', marginBottom: '1.5rem' }}>Регистрация в RockShop</h2>
        <form onSubmit={formik.handleSubmit}>
          <div>
            <label>Полное имя</label>
            <input name="fullName" type="text" onChange={formik.handleChange} onBlur={formik.handleBlur} value={formik.values.fullName} style={inputStyle} />
            {formik.touched.fullName && formik.errors.fullName && <div style={errorStyle}>{formik.errors.fullName}</div>}
          </div>
          <div>
            <label>Email</label>
            <input name="email" type="email" onChange={formik.handleChange} onBlur={formik.handleBlur} value={formik.values.email} style={inputStyle} />
            {formik.touched.email && formik.errors.email && <div style={errorStyle}>{formik.errors.email}</div>}
          </div>
          <div>
            <label>Пароль</label>
            <input name="password" type="password" onChange={formik.handleChange} onBlur={formik.handleBlur} value={formik.values.password} style={inputStyle} />
            {formik.touched.password && formik.errors.password && <div style={errorStyle}>{formik.errors.password}</div>}
          </div>
          <div>
            <label>Подтверждение пароля</label>
            <input name="confirmPassword" type="password" onChange={formik.handleChange} onBlur={formik.handleBlur} value={formik.values.confirmPassword} style={inputStyle} />
            {formik.touched.confirmPassword && formik.errors.confirmPassword && <div style={errorStyle}>{formik.errors.confirmPassword}</div>}
          </div>
          {formik.status && <div style={{ ...errorStyle, textAlign: 'center' }}>{formik.status}</div>}
          <button type="submit" disabled={formik.isSubmitting} style={{ width: '100%', padding: '0.75rem', backgroundColor: '#007bff', color: 'white', border: 'none', borderRadius: '4px', cursor: 'pointer' }}>
            {formik.isSubmitting ? 'Регистрация...' : 'Зарегистрироваться'}
          </button>
        </form>
        <div style={{ textAlign: 'center', marginTop: '1rem' }}>
          Уже есть аккаунт? <Link to="/login">Войти</Link>
        </div>
      </div>
    </div>
  );
};

export default RegisterPage;