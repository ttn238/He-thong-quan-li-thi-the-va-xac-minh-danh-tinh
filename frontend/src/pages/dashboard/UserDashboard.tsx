import { useAuth } from '../../hooks/useAuth';
import LogoutButton from '../../components/common/LogoutButton';
import { Link } from 'react-router-dom';
import authHelper from '../../features/auth/authHelper';
import DashboardChartsPanel from './DashboardChartsPanel';
import MortuaryKpiPanel from '../../components/storage/MortuaryKpiPanel';
import CitizenDashboard from './CitizenDashboard';

export default function UserDashboard() {
    const { user, donVi } = useAuth();
    if (!user) return null;

    if (authHelper.isCitizen()) {
        return <CitizenDashboard />;
    }

    const canViewStorage = authHelper.canViewStorage();
    const isAdmin = authHelper.isAdmin();

    return (
        <div className="p-6 sm:p-8 max-w-7xl mx-auto space-y-6">
            <div className="bg-white rounded-xl shadow-xs border border-slate-200 p-6">
                <h2 className="text-xl font-bold text-slate-900 mb-3">Đăng nhập thành công</h2>
                <div className="text-sm text-slate-600 space-y-1.5">
                    <div><span className="font-semibold text-slate-700">Họ và tên:</span> {user.hoTen}</div>
                    <div><span className="font-semibold text-slate-700">Vai trò:</span> <span className="inline-block px-2.5 py-0.5 rounded-full text-xs font-semibold bg-blue-50 text-blue-700 border border-blue-100">{user.tenVaiTro}</span></div>
                    {donVi && <div><span className="font-semibold text-slate-700">Đơn vị:</span> {donVi}</div>}
                </div>
                <div className="mt-4">
                    <LogoutButton style={{ padding: '8px 20px' }} />
                </div>
            </div>

            {canViewStorage && (
                <section className="bg-white rounded-xl shadow-xs border border-slate-200 p-5 sm:p-6">
                    <div className="flex flex-wrap items-center justify-between gap-2 pb-3 mb-4 border-b border-slate-100">
                        <h3 className="text-sm font-bold uppercase tracking-wider text-slate-800">
                            Tổng quan Nhà tang lễ &amp; Kho lưu trữ
                        </h3>
                        <Link to="/storage" className="inline-flex items-center gap-1 text-xs font-semibold text-blue-600 hover:text-blue-700 hover:underline">
                            <span>Mở quản lý kho</span>
                            <svg className="w-3.5 h-3.5" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={2} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                                <path d="M5 12h14" />
                                <path d="m12 5 7 7-7 7" />
                            </svg>
                        </Link>
                    </div>
                    <MortuaryKpiPanel compact />
                </section>
            )}

            <div>
            <h3 className="text-sm font-bold uppercase tracking-wider text-slate-600 mb-3">Phân hệ nghiệp vụ</h3>
            <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-4">
                <Link
                    to="/missing-persons"
                    className="p-5 bg-white rounded-xl border border-slate-200 hover:border-blue-500 hover:shadow-sm transition group block"
                >
                    <div className="w-10 h-10 rounded-lg bg-slate-100 text-[#0f2b4d] group-hover:bg-blue-50 group-hover:text-blue-600 flex items-center justify-center mb-3 transition-colors">
                        <svg className="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={1.8} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                            <path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2" />
                            <circle cx="9" cy="7" r="4" />
                            <path d="M22 21v-2a4 4 0 0 0-3-3.87" />
                            <path d="M16 3.13a4 4 0 0 1 0 7.75" />
                        </svg>
                    </div>
                    <div className="font-bold text-slate-900 group-hover:text-blue-600 transition">Hồ sơ Người mất tích</div>
                    <div className="text-xs text-slate-500 mt-1 leading-relaxed">Tìm kiếm, lọc đa tiêu chí và quản lý trạng thái hồ sơ</div>
                </Link>

                {canViewStorage && (
                    <Link
                        to="/storage"
                        className="p-5 bg-white rounded-xl border border-slate-200 hover:border-blue-500 hover:shadow-sm transition group block"
                    >
                        <div className="w-10 h-10 rounded-lg bg-slate-100 text-[#0f2b4d] group-hover:bg-blue-50 group-hover:text-blue-600 flex items-center justify-center mb-3 transition-colors">
                            <svg className="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={1.8} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                                <rect x="3" y="4" width="18" height="16" rx="2" />
                                <path d="M3 10h18M9 4v16M15 4v16" />
                            </svg>
                        </div>
                        <div className="font-bold text-slate-900 group-hover:text-blue-600 transition">Quản lý Vị trí Lưu trữ</div>
                        <div className="text-xs text-slate-500 mt-1 leading-relaxed">Danh mục phân cấp Khu - Tủ - Ngăn lưu trữ thi thể</div>
                    </Link>
                )}

                {isAdmin && (
                    <>
                        <Link
                            to="/users"
                            className="p-5 bg-white rounded-xl border border-slate-200 hover:border-blue-500 hover:shadow-sm transition group block"
                        >
                            <div className="w-10 h-10 rounded-lg bg-slate-100 text-[#0f2b4d] group-hover:bg-blue-50 group-hover:text-blue-600 flex items-center justify-center mb-3 transition-colors">
                                <svg className="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={1.8} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                                    <path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2" />
                                    <circle cx="9" cy="7" r="4" />
                                    <path d="M23 21v-2a4 4 0 0 0-3-3.87" />
                                    <path d="M16 3.13a4 4 0 0 1 0 7.75" />
                                </svg>
                            </div>
                            <div className="font-bold text-slate-900 group-hover:text-blue-600 transition">Quản trị Người dùng</div>
                            <div className="text-xs text-slate-500 mt-1 leading-relaxed">Quản lý tài khoản, trạng thái và cấp quyền</div>
                        </Link>

                        <Link
                            to="/roles"
                            className="p-5 bg-white rounded-xl border border-slate-200 hover:border-blue-500 hover:shadow-sm transition group block"
                        >
                            <div className="w-10 h-10 rounded-lg bg-slate-100 text-[#0f2b4d] group-hover:bg-blue-50 group-hover:text-blue-600 flex items-center justify-center mb-3 transition-colors">
                                <svg className="w-5 h-5" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={1.8} strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
                                    <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z" />
                                    <path d="m9 12 2 2 4-4" />
                                </svg>
                            </div>
                            <div className="font-bold text-slate-900 group-hover:text-blue-600 transition">Quản lý Vai trò &amp; RBAC</div>
                            <div className="text-xs text-slate-500 mt-1 leading-relaxed">5 vai trò hệ thống và ma trận đặc quyền bảo mật</div>
                        </Link>
                    </>
                )}
            </div>
            </div>

            {/* Biểu đồ Dashboard thống kê lãnh đạo (Task 10.14) */}
            {!authHelper.isCitizen() && <DashboardChartsPanel />}
        </div>
    );
}
