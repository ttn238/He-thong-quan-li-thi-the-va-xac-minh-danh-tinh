import { post } from './api';
import { session, type Session } from './session';
import type { User } from '../types/User';

export interface LoginResponse extends User {
    token?: string;
    requires2FA?: boolean;
    mustChangePassword?: boolean;
    forceChangePassword?: boolean;
    tempToken?: string;
    maskedPhone?: string;
}

export interface OtpRequestResult {
    maskedPhone?: string;
    expiresInSeconds?: number;
    message?: string;
}

export interface OtpVerifyResult {
    purpose?: 'login' | 'set_password';
    tempToken?: string;
    token?: string;
    user?: User;
}

export const authService = {
    async login(tenDangNhap: string, matKhau: string, donVi: string): Promise<LoginResponse> {
        const res = await post<LoginResponse>('/auth/login', { tenDangNhap, matKhau, donVi });
        if (!res.requires2FA && res.token) {
            const { token, ...user } = res;
            session.set({ user: user as User, donVi, token });
        } else if (!res.requires2FA && !res.tempToken) {
            const { token, ...user } = res;
            session.set({ user: user as User, donVi, token });
        }
        return res;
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

    async requestCitizenOtp(cccd: string): Promise<OtpRequestResult> {
        return await post<OtpRequestResult>('/auth/otp/request', { cccd });
    },

    async verifyCitizenOtp(cccd: string, otp: string): Promise<OtpVerifyResult> {
        const res = await post<OtpVerifyResult>('/auth/otp/verify', { cccd, otp });
        if (res.purpose !== 'set_password' && res.user && res.token) {
            session.set({
                user: res.user,
                donVi: 'Người dân / Thân nhân (tự tra cứu)',
                token: res.token,
            });
        }
        return res;
    },

    async setFirstPassword(tempToken: string, matKhauMoi: string): Promise<LoginResponse> {
        const res = await post<LoginResponse>('/auth/set-password', { tempToken, matKhauMoi });
        const { token, ...user } = res;
        session.set({
            user: user as User,
            donVi: 'Người dân / Thân nhân (tự tra cứu)',
            token,
        });
        return res;
    },

    async verifyTwoFactor(tempToken: string, code: string, donVi: string): Promise<LoginResponse> {
        const res = await post<LoginResponse>('/auth/verify-2fa', { tempToken, code });
        const { token, ...user } = res;
        session.set({ user: user as User, donVi, token });
        return res;
    },

    getSession(): Session | null {
        return session.get();
    },

    // Backend dùng JWT và không có endpoint đăng xuất.
    async logout(): Promise<void> {
        session.clear();
    },
};
