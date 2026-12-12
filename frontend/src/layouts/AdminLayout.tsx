import type { ReactNode } from 'react';
import { Outlet } from 'react-router-dom';
import authHelper from '../features/auth/authHelper';
import MainLayout, { LayoutStatusNotice, type AppNavItem } from './MainLayout';

export interface AdminLayoutProps {
    children?: ReactNode;
    pageTitle?: string;
}

/**
 * Layout dành riêng cho khu vực Quản trị hệ thống (ADMIN).
 * Dùng chung khung Sidebar/Header từ MainLayout; hiển thị thông báo 403 rõ ràng nếu không đủ thẩm quyền.
 */
export default function AdminLayout({ children, pageTitle }: AdminLayoutProps) {
    const isAdmin = authHelper.isAdmin();
    const user = authHelper.getCurrentUser();

    const adminNavItems: AppNavItem[] = [
        { to: '/dashboard', label: 'Trang chủ', icon: 'home' },
        {
            to: '/users',
            label: 'Quản trị người dùng',
            icon: 'users',
            matchPrefixes: ['/users', '/admin/users'],
        },
        {
            to: '/roles',
            label: 'Vai trò & RBAC',
            icon: 'shield',
            matchPrefixes: ['/roles', '/admin/roles'],
        },
        {
            to: '/audit-logs',
            label: 'Nhật ký hệ thống',
            icon: 'audit',
            matchPrefixes: ['/audit-logs', '/admin/audit-logs'],
        },
        {
            to: '/storage',
            label: 'Vị trí lưu trữ',
            icon: 'storage',
            matchPrefixes: ['/storage'],
        },
        {
            to: '/identification/ai-result',
            label: 'Phân tích AI',
            icon: 'ai',
            matchPrefixes: ['/identification'],
        },
    ];

    if (!isAdmin) {
        return (
            <MainLayout pageTitle="Không đủ thẩm quyền truy cập">
                <LayoutStatusNotice
                    code="403"
                    title="Không đủ thẩm quyền truy cập"
                    description={`Tài khoản hiện tại (${user?.tenVaiTro ?? 'Chưa xác định'}) không thuộc nhóm Quản trị hệ thống nên không thể truy cập phân hệ này.`}
                />
            </MainLayout>
        );
    }

    return (
        <MainLayout
            pageTitle={pageTitle}
            roleBadge="QUẢN TRỊ VIÊN"
            navItems={adminNavItems}
        >
            {children ?? <Outlet />}
        </MainLayout>
    );
}
