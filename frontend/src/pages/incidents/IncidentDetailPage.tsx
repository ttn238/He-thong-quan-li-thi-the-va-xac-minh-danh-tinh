import React, { useCallback, useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import incidentService from '../../services/incidentService';
import authHelper from '../../features/auth/authHelper';
import { buildGoogleMapsUrl, buildOsmEmbedUrl, tryExtractGpsTag } from '../../utils/gpsUtils';
import { BodyCreateModal } from '../../features/body';
import {
  INCIDENT_FILTER_STATUS_OPTIONS,
  PRIORITY_OPTIONS,
  type IncidentDetail,
  type IncidentStatus,
} from '../../types/Incident';

const PROCESS_ACTIONS: {
  status: IncidentStatus;
  label: string;
  buttonClass: string;
  confirmText?: string;
}[] = [
  {
    status: 'DaTiepNhan',
    label: 'Tiếp nhận',
    buttonClass: 'bg-emerald-600 hover:bg-emerald-700 text-white',
  },
  {
    status: 'YeuCauBoSung',
    label: 'Yêu cầu bổ sung',
    buttonClass: 'bg-amber-500 hover:bg-amber-600 text-slate-950',
  },
  {
    status: 'TuChoi',
    label: 'Từ chối tin giả / không hợp lệ',
    buttonClass: 'bg-red-600 hover:bg-red-700 text-white',
    confirmText: 'Xác nhận từ chối tin báo này?',
  },
  {
    status: 'DangXacMinh',
    label: 'Chuyển xác minh',
    buttonClass: 'bg-blue-600 hover:bg-blue-700 text-white',
  },
];

export const IncidentDetailPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const incidentId = Number(id);

  const [detail, setDetail] = useState<IncidentDetail | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const [note, setNote] = useState('');
  const [processingStatus, setProcessingStatus] = useState<string | null>(null);
  const [processError, setProcessError] = useState<string | null>(null);
  const [processSuccess, setProcessSuccess] = useState<string | null>(null);

  const [previewUrl, setPreviewUrl] = useState<string | null>(null);
  const [createBodyOpen, setCreateBodyOpen] = useState(false);

  const canProcess = !authHelper.isCitizen();
  const canCreateBody = authHelper.isAdmin() || authHelper.isOfficer() || authHelper.isApprover();

  const loadDetail = useCallback(async () => {
    if (!Number.isInteger(incidentId) || incidentId <= 0) {
      setError('Mã tin báo không hợp lệ.');
      setLoading(false);
      return;
    }

    setLoading(true);
    setError(null);
    try {
      const data = await incidentService.getById(incidentId);
      setDetail(data);
      setNote(data.phanHoiNguoiBao ?? '');
    } catch (err: any) {
      setError(err?.message || 'Không thể tải chi tiết tin báo.');
    } finally {
      setLoading(false);
    }
  }, [incidentId]);

  useEffect(() => {
    loadDetail();
  }, [loadDetail]);

  const handleProcess = async (status: IncidentStatus, confirmText?: string) => {
    if (!detail) return;
    if ((status === 'YeuCauBoSung' || status === 'TuChoi') && !note.trim()) {
      setProcessError('Vui lòng nhập ghi chú / phản hồi lý do trước khi yêu cầu bổ sung hoặc từ chối.');
      return;
    }
    if (confirmText && !window.confirm(confirmText)) return;

    setProcessingStatus(status);
    setProcessError(null);
    setProcessSuccess(null);
    try {
      await incidentService.process(detail.maTinBao, {
        trangThai: status,
        phanHoiNguoiBao: note.trim() || undefined,
      });
      setProcessSuccess('Đã cập nhật trạng thái xử lý tin báo thành công.');
      await loadDetail();
    } catch (err: any) {
      setProcessError(err?.message || 'Không thể cập nhật trạng thái tin báo.');
    } finally {
      setProcessingStatus(null);
    }
  };

  if (loading) {
    return (
      <div className="p-6 max-w-6xl mx-auto text-center text-slate-500">
        Đang tải chi tiết tin báo...
      </div>
    );
  }

  if (error || !detail) {
    return (
      <div className="p-6 max-w-4xl mx-auto space-y-4">
        <div className="bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-xl text-sm">
          {error || 'Không tìm thấy tin báo.'}
        </div>
        <Link to="/incidents" className="text-sm font-semibold text-blue-600 hover:underline">
          ← Quay lại danh sách tin báo
        </Link>
      </div>
    );
  }

  const statusMeta = INCIDENT_FILTER_STATUS_OPTIONS.find((s) => s.value === detail.trangThai);
  const prioMeta = PRIORITY_OPTIONS.find((p) => p.value === detail.mucDoUuTien);
  const images = detail.tepDinhKem.filter((t) => t.laHinhAnh);
  const gpsCoords = tryExtractGpsTag(detail.diaDiem);
  const googleMapsUrl = gpsCoords
    ? buildGoogleMapsUrl(gpsCoords.lat, gpsCoords.lon)
    : `https://www.google.com/maps/search/?api=1&query=${encodeURIComponent(detail.diaDiem)}`;
  const osmEmbedUrl = gpsCoords
    ? buildOsmEmbedUrl(gpsCoords.lat, gpsCoords.lon)
    : `https://www.openstreetmap.org/export/embed.html?bbox=102.0%2C8.0%2C110.0%2C23.5&layer=mapnik`;

  return (
    <div className="p-6 max-w-7xl mx-auto space-y-6">
      {/* Header */}
      <div className="bg-white rounded-xl border border-slate-200 p-5 flex flex-col lg:flex-row lg:items-center lg:justify-between gap-4">
        <div>
          <div className="flex flex-wrap items-center gap-2 mb-1.5">
            <Link to="/incidents" className="text-xs font-semibold text-blue-600 hover:underline">
              ← Danh sách tin báo
            </Link>
            <span className="text-slate-300">|</span>
            <span className="font-mono text-xs font-bold px-2 py-0.5 rounded bg-slate-100 text-[#0f2b4d]">
              {detail.maTin}
            </span>
            <span
              className={`inline-flex rounded-full border px-2.5 py-0.5 text-xs font-semibold ${
                statusMeta?.badgeClass ?? 'bg-slate-100 text-slate-700 border-slate-200'
              }`}
            >
              {detail.nhanTrangThai}
            </span>
            <span
              className={`inline-flex rounded-full px-2.5 py-0.5 text-xs font-semibold ${
                prioMeta?.badgeClass ?? 'bg-slate-100 text-slate-700'
              }`}
            >
              Ưu tiên: {detail.nhanMucDoUuTien}
            </span>
          </div>
          <h1 className="text-xl font-bold text-slate-900">{detail.tieuDe}</h1>
          <p className="text-xs text-slate-500 mt-1">
            Loại tin: <strong className="text-slate-700">{detail.tenLoaiTinBao}</strong> • Nguồn tin:{' '}
            <strong className="text-slate-700">{detail.nhanNguonTin}</strong>
          </p>
        </div>

        {canCreateBody && (
          <button
            type="button"
            onClick={() => setCreateBodyOpen(true)}
            className="inline-flex items-center gap-2 px-4 py-2.5 rounded-lg bg-[#0f2b4d] hover:bg-slate-800 text-white text-sm font-semibold shadow-xs transition shrink-0"
          >
            <span>🗂️</span>
            <span>Lập hồ sơ thi thể từ tin báo này</span>
          </button>
        )}
      </div>

      {/* Nội dung chi tiết + Người trình báo + Bản đồ */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 space-y-6">
          {/* Toàn văn nội dung */}
          <section className="bg-white rounded-xl border border-slate-200 p-5 space-y-3">
            <h2 className="text-sm font-bold uppercase tracking-wider text-slate-700 border-b border-slate-100 pb-2">
              Toàn văn nội dung tin báo
            </h2>
            <div className="text-sm text-slate-800 whitespace-pre-line leading-relaxed bg-slate-50 rounded-lg p-4 border border-slate-100">
              {detail.noiDung}
            </div>
            <div className="grid grid-cols-1 sm:grid-cols-3 gap-3 text-xs pt-1">
              <div className="bg-slate-50 rounded-lg p-3 border border-slate-100">
                <div className="text-slate-500">Thời gian xảy ra</div>
                <div className="font-semibold text-slate-900 mt-0.5">
                  {new Date(detail.thoiGianXayRa).toLocaleString('vi-VN')}
                </div>
              </div>
              <div className="bg-slate-50 rounded-lg p-3 border border-slate-100">
                <div className="text-slate-500">Ngày tiếp nhận</div>
                <div className="font-semibold text-slate-900 mt-0.5">
                  {new Date(detail.ngayTiepNhan).toLocaleString('vi-VN')}
                </div>
              </div>
              <div className="bg-slate-50 rounded-lg p-3 border border-slate-100">
                <div className="text-slate-500">Cập nhật gần nhất</div>
                <div className="font-semibold text-slate-900 mt-0.5">
                  {new Date(detail.ngayCapNhat).toLocaleString('vi-VN')}
                </div>
              </div>
            </div>
          </section>

          {/* Thư viện ảnh & tệp đính kèm */}
          <section className="bg-white rounded-xl border border-slate-200 p-5 space-y-3">
            <div className="flex items-center justify-between border-b border-slate-100 pb-2">
              <h2 className="text-sm font-bold uppercase tracking-wider text-slate-700">
                Thư viện ảnh &amp; tệp đính kèm ({detail.tepDinhKem.length})
              </h2>
              <Link
                to="/identification/ai-result"
                className="text-xs font-semibold text-blue-600 hover:underline"
              >
                Mở phân tích AI →
              </Link>
            </div>
            {detail.tepDinhKem.length === 0 ? (
              <p className="text-sm text-slate-400 italic py-4 text-center">
                Tin báo chưa có ảnh hoặc tệp đính kèm.
              </p>
            ) : (
              <div className="grid grid-cols-2 sm:grid-cols-3 gap-3">
                {detail.tepDinhKem.map((att, idx) => (
                  <div
                    key={att.maHinhAnh ?? att.maTep ?? idx}
                    className="border border-slate-200 rounded-lg overflow-hidden bg-slate-50 flex flex-col"
                  >
                    {att.laHinhAnh ? (
                      <button
                        type="button"
                        onClick={() => setPreviewUrl(att.duongDan)}
                        className="h-36 w-full bg-slate-200 overflow-hidden"
                      >
                        <img
                          src={att.duongDan}
                          alt={att.tenFile}
                          className="h-full w-full object-cover hover:scale-105 transition"
                        />
                      </button>
                    ) : (
                      <div className="h-36 flex items-center justify-center text-xs text-slate-500 px-2 text-center">
                        📄 {att.loaiTep}
                      </div>
                    )}
                    <div className="p-2 text-xs space-y-1.5">
                      <div className="font-semibold text-slate-800 truncate" title={att.tenFile}>
                        {att.tenFile}
                      </div>
                      {att.moTa && <div className="text-slate-500 truncate">{att.moTa}</div>}
                      {att.laHinhAnh && (
                        <Link
                          to={`/identification/ai-result?imageUrl=${encodeURIComponent(att.duongDan)}&fileName=${encodeURIComponent(att.tenFile)}&incidentId=${detail.maTinBao}`}
                          className="inline-flex w-full items-center justify-center gap-1 rounded bg-[#0f2b4d] px-2 py-1 text-[11px] font-semibold text-white hover:bg-slate-800 transition"
                        >
                          🤖 Phân tích AI
                        </Link>
                      )}
                    </div>
                  </div>
                ))}
              </div>
            )}
          </section>

          {/* Thanh công cụ xử lý sp_XuLyTinBao */}
          {canProcess && (
            <section className="bg-white rounded-xl border border-slate-200 p-5 space-y-4">
              <div>
                <h2 className="text-sm font-bold uppercase tracking-wider text-slate-700">
                  Bảng điều khiển xử lý tin báo (sp_XuLyTinBao)
                </h2>
                <p className="text-xs text-slate-500 mt-0.5">
                  Nhập ghi chú / phản hồi gửi người báo rồi chọn quyết định xử lý tương ứng
                </p>
              </div>

              {processError && (
                <div className="bg-red-50 border border-red-200 text-red-700 text-xs px-3 py-2 rounded-lg">
                  {processError}
                </div>
              )}
              {processSuccess && (
                <div className="bg-emerald-50 border border-emerald-200 text-emerald-800 text-xs px-3 py-2 rounded-lg">
                  {processSuccess}
                </div>
              )}

              <div>
                <label className="block text-xs font-semibold text-slate-700 mb-1">
                  Ghi chú xử lý / Phản hồi cho người báo tin
                </label>
                <textarea
                  rows={3}
                  maxLength={1000}
                  value={note}
                  onChange={(e) => setNote(e.target.value)}
                  placeholder="Nhập nội dung ghi chú xử lý, lý do từ chối hoặc thông tin cần người dân bổ sung..."
                  className="w-full rounded-lg border border-slate-300 px-3 py-2 text-sm focus:ring-2 focus:ring-blue-500 outline-none"
                />
              </div>

              <div className="flex flex-wrap gap-2.5">
                {PROCESS_ACTIONS.map((act) => (
                  <button
                    key={act.status}
                    type="button"
                    disabled={processingStatus !== null}
                    onClick={() => handleProcess(act.status, act.confirmText)}
                    className={`px-4 py-2 rounded-lg text-xs font-semibold transition disabled:opacity-50 ${act.buttonClass}`}
                  >
                    {processingStatus === act.status ? 'Đang xử lý...' : act.label}
                  </button>
                ))}
                <button
                  type="button"
                  disabled={processingStatus !== null}
                  onClick={() => {
                    const escalateNote = note.trim()
                      ? `[CHUYỂN TUYẾN TRÊN] ${note.trim()}`
                      : '[CHUYỂN TUYẾN TRÊN] Chuyển Phòng CSHS / cấp trên xử lý.';
                    setNote(escalateNote);
                    void handleProcess('DangXacMinh', 'Chuyển tin báo này lên tuyến trên xử lý?');
                  }}
                  className="px-4 py-2 rounded-lg text-xs font-semibold transition bg-blue-700 text-white hover:bg-blue-800 disabled:opacity-50"
                >
                  ⬆️ Chuyển tuyến trên
                </button>
              </div>
            </section>
          )}
        </div>

        {/* Cột phải: Người trình báo + Vị trí bản đồ + Lịch sử */}
        <div className="space-y-6">
          <section className="bg-white rounded-xl border border-slate-200 p-5 space-y-2.5 text-sm">
            <h2 className="text-sm font-bold uppercase tracking-wider text-slate-700 border-b border-slate-100 pb-2">
              Thông tin người trình báo
            </h2>
            <div>
              <span className="text-xs text-slate-500 block">Họ và tên</span>
              <span className="font-semibold text-slate-900">
                {detail.hoTenNguoiBao || 'Ẩn danh'}
              </span>
            </div>
            <div>
              <span className="text-xs text-slate-500 block">Số điện thoại</span>
              <span className="font-semibold text-slate-900 tabular-nums">
                {detail.soDienThoaiNguoiBao || 'Không cung cấp'}
              </span>
            </div>
            <div>
              <span className="text-xs text-slate-500 block">Email</span>
              <span className="font-semibold text-slate-900">
                {detail.emailNguoiBao || 'Không cung cấp'}
              </span>
            </div>
          </section>

          <section className="bg-white rounded-xl border border-slate-200 p-5 space-y-3 text-sm">
            <div className="flex items-center justify-between border-b border-slate-100 pb-2">
              <h2 className="text-sm font-bold uppercase tracking-wider text-slate-700">
                Địa điểm &amp; Bản đồ
              </h2>
              <a
                href={googleMapsUrl}
                target="_blank"
                rel="noreferrer"
                className="text-xs font-semibold text-blue-600 hover:underline"
              >
                Mở Google Maps ↗
              </a>
            </div>
            <div className="text-sm font-medium text-slate-800">{detail.diaDiem}</div>
            <div className="rounded-lg overflow-hidden border border-slate-200 h-44 bg-slate-100">
              <iframe
                title="Bản đồ khu vực tin báo"
                src={osmEmbedUrl}
                className="w-full h-full border-0"
                loading="lazy"
              />
            </div>
          </section>

          <section className="bg-white rounded-xl border border-slate-200 p-5 space-y-3">
            <h2 className="text-sm font-bold uppercase tracking-wider text-slate-700 border-b border-slate-100 pb-2">
              Lịch sử xử lý ({detail.lichSu.length})
            </h2>
            <ol className="space-y-2.5 text-xs">
              {detail.lichSu.map((h, i) => (
                <li key={i} className="border-l-2 border-blue-500 pl-3 py-0.5">
                  <div className="font-semibold text-slate-800">{h.nhanTrangThai}</div>
                  <div className="text-slate-500">
                    {new Date(h.thoiGian).toLocaleString('vi-VN')}
                  </div>
                </li>
              ))}
            </ol>
          </section>
        </div>
      </div>

      {previewUrl && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/80 p-4"
          onClick={() => setPreviewUrl(null)}
        >
          <img
            src={previewUrl}
            alt="Xem ảnh lớn"
            className="max-h-[88vh] max-w-[92vw] rounded-lg shadow-2xl"
          />
        </div>
      )}

      <BodyCreateModal
        open={createBodyOpen}
        onClose={() => setCreateBodyOpen(false)}
        initialData={{
          maTinBao: detail.maTinBao,
          thoiGianPhatHien: detail.thoiGianXayRa,
          diaDiem: detail.diaDiem,
          dacDiemCoThe: `Tiếp nhận từ tin báo ${detail.maTin}: ${detail.tieuDe}`,
          inheritedImageCount: images.length,
        }}
        onCreated={(created) => {
          setCreateBodyOpen(false);
          navigate(`/bodies/${created.maHoSoThiThe}`);
        }}
      />
    </div>
  );
};

export default IncidentDetailPage;
