import { post } from './api';
import { session, type Session } from './session';
import type { User } from '../types/User';

export const authService = {
    async login(tenDangNhap: string, matKhau: string, donVi: string): Promise<User> {
        const res = await post<User & { token?: string }>('/auth/login', { tenDangNhap, matKhau, donVi });
        const { token, ...user } = res;
        session.set({ user: user as User, donVi, token });
        return user as User;
    },
    async registerCitizen(payload: {
        cccd: string;
        hoTen: string;
        soDienThoai?: string;
        email?: string;
        matKhau: string;
    }): Promise<User> {
        const res = await post<User & { token?: string }>('/auth/register-citizen', payload);
        const { token, ...user } = res;
        session.set({ user: user as User, donVi: 'Người dân / Thân nhân (tự tra cứu)', token });
        return user as User;
    },
    getSession(): Session | null {
        return session.get();
    },
    // Backend dùng JWT và không có endpoint đăng xuất.
    async logout(): Promise<void> {
        session.clear();
    },
};
