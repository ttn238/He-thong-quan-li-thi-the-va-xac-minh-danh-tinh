import { useEffect, useState } from 'react';
import ApiClient from '../../services/api';

interface ObjectItem {
    maDoVat: number;
    maHoSoThiThe?: number;
    tenDoVat: string;
    loaiDoVat?: string;
    moTa?: string;
    viTriPhatHien?: string;
    trangThai?: string;
}

export default function ObjectsPage() {
    const [items, setItems] = useState<ObjectItem[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [keyword, setKeyword] = useState('');

    const load = async () => {
        setLoading(true);
        setError(null);
        try {
            const res = await ApiClient.get<{ items?: ObjectItem[] } | ObjectItem[]>('/objects');
            const list = Array.isArray(res) ? res : (res?.items ?? []);
            setItems(list);
        } catch (err: any) {
            setError(err?.message || 'Không thể tải danh sách đồ vật.');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        void load();
    }, []);

    const filtered = items.filter((it) => {
        const q = keyword.trim().toLowerCase();
        if (!q) return true;
        return (
            it.tenDoVat?.toLowerCase().includes(q) ||
            it.loaiDoVat?.toLowerCase().includes(q) ||
            it.moTa?.toLowerCase().includes(q) ||
            String(it.maHoSoThiThe ?? '').includes(q)
        );
    });

    return (
        <div className="space-y-5">
            <div className="flex flex-wrap items-center justify-between gap-3">
                <div>
                    <h1 className="text-2xl font-bold text-slate-900">Quản lý Đồ vật &amp; Di vật</h1>
                    <p className="text-sm text-slate-500">Theo dõi tư trang, giấy tờ và vật chứng thu giữ gắn với hồ sơ thi thể</p>
                </div>
                <button
                    onClick={() => void load()}
                    className="rounded-lg border border-slate-200 bg-white px-4 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50"
                >
                    ↻ Tải lại
                </button>
            </div>

            <div className="rounded-xl border border-slate-200 bg-white p-4 shadow-sm">
                <input
                    value={keyword}
                    onChange={(e) => setKeyword(e.target.value)}
                    placeholder="Tìm theo tên đồ vật, loại, mô tả hoặc mã hồ sơ thi thể..."
                    className="w-full max-w-md rounded-lg border border-slate-200 px-3 py-2 text-sm outline-none focus:border-blue-500"
                />
            </div>

            {error && (
                <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">{error}</div>
            )}

            <div className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-sm">
                <div className="overflow-x-auto">
                <table className="w-full min-w-[640px] border-collapse text-left text-sm">
                    <thead className="bg-slate-50 text-xs font-semibold uppercase text-slate-600">
                        <tr>
                            <th className="px-4 py-3">Mã ĐV</th>
                            <th className="px-4 py-3">Hồ sơ TT</th>
                            <th className="px-4 py-3">Tên đồ vật</th>
                            <th className="px-4 py-3">Loại</th>
                            <th className="px-4 py-3">Mô tả / Vị trí</th>
                            <th className="px-4 py-3">Trạng thái</th>
                        </tr>
                    </thead>
                    <tbody className="divide-y divide-slate-100">
                        {loading ? (
                            <tr><td colSpan={6} className="px-4 py-8 text-center text-slate-500">Đang tải dữ liệu...</td></tr>
                        ) : filtered.length === 0 ? (
                            <tr><td colSpan={6} className="px-4 py-8 text-center text-slate-500">Chưa có đồ vật nào phù hợp.</td></tr>
                        ) : (
                            filtered.map((item) => (
                                <tr key={item.maDoVat} className="hover:bg-slate-50">
                                    <td className="px-4 py-3 font-semibold text-slate-900">#{item.maDoVat}</td>
                                    <td className="px-4 py-3 text-slate-600">{item.maHoSoThiThe ? `TT-${item.maHoSoThiThe}` : '—'}</td>
                                    <td className="px-4 py-3 font-medium text-slate-900">{item.tenDoVat}</td>
                                    <td className="px-4 py-3 text-slate-600">{item.loaiDoVat || '—'}</td>
                                    <td className="px-4 py-3 text-slate-600">{item.moTa || item.viTriPhatHien || '—'}</td>
                                    <td className="px-4 py-3">
                                        <span className="rounded-full bg-blue-50 px-2.5 py-1 text-xs font-semibold text-blue-700">
                                            {item.trangThai || 'Đang lưu giữ'}
                                        </span>
                                    </td>
                                </tr>
                            ))
                        )}
                    </tbody>
                </table>
                </div>
            </div>
        </div>
    );
}
