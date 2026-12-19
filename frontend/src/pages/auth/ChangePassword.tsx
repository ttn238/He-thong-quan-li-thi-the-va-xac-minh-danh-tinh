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

    const inputCls =
        'w-full bg-[#060605] border border-[#2A2620] px-3.5 py-2.5 text-sm text-[#F1EFEA] noir-mono placeholder:text-[#8C8473] focus:border-[#B72C32] focus:outline-none';

    return (
        <div className="max-w-lg mx-auto dossier-panel dossier-corners p-6 sm:p-8">
            <div className="flex items-center justify-between border-b border-[#1E1B17] pb-3 mb-4 text-[11px] noir-mono">
                <span className="text-[#968D7E]">03 / BẢO MẬT TÀI KHOẢN</span>
                <span className="text-[#CA9A4E] font-bold">PASSWORD</span>
            </div>
            <h2 className="text-xl font-extrabold uppercase text-[#F1EFEA] mb-1">ĐỔI MẬT KHẨU TÀI KHOẢN</h2>
            <p className="text-xs noir-mono text-[#968D7E] mb-5">Mật khẩu mới cần tối thiểu 6 ký tự.</p>

            {error && (
                <div className="mb-4 border border-[#B72C32] bg-[#B72C32]/15 px-3 py-2 text-xs noir-mono text-[#F1EFEA]">
                    [ERR] {error}
                </div>
            )}
            {success && (
                <div className="mb-4 border border-[#4FAE90] bg-[#4F817A]/15 px-3 py-2 text-xs noir-mono text-[#4FAE90]">
                    [OK] {success}
                </div>
            )}

            <form onSubmit={handleSubmit} className="space-y-4">
                <div>
                    <label className="block text-[11px] noir-mono uppercase tracking-wider text-[#968D7E] mb-1.5">
                        MẬT KHẨU HIỆN TẠI
                    </label>
                    <input
                        type="password"
                        value={matKhauCu}
                        onChange={(e) => setMatKhauCu(e.target.value)}
                        className={inputCls}
                        placeholder="••••••••"
                    />
                </div>
                <div>
                    <label className="block text-[11px] noir-mono uppercase tracking-wider text-[#968D7E] mb-1.5">
                        MẬT KHẨU MỚI
                    </label>
                    <input
                        type="password"
                        value={matKhauMoi}
                        onChange={(e) => setMatKhauMoi(e.target.value)}
                        className={inputCls}
                        placeholder="Tối thiểu 6 ký tự"
                    />
                </div>
                <div>
                    <label className="block text-[11px] noir-mono uppercase tracking-wider text-[#968D7E] mb-1.5">
                        XÁC NHẬN MẬT KHẨU MỚI
                    </label>
                    <input
                        type="password"
                        value={xacNhan}
                        onChange={(e) => setXacNhan(e.target.value)}
                        className={inputCls}
                        placeholder="Nhập lại mật khẩu mới"
                    />
                </div>
                <button
                    type="submit"
                    disabled={loading}
                    className="w-full bg-[#B72C32] hover:bg-[#9c2227] py-3 text-xs noir-mono font-bold uppercase tracking-widest text-[#F1EFEA] noir-glow-red disabled:opacity-50"
                >
                    {loading ? 'ĐANG LƯU...' : 'CẬP NHẬT MẬT KHẨU'}
                </button>
            </form>
        </div>
    );
}
