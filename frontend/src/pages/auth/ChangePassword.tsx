import { useState } from 'react';
import ApiClient from '../../services/api';

export default function ChangePassword() {
    const [matKhauCu, setMatKhauCu] = useState('');
    const [matKhauMoi, setMatKhauMoi] = useState('');
    const [xacNhan, setXacNhan] = useState('');
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [success, setSuccess] = useState<string | null>(null);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError(null);
        setSuccess(null);

        if (!matKhauCu || !matKhauMoi || !xacNhan) {
            setError('Vui lòng nhập đầy đủ các trường mật khẩu.');
            return;
        }
        if (matKhauMoi.length < 6) {
            setError('Mật khẩu mới phải có tối thiểu 6 ký tự.');
            return;
        }
        if (matKhauMoi !== xacNhan) {
            setError('Mật khẩu xác nhận không khớp.');
            return;
        }

        setLoading(true);
        try {
            const res = await ApiClient.request<{ message: string }>('/auth/change-password', {
                method: 'POST',
                body: JSON.stringify({ matKhauCu, matKhauMoi }),
            });
            setSuccess(res.message || 'Đổi mật khẩu thành công.');
            setMatKhauCu('');
            setMatKhauMoi('');
            setXacNhan('');
        } catch (err: any) {
            setError(err?.message || 'Không thể đổi mật khẩu.');
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="max-w-lg mx-auto bg-white rounded-xl border border-slate-200 shadow-xs p-6">
            <h2 className="text-lg font-bold text-slate-900 mb-1">Đổi mật khẩu tài khoản</h2>
            <p className="text-xs text-slate-500 mb-5">Mật khẩu mới cần tối thiểu 6 ký tự.</p>

            {error && (
                <div className="mb-4 rounded-lg bg-red-50 border border-red-200 px-3 py-2 text-sm text-red-700">
                    {error}
                </div>
            )}
            {success && (
                <div className="mb-4 rounded-lg bg-emerald-50 border border-emerald-200 px-3 py-2 text-sm text-emerald-700">
                    {success}
                </div>
            )}

            <form onSubmit={handleSubmit} className="space-y-4">
                <div>
                    <label className="block text-xs font-semibold text-slate-700 mb-1">Mật khẩu hiện tại</label>
                    <input
                        type="password"
                        value={matKhauCu}
                        onChange={(e) => setMatKhauCu(e.target.value)}
                        className="w-full px-3 py-2 text-sm border border-slate-300 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none"
                        required
                    />
                </div>
                <div>
                    <label className="block text-xs font-semibold text-slate-700 mb-1">Mật khẩu mới</label>
                    <input
                        type="password"
                        value={matKhauMoi}
                        onChange={(e) => setMatKhauMoi(e.target.value)}
                        minLength={6}
                        className="w-full px-3 py-2 text-sm border border-slate-300 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none"
                        required
                    />
                </div>
                <div>
                    <label className="block text-xs font-semibold text-slate-700 mb-1">Xác nhận mật khẩu mới</label>
                    <input
                        type="password"
                        value={xacNhan}
                        onChange={(e) => setXacNhan(e.target.value)}
                        minLength={6}
                        className="w-full px-3 py-2 text-sm border border-slate-300 rounded-lg focus:ring-2 focus:ring-blue-500 outline-none"
                        required
                    />
                </div>
                <button
                    type="submit"
                    disabled={loading}
                    className="w-full py-2.5 rounded-lg bg-slate-900 hover:bg-slate-800 text-white text-sm font-semibold transition disabled:opacity-50"
                >
                    {loading ? 'Đang cập nhật...' : 'Cập nhật mật khẩu'}
                </button>
            </form>
        </div>
    );
}

