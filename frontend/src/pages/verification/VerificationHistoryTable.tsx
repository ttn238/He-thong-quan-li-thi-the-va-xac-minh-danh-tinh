import React, { useCallback, useEffect, useState } from 'react';
import verificationService from '../../services/verificationService';
import {
  VERIFICATION_STATUS_BADGES,
  type VerificationHistoryResult,
} from '../../types/Verification';

interface VerificationHistoryTableProps {
  maHoSoThiThe?: number;
  maHoSoMatTich?: number;
}

function formatDateTime(iso?: string | null): string {
  if (!iso) return '—';
  const d = new Date(iso);
  if (Number.isNaN(d.getTime())) return iso;
  return d.toLocaleString('vi-VN', { dateStyle: 'short', timeStyle: 'short' });
}

export const VerificationHistoryTable: React.FC<VerificationHistoryTableProps> = ({
  maHoSoThiThe,
  maHoSoMatTich,
}) => {
  const [data, setData] = useState<VerificationHistoryResult | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [viewMode, setViewMode] = useState<'sessions' | 'audit'>('sessions');
  const [expandedId, setExpandedId] = useState<number | null>(null);

  const loadHistory = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const res = await verificationService.getHistory({ maHoSoThiThe, maHoSoMatTich });
      setData(res);
    } catch (err: any) {
      setData(null);
      setError(err?.message || 'Không thể tải lịch sử xác minh.');
    } finally {
      setLoading(false);
    }
  }, [maHoSoThiThe, maHoSoMatTich]);

  useEffect(() => {
    loadHistory();
  }, [loadHistory]);

  if (loading) {
    return (
      <div className="py-8 text-center text-sm text-slate-500">
        Đang tải lịch sử xác minh &amp; phê duyệt...
      </div>
    );
  }

  if (error) {
    return (
      <div className="rounded-xl border border-red-200 bg-red-50 p-4 text-sm text-red-700">
        <p className="font-semibold">Không thể tải lịch sử xác minh</p>
        <p className="mt-1">{error}</p>
        <button
          type="button"
          onClick={loadHistory}
          className="mt-3 rounded-lg border border-red-300 bg-white px-3 py-1 text-xs font-medium text-red-700"
        >
          Thử lại
        </button>
      </div>
    );
  }

  if (!data) return null;

  return (
    <div className="space-y-4">
      {/* Thống kê nhanh + chuyển tab */}
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex flex-wrap gap-2 text-xs font-semibold">
          <span className="rounded-full bg-slate-100 px-3 py-1 text-slate-700">
            Tổng phiên: {data.tongSoPhien}
          </span>
          <span className="rounded-full bg-emerald-50 px-3 py-1 text-emerald-700">
            Đã duyệt: {data.soPhienDaDuyet}
          </span>
          <span className="rounded-full bg-amber-50 px-3 py-1 text-amber-700">
            Chờ duyệt: {data.soPhienChoDuyet}
          </span>
          <span className="rounded-full bg-red-50 px-3 py-1 text-red-700">
            Từ chối / Không khớp: {data.soPhienTuChoi}
          </span>
        </div>

        <div className="flex gap-1 rounded-lg border border-slate-200 bg-slate-50 p-1 text-xs">
          <button
            type="button"
            onClick={() => setViewMode('sessions')}
            className={`rounded-md px-3 py-1 font-semibold transition ${
              viewMode === 'sessions' ? 'bg-white text-slate-900 shadow-sm' : 'text-slate-600'
            }`}
          >
            Phiên xác minh ({data.phienXacMinh.length})
          </button>
          <button
            type="button"
            onClick={() => setViewMode('audit')}
            className={`rounded-md px-3 py-1 font-semibold transition ${
              viewMode === 'audit' ? 'bg-white text-slate-900 shadow-sm' : 'text-slate-600'
            }`}
          >
            Nhật ký hệ thống ({data.nhatKyLienQuan.length})
          </button>
        </div>
      </div>

      {viewMode === 'sessions' ? (
        data.phienXacMinh.length === 0 ? (
          <p className="rounded-lg border border-dashed border-slate-200 p-6 text-center text-sm text-slate-500">
            Chưa có phiên xác minh nào được ghi nhận.
          </p>
        ) : (
          <div className="overflow-x-auto rounded-lg border border-slate-200">
            <table className="min-w-full divide-y divide-slate-200 text-xs">
              <thead className="bg-slate-800 text-left font-semibold uppercase text-white">
                <tr>
                  <th className="px-3 py-2.5">Mã XM</th>
                  <th className="px-3 py-2.5">Cặp đối sánh</th>
                  <th className="px-3 py-2.5">Phương pháp</th>
                  <th className="px-3 py-2.5">Người thẩm tra</th>
                  <th className="px-3 py-2.5">Kết luận</th>
                  <th className="px-3 py-2.5">Trạng thái XM</th>
                  <th className="px-3 py-2.5">Người duyệt &amp; Ý kiến</th>
                  <th className="px-3 py-2.5">Thời gian</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-100 bg-white">
                {data.phienXacMinh.map((item) => {
                  const badge =
                    VERIFICATION_STATUS_BADGES[item.trangThaiXacMinh] ||
                    'bg-slate-100 text-slate-700 border-slate-200';
                  const isExpanded = expandedId === item.maXacMinh;
                  return (
                    <React.Fragment key={item.maXacMinh}>
                      <tr
                        onClick={() => setExpandedId(isExpanded ? null : item.maXacMinh)}
                        className="cursor-pointer hover:bg-slate-50"
                      >
                        <td className="px-3 py-2.5 font-mono font-semibold text-slate-800">
                          #{item.maXacMinh}
                        </td>
                        <td className="px-3 py-2.5">
                          <div className="font-semibold text-slate-900">
                            TT #{item.maHoSoThiThe} ↔ MT #{item.maHoSoMatTich}
                          </div>
                          <div className="text-slate-500">
                            {item.hoTenNguoiMatTich} ({item.diemDoiSanhHienThi ?? '—'})
                          </div>
                        </td>
                        <td className="px-3 py-2.5 text-slate-700">{item.phuongPhap || '—'}</td>
                        <td className="px-3 py-2.5 text-slate-700">{item.nguoiThucHien}</td>
                        <td className="px-3 py-2.5">
                          <div className="font-medium text-slate-900">
                            {item.nhanKetQua || item.ketQua || 'Chưa kết luận'}
                          </div>
                          {item.mucDoChacChan != null && (
                            <div className="text-slate-500">
                              Chắc chắn: {item.mucDoChacChanHienThi}
                            </div>
                          )}
                        </td>
                        <td className="px-3 py-2.5">
                          <span className={`inline-block rounded-full border px-2 py-0.5 font-semibold ${badge}`}>
                            {item.nhanTrangThaiXacMinh || item.trangThaiXacMinh}
                          </span>
                        </td>
                        <td className="px-3 py-2.5">
                          <div className="font-medium text-slate-800">
                            {item.nguoiDuyet || 'Chưa duyệt'}
                          </div>
                          <div className="text-slate-500">
                            {item.nhanTrangThaiPheDuyet || 'Chưa trình duyệt'}
                          </div>
                        </td>
                        <td className="px-3 py-2.5 text-slate-600">
                          <div>XM: {formatDateTime(item.thoiGianXacMinh)}</div>
                          {item.thoiGianPheDuyet && (
                            <div>Duyệt: {formatDateTime(item.thoiGianPheDuyet)}</div>
                          )}
                        </td>
                      </tr>
                      {isExpanded && (
                        <tr className="bg-slate-50">
                          <td colSpan={8} className="px-4 py-3 text-xs text-slate-700 space-y-1">
                            <div>
                              <span className="font-semibold">Nhận xét thẩm tra:</span>{' '}
                              {item.nhanXet || 'Không có nhận xét.'}
                            </div>
                            <div>
                              <span className="font-semibold">Bằng chứng:</span>{' '}
                              {item.bangChung || 'Không có bằng chứng đính kèm.'}
                            </div>
                            <div>
                              <span className="font-semibold">Ý kiến phê duyệt:</span>{' '}
                              {item.yKienPheDuyet || 'Chưa có ý kiến phê duyệt.'}
                            </div>
                          </td>
                        </tr>
                      )}
                    </React.Fragment>
                  );
                })}
              </tbody>
            </table>
          </div>
        )
      ) : data.nhatKyLienQuan.length === 0 ? (
        <p className="rounded-lg border border-dashed border-slate-200 p-6 text-center text-sm text-slate-500">
          Chưa có dòng nhật ký hệ thống nào liên quan.
        </p>
      ) : (
        <div className="overflow-x-auto rounded-lg border border-slate-200">
          <table className="min-w-full divide-y divide-slate-200 text-xs">
            <thead className="bg-slate-800 text-left font-semibold uppercase text-white">
              <tr>
                <th className="px-3 py-2.5">Thời gian</th>
                <th className="px-3 py-2.5">Loại sự kiện</th>
                <th className="px-3 py-2.5">Hành động</th>
                <th className="px-3 py-2.5">Đối tượng tác động</th>
                <th className="px-3 py-2.5">Người thao tác</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-100 bg-white">
              {data.nhatKyLienQuan.map((log) => (
                <tr key={log.maNhatKy} className="hover:bg-slate-50">
                  <td className="px-3 py-2 text-slate-600">{formatDateTime(log.thoiGian)}</td>
                  <td className="px-3 py-2 font-medium text-slate-800">{log.loaiSuKien}</td>
                  <td className="px-3 py-2 font-mono text-slate-700">{log.hanhDong}</td>
                  <td className="px-3 py-2 text-slate-700">{log.doiTuongTacDong}</td>
                  <td className="px-3 py-2 text-slate-700">{log.nguoiThaoTac}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
};

export default VerificationHistoryTable;
