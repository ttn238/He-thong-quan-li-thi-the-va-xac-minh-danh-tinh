import { useCallback, useEffect, useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import authHelper from '../../features/auth/authHelper';

export interface EmergencyReportPayload {
    maTinBao?: number;
    maTin?: string;
    tieuDe: string;
    diaDiem: string;
    latitude?: number;
    longitude?: number;
    distanceKm?: number;
    imageUrl?: string;
    thoiGianGui?: string;
}

/**
 * Thanh trạng thái ca trực + Overlay cảnh báo đỏ toàn màn hình (Wireframe 4.1 & 4.2)
 * kèm âm thanh khẩn cấp Web Audio API cho cán bộ trực ban.
 */
export default function EmergencyAlertOverlay() {
    const navigate = useNavigate();
    const user = authHelper.getCurrentUser();
    const [dutyActive, setDutyActive] = useState(false);
    const [alertData, setAlertData] = useState<EmergencyReportPayload | null>(null);
    const [countdownSec, setCountdownSec] = useState(45);
    const [ackBusy, setAckBusy] = useState(false);

    const audioCtxRef = useRef<AudioContext | null>(null);
    const sirenTimerRef = useRef<number | null>(null);

    const stopSiren = useCallback(() => {
        if (sirenTimerRef.current !== null) {
            window.clearInterval(sirenTimerRef.current);
            sirenTimerRef.current = null;
        }
    }, []);

    const playSirenPulse = useCallback(() => {
        const ctx = audioCtxRef.current;
        if (!ctx) return;
        if (ctx.state === 'suspended') {
            ctx.resume().catch(() => undefined);
        }
        const osc = ctx.createOscillator();
        const gain = ctx.createGain();
        osc.type = 'sawtooth';
        const now = ctx.currentTime;
        osc.frequency.setValueAtTime(720, now);
        osc.frequency.linearRampToValueAtTime(1120, now + 0.35);
        osc.frequency.linearRampToValueAtTime(720, now + 0.7);
        gain.gain.setValueAtTime(0.14, now);
        gain.gain.exponentialRampToValueAtTime(0.001, now + 0.75);
        osc.connect(gain);
        gain.connect(ctx.destination);
        osc.start(now);
        osc.stop(now + 0.76);
    }, []);

    const startSiren = useCallback(() => {
        stopSiren();
        playSirenPulse();
        sirenTimerRef.current = window.setInterval(playSirenPulse, 950);
    }, [playSirenPulse, stopSiren]);

    useEffect(() => {
        const onEmergency = (event: Event) => {
            const detail = (event as CustomEvent<EmergencyReportPayload>).detail;
            if (!detail) return;
            setAlertData(detail);
            setCountdownSec(45);
            if (dutyActive) {
                startSiren();
            }
        };
        window.addEventListener('emergency-report', onEmergency);
        return () => {
            window.removeEventListener('emergency-report', onEmergency);
            stopSiren();
        };
    }, [dutyActive, startSiren, stopSiren]);

    useEffect(() => {
        if (!alertData) return;
        const timer = window.setInterval(() => {
            setCountdownSec((prev) => (prev <= 1 ? 0 : prev - 1));
        }, 1000);
        return () => window.clearInterval(timer);
    }, [alertData]);

    function handleToggleDuty() {
        if (!dutyActive) {
            const AudioCtx =
                window.AudioContext ||
                (window as unknown as { webkitAudioContext: typeof AudioContext }).webkitAudioContext;
            if (AudioCtx && !audioCtxRef.current) {
                audioCtxRef.current = new AudioCtx();
            }
            if (audioCtxRef.current?.state === 'suspended') {
                audioCtxRef.current.resume().catch(() => undefined);
            }
            setDutyActive(true);
        } else {
            stopSiren();
            setDutyActive(false);
        }
    }

    function handleSimulateAlert() {
        const sample: EmergencyReportPayload = {
            maTin: 'TB-2412-0007',
            tieuDe: 'CẢNH BÁO KHẨN: TIN BÁO MỚI',
            diaDiem: '12 Nguyễn Huệ, P. Bến Nghé, Q.1',
            latitude: 10.7769,
            longitude: 106.7009,
            distanceKm: 0.8,
            thoiGianGui: new Date().toLocaleTimeString('vi-VN'),
        };
        setAlertData(sample);
        setCountdownSec(45);
        if (dutyActive) {
            startSiren();
        }
    }

    function handleAcknowledge() {
        setAckBusy(true);
        stopSiren();
        const targetId = alertData?.maTinBao;
        setAlertData(null);
        setAckBusy(false);
        if (targetId) {
            navigate(`/incidents/${targetId}`);
        } else {
            navigate('/incidents');
        }
    }

    function handleMarkSpam() {
        stopSiren();
        setAlertData(null);
    }

    return (
        <>
            {/* Thanh điều khiển ca trực (Noir / Industrial bar) */}
            <div className="mb-4 flex flex-wrap items-center justify-between gap-3 border border-[#1E1B17] bg-[#060605] px-4 py-2.5 text-[#F1EFEA]">
                <div className="flex items-center gap-2.5 text-xs noir-mono">
                    <span
                        className={`inline-block h-2.5 w-2.5 ${
                            dutyActive ? 'animate-pulse bg-[#4FAE90]' : 'bg-[#8C8473]'
                        }`}
                    />
                    <span>
                        {dutyActive
                            ? `TRỰC BAN SIGNALR · ${user?.tenVaiTro ?? 'CÁN BỘ'} (ÂM THANH ĐÃ MỞ KHÓA)`
                            : 'CHƯA BẬT CA TRỰC ÂM THANH — BẤM ĐỂ MỞ KHÓA CÒI CẢNH BÁO'}
                    </span>
                </div>

                <div className="flex items-center gap-2">
                    <button
                        type="button"
                        onClick={handleToggleDuty}
                        className={`px-3 py-1.5 text-xs noir-mono font-bold uppercase transition ${
                            dutyActive
                                ? 'border border-[#4FAE90] bg-[#4F817A]/20 text-[#4FAE90]'
                                : 'bg-[#B72C32] text-[#F1EFEA] noir-glow-red'
                        }`}
                    >
                        {dutyActive ? '■ ĐANG TRỰC CA (TẮT CÒI)' : '▶ BẮT ĐẦU CA TRỰC / BẬT CÒI'}
                    </button>
                    {dutyActive && (
                        <button
                            type="button"
                            onClick={handleSimulateAlert}
                            className="border border-[#C49A45] bg-[#151310] px-3 py-1.5 text-xs noir-mono uppercase text-[#CA9A4E] hover:bg-[#1E1B17]"
                        >
                            TEST CẢNH BÁO ĐỎ
                        </button>
                    )}
                </div>
            </div>

            {/* Overlay đỏ toàn màn hình (Wireframe 4.2) */}
            {alertData && (
                <div
                    role="alertdialog"
                    aria-modal="true"
                    className="noir-scanlines fixed inset-0 z-50 overflow-y-auto bg-[#8f1d22] p-4 sm:p-8 text-[#F1EFEA]"
                >
                    <div className="mx-auto max-w-5xl space-y-5">
                        {/* Header tags */}
                        <div className="flex flex-wrap items-center justify-between gap-2 text-xs noir-mono">
                            <span className="border border-[#2A2620] bg-[#060605] px-3 py-1 font-bold uppercase">
                                EMERGENCYREPORT · UNIT_{user?.donVi ? 'ONLINE' : 'BN01'}
                            </span>
                            <span className="border border-[#2A2620] bg-[#060605] px-3 py-1 font-bold uppercase text-[#F1EFEA]">
                                <span className="text-[#B72C32]">■</span> ÂM THANH KHẨN CẤP: ĐANG PHÁT
                            </span>
                        </div>

                        <div>
                            <h2 className="text-3xl sm:text-5xl font-extrabold uppercase tracking-tight text-[#F1EFEA]">
                                CẢNH BÁO KHẨN: TIN BÁO MỚI
                            </h2>
                            <p className="mt-1 text-sm text-[#F1EFEA]/90">
                                Đồn công an hiện tại là đồn gần nhất đang có cán bộ trực.
                            </p>
                        </div>

                        {/* Two-column dossier grid */}
                        <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
                            {/* Left: Scene photo frame */}
                            <div className="dossier-panel flex min-h-[260px] items-center justify-center p-4">
                                {alertData.imageUrl ? (
                                    <img
                                        src={alertData.imageUrl}
                                        alt="Ảnh hiện trường khẩn cấp"
                                        className="max-h-72 w-full object-cover"
                                    />
                                ) : (
                                    <div className="border border-[#2A2620] bg-[#0C0B0A] px-5 py-3 text-center text-xs noir-mono text-[#968D7E]">
                                        ẢNH HIỆN TRƯỜNG
                                        <br />
                                        PRIVATE STORAGE · PRESIGNED URL
                                    </div>
                                )}
                            </div>

                            {/* Right: Dossier key-value table */}
                            <div className="dossier-panel p-5 flex flex-col justify-between">
                                <div>
                                    <div className="flex items-center justify-between border-b border-[#1E1B17] pb-2.5 text-xs noir-mono">
                                        <span className="text-[#968D7E]">THÔNG TIN TIN BÁO</span>
                                        <span className="text-[#F1EFEA] font-bold">
                                            {alertData.maTin || 'TB-KHAN'}
                                        </span>
                                    </div>

                                    <dl className="mt-3 divide-y divide-[#1E1B17] text-xs noir-mono">
                                        <div className="flex justify-between py-2">
                                            <dt className="text-[#968D7E]">GỬI LÚC</dt>
                                            <dd className="text-[#F1EFEA]">{alertData.thoiGianGui || 'Vừa xong'}</dd>
                                        </div>
                                        <div className="flex justify-between py-2">
                                            <dt className="text-[#968D7E]">TỌA ĐỘ</dt>
                                            <dd className="text-[#F1EFEA]">
                                                {alertData.latitude ?? '10.77690'} · {alertData.longitude ?? '106.70090'}
                                            </dd>
                                        </div>
                                        <div className="flex justify-between gap-4 py-2">
                                            <dt className="shrink-0 text-[#968D7E]">ĐỊA CHỈ</dt>
                                            <dd className="text-right text-[#F1EFEA]">{alertData.diaDiem}</dd>
                                        </div>
                                        <div className="flex justify-between py-2">
                                            <dt className="text-[#968D7E]">CÁCH ĐỒN</dt>
                                            <dd className="text-[#F1EFEA]">
                                                {alertData.distanceKm != null
                                                    ? `${alertData.distanceKm.toFixed(1)} km (Haversine)`
                                                    : 'Đồn gần nhất'}
                                            </dd>
                                        </div>
                                        <div className="flex justify-between py-2">
                                            <dt className="text-[#968D7E]">NGƯỜI GỬI</dt>
                                            <dd className="text-[#4FAE90]">NGUOI_DAN đã xác thực</dd>
                                        </div>
                                    </dl>
                                </div>

                                <div className="mt-4 border-t border-[#1E1B17] pt-3">
                                    <div className="flex items-center justify-between text-xs noir-mono">
                                        <span className="text-[#968D7E]">TỰ CHUYỂN TIẾP SAU</span>
                                        <span className="text-lg font-bold text-[#F1EFEA]">
                                            00:{countdownSec.toString().padStart(2, '0')}
                                        </span>
                                    </div>
                                    <div className="mt-2 h-1.5 w-full bg-[#1E1B17]">
                                        <div
                                            className="h-full bg-[#B72C32] transition-all"
                                            style={{ width: `${(countdownSec / 45) * 100}%` }}
                                        />
                                    </div>
                                    <p className="mt-2 text-[11px] noir-mono text-[#968D7E]">
                                        Hết giờ: chuyển đồn gần thứ 2, sau đó cấp chỉ huy CONG_AN_DUYET.
                                    </p>
                                </div>
                            </div>
                        </div>

                        {/* Action Buttons */}
                        <div className="grid grid-cols-1 gap-3 sm:grid-cols-3">
                            <button
                                type="button"
                                disabled={ackBusy}
                                onClick={handleAcknowledge}
                                className="sm:col-span-2 bg-[#F1EFEA] hover:bg-white py-3.5 text-sm noir-mono font-extrabold uppercase tracking-widest text-[#060605]"
                            >
                                TIẾP NHẬN XỬ LÝ
                            </button>
                            <button
                                type="button"
                                onClick={handleMarkSpam}
                                className="border border-[#2A2620] bg-[#060605] hover:bg-[#151310] py-3.5 text-xs noir-mono font-bold uppercase tracking-wider text-[#F1EFEA]"
                            >
                                ĐÁNH DẤU TIN GIẢ
                            </button>
                        </div>

                        {/* Dashed Gold/Brass Audit Note */}
                        <div className="dossier-dashed bg-[#060605]/85 p-3 text-xs noir-mono text-[#CA9A4E]">
                            <strong>GHI VẾT ·</strong> Còi phát liên tục cho đến khi bấm Tiếp nhận. Mọi mốc (tin gửi, đồn nhận, người tiếp nhận) ghi vào NhatKyHeThong. Đánh dấu tin giả sẽ khóa tài khoản vi phạm.
                        </div>
                    </div>
                </div>
            )}
        </>
    );
}
