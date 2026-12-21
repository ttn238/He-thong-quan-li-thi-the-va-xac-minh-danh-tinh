import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import EmergencySosButton from '../../components/common/EmergencySosButton';
import { useAuth } from '../../hooks/useAuth';
import missingPersonService from '../../services/missingPersonService';
import incidentService from '../../services/incidentService';
import { MISSING_STATUS_LABELS, type MissingPerson } from '../../types/MissingPerson';
import type { IncidentPriority } from '../../types/Incident';
import { offlineIncidentQueue, type OfflineIncidentDraft } from '../../utils/offlineIncidentQueue';

interface BeforeInstallPromptEvent extends Event {
  prompt: () => Promise<void>;
  userChoice: Promise<{ outcome: 'accepted' | 'dismissed' }>;
}

export default function CitizenDashboard() {
  const { user } = useAuth();
  const [recentMissing, setRecentMissing] = useState<MissingPerson[]>([]);
  const [loadingMissing, setLoadingMissing] = useState(false);
  const [missingError, setMissingError] = useState<string | null>(null);
  const [installEvent, setInstallEvent] = useState<BeforeInstallPromptEvent | null>(null);
  const [pendingOffline, setPendingOffline] = useState<OfflineIncidentDraft[]>([]);
  const [syncingOffline, setSyncingOffline] = useState(false);
  const [syncMsg, setSyncMsg] = useState<string | null>(null);

  useEffect(() => {
    const onPrompt = (e: Event) => {
      e.preventDefault();
      setInstallEvent(e as BeforeInstallPromptEvent);
    };
    window.addEventListener('beforeinstallprompt', onPrompt);
    return () => window.removeEventListener('beforeinstallprompt', onPrompt);
  }, []);

  useEffect(() => {
    offlineIncidentQueue.getAll().then(setPendingOffline).catch(() => undefined);
  }, []);

  useEffect(() => {
    if (!user) {
      setRecentMissing([]);
      setLoadingMissing(false);
      return;
    }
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
  }, [user]);

  async function handleInstallPwa() {
    if (!installEvent) return;
    await installEvent.prompt();
    await installEvent.userChoice;
    setInstallEvent(null);
  }

  async function syncOfflineQueue() {
    if (pendingOffline.length === 0) return;
    setSyncingOffline(true);
    setSyncMsg(null);
    let sent = 0;
    for (const item of pendingOffline) {
      try {
        const files = item.files.map((f) => new File([f.buffer], f.name, { type: f.type }));
        await incidentService.submitIncident(
          {
            maLoaiTinBao: item.maLoaiTinBao,
            tieuDe: item.tieuDe,
            noiDung: item.noiDung,
            thoiGianXayRa: item.thoiGianXayRa,
            diaDiem: item.diaDiem,
            mucDoUuTien: item.mucDoUuTien as IncidentPriority,
            anDanh: item.anDanh,
            hoTenNguoiBao: item.hoTenNguoiBao,
            soDienThoaiNguoiBao: item.soDienThoaiNguoiBao,
          },
          files
        );
        await offlineIncidentQueue.remove(item.id);
        sent++;
      } catch {
        // Keep in queue if still offline
      }
    }
    const remaining = await offlineIncidentQueue.getAll();
    setPendingOffline(remaining);
    setSyncingOffline(false);
    setSyncMsg(
      sent > 0
        ? `Đã đồng bộ ${sent} tin báo tạm và xóa bộ nhớ tạm.`
        : 'Chưa thể đồng bộ. Kiểm tra lại kết nối mạng.'
    );
  }

  return (
    <div className="space-y-5">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <h1 className="text-2xl sm:text-3xl font-extrabold uppercase tracking-tight text-[var(--noir-text)]">
          CỔNG CÔNG DÂN
        </h1>
        {!user && (
          <Link
            to="/login"
            className="border border-[var(--noir-border-hover)] bg-[var(--noir-raised)] px-3 py-1.5 text-xs noir-mono font-bold uppercase text-[var(--noir-text)] hover:border-[var(--noir-accent)]"
          >
            ĐĂNG NHẬP TÀI KHOẢN
          </Link>
        )}
      </div>

      {/* Nút KHẨN CẤP 1-chạm (GPS + Camera + 113/115) ngay vùng nhìn đầu tiên */}
      <EmergencySosButton />

      {/* Nút BÁO TIN / CHỤP NHANH nổi bật + 2 nút nghiệp vụ chính */}
      <section className="grid grid-cols-1 gap-3 sm:grid-cols-3">
        <Link
          to="/incidents/report?mode=quick"
          className="sm:col-span-3 dossier-panel dossier-corners noir-glow-red p-5 sm:p-6 transition hover:bg-[var(--noir-raised)] flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3"
        >
          <div>
            <div className="inline-block border border-[var(--noir-accent)] px-2.5 py-0.5 text-[11px] noir-mono font-bold uppercase tracking-widest text-[var(--noir-accent)]">
              CHỤP NHANH HIỆN TRƯỜNG
            </div>
            <div className="mt-2 text-xl sm:text-2xl font-extrabold uppercase tracking-wide text-[var(--noir-text)]">
              BÁO TIN / CHỤP NHANH HIỆN TRƯỜNG
            </div>
            <div className="mt-1 text-xs noir-mono text-[var(--noir-muted)]">
              1–2 CHẠM · CHỤP ẢNH CAMERA · TỰ ĐỊNH VỊ GPS
            </div>
          </div>
          <span className="shrink-0 bg-[var(--noir-accent)] px-5 py-3 text-center text-xs noir-mono font-bold uppercase tracking-wider text-white">
            MỞ CHỤP NHANH &rarr;
          </span>
        </Link>

        <Link
          to="/incidents/report"
          className="dossier-panel p-5 transition hover:border-[var(--noir-accent)] hover:bg-[var(--noir-raised)]"
        >
          <div className="text-[11px] noir-mono font-bold uppercase tracking-widest text-[var(--noir-accent)]">
            01 / HIỆN TRƯỜNG
          </div>
          <div className="mt-1.5 text-lg font-extrabold uppercase text-[var(--noir-text)]">
            BÁO TIN HIỆN TRƯỜNG
          </div>
          <div className="mt-2 text-xs noir-mono text-[var(--noir-muted)]">
            Gửi tin báo chi tiết kèm vị trí GPS
          </div>
        </Link>

        <Link
          to="/missing-persons"
          className="dossier-panel p-5 transition hover:border-[var(--noir-green)] hover:bg-[var(--noir-raised)]"
        >
          <div className="text-[11px] noir-mono font-bold uppercase tracking-widest text-[var(--noir-green)]">
            02 / KHAI BÁO
          </div>
          <div className="mt-1.5 text-lg font-extrabold uppercase text-[var(--noir-text)]">
            BÁO NGƯỜI MẤT TÍCH
          </div>
          <div className="mt-2 text-xs noir-mono text-[var(--noir-muted)]">
            Tạo &amp; theo dõi hồ sơ người thân
          </div>
        </Link>

        <Link
          to="/incidents/track"
          className="dossier-panel p-5 transition hover:border-[var(--noir-brass)] hover:bg-[var(--noir-raised)]"
        >
          <div className="text-[11px] noir-mono font-bold uppercase tracking-widest text-[var(--noir-brass)]">
            03 / TRA CỨU
          </div>
          <div className="mt-1.5 text-lg font-extrabold uppercase text-[var(--noir-text)]">
            TRA CỨU HỒ SƠ
          </div>
          <div className="mt-2 text-xs noir-mono text-[var(--noir-muted)]">
            Tra cứu tiến trình bằng mã tin / SĐT
          </div>
        </Link>
      </section>

        {/* Banner Cài PWA (Dashed Brass Box - Wireframe 3.1) */}
        {installEvent && (
          <section className="dossier-dashed flex items-center justify-between gap-4 p-4">
            <div>
              <div className="text-xs noir-mono font-bold uppercase text-[#CA9A4E]">
                CÀI NHƯ ỨNG DỤNG
              </div>
              <p className="mt-1 text-xs text-[#968D7E]">
                Thêm vào màn hình chính để mở toàn màn hình không thanh địa chỉ.
              </p>
            </div>
            <button
              type="button"
              onClick={handleInstallPwa}
              className="shrink-0 border border-[#C49A45] bg-[#151310] px-4 py-2 text-xs noir-mono font-bold uppercase text-[#F1EFEA] hover:bg-[#1E1B17]"
            >
              CÀI ĐẶT
            </button>
          </section>
        )}

        {/* Hàng đợi Offline (Wireframe 3.4) */}
        {(pendingOffline.length > 0 || syncMsg) && (
          <section className="dossier-panel border-[#C49A45] p-4 flex flex-col sm:flex-row sm:items-center justify-between gap-3">
            <div className="text-xs noir-mono text-[#CA9A4E]">
              <strong>HÀNG ĐỢI NGOẠI TUYẾN (INDEXEDDB):</strong>{' '}
              {syncMsg || `Có ${pendingOffline.length} tin báo chụp nhanh đang chờ mạng để gửi.`}
            </div>
            {pendingOffline.length > 0 && (
              <button
                type="button"
                disabled={syncingOffline}
                onClick={syncOfflineQueue}
                className="shrink-0 bg-[#C49A45] px-4 py-2 text-xs noir-mono font-bold uppercase text-[#060605]"
              >
                {syncingOffline ? 'ĐANG ĐỒNG BỘ...' : 'GỬI NGAY'}
              </button>
            )}
          </section>
        )}

        {/* Hồ sơ người mất tích gần đây */}
        <section className="space-y-3">
          <div className="flex items-center justify-between">
            <span className="text-xs noir-mono uppercase tracking-widest text-[var(--noir-muted)]">
              HỒ SƠ NGƯỜI MẤT TÍCH GẦN ĐÂY
            </span>
            <Link
              to="/missing-persons"
              className="border border-[var(--noir-border-hover)] px-2.5 py-1 text-[11px] noir-mono font-bold uppercase text-[var(--noir-text)] hover:border-[var(--noir-accent)]"
            >
              XEM TẤT CẢ
            </Link>
          </div>

          {loadingMissing && (
            <div className="dossier-panel p-5 text-xs noir-mono text-[var(--noir-muted)]">
              &gt; ĐANG TẢI DỮ LIỆU HỒ SƠ...
            </div>
          )}

          {!loadingMissing && missingError && (
            <div className="border border-[#B72C32] bg-[#B72C32]/15 p-3 text-xs noir-mono font-semibold text-[var(--noir-text)]">
              [ERR] {missingError}
            </div>
          )}

          {!loadingMissing && !missingError && recentMissing.length === 0 && (
            <div className="dossier-panel p-5 text-xs noir-mono text-[#8C8473]">
              CHƯA CÓ HỒ SƠ NGƯỜI MẤT TÍCH NÀO ĐƯỢC HIỂN THỊ.
            </div>
          )}

          {!loadingMissing && !missingError && recentMissing.length > 0 && (
            <div className="space-y-2.5">
              {recentMissing.map((item) => {
                const statusText =
                  MISSING_STATUS_LABELS[item.trangThai] || item.nhanTrangThai || item.trangThai;
                return (
                  <Link
                    key={item.maHoSoMatTich}
                    to="/missing-persons"
                    className="dossier-panel flex items-center justify-between gap-4 p-4 transition hover:border-[#2A2620]"
                  >
                    <div>
                      <div className="font-bold text-[#F1EFEA]">{item.hoTen}</div>
                      <div className="mt-1 text-xs noir-mono text-[#968D7E]">
                        {item.noiMatTich || 'Chưa cập nhật'}
                        {item.tuoiUocTinh != null ? ` · ~${item.tuoiUocTinh} tuổi` : ''}
                      </div>
                    </div>
                    <span className="shrink-0 border border-[#4FAE90] px-3 py-1 text-[11px] noir-mono font-bold uppercase text-[#4FAE90]">
                      {statusText}
                    </span>
                  </Link>
                );
              })}
            </div>
          )}
        </section>
    </div>
  );
}
