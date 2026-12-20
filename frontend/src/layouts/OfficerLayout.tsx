import type { ReactNode } from 'react';
import { Outlet } from 'react-router-dom';
import authHelper from '../features/auth/authHelper';
import EmergencyAlertOverlay from '../components/common/EmergencyAlertOverlay';
import MainLayout, { LayoutStatusNotice, resolveCurrentRoleBadge } from './MainLayout';

export interface OfficerLayoutProps {
    children?: ReactNode;
    pageTitle?: string;
}

/**
 * Layout dành cho Cán bộ nghiệp vụ (ADMIN, CONG_AN, CONG_AN_DUYET, NHA_XAC).
 * Hiển thị thông báo 403 rõ ràng nếu vai trò NGUOI_DAN truy cập trực tiếp.
 */
export default function OfficerLayout({ children, pageTitle }: OfficerLayoutProps) {
    const canAccessOfficerArea =
        authHelper.isAdmin() ||
        authHelper.isOfficer() ||
        authHelper.isApprover() ||
        authHelper.isMorgue();
    const user = authHelper.getCurrentUser();

    if (!canAccessOfficerArea) {
        return (
            <MainLayout pageTitle="Không đủ thẩm quyền truy cập">
                <LayoutStatusNotice
                    code="403"
                    title="Không đủ thẩm quyền truy cập"
                    description={`Tài khoản hiện tại (${user?.tenVaiTro ?? 'Công dân'}) chỉ sử dụng các chức năng tra cứu và khai báo công dân, không thể truy cập phân hệ nghiệp vụ nội bộ.`}
                />
            </MainLayout>
        );
    }

    return (
        <MainLayout pageTitle={pageTitle} roleBadge={resolveCurrentRoleBadge()}>
            <EmergencyAlertOverlay />
            {children ?? <Outlet />}
        </MainLayout>
    );
}
