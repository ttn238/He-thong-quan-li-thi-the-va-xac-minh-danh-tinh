import { useEffect, useState } from 'react';
import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom';
import ThemeSwitcher from '../components/common/ThemeSwitcher';
import { useAuth } from '../hooks/useAuth';
import { authService } from '../services/authService';

function maskCccd(cccd?: string, fallback?: string): string {
    const val = cccd || fallback || '';
    if (val.length >= 8) return `${val.slice(0, 4)}****${val.slice(-4)}`;
    return val || 'CHƯA CẬP NHẬT';
}

const NAV_ITEMS = [
    { to: '/dashboard', label: 'TRANG CHỦ', end: true },
    { to: '/incidents/report?mode=quick', label: 'CHỤP NHANH' },
    { to: '/incidents/track', label: 'TIN BÁO' },
    { to: '/missing-persons', label: 'MẤT TÍCH' },
    { to: '/change-password', label: 'TÀI KHOẢN' },
];

export default function CitizenNoirLayout() {
    const { user } = useAuth();
    const navigate = useNavigate();
    const [isOnline, setIsOnline] = useState(() => navigator.onLine);

    useEffect(() => {
        const onOnline = () => setIsOnline(true);
        const onOffline = () => setIsOnline(false);
        window.addEventListener('online', onOnline);
        window.addEventListener('offline', onOffline);
        return () => {
            window.removeEventListener('online', onOnline);
            window.removeEventListener('offline', onOffline);
        };
    }, []);

    async function handleLogout() {
        await authService.logout();
        navigate('/login', { replace: true });
    }

    return (
        <div className="noir-root noir-scanlines noir-grain min-h-screen pb-20">
            <div className="mx-auto max-w-5xl px-4 pt-4 sm:px-8 sm:pt-6">
                {/* Top Noir Dossier Bar */}
                <header className="flex flex-wrap items-center justify-between gap-3 border-b border-[var(--noir-border)] pb-4 mb-6">
                    <Link to="/dashboard" className="text-xs noir-mono block group">
                        <div className="text-[var(--noir-muted)] group-hover:text-[var(--noir-brass)] transition">
                            DM // CỔNG CÔNG DÂN PWA
                        </div>
                        <div className="mt-0.5 text-[var(--noir-text)] font-bold">
                            {user
                                ? `CCCD ${maskCccd(user.cccd, user.tenDangNhap)} · ${user.hoTen}`
                                : 'KHÁCH VÃNG LAI · BÁO TIN & TRA CỨU CÔNG KHAI'}
                        </div>
                    </Link>

                    <div className="flex flex-wrap items-center gap-2">
                        <ThemeSwitcher />

                        <span
                            className={`border px-2.5 py-1 text-[11px] noir-mono font-bold uppercase ${
                                isOnline
                                    ? 'border-[var(--noir-green)] text-[var(--noir-green)]'
                                    : 'border-[#B72C32] text-[#B72C32]'
                            }`}
                        >
                            {isOnline ? 'TRỰC TUYẾN' : 'NGOẠI TUYẾN'}
                        </span>
                        {user ? (
                            <button
                                type="button"
                                onClick={handleLogout}
                                className="border border-[var(--noir-border-hover)] bg-[var(--noir-raised)] px-3 py-1 text-[11px] noir-mono font-bold uppercase text-[var(--noir-text)] hover:border-[var(--noir-accent)] transition"
                            >
                                ĐĂNG XUẤT
                            </button>
                        ) : (
                            <Link
                                to="/login"
                                className="border border-[var(--noir-accent)] bg-[var(--noir-accent)] px-3 py-1 text-[11px] noir-mono font-bold uppercase text-white transition"
                            >
                                ĐĂNG NHẬP
                            </Link>
                        )}
                    </div>
                </header>

                <main className="noir-scope">
                    <Outlet />
                </main>
            </div>

            {/* Bottom PWA Tab Bar */}
            <nav className="fixed bottom-0 inset-x-0 z-30 border-t border-[var(--noir-border)] bg-[var(--noir-surface)] pb-[env(safe-area-inset-bottom)]">
                <div className="mx-auto grid max-w-5xl grid-cols-5 text-center text-[9px] sm:text-[11px] noir-mono uppercase tracking-normal sm:tracking-wider">
                    {NAV_ITEMS.map((item) => (
                        <NavLink
                            key={item.to}
                            to={item.to}
                            end={item.end}
                            className={({ isActive }) =>
                                `flex items-center justify-center px-1 py-3 leading-tight transition ${
                                    isActive
                                        ? 'border-t-2 border-[var(--noir-accent)] font-bold text-[var(--noir-accent)] bg-[var(--noir-raised)]'
                                        : 'text-[var(--noir-muted)] hover:text-[var(--noir-text)]'
                                }`
                            }
                        >
                            {item.label}
                        </NavLink>
                    ))}
                </div>
            </nav>
        </div>
    );
}
