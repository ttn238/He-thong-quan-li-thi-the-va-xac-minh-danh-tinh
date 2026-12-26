import { useRef, useState } from 'react';
import { Link } from 'react-router-dom';
import incidentService from '../../services/incidentService';
import type { SubmitIncidentResult } from '../../types/Incident';

interface EmergencySosButtonProps {
  compact?: boolean;
}

export default function EmergencySosButton({ compact = false }: EmergencySosButtonProps) {
  const cameraInputRef = useRef<HTMLInputElement>(null);
  const [open, setOpen] = useState(false);
  const [gpsLoading, setGpsLoading] = useState(false);
  const [coords, setCoords] = useState<{ lat: number; lng: number } | null>(null);
  const [address, setAddress] = useState('');
  const [gpsStatus, setGpsStatus] = useState('');
  const [note, setNote] = useState('');
  const [phone, setPhone] = useState('');
  const [photos, setPhotos] = useState<File[]>([]);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [result, setResult] = useState<SubmitIncidentResult | null>(null);

  function acquireGps() {
    if (!('geolocation' in navigator)) {
      setGpsStatus('Trình duyệt không hỗ trợ GPS. Hệ thống sẽ định tuyến mặc định.');
      return;
    }
    setGpsLoading(true);
    setGpsStatus('Đang lấy tọa độ GPS khẩn cấp...');
    navigator.geolocation.getCurrentPosition(
      (pos) => {
        const lat = Number(pos.coords.latitude.toFixed(6));
        const lng = Number(pos.coords.longitude.toFixed(6));
        setCoords({ lat, lng });
        setAddress((prev) => prev || `Vị trí GPS: ${lat}, ${lng}`);
        setGpsStatus(`Đã định vị GPS: ${lat}, ${lng}`);
        setGpsLoading(false);
      },
      () => {
        setGpsStatus('Không thể lấy GPS tự động. Bạn vẫn có thể chụp ảnh và gửi ngay.');
        setGpsLoading(false);
      },
      { enableHighAccuracy: true, timeout: 8000, maximumAge: 0 }
    );
  }

  function handleOpenSos() {
    setOpen(true);
    setError(null);
    setResult(null);
    acquireGps();
  }

  function handlePhotoSelected(e: React.ChangeEvent<HTMLInputElement>) {
    const selected = Array.from(e.target.files ?? []);
    if (selected.length > 0) {
      setPhotos((prev) => [...prev, ...selected].slice(0, 5));
    }
    e.target.value = '';
  }

  async function handleSendEmergency() {
    setSubmitting(true);
    setError(null);
    try {
      const res = await incidentService.submitEmergency(
        {
          lat: coords?.lat ?? null,
          lng: coords?.lng ?? null,
          diaDiem: address.trim() || undefined,
          noiDung: note.trim() || undefined,
          soDienThoaiNguoiBao: phone.trim() || undefined,
        },
        photos
      );
      setResult(res);
      setPhotos([]);
    } catch (err: any) {
      setError(err?.message || 'Không gửi được tín hiệu khẩn cấp. Hãy gọi 113 / 115 ngay.');
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <>
      <div className={`dossier-panel border-2 border-[#B72C32] bg-[#B72C32]/10 ${compact ? 'p-4' : 'p-5 sm:p-6'} noir-glow-red`}>
        <div className={`flex flex-col gap-3 ${compact ? '' : 'md:flex-row md:items-center md:justify-between'}`}>
          <div className="min-w-0">
            <div className="inline-flex items-center gap-2 border border-[#B72C32] bg-[#B72C32] px-2.5 py-0.5 text-[11px] noir-mono font-bold uppercase tracking-widest text-white">
              SOS · KHẨN CẤP 1-CHẠM
            </div>
            <h2 className={`mt-2 font-extrabold uppercase tracking-wide text-[var(--noir-text)] ${compact ? 'text-base sm:text-lg' : 'text-lg sm:text-xl'}`}>
              BÁO KHẨN CẤP NGAY (KHÔNG CẦN ĐĂNG NHẬP)
            </h2>
            <p className="mt-1 text-xs text-[var(--noir-muted)]">
              Tự động lấy GPS, mở camera chụp tại chỗ, định tuyến tới cơ quan gần nhất &amp; gọi nhanh 113 / 115.
            </p>
          </div>

          <div className={`flex flex-col gap-2 shrink-0 ${compact ? 'w-full sm:flex-row' : 'sm:flex-row'}`}>
            <button
              type="button"
              onClick={handleOpenSos}
              className={`${compact ? 'flex-1' : 'w-full sm:w-auto'} bg-[#B72C32] hover:bg-[#9c2328] px-4 py-2.5 text-xs sm:text-sm noir-mono font-extrabold uppercase tracking-wider text-white shadow-lg transition`}
            >
              KHẨN CẤP (GPS + CAMERA)
            </button>
            <div className="grid grid-cols-2 sm:flex gap-2">
              <a
                href="tel:113"
                className="flex items-center justify-center border border-[#B72C32] bg-[var(--noir-surface)] px-3.5 py-2.5 text-xs noir-mono font-bold uppercase text-[#B72C32] hover:bg-[#B72C32]/15"
              >
                GỌI 113
              </a>
              <a
                href="tel:115"
                className="flex items-center justify-center border border-[#B72C32] bg-[var(--noir-surface)] px-3.5 py-2.5 text-xs noir-mono font-bold uppercase text-[#B72C32] hover:bg-[#B72C32]/15"
              >
                GỌI 115
              </a>
            </div>
          </div>
        </div>
      </div>

      {open && (
        <div className="fixed inset-0 z-50 flex items-start sm:items-center justify-center bg-black/75 p-3 sm:p-4 overflow-y-auto" role="dialog" aria-modal="true" aria-label="Gửi tin báo khẩn cấp">
          <div className="dossier-panel dossier-corners w-full max-w-lg my-auto max-h-[calc(100vh-1.5rem)] sm:max-h-[calc(100vh-2rem)] flex flex-col bg-[var(--noir-surface)]">
            <div className="flex items-start justify-between gap-3 border-b border-[var(--noir-border)] px-4 py-3 sm:px-5 sm:py-4 shrink-0">
              <div>
                <div className="text-[11px] noir-mono font-bold uppercase tracking-widest text-[#B72C32]">
                  KÊNH KHẨN CẤP CÔNG KHAI
                </div>
                <h3 className="mt-1 text-base sm:text-lg font-extrabold uppercase text-[var(--noir-text)]">
                  GỬI TIN KHẨN CẤP + GPS + ẢNH
                </h3>
              </div>
              <button
                type="button"
                onClick={() => setOpen(false)}
                className="border border-[var(--noir-border-hover)] bg-[var(--noir-raised)] px-2.5 py-1 text-xs noir-mono font-bold text-[var(--noir-text)] hover:border-[#B72C32] hover:bg-[#B72C32]/15 shrink-0"
              >
                ĐÓNG
              </button>
            </div>

            <div className="overflow-y-auto overflow-x-hidden px-4 py-3 sm:px-5 sm:py-4 space-y-3">

            <div className="grid grid-cols-2 gap-2">
              <a
                href="tel:113"
                className="block border border-[#B72C32] bg-[#B72C32] py-2.5 text-center text-xs noir-mono font-bold uppercase text-white"
              >
                GỌI CÔNG AN 113
              </a>
              <a
                href="tel:115"
                className="block border border-[#B72C32] bg-[var(--noir-raised)] py-2.5 text-center text-xs noir-mono font-bold uppercase text-[#B72C32]"
              >
                GỌI CẤP CỨU 115
              </a>
            </div>

            <div className="border border-[var(--noir-border)] bg-[var(--noir-raised)] p-3 text-xs noir-mono">
              <div className="flex items-center justify-between gap-2">
                <span className="font-bold text-[var(--noir-brass)]">TỌA ĐỘ GPS HIỆN TẠI</span>
                <button
                  type="button"
                  onClick={acquireGps}
                  disabled={gpsLoading}
                  className="border border-[var(--noir-border-hover)] bg-[var(--noir-surface)] px-2.5 py-1 text-[11px] font-bold text-[var(--noir-text)] hover:border-[var(--noir-brass)] hover:text-[var(--noir-brass)] disabled:opacity-60 shrink-0"
                >
                  {gpsLoading ? 'ĐANG LẤY...' : 'LẤY LẠI GPS'}
                </button>
              </div>
              <p className="mt-1 text-[var(--noir-muted)]">{gpsStatus || 'Chưa có tọa độ GPS'}</p>
            </div>

            {result ? (
              <div className="space-y-3 border border-[var(--noir-green)] bg-[var(--noir-green)]/10 p-4 text-xs noir-mono">
                <div className="text-sm font-bold text-[var(--noir-green)]">
                  ĐÃ GỬI TIN KHẨN CẤP THÀNH CÔNG
                </div>
                <p className="text-[var(--noir-text)]">{result.thongBao}</p>
                <div className="text-[var(--noir-brass)]">
                  Mã tra cứu: <strong>{result.maTin}</strong>
                  {(result.coQuanTiepNhan?.tenDonVi || result.coQuanTiepNhan?.tenCoQuan || result.coQuanGanNhat)
                    ? ` · Cơ quan tiếp nhận: ${result.coQuanTiepNhan?.tenDonVi || result.coQuanTiepNhan?.tenCoQuan || result.coQuanGanNhat}`
                    : ''}
                </div>
                <div className="flex flex-wrap gap-2 pt-1">
                  <Link
                    to={`/incidents/track?code=${encodeURIComponent(result.maTin)}`}
                    onClick={() => setOpen(false)}
                    className="bg-[var(--noir-green)] px-3 py-2 text-xs font-bold uppercase text-[#060605]"
                  >
                    THEO DÕI TIN BÁO
                  </Link>
                  <button
                    type="button"
                    onClick={() => setOpen(false)}
                    className="border border-[var(--noir-border-hover)] bg-[var(--noir-raised)] px-3 py-2 text-xs font-bold uppercase text-[var(--noir-text)] hover:bg-[var(--noir-surface)]"
                  >
                    ĐÓNG
                  </button>
                </div>
              </div>
            ) : (
              <div className="space-y-3">
                <div>
                  <label className="block text-xs noir-mono font-bold uppercase text-[var(--noir-muted)] mb-1">
                    Chụp ảnh tại chỗ (Camera)
                  </label>
                  <input
                    ref={cameraInputRef}
                    type="file"
                    accept="image/*"
                    capture="environment"
                    multiple
                    onChange={handlePhotoSelected}
                    className="hidden"
                  />
                  <div className="flex flex-wrap items-center gap-2">
                    <button
                      type="button"
                      onClick={() => cameraInputRef.current?.click()}
                      className="border border-[var(--noir-brass)] bg-[var(--noir-raised)] px-3.5 py-2 text-xs noir-mono font-bold uppercase text-[var(--noir-brass)]"
                    >
                      MỞ CAMERA CHỤP ẢNH ({photos.length}/5)
                    </button>
                    {photos.length > 0 && (
                      <span className="text-xs text-[var(--noir-green)]">
                        Đã chọn {photos.length} ảnh
                      </span>
                    )}
                  </div>
                </div>

                <div>
                  <label className="block text-xs noir-mono font-bold uppercase text-[var(--noir-muted)] mb-1">
                    Địa điểm bổ sung (tùy chọn)
                  </label>
                  <input
                    type="text"
                    value={address}
                    onChange={(e) => setAddress(e.target.value)}
                    placeholder="Số nhà, đường, phường/xã..."
                    className="w-full border border-[var(--noir-border-hover)] bg-[var(--noir-bg)] px-3 py-2 text-sm text-[var(--noir-text)]"
                  />
                </div>

                <div>
                  <label className="block text-xs noir-mono font-bold uppercase text-[var(--noir-muted)] mb-1">
                    Mô tả nhanh tình huống (tùy chọn)
                  </label>
                  <textarea
                    rows={2}
                    value={note}
                    onChange={(e) => setNote(e.target.value)}
                    placeholder="VD: Phát hiện tai nạn / trường hợp cần hỗ trợ gấp..."
                    className="w-full border border-[var(--noir-border-hover)] bg-[var(--noir-bg)] px-3 py-2 text-sm text-[var(--noir-text)]"
                  />
                </div>

                <div>
                  <label className="block text-xs noir-mono font-bold uppercase text-[var(--noir-muted)] mb-1">
                    Số điện thoại liên hệ (tùy chọn)
                  </label>
                  <input
                    type="tel"
                    value={phone}
                    onChange={(e) => setPhone(e.target.value)}
                    placeholder="Để trống nếu gửi ẩn danh"
                    className="w-full border border-[var(--noir-border-hover)] bg-[var(--noir-bg)] px-3 py-2 text-sm text-[var(--noir-text)]"
                  />
                </div>

                {error && (
                  <div className="border border-[#B72C32] bg-[#B72C32]/15 p-2.5 text-xs text-[var(--noir-text)]">
                    {error}
                  </div>
                )}

                <button
                  type="button"
                  disabled={submitting}
                  onClick={() => void handleSendEmergency()}
                  className="w-full bg-[#B72C32] py-3 text-sm noir-mono font-extrabold uppercase tracking-wider text-white disabled:opacity-60"
                >
                  {submitting ? 'ĐANG GỬI TÍN HIỆU KHẨN CẤP...' : 'GỬI TIN KHẨN CẤP NGAY'}
                </button>
              </div>
            )}
            </div>
          </div>
        </div>
      )}
    </>
  );
}
