import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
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

  if (!user) return null;

  return (
    <div className="space-y-6">
      <h1 className="text-3xl font-extrabold uppercase tracking-tight text-[#F1EFEA]">TRANG CHỦ</h1>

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

        {/* Giant Quick Capture + Emergency CTA (Wireframe 3.1) */}
        <div className="grid grid-cols-1 gap-3 sm:grid-cols-3">
          <Link
            to="/incidents/report?mode=quick"
            className="sm:col-span-2 dossier-panel dossier-corners noir-glow-red block p-7 sm:p-9 text-center transition hover:bg-[var(--noir-raised)]"
          >
            <div className="mx-auto mb-3 inline-block border border-[var(--noir-accent)] px-3 py-1 text-[11px] noir-mono font-bold uppercase tracking-widest text-[var(--noir-accent)]">
              CHỤP NHANH HIỆN TRƯỜNG
            </div>
            <div className="text-2xl sm:text-3xl font-extrabold uppercase tracking-wide text-[var(--noir-text)]">
              BÁO TIN / CHỤP NHANH
            </div>
            <div className="mt-2 text-xs noir-mono uppercase tracking-widest text-[var(--noir-muted)]">
              1–2 CHẠM · TỰ ĐỊNH VỊ GPS
            </div>
          </Link>

          <div className="dossier-panel border-[#B72C32] p-5 flex flex-col justify-between gap-3">
            <div>
              <div className="text-[11px] noir-mono font-bold uppercase tracking-widest text-[#B72C32]">
                KHẨN CẤP
              </div>
              <div className="mt-1 text-lg font-extrabold uppercase text-[var(--noir-text)]">
                BÁO KHẨN CẤP
              </div>
              <p className="mt-1 text-xs text-[var(--noir-muted)]">
                Gửi tin khẩn kèm GPS tới đồn công an gần nhất hoặc gọi 113 ngay.
              </p>
            </div>
            <div className="space-y-2">
              <Link
                to="/incidents/report?mode=quick"
                className="block w-full bg-[#B72C32] py-2.5 text-center text-xs noir-mono font-bold uppercase tracking-wider text-[#F5F3EE] noir-glow-red"
              >
                GỬI TIN KHẨN NGAY
              </Link>
              <a
                href="tel:113"
                className="block w-full border border-[#B72C32] bg-[var(--noir-raised)] py-2 text-center text-xs noir-mono font-bold uppercase tracking-wider text-[#B72C32]"
              >
                GỌI TỔNG ĐÀI 113
              </a>
            </div>
          </div>
        </div>

        {/* Quick Links (Phạm vi OWN) */}
        <section className="grid grid-cols-1 gap-3 sm:grid-cols-3">
          <Link
            to="/incidents/track"
            className="dossier-panel p-4 transition hover:border-[var(--noir-accent)]"
          >
            <div className="text-[11px] noir-mono text-[var(--noir-muted)]">01 / TRA CỨU</div>
            <div className="mt-1 font-bold uppercase text-[var(--noir-text)]">TIN BÁO CỦA TÔI (OWN)</div>
            <div className="mt-2 text-xs noir-mono font-semibold text-[var(--noir-accent)]">MỞ TRA CỨU &rarr;</div>
          </Link>

          <Link
            to="/missing-persons"
            className="dossier-panel p-4 transition hover:border-[var(--noir-green)]"
          >
            <div className="text-[11px] noir-mono text-[var(--noir-muted)]">02 / KHAI BÁO</div>
            <div className="mt-1 font-bold uppercase text-[var(--noir-text)]">NGƯỜI MẤT TÍCH</div>
            <div className="mt-2 text-xs noir-mono font-semibold text-[var(--noir-green)]">MỞ HỒ SƠ &rarr;</div>
          </Link>

          <Link
            to="/change-password"
            className="dossier-panel p-4 transition hover:border-[var(--noir-brass)]"
          >
            <div className="text-[11px] noir-mono text-[var(--noir-muted)]">03 / BẢO MẬT</div>
            <div className="mt-1 font-bold uppercase text-[var(--noir-text)]">ĐỔI MẬT KHẨU</div>
            <div className="mt-2 text-xs noir-mono font-semibold text-[var(--noir-brass)]">CÀI ĐẶT &rarr;</div>
          </Link>
        </section>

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
                  item.nhanTrangThai || MISSING_STATUS_LABELS[item.trangThai] || item.trangThai;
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
