import React, { useCallback, useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import BodyImageGallery from '../../components/upload/BodyImageGallery';
import BodyImageUploader from '../../components/upload/BodyImageUploader';
import authHelper from '../../features/auth/authHelper';
import bodyService from '../../services/bodyService';
import {
  BODY_GENDER_LABELS,
  BODY_STATUS_BADGES,
  BODY_STATUS_LABELS,
  type BodyDetail,
  type BodyImageItem,
  type BodyRecord,
  type BodyStatusRule,
} from '../../types/Body';
import {
  BodyCharacteristicsSection,
  BodyEditForm,
  StorageMovementTimeline,
  canEditBody,
  formatDateTimeDisplay,
  isBodyClosed,
  isRestrictedBodyEditor,
} from '../../features/body';

type BodyDetailTab = 'overview' | 'characteristics' | 'images' | 'storage' | 'matches';

export const BodyDetailPage: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const bodyId = Number(id);

  const [body, setBody] = useState<BodyDetail | null>(null);
  const [statusRules, setStatusRules] = useState<BodyStatusRule[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [isEditing, setIsEditing] = useState(false);
  const [activeTab, setActiveTab] = useState<BodyDetailTab>('overview');
  const [statusReason, setStatusReason] = useState('');
  const [statusBusy, setStatusBusy] = useState(false);
  const [feedback, setFeedback] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const allowEdit = canEditBody();
  const restricted = isRestrictedBodyEditor();
  const canUploadImage = authHelper.isOfficer() || authHelper.isApprover() || authHelper.isMorgue() || authHelper.isAdmin();

  const fetchDetail = useCallback(async () => {
    if (!Number.isInteger(bodyId) || bodyId <= 0) {
      setError('Mã hồ sơ thi thể không hợp lệ.');
      setLoading(false);
      return;
    }

    setLoading(true);
    setError(null);
    try {
      const [data, rules] = await Promise.all([
        bodyService.getDetail(bodyId),
        bodyService.getStatusRules().catch(() => [] as BodyStatusRule[]),
      ]);
      setBody(data);
      setStatusRules(rules);
    } catch (err: any) {
      setBody(null);
      setError(err?.message || 'Không thể tải thông tin hồ sơ thi thể.');
    } finally {
      setLoading(false);
    }
  }, [bodyId]);

  useEffect(() => {
    void fetchDetail();
  }, [fetchDetail]);

  const handleUpdated = async (message: string, updated?: BodyRecord) => {
    if (updated) setBody((prev) => (prev ? { ...prev, ...updated } : updated));
    setIsEditing(false);
    setFeedback({ type: 'success', text: message });
    await fetchDetail();
  };

  const handleTransition = async (nextStatus: string) => {
    if (!body) return;
    if (body.trangThai === 'DongHoSo' && nextStatus === 'TiepTucLuuGiu' && !statusReason.trim()) {
      setFeedback({ type: 'error', text: 'Vui lòng nhập lý do khi mở lại hồ sơ đã đóng.' });
      return;
    }

    setStatusBusy(true);
    setFeedback(null);
    try {
      let res;
      if (nextStatus === 'DongHoSo') {
        res = await bodyService.closeBody(body.maHoSoThiThe, statusReason);
      } else if (body.trangThai === 'DongHoSo' && nextStatus === 'TiepTucLuuGiu') {
        res = await bodyService.reopenBody(body.maHoSoThiThe, statusReason);
      } else {
        res = await bodyService.changeStatus(body.maHoSoThiThe, nextStatus, statusReason);
      }

      setStatusReason('');
      setFeedback({
        type: 'success',
        text: res?.message || `Đã chuyển trạng thái hồ sơ sang "${BODY_STATUS_LABELS[nextStatus] ?? nextStatus}".`,
      });
      await fetchDetail();
    } catch (err: any) {
      setFeedback({
        type: 'error',
        text: err?.message || 'Không thể chuyển trạng thái hồ sơ thi thể.',
      });
    } finally {
      setStatusBusy(false);
    }
  };

  const handleImageUploaded = (anh: BodyImageItem) => {
    setBody((prev) => {
      if (!prev) return prev;
      const existing = prev.hinhAnh ?? [];
      return {
        ...prev,
        hinhAnh: [anh, ...existing.filter((x) => x.maHinhAnh !== anh.maHinhAnh)],
      };
    });
    setFeedback({ type: 'success', text: `Đã tải ảnh "${anh.tenGoc}" lên hồ sơ #${bodyId}.` });
  };

  const closed = isBodyClosed(body);
  const isRestrictedView = restricted || Boolean(body?.cheDoHanCheNhaXac);
  const statusBadgeClass =
    (body && BODY_STATUS_BADGES[body.trangThai]) || 'bg-slate-100 text-slate-700 border-slate-200';
  const statusLabel =
    (body && (body.nhanTrangThai || BODY_STATUS_LABELS[body.trangThai] || body.trangThai)) || '';

  const allowedNextStatuses: Array<{ trangThai: string; nhanTrangThai: string }> = (() => {
    if (!body) return [];
    if (body.trangThaiTiepTheoHopLe && body.trangThaiTiepTheoHopLe.length > 0) {
      return body.trangThaiTiepTheoHopLe.map((code) => ({
        trangThai: code,
        nhanTrangThai: BODY_STATUS_LABELS[code] || code,
      }));
    }
    const rule = statusRules.find((r) => r.trangThai === body.trangThai);
    return rule?.chuyenSangHopLe ?? [];
  })();

  const tabs: Array<{ key: BodyDetailTab; label: string; visible: boolean }> = [
    { key: 'overview', label: 'Thông tin chung & Trạng thái', visible: true },
    {
      key: 'characteristics',
      label: `Đặc điểm & Đồ vật (${(body?.dacDiemNhanDang?.length ?? 0) + (body?.doVatCaNhan?.length ?? 0)})`,
      visible: true,
    },
    { key: 'images', label: `Hình ảnh (${body?.hinhAnh?.length ?? 0})`, visible: true },
    { key: 'storage', label: 'Lưu trữ & Lịch sử', visible: true },
    {
      key: 'matches',
      label: `Đối sánh (${body?.ketQuaDoiSanh?.length ?? 0})`,
      visible: body?.coQuyenXemDoiSanh !== false && !isRestrictedView,
    },
  ];

  return (
    <div className="min-h-screen bg-[#eef2f7] px-4 py-6 sm:px-6 lg:px-8">
      <div className="mx-auto max-w-6xl space-y-5">
        {/* Thanh điều hướng trên cùng */}
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div>
            <Link to="/bodies" className="text-sm font-medium text-[#1f5fae] hover:underline">
              ← Quay lại danh sách hồ sơ thi thể
            </Link>
            <h1 className="mt-1 text-2xl font-bold text-[#0f2b4d]">
              Chi tiết hồ sơ thi thể {Number.isInteger(bodyId) && bodyId > 0 ? `#${bodyId}` : ''}
            </h1>
          </div>

          {body && !isEditing && (
            <div className="flex flex-wrap items-center gap-2">
              <Link
                to={`/bodies/${body.maHoSoThiThe}/images`}
                className="rounded-lg border border-slate-300 bg-white px-3 py-2 text-xs font-semibold text-slate-700 hover:bg-slate-50"
              >
                Trang ảnh toàn màn hình
              </Link>
              {allowEdit && !closed ? (
                <button
                  type="button"
                  onClick={() => {
                    setFeedback(null);
                    setActiveTab('overview');
                    setIsEditing(true);
                  }}
                  className="rounded-lg bg-[#0f2b4d] px-4 py-2 text-sm font-medium text-white shadow-sm hover:bg-[#1a3f6e]"
                >
                  Chỉnh sửa hồ sơ
                </button>
              ) : (
                <span className="rounded-lg border border-slate-200 bg-white px-3 py-2 text-xs text-slate-600">
                  {closed ? 'Hồ sơ đã đóng — không thể chỉnh sửa' : 'Tài khoản chỉ có quyền xem'}
                </span>
              )}
            </div>
          )}
        </div>

        {feedback && (
          <div
            role="status"
            className={`flex items-center justify-between rounded-lg border px-4 py-3 text-sm ${
              feedback.type === 'success'
                ? 'border-emerald-200 bg-emerald-50 text-emerald-800'
                : 'border-red-200 bg-red-50 text-red-700'
            }`}
          >
            <span>{feedback.text}</span>
            <button
              type="button"
              onClick={() => setFeedback(null)}
              className="ml-4 text-xs font-semibold underline"
            >
              Đóng
            </button>
          </div>
        )}

        {loading && (
          <div className="rounded-xl border border-slate-200 bg-white p-8 text-center text-sm text-slate-500">
            Đang tải thông tin hồ sơ thi thể...
          </div>
        )}

        {!loading && error && (
          <div role="alert" className="rounded-xl border border-red-200 bg-red-50 p-6 text-sm text-red-700">
            <p className="font-semibold">Không thể hiển thị hồ sơ</p>
            <p className="mt-1">{error}</p>
            <button
              type="button"
              onClick={() => void fetchDetail()}
              className="mt-4 rounded-lg border border-red-300 bg-white px-3 py-1.5 text-xs font-medium text-red-700 hover:bg-red-50"
            >
              Thử tải lại
            </button>
          </div>
        )}

        {!loading && !error && body && (
          <>
            {/* Thanh tab chuyển mục */}
            <div className="flex flex-wrap gap-2 rounded-xl border border-slate-200 bg-white p-2 shadow-xs">
              {tabs
                .filter((t) => t.visible)
                .map((tab) => (
                  <button
                    key={tab.key}
                    type="button"
                    onClick={() => setActiveTab(tab.key)}
                    className={`rounded-lg px-3.5 py-2 text-xs font-semibold transition ${
                      activeTab === tab.key
                        ? 'bg-[#0f2b4d] text-white'
                        : 'text-slate-600 hover:bg-slate-100 hover:text-slate-900'
                    }`}
                  >
                    {tab.label}
                  </button>
                ))}
            </div>

            {/* Tab 1: Thông tin chung & Trạng thái */}
            {activeTab === 'overview' && (
              <div className="space-y-5">
                <div className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm">
                  <div className="mb-6 flex flex-wrap items-center justify-between gap-3 border-b border-slate-200 pb-4">
                    <div>
                      <p className="text-xs font-medium uppercase tracking-wide text-slate-500">
                        Hồ sơ tử thi
                      </p>
                      <p className="text-lg font-bold text-[#0f2b4d]">Mã #{body.maHoSoThiThe}</p>
                    </div>
                    <span
                      className={`inline-flex items-center rounded-full border px-3 py-1 text-xs font-semibold ${statusBadgeClass}`}
                    >
                      {statusLabel}
                    </span>
                  </div>

                  {isEditing ? (
                    <BodyEditForm
                      body={body}
                      restricted={restricted}
                      onCancel={() => setIsEditing(false)}
                      onUpdated={handleUpdated}
                    />
                  ) : (
                    <dl className="grid grid-cols-1 gap-5 sm:grid-cols-2 lg:grid-cols-3">
                      <div>
                        <dt className="text-xs font-medium uppercase text-slate-500">
                          Thời gian phát hiện
                        </dt>
                        <dd className="mt-1 text-sm font-medium text-slate-900">
                          {formatDateTimeDisplay(body.thoiGianPhatHien)}
                        </dd>
                      </div>

                      <div>
                        <dt className="text-xs font-medium uppercase text-slate-500">
                          Giới tính ước tính
                        </dt>
                        <dd className="mt-1 text-sm font-medium text-slate-900">
                          {body.nhanGioiTinh ||
                            (body.gioiTinh ? BODY_GENDER_LABELS[body.gioiTinh] || body.gioiTinh : 'Không xác định')}
                        </dd>
                      </div>

                      <div>
                        <dt className="text-xs font-medium uppercase text-slate-500">Tuổi ước lượng</dt>
                        <dd className="mt-1 text-sm font-medium text-slate-900">
                          {body.tuoiUocLuong != null ? `${body.tuoiUocLuong} tuổi` : 'Chưa xác định'}
                        </dd>
                      </div>

                      <div>
                        <dt className="text-xs font-medium uppercase text-slate-500">Chiều cao</dt>
                        <dd className="mt-1 text-sm font-medium text-slate-900">
                          {body.chieuCao != null ? `${body.chieuCao} cm` : isRestrictedView ? 'Ẩn theo quyền' : 'Chưa xác định'}
                        </dd>
                      </div>

                      <div>
                        <dt className="text-xs font-medium uppercase text-slate-500">
                          Mã tin báo liên kết
                        </dt>
                        <dd className="mt-1 text-sm font-medium text-slate-900">
                          {body.maTinBao != null ? `#${body.maTinBao}` : 'Không có'}
                        </dd>
                      </div>

                      <div>
                        <dt className="text-xs font-medium uppercase text-slate-500">Vị trí lưu trữ</dt>
                        <dd className="mt-1 text-sm font-medium text-slate-900">
                          {body.khu || body.tu || body.ngan
                            ? `Khu ${body.khu ?? '-'} / Tủ ${body.tu ?? '-'} / Ngăn ${body.ngan ?? '-'}`
                            : 'Chưa xếp vị trí'}
                        </dd>
                      </div>

                      <div className="sm:col-span-2 lg:col-span-3">
                        <dt className="text-xs font-medium uppercase text-slate-500">
                          Địa điểm phát hiện
                        </dt>
                        <dd className="mt-1 text-sm text-slate-900">
                          {body.diaDiem || (isRestrictedView ? 'Ẩn theo phạm vi quyền nhà xác' : 'Chưa cập nhật')}
                        </dd>
                      </div>

                      <div className="sm:col-span-2 lg:col-span-3">
                        <dt className="text-xs font-medium uppercase text-slate-500">
                          Đặc điểm cơ thể / nhận dạng
                        </dt>
                        <dd className="mt-1 whitespace-pre-wrap rounded-lg border border-slate-100 bg-slate-50 p-3 text-sm text-slate-800">
                          {body.dacDiemCoThe ||
                            (isRestrictedView ? 'Ẩn theo phạm vi quyền nhà xác' : 'Chưa có mô tả đặc điểm.')}
                        </dd>
                      </div>
                    </dl>
                  )}
                </div>

                {/* Chuyển đổi trạng thái nghiệp vụ */}
                {allowEdit && allowedNextStatuses.length > 0 && (
                  <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
                    <h2 className="text-sm font-bold text-[#0f2b4d]">
                      Quy trình Chuyển đổi Trạng thái Hồ sơ
                    </h2>
                    <p className="mt-1 text-xs text-slate-500">
                      Chỉ hiển thị các trạng thái đích hợp lệ theo State Machine của hệ thống.
                    </p>

                    <div className="mt-3 flex flex-col gap-3 sm:flex-row sm:items-center">
                      <input
                        type="text"
                        value={statusReason}
                        onChange={(e) => setStatusReason(e.target.value)}
                        placeholder={
                          closed
                            ? 'Nhập lý do mở lại hồ sơ (bắt buộc)...'
                            : 'Ghi chú / lý do chuyển trạng thái (tùy chọn)...'
                        }
                        className="flex-1 rounded-lg border border-slate-300 px-3 py-2 text-sm"
                      />
                      <div className="flex flex-wrap gap-2">
                        {allowedNextStatuses.map((next) => (
                          <button
                            key={next.trangThai}
                            type="button"
                            disabled={statusBusy}
                            onClick={() => void handleTransition(next.trangThai)}
                            className={`rounded-lg px-3.5 py-2 text-xs font-semibold text-white transition disabled:opacity-50 ${
                              next.trangThai === 'DongHoSo'
                                ? 'bg-slate-700 hover:bg-slate-800'
                                : 'bg-[#1f5fae] hover:bg-[#174c8c]'
                            }`}
                          >
                            → {next.nhanTrangThai}
                          </button>
                        ))}
                      </div>
                    </div>
                  </section>
                )}

                {/* Tin báo liên kết */}
                {!isRestrictedView && body.tinBao && (
                  <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
                    <h2 className="text-sm font-bold text-[#0f2b4d]">
                      Tin báo gốc liên kết ({body.tinBao.maTin})
                    </h2>
                    <div className="mt-2 grid grid-cols-1 gap-2 text-xs text-slate-600 sm:grid-cols-2">
                      <div>
                        <span className="font-semibold text-slate-700">Tiêu đề:</span> {body.tinBao.tieuDe}
                      </div>
                      <div>
                        <span className="font-semibold text-slate-700">Nguồn tin:</span>{' '}
                        {body.tinBao.nhanNguonTin || body.tinBao.nguonTin} · Mức độ:{' '}
                        {body.tinBao.nhanMucDoUuTien || body.tinBao.mucDoUuTien}
                      </div>
                      <div className="sm:col-span-2">
                        <span className="font-semibold text-slate-700">Địa điểm:</span> {body.tinBao.diaDiem}
                      </div>
                    </div>
                  </section>
                )}
              </div>
            )}

            {/* Tab 2: Đặc điểm & Đồ vật cá nhân */}
            {activeTab === 'characteristics' && (
              <div className="space-y-5">
                <BodyCharacteristicsSection
                  bodyId={body.maHoSoThiThe}
                  initialItems={body.dacDiemNhanDang}
                  canManage={allowEdit && !restricted}
                  restricted={isRestrictedView}
                  closed={closed}
                  onChanged={fetchDetail}
                />

                <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
                  <h2 className="text-sm font-bold text-[#0f2b4d]">Đồ vật cá nhân kèm theo</h2>
                  {body.coQuyenXemDoVat === false ? (
                    <p className="mt-2 text-sm text-slate-500">
                      Tài khoản của bạn không có quyền xem danh sách đồ vật cá nhân.
                    </p>
                  ) : !body.doVatCaNhan || body.doVatCaNhan.length === 0 ? (
                    <p className="mt-2 text-sm text-slate-500">
                      Chưa ghi nhận đồ vật cá nhân nào kèm theo hồ sơ này.
                    </p>
                  ) : (
                    <div className="mt-3 overflow-x-auto">
                      <table className="min-w-full divide-y divide-slate-200 text-sm">
                        <thead className="bg-slate-50 text-left text-xs font-semibold uppercase text-slate-600">
                          <tr>
                            <th className="px-3 py-2.5">Tên đồ vật</th>
                            <th className="px-3 py-2.5">Loại</th>
                            <th className="px-3 py-2.5">Tình trạng</th>
                            <th className="px-3 py-2.5">Mô tả</th>
                          </tr>
                        </thead>
                        <tbody className="divide-y divide-slate-100">
                          {body.doVatCaNhan.map((item) => (
                            <tr key={item.maDoVat}>
                              <td className="px-3 py-2.5 font-medium text-slate-900">{item.ten}</td>
                              <td className="px-3 py-2.5 text-slate-700">{item.tenLoaiDoVat}</td>
                              <td className="px-3 py-2.5 text-slate-700">{item.tinhTrang || '—'}</td>
                              <td className="px-3 py-2.5 text-slate-600">{item.moTa || '—'}</td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  )}
                </section>
              </div>
            )}

            {/* Tab 3: Hình ảnh thi thể */}
            {activeTab === 'images' && (
              <div className="space-y-5">
                {body.coQuyenXemHinhAnh === false ? (
                  <div className="rounded-xl border border-amber-200 bg-amber-50 p-5 text-sm text-amber-800">
                    Bạn không có quyền xem hình ảnh của hồ sơ thi thể này.
                  </div>
                ) : (
                  <>
                    {canUploadImage && !closed && (
                      <BodyImageUploader
                        maHoSoThiThe={body.maHoSoThiThe}
                        onUploaded={handleImageUploaded}
                      />
                    )}
                    <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
                      <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
                        <h2 className="text-sm font-bold text-[#0f2b4d]">
                          Hình ảnh hồ sơ thi thể ({body.hinhAnh?.length ?? 0})
                        </h2>
                        <div className="flex flex-wrap items-center gap-3">
                          {canUploadImage && (
                            <Link
                              to={`/identification/ai-result?bodyId=${body.maHoSoThiThe}`}
                              className="text-xs font-semibold text-[#0f2b4d] hover:underline"
                            >
                              Tải ảnh mới lên AI →
                            </Link>
                          )}
                          <Link
                            to={`/bodies/${body.maHoSoThiThe}/images`}
                            className="text-xs font-semibold text-[#1f5fae] hover:underline"
                          >
                            Mở chế độ xem riêng →
                          </Link>
                        </div>
                      </div>
                      <BodyImageGallery
                        maHoSoThiThe={body.maHoSoThiThe}
                        danhSach={body.hinhAnh ?? []}
                      />
                    </section>
                  </>
                )}
              </div>
            )}

            {/* Tab 4: Lưu trữ & Lịch sử trạng thái */}
            {activeTab === 'storage' && (
              <div className="space-y-5">
                <StorageMovementTimeline bodyId={body.maHoSoThiThe} />

                <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
                  <h2 className="text-sm font-bold text-[#0f2b4d]">
                    Lịch sử thay đổi trạng thái &amp; thao tác
                  </h2>
                  {!body.lichSuTrangThai || body.lichSuTrangThai.length === 0 ? (
                    <p className="mt-2 text-sm text-slate-500">Chưa có lịch sử ghi nhận.</p>
                  ) : (
                    <div className="mt-3 overflow-x-auto">
                      <table className="min-w-full divide-y divide-slate-200 text-sm">
                        <thead className="bg-slate-50 text-left text-xs font-semibold uppercase text-slate-600">
                          <tr>
                            <th className="px-3 py-2.5">Thời gian</th>
                            <th className="px-3 py-2.5">Hành động</th>
                            <th className="px-3 py-2.5">Chuyển trạng thái</th>
                            <th className="px-3 py-2.5">Người thực hiện</th>
                            <th className="px-3 py-2.5">Chi tiết</th>
                          </tr>
                        </thead>
                        <tbody className="divide-y divide-slate-100">
                          {body.lichSuTrangThai.map((h, idx) => (
                            <tr key={h.maNhatKy ?? idx}>
                              <td className="px-3 py-2.5 text-xs text-slate-600 tabular-nums">
                                {formatDateTimeDisplay(h.thoiGian)}
                              </td>
                              <td className="px-3 py-2.5 font-medium text-slate-900">{h.hanhDong}</td>
                              <td className="px-3 py-2.5 text-xs text-slate-700">
                                {h.trangThaiCu || h.trangThaiMoi
                                  ? `${h.nhanTrangThaiCu || h.trangThaiCu || '—'} → ${h.nhanTrangThaiMoi || h.trangThaiMoi || '—'}`
                                  : '—'}
                              </td>
                              <td className="px-3 py-2.5 text-slate-700">{h.nguoiThucHien || 'Hệ thống'}</td>
                              <td className="px-3 py-2.5 text-slate-600">{h.lyDo || h.chiTiet || '—'}</td>
                            </tr>
                          ))}
                        </tbody>
                      </table>
                    </div>
                  )}
                </section>
              </div>
            )}

            {/* Tab 5: Kết quả đối sánh */}
            {activeTab === 'matches' && (
              <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <h2 className="text-sm font-bold text-[#0f2b4d]">
                    Kết quả đối sánh với hồ sơ người mất tích
                  </h2>
                  {!closed && (
                    <Link
                      to={`/identification/matching?bodyId=${body.maHoSoThiThe}`}
                      className="inline-flex items-center rounded-lg bg-[#0f2b4d] px-3 py-1.5 text-xs font-semibold text-white hover:bg-[#173d6d]"
                    >
                      Chạy đối sánh mới →
                    </Link>
                  )}
                </div>
                {!body.ketQuaDoiSanh || body.ketQuaDoiSanh.length === 0 ? (
                  <p className="mt-2 text-sm text-slate-500">Chưa có kết quả đối sánh nào.</p>
                ) : (
                  <div className="mt-3 overflow-x-auto">
                    <table className="min-w-full divide-y divide-slate-200 text-sm">
                      <thead className="bg-slate-50 text-left text-xs font-semibold uppercase text-slate-600">
                        <tr>
                          <th className="px-3 py-2.5">Người mất tích</th>
                          <th className="px-3 py-2.5">Điểm</th>
                          <th className="px-3 py-2.5">Mức độ phù hợp</th>
                          <th className="px-3 py-2.5">Trạng thái</th>
                          <th className="px-3 py-2.5">Người yêu cầu</th>
                          <th className="px-3 py-2.5">Thời gian</th>
                        </tr>
                      </thead>
                      <tbody className="divide-y divide-slate-100">
                        {body.ketQuaDoiSanh.map((m) => (
                          <tr key={m.maDoiSanh}>
                            <td className="px-3 py-2.5 font-medium text-slate-900">
                              #{m.maHoSoMatTich} · {m.hoTenNguoiMatTich}
                            </td>
                            <td className="px-3 py-2.5 font-semibold text-[#0f2b4d] tabular-nums">
                              {m.diemHienThi ?? (m.diemDoiSanh != null ? `${m.diemDoiSanh}%` : '—')}
                            </td>
                            <td className="px-3 py-2.5 text-slate-700">{m.nhanMucDoPhuHop || m.mucDoPhuHop || '—'}</td>
                            <td className="px-3 py-2.5 text-slate-700">{m.nhanTrangThai || m.trangThai}</td>
                            <td className="px-3 py-2.5 text-slate-700">{m.nguoiYeuCau || '—'}</td>
                            <td className="px-3 py-2.5 text-xs text-slate-600 tabular-nums">
                              {formatDateTimeDisplay(m.thoiGianYeuCau)}
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                )}
              </section>
            )}
          </>
        )}
      </div>
    </div>
  );
};

export default BodyDetailPage;
