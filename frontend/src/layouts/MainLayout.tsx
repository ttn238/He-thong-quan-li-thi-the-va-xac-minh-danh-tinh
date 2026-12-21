import { useEffect, useMemo, useState, type ReactNode } from 'react';
import { Link, NavLink, Outlet, useLocation } from 'react-router-dom';
import LogoutButton from '../components/common/LogoutButton';
import authHelper from '../features/auth/authHelper';
import { useAuth } from '../hooks/useAuth';

export type NavIconKey = 'home' | 'storage' | 'ai' | 'users' | 'shield' | 'audit';

export interface AppNavItem {
    to: string;
    label: string;
    icon: NavIconKey;
    matchPrefixes?: string[];
    visible?: boolean;
    badge?: string;
}

export interface MainLayoutProps {
    children?: ReactNode;
    pageTitle?: string;
    roleBadge?: string;
    navItems?: AppNavItem[];
}

function NavIcon({ name }: { name: NavIconKey }) {
    const cls = 'w-[18px] h-[18px] shrink-0';
    switch (name) {
        case 'home':
            return (
                <svg className={cls} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={1.8} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                    <path d="M3 10.5 12 3l9 7.5" />
                    <path d="M5 9.5V20a1 1 0 0 0 1 1h4v-6h4v6h4a1 1 0 0 0 1-1V9.5" />
                </svg>
            );
        case 'storage':
            return (
                <svg className={cls} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={1.8} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                    <rect x="3" y="4" width="18" height="16" rx="2" />
                    <path d="M3 10h18M9 4v16M15 4v16" />
                </svg>
            );
        case 'ai':
            return (
                <svg className={cls} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={1.8} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                    <circle cx="11" cy="11" r="7" />
                    <path d="m21 21-4.35-4.35" />
                    <path d="M11 8v6M8 11h6" />
                </svg>
            );
        case 'users':
            return (
                <svg className={cls} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={1.8} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                    <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" />
                    <circle cx="9" cy="7" r="4" />
                    <path d="M22 21v-2a4 4 0 0 0-3-3.87" />
                    <path d="M16 3.13a4 4 0 0 1 0 7.75" />
                </svg>
            );
        case 'shield':
            return (
                <svg className={cls} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={1.8} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                    <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z" />
                    <path d="m9 12 2 2 4-4" />
                </svg>
            );
        case 'audit':
            return (
                <svg className={cls} viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={1.8} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                    <path d="M9 5H7a2 2 0 0 0-2 2v12a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2V7a2 2 0 0 0-2-2h-2" />
                    <rect x="9" y="3" width="6" height="4" rx="1" />
                    <path d="M9 12h6M9 16h4" />
                </svg>
            );
    }
}

const ROUTE_TITLES: Array<{ prefix: string; title: string }> = [
    { prefix: '/dashboard', title: 'Tổng quan hệ thống' },
    { prefix: '/storage', title: 'Quản lý vị trí lưu trữ' },
    { prefix: '/identification/ai-result', title: 'Kết quả phân tích AI' },
    { prefix: '/bodies', title: 'Hồ sơ thi thể' },
    { prefix: '/missing-persons', title: 'Hồ sơ người mất tích' },
    { prefix: '/citizens', title: 'Kho hồ sơ công dân (CCCD)' },
    { prefix: '/identification/matching', title: 'Đối sánh hồ sơ' },
    { prefix: '/incidents/report', title: 'Gửi tin báo' },
    { prefix: '/incidents/track', title: 'Theo dõi tin báo' },
    { prefix: '/incidents', title: 'Danh sách tin báo' },
    { prefix: '/verifications', title: 'Lịch sử xác minh & phê duyệt' },
    { prefix: '/handover', title: 'Bàn giao thi thể' },
    { prefix: '/reports', title: 'Báo cáo & thống kê' },
    { prefix: '/users', title: 'Quản trị người dùng' },
    { prefix: '/admin/users', title: 'Quản trị người dùng' },
    { prefix: '/roles', title: 'Vai trò & phân quyền RBAC' },
    { prefix: '/admin/roles', title: 'Vai trò & phân quyền RBAC' },
    { prefix: '/audit-logs', title: 'Nhật ký hoạt động hệ thống' },
    { prefix: '/admin/audit-logs', title: 'Nhật ký hoạt động hệ thống' },
];

function resolveRouteTitle(pathname: string, explicitTitle?: string): string {
    if (explicitTitle) return explicitTitle;
    const match = ROUTE_TITLES.find(
        (item) => pathname === item.prefix || pathname.startsWith(`${item.prefix}/`),
    );
    return match?.title ?? 'Hệ thống Quản lý Thi thể & Xác minh Danh tính';
}

export function resolveCurrentRoleBadge(): string {
    if (authHelper.isAdmin()) return 'QUẢN TRỊ VIÊN';
    if (authHelper.isApprover()) return 'LÃNH ĐẠO DUYỆT';
    if (authHelper.isMorgue()) return 'CÁN BỘ NHÀ XÁC';
    if (authHelper.isOfficer()) return 'CÁN BỘ CÔNG AN';
    return 'CÔNG DÂN';
}

export function buildDefaultNavItems(): AppNavItem[] {
    const isAdmin = authHelper.isAdmin();
    const isOfficer = authHelper.isOfficer();
    const isApprover = authHelper.isApprover();
    const isMorgue = authHelper.isMorgue();
    const isCitizen = authHelper.isCitizen();

    const canViewStorage = isAdmin || isOfficer || isApprover || isMorgue;
    const canViewAi = !isCitizen && !isMorgue && (isAdmin || isOfficer || isApprover);

    return [
        {
            to: '/dashboard',
            label: 'Trang chủ',
            icon: 'home',
            visible: true,
        },
        {
            to: '/incidents/report',
            label: 'Gửi tin báo',
            icon: 'audit',
            matchPrefixes: ['/incidents/report'],
            visible: isCitizen || isOfficer || isAdmin,
        },
        {
            to: '/incidents',
            label: 'Danh sách tin báo',
            icon: 'audit',
            visible: isAdmin || isOfficer || isApprover,
        },
        {
            to: '/incidents/track',
            label: 'Theo dõi tin báo',
            icon: 'ai',
            matchPrefixes: ['/incidents/track'],
            visible: isCitizen || isOfficer || isAdmin || isApprover,
        },
        {
            to: '/missing-persons',
            label: 'Người mất tích',
            icon: 'users',
            matchPrefixes: ['/missing-persons'],
            visible: !isMorgue,
        },
        {
            to: '/citizens',
            label: 'Kho công dân',
            icon: 'users',
            matchPrefixes: ['/citizens'],
            visible: !isCitizen && !isMorgue,
        },
        {
            to: '/bodies',
            label: 'Hồ sơ thi thể',
            icon: 'storage',
            matchPrefixes: ['/bodies'],
            visible: canViewStorage,
        },
        {
            to: '/storage',
            label: 'Vị trí lưu trữ',
            icon: 'storage',
            matchPrefixes: ['/storage'],
            visible: canViewStorage,
        },
        {
            to: '/identification/ai-result',
            label: 'Phân tích AI',
            icon: 'ai',
            matchPrefixes: ['/identification/ai-result'],
            visible: canViewAi,
        },
        {
            to: '/identification/matching',
            label: 'Đối sánh hồ sơ',
            icon: 'shield',
            matchPrefixes: ['/identification/matching'],
            visible: isOfficer || isApprover,
        },
        {
            to: '/verifications/history',
            label: 'Lịch sử xác minh',
            icon: 'shield',
            matchPrefixes: ['/verifications'],
            visible: canViewAi,
        },
        {
            to: '/handover',
            label: 'Bàn giao thi thể',
            icon: 'shield',
            matchPrefixes: ['/handover'],
            visible: canViewStorage,
        },
        {
            to: '/objects',
            label: 'Quản lý đồ vật',
            icon: 'storage',
            matchPrefixes: ['/objects'],
            visible: canViewStorage,
        },
        {
            to: '/notifications',
            label: 'Thông báo',
            icon: 'audit',
            matchPrefixes: ['/notifications'],
            visible: true,
        },
        {
            to: '/reports',
            label: 'Báo cáo & thống kê',
            icon: 'audit',
            matchPrefixes: ['/reports'],
            visible: canViewStorage,
        },
        {
            to: '/case-history',
            label: 'Lịch sử Case',
            icon: 'audit',
            matchPrefixes: ['/case-history'],
            visible: isOfficer || isApprover || isAdmin || isMorgue,
        },
        {
            to: '/users',
            label: 'Quản trị người dùng',
            icon: 'users',
            matchPrefixes: ['/users', '/admin/users'],
            visible: isAdmin,
        },
        {
            to: '/roles',
            label: 'Vai trò & RBAC',
            icon: 'shield',
            matchPrefixes: ['/roles', '/admin/roles'],
            visible: isAdmin,
        },
        {
            to: '/audit-logs',
            label: 'Nhật ký hệ thống',
            icon: 'audit',
            matchPrefixes: ['/audit-logs', '/admin/audit-logs'],
            visible: isAdmin,
        },
    ];
}

export function LayoutStatusNotice({
    code,
    title,
    description,
}: {
    code: '403' | '404';
    title: string;
    description: string;
}) {
    const isForbidden = code === '403';
    return (
        <div className="p-6 sm:p-10 max-w-xl mx-auto">
            <div className="bg-white border border-line rounded-xl p-8 text-center shadow-xs">
                <div
                    className={`mx-auto w-14 h-14 rounded-full flex items-center justify-center mb-4 ${
                        isForbidden ? 'bg-red/10 text-red' : 'bg-navy/10 text-navy'
                    }`}
                    aria-hidden="true"
                >
                    {isForbidden ? (
                        <svg className="w-7 h-7" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={1.8} strokeLinecap="round" strokeLinejoin="round">
                            <rect x="3" y="11" width="18" height="11" rx="2" />
                            <path d="M7 11V7a5 5 0 0 1 10 0v4" />
                        </svg>
                    ) : (
                        <svg className="w-7 h-7" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={1.8} strokeLinecap="round" strokeLinejoin="round">
                            <circle cx="11" cy="11" r="8" />
                            <path d="m21 21-4.35-4.35" />
                            <path d="m8.5 8.5 5 5M13.5 8.5l-5 5" />
                        </svg>
                    )}
                </div>
                <h2 className="text-lg font-bold text-navy mb-2">
                    {code} — {title}
                </h2>
                <p className="text-sm text-slate-600 mb-6 leading-relaxed">{description}</p>
                <Link
                    to="/dashboard"
                    className="inline-flex items-center justify-center px-5 py-2.5 rounded-lg bg-navy hover:bg-brand text-white text-xs font-bold uppercase tracking-wide transition no-underline"
                >
                    Quay về Trang chủ
                </Link>
            </div>
        </div>
    );
}

export default function MainLayout({
    children,
    pageTitle,
    roleBadge,
    navItems,
}: MainLayoutProps) {
    const { user, donVi } = useAuth();
    const location = useLocation();
    const [mobileMenuOpen, setMobileMenuOpen] = useState(false);
    const [sidebarCollapsed, setSidebarCollapsed] = useState(false);

    useEffect(() => {
        if (!mobileMenuOpen) return;
        const prevOverflow = document.body.style.overflow;
        document.body.style.overflow = 'hidden';
        const onKeyDown = (e: KeyboardEvent) => {
            if (e.key === 'Escape') setMobileMenuOpen(false);
        };
        window.addEventListener('keydown', onKeyDown);
        return () => {
            document.body.style.overflow = prevOverflow;
            window.removeEventListener('keydown', onKeyDown);
        };
    }, [mobileMenuOpen]);

    const visibleNavItems = useMemo(
        () => (navItems ?? buildDefaultNavItems()).filter((item) => item.visible !== false),
        [navItems, user],
    );

    const resolvedTitle = resolveRouteTitle(location.pathname, pageTitle);
    const resolvedBadge = roleBadge ?? resolveCurrentRoleBadge();

    const formattedDate = useMemo(
        () =>
            new Intl.DateTimeFormat('vi-VN', {
                weekday: 'long',
                day: '2-digit',
                month: '2-digit',
                year: 'numeric',
            }).format(new Date()),
        [],
    );

    const isItemActive = (item: AppNavItem) => {
        if (location.pathname === item.to) return true;
        return (
            item.matchPrefixes?.some(
                (prefix) =>
                    location.pathname === prefix || location.pathname.startsWith(`${prefix}/`),
            ) ?? false
        );
    };

    const renderSidebar = (compact: boolean) => (
        <div className="flex h-full flex-col bg-navy text-white select-none">
            <Link
                to="/dashboard"
                onClick={() => setMobileMenuOpen(false)}
                className={`flex h-[68px] shrink-0 items-center bg-navy-dark border-b border-white/10 no-underline ${
                    compact ? 'justify-center px-2' : 'gap-3 px-4'
                }`}
                title="Trang chủ"
            >
                <div className="flex h-9 w-9 shrink-0 items-center justify-center rounded-lg border border-gold/60 bg-navy text-gold font-bold text-sm">
                    QL
                </div>
                {!compact && (
                    <div className="min-w-0">
                        <div className="text-xs font-bold leading-tight text-white truncate">
                            Hệ thống Quản lý
                        </div>
                        <div className="text-[11px] font-semibold text-gold leading-tight truncate">
                            Thi thể &amp; Xác minh
                        </div>
                    </div>
                )}
            </Link>

            {!compact && (
                <div className="px-4 pt-3.5 pb-1 text-[10px] font-bold uppercase tracking-wider text-slate-400">
                    Danh mục nghiệp vụ
                </div>
            )}

            <nav className="flex-1 overflow-y-auto px-2 py-2 space-y-1" aria-label="Điều hướng chính">
                {visibleNavItems.map((item) => {
                    const active = isItemActive(item);
                    return (
                        <NavLink
                            key={item.to}
                            to={item.to}
                            title={item.label}
                            aria-current={active ? 'page' : undefined}
                            onClick={() => setMobileMenuOpen(false)}
                            className={`flex items-center rounded-r-lg py-2.5 text-[13px] transition-colors border-l-[3px] no-underline ${
                                compact ? 'justify-center px-2' : 'justify-between gap-2.5 px-3'
                            } ${
                                active
                                    ? 'border-gold bg-sidebar-active text-white font-semibold'
                                    : 'border-transparent text-slate-200 hover:bg-sidebar-hover hover:text-white font-medium'
                            }`}
                        >
                            <span className={`flex items-center min-w-0 ${compact ? 'justify-center' : 'gap-2.5'}`}>
                                <NavIcon name={item.icon} />
                                {!compact && <span className="truncate">{item.label}</span>}
                            </span>
                            {!compact && item.badge && (
                                <span className="shrink-0 rounded-full bg-white/15 px-2 py-0.5 text-[10px] font-semibold">
                                    {item.badge}
                                </span>
                            )}
                        </NavLink>
                    );
                })}
            </nav>

            <div className="flex h-9 shrink-0 items-center justify-center bg-navy-dark border-t border-white/10 px-2 text-[11px] text-slate-400">
                {compact ? 'v1.0' : 'Lưu hành nội bộ • v1.0.0'}
            </div>
        </div>
    );

    return (
        <div className="min-h-screen flex flex-col bg-bg text-slate-800">
            {/* Dải định danh hệ thống cơ quan nhà nước */}
            <div className="h-[26px] shrink-0 bg-navy-dark text-slate-200 px-4 flex items-center justify-between text-[11px] border-b border-white/10">
                <span className="font-semibold tracking-wide truncate text-gold/95">
                    CỔNG NGHIỆP VỤ QUẢN LÝ THI THỂ &amp; XÁC MINH DANH TÍNH
                </span>
                <span className="hidden sm:inline text-slate-400">
                    Hệ thống cơ quan chuyên trách • Lưu hành nội bộ
                </span>
            </div>

            <div className="flex-1 flex min-h-0">
                {/* Desktop Fixed Sidebar */}
                <aside className={`hidden lg:block shrink-0 sticky top-0 h-[calc(100vh-26px)] transition-all duration-200 ${sidebarCollapsed ? 'w-[68px]' : 'w-60'}`}>
                    {renderSidebar(sidebarCollapsed)}
                </aside>

                {/* Mobile Drawer Sidebar */}
                {mobileMenuOpen && (
                    <div className="fixed inset-0 z-50 flex lg:hidden" role="dialog" aria-modal="true" aria-label="Menu điều hướng">
                        <div
                            className="fixed inset-0 bg-slate-900/50"
                            onClick={() => setMobileMenuOpen(false)}
                            aria-hidden="true"
                        />
                        <aside className="relative z-10 w-64 max-w-[80vw] h-full shadow-xl">
                            {renderSidebar(false)}
                        </aside>
                    </div>
                )}

                {/* Main Content Column */}
                <div className="flex-1 min-w-0 flex flex-col">
                    <header className="sticky top-0 z-30 h-[62px] shrink-0 bg-white border-b border-line px-4 sm:px-6 flex items-center justify-between gap-3">
                        <div className="flex items-center gap-3 min-w-0">
                            <button
                                type="button"
                                onClick={() => setMobileMenuOpen(true)}
                                className="lg:hidden inline-flex items-center justify-center w-9 h-9 rounded-lg border border-line bg-soft text-navy hover:bg-slate-100 cursor-pointer"
                                aria-label="Mở menu điều hướng"
                                aria-expanded={mobileMenuOpen}
                            >
                                <svg className="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={2} strokeLinecap="round" aria-hidden="true">
                                    <path d="M4 6h16M4 12h16M4 18h16" />
                                </svg>
                            </button>
                            <button
                                type="button"
                                onClick={() => setSidebarCollapsed((v) => !v)}
                                className="hidden lg:inline-flex items-center justify-center w-8 h-8 rounded-lg border border-line bg-soft text-navy hover:bg-slate-100 cursor-pointer shrink-0"
                                title={sidebarCollapsed ? 'Mở rộng thanh điều hướng' : 'Thu gọn thanh điều hướng'}
                                aria-label={sidebarCollapsed ? 'Mở rộng thanh điều hướng' : 'Thu gọn thanh điều hướng'}
                                aria-expanded={!sidebarCollapsed}
                            >
                                <svg className="w-4 h-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={2} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                                    {sidebarCollapsed ? <path d="m9 18 6-6-6-6" /> : <path d="m15 18-6-6 6-6" />}
                                </svg>
                            </button>
                            <div className="min-w-0">
                                <h1 className="text-sm sm:text-base font-bold text-navy truncate m-0 uppercase tracking-tight">
                                    {resolvedTitle}
                                </h1>
                                <div className="hidden sm:flex items-center gap-2 text-[11px] text-muted">
                                    <span>{formattedDate}</span>
                                    {donVi && (
                                        <>
                                            <span>•</span>
                                            <span className="truncate">
                                                Đơn vị: <strong className="text-slate-700 font-semibold">{donVi}</strong>
                                            </span>
                                        </>
                                    )}
                                </div>
                            </div>
                        </div>

                        <div className="flex items-center gap-2.5 shrink-0">
                            {resolvedBadge && (
                                <span className="hidden md:inline-flex items-center px-2.5 py-1 rounded-md text-[11px] font-bold bg-navy/5 text-navy border border-navy/15">
                                    {resolvedBadge}
                                </span>
                            )}
                            {user && (
                                <div className="hidden sm:flex flex-col items-end leading-tight mr-1">
                                    <span className="text-xs font-bold text-navy">{user.hoTen}</span>
                                    <span className="text-[11px] text-muted">{user.tenVaiTro}</span>
                                </div>
                            )}
                            <LogoutButton className="px-3 py-1.5 rounded-lg bg-red text-white text-xs font-bold hover:opacity-90 transition cursor-pointer disabled:opacity-60 border-0" />
                        </div>
                    </header>

                    <main className="flex-1 min-w-0">{children ?? <Outlet />}</main>
                </div>
            </div>
        </div>
    );
}
