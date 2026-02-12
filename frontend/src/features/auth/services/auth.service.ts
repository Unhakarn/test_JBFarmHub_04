import axiosInstance from '@/lib/axios';
import Cookies from 'js-cookie';

// 1. Interface ขาเข้า (Login)
export interface LoginCredentials {
  username: string;
  password?: string;
}

// 2. Interface ข้อมูล User
export interface User {
  id: number;
  username: string;
  firstName: string;
  lastName: string;
  roles: string[];
}

// 3. (เพิ่มใหม่) Interface สำหรับ Response จาก API Login
// เพื่อบอกว่า response.data จะมีหน้าตาแบบนี้
interface AuthResponse {
  token: string;
  user: User;
}

export const authService = {
  login: async (data: LoginCredentials) => {
    // 4. ใส่ <AuthResponse> เพื่อบอก Type ของผลลัพธ์
    const response = await axiosInstance.post<AuthResponse>(
      '/api/Auth/login',
      data,
    );

    // ตอนนี้ TypeScript จะรู้จัก response.data.token แล้ว
    if (response.data?.token) {
      Cookies.set('accessToken', response.data.token);
      localStorage.setItem('user_info', JSON.stringify(response.data.user));
    }
    return response.data;
  },

  logout: () => {
    Cookies.remove('accessToken');
    localStorage.removeItem('user_info');
  },

  getUser: (): User | null => {
    if (typeof window === 'undefined') return null;
    const user = localStorage.getItem('user_info');
    return user ? JSON.parse(user) : null;
  },

  isAuthenticated: () => {
    const token = Cookies.get('accessToken');
    return !!token;
  },
};
