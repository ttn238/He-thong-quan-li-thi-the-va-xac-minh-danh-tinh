import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import LogoutButton from '../../components/common/LogoutButton';
import { useAuth } from '../../hooks/useAuth';
import missingPersonService from '../../services/missingPersonService';
import {
  MISSING_STATUS_BADGES,
  MISSING_STATUS_LABELS,
  type MissingPerson,
} from '../../types/MissingPerson';

export default function CitizenDashboard() {
  const { user, donVi } = useAuth();
  const [recentMissing, setRecentMissing] = useState<MissingPerson[]>([]);
  const [loadingMissing, setLoadingMissing] = useState(false);
  const [missingError, setMissingError] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    setLoadingMissing(true);
    setMissingError(null);

    missingPersonService
      .getMissingPersons({ page: 1, pageSize: 5 })
      .then((res) => {
        if (!active) return;
        setRecentMissing(res.items || []);
      })
      .catch((err: any) => {
        if (!active) return;
        setMissingError(err?.message || 'Không thể tải danh sách hồ sơ người mất tích.');
      })
      .finally(() => {
        if (active) setLoadingMissing(false);
      });

    return () => {
      active = false;
    };
  }, []);

  if (!user) return null;

  return (
    <div className="mx-auto max-w-6xl space-y-6 p-6 sm:p-8">
      {/* Banner chào mừng Công dân */}
      <section className="rounded-2xl bg-gradient-to-r from-[#0f2b4d] to-[#1d4ed8] p-6 text-white shadow-md">
        <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-center">
          <div>
            <span className="inline-block rounded-full bg-white/15 px-3 py-1 text-xs font-semibold uppercase tracking-wider text-blue-100">
              Cổng thông tin Công dân
            </span>
            <h1 className="mt-2 text-2xl font-bold">Xin chào, {user.hoTen}</h1>
            <p className="mt-1 text-sm text-blue-100">
              Vai trò: <strong>{user.tenVaiTro}</strong>
              {donVi ? ` · Đơn vị: ${donVi}` : ''}
            </p>
            <p className="mt-2 max-w-2xl text-sm text-blue-50/90">
              Bạn có thể gửi tin báo phát hiện sự việc (hỗ trợ ẩn danh), khai báo hồ sơ người thân mất tích
              và tra cứu thông tin hỗ trợ tìm kiếm từ cơ quan chức năng.
            </p>
          </div>

          <div className="flex flex-wrap items-center gap-3">
            <Link
              to="/incidents/report"
              className="rounded-xl bg-amber-400 px-4 py-2.5 text-sm font-bold text-slate-950 shadow-sm transition hover:bg-amber-300"
            >
              + Gửi tin báo ngay
            </Link>
            <LogoutButton style={{ padding: '10px 18px' }} />
          </div>
        </div>
      </section>

      {/* Chức năng chính dành cho Người dân */}
      <section>
        <h2 className="mb-3 text-sm font-semibold uppercase tracking-wider text-slate-500">
          Dịch vụ dành cho Công dân
        </h2>
        <div className="grid grid-cols-1 gap-4 md:grid-cols-3">
          <Link
            to="/incidents/report"
            className="group block rounded-xl border border-slate-200 bg-white p-5 transition hover:border-blue-500 hover:shadow-md"
          >
            <div className="mb-2 text-2xl">📢</div>
            <div className="font-bold text-slate-900 transition group-hover:text-blue-600">
              Gửi tin báo sự việc
            </div>
            <p className="mt-1 text-xs text-slate-500">
              Cung cấp thông tin hiện trường, địa điểm và hình ảnh liên quan (có tùy chọn gửi ẩn danh).
            </p>
            <span className="mt-3 inline-block text-xs font-semibold text-blue-600">
              Thực hiện ngay &rarr;
            </span>
          </Link>

          <Link
            to="/missing-persons"
            className="group block rounded-xl border border-slate-200 bg-white p-5 transition hover:border-blue-500 hover:shadow-md"
          >
            <div className="mb-2 text-2xl">👤</div>
            <div className="font-bold text-slate-900 transition group-hover:text-blue-600">
              Khai báo &amp; Tra cứu Người mất tích
            </div>
            <p className="mt-1 text-xs text-slate-500">
              Tạo hồ sơ người thân mất tích, bổ sung đặc điểm nhận dạng, tải ảnh chân dung và theo dõi trạng thái.
            </p>
            <span className="mt-3 inline-block text-xs font-semibold text-blue-600">
              Mở danh sách &rarr;
            </span>
          </Link>

          <div className="rounded-xl border border-slate-200 bg-slate-50 p-5">
            <div className="mb-2 text-2xl">📞</div>
            <div className="font-bold text-slate-900">Hỗ trợ &amp; Liên hệ khẩn cấp</div>
            <p className="mt-1 text-xs text-slate-600">
              Trường hợp khẩn cấp tại hiện trường, vui lòng liên hệ trực tiếp cơ quan Công an gần nhất
              hoặc tổng đài <strong>113</strong> để được tiếp nhận nhanh nhất.
            </p>
            <p className="mt-3 text-[11px] text-slate-500">
              Thông tin cá nhân của công dân được bảo mật theo quy định.
            </p>
          </div>
        </div>
      </section>

      {/* Danh sách hồ sơ người mất tích gần đây */}
      <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-xs">
        <div className="mb-4 flex items-center justify-between">
          <div>
            <h2 className="text-base font-bold text-slate-900">
              Hồ sơ người mất tích gần đây
            </h2>
            <p className="text-xs text-slate-500">
              Nếu có thông tin liên quan, bạn có thể gửi tin báo hỗ trợ cơ quan chức năng.
            </p>
          </div>
          <Link
            to="/missing-persons"
            className="text-xs font-semibold text-blue-600 hover:underline"
          >
            Xem tất cả &rarr;
          </Link>
        </div>

        {loadingMissing && (
          <p className="py-6 text-center text-sm text-slate-500">
            Đang tải danh sách hồ sơ người mất tích...
          </p>
        )}

        {!loadingMissing && missingError && (
          <div className="rounded-lg border border-amber-200 bg-amber-50 p-3 text-xs text-amber-800">
            {missingError}
          </div>
        )}

        {!loadingMissing && !missingError && recentMissing.length === 0 && (
          <p className="rounded-lg border border-dashed border-slate-200 p-6 text-center text-sm text-slate-500">
            Chưa có hồ sơ người mất tích nào được hiển thị.
          </p>
        )}

        {!loadingMissing && !missingError && recentMissing.length > 0 && (
          <div className="divide-y divide-slate-100">
            {recentMissing.map((item) => {
              const badgeCls =
                MISSING_STATUS_BADGES[item.trangThai] ||
                'bg-slate-100 text-slate-700 border-slate-200';
              const statusText =
                item.nhanTrangThai || MISSING_STATUS_LABELS[item.trangThai] || item.trangThai;

              return (
                <div
                  key={item.maHoSoMatTich}
                  className="flex flex-col justify-between gap-2 py-3 sm:flex-row sm:items-center"
                >
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="font-semibold text-slate-900">{item.hoTen}</span>
                      <span className={`rounded-full border px-2.5 py-0.5 text-[11px] font-semibold ${badgeCls}`}>
                        {statusText}
                      </span>
                    </div>
                    <p className="mt-0.5 text-xs text-slate-500">
                      Nơi mất tích: {item.noiMatTich || 'Chưa cập nhật'}
                      {item.tuoiUocTinh != null ? ` · Khoảng ${item.tuoiUocTinh} tuổi` : ''}
                    </p>
                  </div>

                  <Link
                    to="/missing-persons"
                    className="text-xs font-semibold text-blue-600 hover:underline"
                  >
                    Xem chi tiết &rarr;
                  </Link>
                </div>
              );
            })}
          </div>
        )}
      </section>

      {/* Quy trình phối hợp dành cho người dân */}
      <section className="rounded-xl border border-slate-200 bg-slate-50 p-5">
        <h2 className="mb-3 text-sm font-semibold uppercase tracking-wider text-slate-600">
          Quy trình tiếp nhận &amp; xác minh
        </h2>
        <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
          <div className="rounded-lg bg-white p-4 border border-slate-200">
            <div className="text-xs font-bold text-blue-600">BƯỚC 1</div>
            <div className="mt-1 font-semibold text-slate-900">Gửi tin báo / Khai báo</div>
            <p className="mt-1 text-xs text-slate-500">
              Công dân cung cấp thông tin sự việc hoặc lập hồ sơ người thân mất tích kèm ảnh nhận dạng.
            </p>
          </div>
          <div className="rounded-lg bg-white p-4 border border-slate-200">
            <div className="text-xs font-bold text-blue-600">BƯỚC 2</div>
            <div className="mt-1 font-semibold text-slate-900">Tiếp nhận &amp; Đối sánh</div>
            <p className="mt-1 text-xs text-slate-500">
              Cán bộ công an xác minh tin báo, phân tích đặc điểm và thực hiện đối sánh hồ sơ.
            </p>
          </div>
          <div className="rounded-lg bg-white p-4 border border-slate-200">
            <div className="text-xs font-bold text-blue-600">BƯỚC 3</div>
            <div className="mt-1 font-semibold text-slate-900">Thông báo &amp; Bàn giao</div>
            <p className="mt-1 text-xs text-slate-500">
              Khi có kết quả xác minh chính xác, cơ quan chức năng sẽ liên hệ gia đình để làm thủ tục.
            </p>
          </div>
        </div>
      </section>
    </div>
  );
}
