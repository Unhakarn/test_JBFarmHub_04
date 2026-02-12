import axios from 'axios';

// สร้าง Instance ของ Axios เพื่อใช้ทั้งโปรเจกต์
const axiosInstance = axios.create({
  // URL ของ Backend (ถ้า Run ใน Docker ใช้ชื่อ Service ได้ แต่ถ้า Run Local ใช้ localhost)
  // แนะนำให้ใช้ Environment Variable หรือ Hardcode ไปก่อนเพื่อทดสอบ
  baseURL: process.env.NEXT_PUBLIC_API_URL || 'http://localhost:8001',
  headers: {
    'Content-Type': 'application/json',
  },
});

// Interceptor สำหรับใส่ Token ในทุก Request โดยอัตโนมัติ
axiosInstance.interceptors.request.use(
  (config) => {
    // ต้อง Import Cookies แบบนี้เพราะไฟล์นี้ไม่ใช่ Component
    // แต่ถ้าใช้ js-cookie ต้องระวังเรื่อง Server Side
    return config;
  },
  (error) => {
    return Promise.reject(error);
  },
);

export default axiosInstance;
