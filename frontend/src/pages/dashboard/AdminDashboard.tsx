import { Link } from 'react-router-dom';
import OfficerDashboard from './OfficerDashboard';

export default function AdminDashboard() {
  const adminSlot = (
    <section>
      <h2 className="text-sm font-bold uppercase tracking-wider text-slate-700 mb-3">
        Quản trị hệ thống (Admin)
      </h2>
      <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
        <Link
          to="/users"
          className="p-5 bg-white rounded-xl border border-slate-200 hover:border-blue-500 hover:shadow-sm transition block"
        >
          <div className="font-bold text-slate-900">Quản trị Người dùng</div>
          <div className="text-xs text-slate-500 mt-1">
            Quản lý tài khoản, trạng thái khóa/mở khóa và cấp quyền cán bộ
          </div>
        </Link>
        <Link
          to="/roles"
          className="p-5 bg-white rounded-xl border border-slate-200 hover:border-blue-500 hover:shadow-sm transition block"
        >
          <div className="font-bold text-slate-900">Quản lý Vai trò &amp; RBAC</div>
          <div className="text-xs text-slate-500 mt-1">
            Cấu hình 5 vai trò hệ thống và ma trận phân quyền tài nguyên
          </div>
        </Link>
      </div>
    </section>
  );

  return <OfficerDashboard adminSlot={adminSlot} />;
}
