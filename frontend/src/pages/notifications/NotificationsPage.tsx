import { useEffect, useState } from 'react';
import ApiClient from '../../services/api';

interface NotificationItem {
    maThongBao: number;
    tieuDe?: string;
    noiDung: string;
    daDoc: boolean;
    thoiGianTao?: string;
}

export default function NotificationsPage() {
    const [items, setItems] = useState<NotificationItem[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const load = async () => {
        setLoading(true);
        setError(null);
        try {
            const res = await ApiClient.get<{ items?: NotificationItem[] } | NotificationItem[]>('/notifications');
            const list = Array.isArray(res) ? res : (res?.items ?? []);
            setItems(list);
        } catch (err: any) {
            setError(err?.message || 'Không thể tải thông báo.');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        void load();
    }, []);

    const markRead = async (id: number) => {
        await ApiClient.patch(`/notifications/${id}/read`, {});
        setItems((prev) => prev.map((x) => (x.maThongBao === id ? { ...x, daDoc: true } : x)));
    };

    const markAllRead = async () => {
        await ApiClient.patch('/notifications/read-all', {});
        setItems((prev) => prev.map((x) => ({ ...x, daDoc: true })));
    };

    return (
        <div className="space-y-5">
            <div className="flex flex-wrap items-center justify-between gap-3">
                <div>
                    <h1 className="text-2xl font-bold text-slate-900">Thông báo Hệ thống</h1>
                    <p className="text-sm text-slate-500">Cập nhật trạng thái tin báo, hồ sơ xác minh và bàn giao theo tài khoản của bạn</p>
                </div>
                <div className="flex gap-2">
                    <button
                        onClick={() => void markAllRead()}
                        className="rounded-lg bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700"
                    >
                        ✓ Đánh dấu tất cả đã đọc
                    </button>
                    <button
                        onClick={() => void load()}
                        className="rounded-lg border border-slate-200 bg-white px-4 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50"
                    >
                        ↻ Tải lại
                    </button>
                </div>
            </div>

            {error && (
                <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">{error}</div>
            )}

            <div className="space-y-3">
                {loading ? (
                    <div className="rounded-xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">Đang tải thông báo...</div>
                ) : items.length === 0 ? (
                    <div className="rounded-xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">Bạn chưa có thông báo nào.</div>
                ) : (
                    items.map((n) => (
                        <div
                            key={n.maThongBao}
                            className={`flex items-start justify-between gap-4 rounded-xl border p-4 shadow-sm ${
                                n.daDoc ? 'border-slate-200 bg-white' : 'border-blue-200 bg-blue-50/70'
                            }`}
                        >
                            <div>
                                {n.tieuDe && <div className="text-sm font-bold text-slate-900">{n.tieuDe}</div>}
                                <p className="mt-1 text-sm text-slate-700">{n.noiDung}</p>
                                <div className="mt-1.5 text-xs text-slate-400">
                                    {n.thoiGianTao ? new Date(n.thoiGianTao).toLocaleString('vi-VN') : ''}
                                </div>
                            </div>
                            {!n.daDoc ? (
                                <button
                                    onClick={() => void markRead(n.maThongBao)}
                                    className="shrink-0 rounded-lg border border-blue-200 bg-white px-3 py-1.5 text-xs font-semibold text-blue-700 hover:bg-blue-50"
                                >
                                    Đánh dấu đã đọc
                                </button>
                            ) : (
                                <span className="shrink-0 text-xs font-medium text-slate-400">Đã đọc</span>
                            )}
                        </div>
                    ))
                )}
            </div>
        </div>
    );
}
