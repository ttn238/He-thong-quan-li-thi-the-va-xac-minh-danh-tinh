import { useEffect, useState, type FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import ThemeSwitcher from '../../components/common/ThemeSwitcher';
import { ApiError } from '../../services/api';
import { authService } from '../../services/authService';

const LAST_USER = 'qltldt.lastUser';
const GENERIC_LOGIN_ERROR = 'Thông tin đăng nhập hoặc mật khẩu không chính xác';
const CITIZEN_UNIT = 'Người dân / Thân nhân (tự tra cứu)';

type CitizenMode = 'password' | 'otp' | 'register' | 'set_password';

export default function Login() {
    const nav = useNavigate();

    const [citizenMode, setCitizenMode] = useState<CitizenMode>('password');
    const [cccd, setCccd] = useState(() => localStorage.getItem(LAST_USER) ?? '');
    const [pass, setPass] = useState('');
    const [showPass, setShowPass] = useState(false);

    const [hoTen, setHoTen] = useState('');
    const [sdt, setSdt] = useState('');
    const [email, setEmail] = useState('');
    const [regPass, setRegPass] = useState('');

    const [otpCode, setOtpCode] = useState('');
    const [otpSent, setOtpSent] = useState(false);
    const [otpCountdown, setOtpCountdown] = useState(0);
    const [maskedPhone, setMaskedPhone] = useState<string | null>(null);
    const [tempToken, setTempToken] = useState('');
    const [newPass, setNewPass] = useState('');
    const [confirmNewPass, setConfirmNewPass] = useState('');

    const [loi, setLoi] = useState<string | null>(null);
    const [info, setInfo] = useState<string | null>(null);
    const [busy, setBusy] = useState(false);
    const [sosOpen, setSosOpen] = useState(false);
    const [sosGps, setSosGps] = useState<string>('');

    function openSosPanel() {
        setSosOpen((v) => !v);
        if (!sosGps && 'geolocation' in navigator) {
            setSosGps('Đang lấy tọa độ GPS...');
            navigator.geolocation.getCurrentPosition(
                (pos) => {
                    setSosGps(`${pos.coords.latitude.toFixed(6)}, ${pos.coords.longitude.toFixed(6)}`);
                },
                () => {
                    setSosGps('Không lấy được GPS (hãy bật định vị thiết bị).');
                },
                { enableHighAccuracy: true, timeout: 5000 }
            );
        }
    }

    useEffect(() => {
        if (otpCountdown <= 0) return;
        const timer = window.setInterval(() => {
            setOtpCountdown((prev) => (prev <= 1 ? 0 : prev - 1));
        }, 1000);
        return () => window.clearInterval(timer);
    }, [otpCountdown]);

    async function handleSendCitizenOtp() {
        setLoi(null);
        setInfo(null);
        if (!/^\d{12}$/.test(cccd.trim())) {
            setLoi('Số CCCD phải gồm đúng 12 chữ số.');
            return;
        }
        setBusy(true);
        try {
            const res = await authService.requestCitizenOtp(cccd.trim());
            setOtpSent(true);
            setOtpCountdown(res.expiresInSeconds ?? 120);
            setMaskedPhone(res.maskedPhone ?? '09******89');
            setInfo(
                res.message ||
                    `Mã OTP 6 số đã gửi tới ${res.maskedPhone ?? 'SĐT đã đăng ký'} (hiệu lực 2–5 phút).`
            );
        } catch (err) {
            setLoi(err instanceof ApiError ? err.message : GENERIC_LOGIN_ERROR);
        } finally {
            setBusy(false);
        }
    }

    async function submit(e: FormEvent) {
        e.preventDefault();
        setBusy(true);
        setLoi(null);
        setInfo(null);

        try {
            if (citizenMode === 'register') {
                if (!/^\d{12}$/.test(cccd.trim())) {
                    setLoi('Số CCCD phải gồm đúng 12 chữ số.');
                    return;
                }
                if (!hoTen.trim() || (!sdt.trim() && !email.trim()) || regPass.length < 6) {
                    setLoi('Vui lòng nhập họ tên, SĐT hoặc Email, và mật khẩu tối thiểu 6 ký tự.');
                    return;
                }
                const tk = await authService.registerCitizen({
                    cccd: cccd.trim(),
                    hoTen: hoTen.trim(),
                    soDienThoai: sdt.trim() || undefined,
                    email: email.trim() || undefined,
                    matKhau: regPass,
                });
                localStorage.setItem(LAST_USER, tk.tenDangNhap);
                nav('/dashboard', { replace: true });
                return;
            }

            if (citizenMode === 'otp') {
                if (!/^\d{12}$/.test(cccd.trim())) {
                    setLoi('Số CCCD phải gồm đúng 12 chữ số.');
                    return;
                }
                if (!/^\d{6}$/.test(otpCode.trim())) {
                    setLoi('Vui lòng nhập đúng mã OTP 6 chữ số.');
                    return;
                }
                const res = await authService.verifyCitizenOtp(cccd.trim(), otpCode.trim());
                if (res.purpose === 'set_password' && res.tempToken) {
                    setTempToken(res.tempToken);
                    setCitizenMode('set_password');
                    setInfo('Xác thực OTP lần đầu thành công. Tạo mật khẩu cá nhân để hoàn tất.');
                    return;
                }
                localStorage.setItem(LAST_USER, cccd.trim());
                nav('/dashboard', { replace: true });
                return;
            }

            if (citizenMode === 'set_password') {
                if (newPass.length < 6 || newPass !== confirmNewPass) {
                    setLoi('Mật khẩu mới tối thiểu 6 ký tự và phải khớp xác nhận.');
                    return;
                }
                await authService.setFirstPassword(tempToken, newPass);
                nav('/dashboard', { replace: true });
                return;
            }

            if (!/^\d{12}$/.test(cccd.trim()) || !pass) {
                setLoi(GENERIC_LOGIN_ERROR);
                return;
            }
            const tk = await authService.login(cccd.trim(), pass, CITIZEN_UNIT);
            localStorage.setItem(LAST_USER, tk.tenDangNhap);
            nav('/dashboard', { replace: true });
        } catch (err) {
            if (err instanceof ApiError && (err.status === 401 || err.status === 404)) {
                setLoi(GENERIC_LOGIN_ERROR);
            } else {
                setLoi(err instanceof ApiError ? err.message : GENERIC_LOGIN_ERROR);
            }
        } finally {
            setBusy(false);
        }
    }

    const inputCls =
        'w-full bg-[#060605] border border-[#2A2620] px-3.5 py-2.5 text-sm text-[#F1EFEA] noir-mono placeholder:text-[#8C8473] focus:border-[#B72C32] focus:outline-none';

    return (
        <div className="noir-root noir-scanlines noir-grain min-h-screen flex flex-col lg:flex-row">
            {/* LEFT DOSSIER SIDEBAR */}
            <aside className="lg:w-[390px] shrink-0 border-b lg:border-b-0 lg:border-r border-[#1E1B17] bg-[#060605] p-6 sm:p-8 flex flex-col justify-between gap-8">
                <div>
                    <div className="dossier-ruler mb-4" />
                    <div className="flex items-center justify-between gap-2 text-[11px] noir-mono text-[#968D7E]">
                        <span>DM-SYS // CỔNG CÔNG DÂN PWA</span>
                        <span className="border border-[#2A2620] px-2 py-0.5 text-[#F1EFEA]">V4.2</span>
                    </div>

                    <div className="mt-6">
                        <span className="dossier-stamp">CỔNG BÁO TIN KHẨN</span>
                    </div>

                    <h1 className="mt-5 text-2xl sm:text-3xl font-extrabold uppercase tracking-tight leading-tight text-[#F1EFEA]">
                        HỆ THỐNG BÁO TIN NHANH &amp; TÌM NGƯỜI MẤT TÍCH
                    </h1>

                    <div className="mt-6 space-y-2 text-xs noir-mono text-[#968D7E]">
                        <div className="terminal-boot-line terminal-boot-1 flex justify-between">
                            <span>&gt; KHỞI TẠO PHIÊN BẢO MẬT .......</span>
                            <span className="text-[#4FAE90] font-bold">OK</span>
                        </div>
                        <div className="terminal-boot-line terminal-boot-2 flex justify-between">
                            <span>&gt; KẾT NỐI MÁY CHỦ XÁC THỰC .....</span>
                            <span className="text-[#4FAE90] font-bold">OK</span>
                        </div>
                        <div className="terminal-boot-line terminal-boot-3 flex justify-between">
                            <span>&gt; MÔ-ĐUN CHỤP NHANH + GPS .......</span>
                            <span className="text-[#4FAE90] font-bold">OK</span>
                        </div>
                        <div className="terminal-boot-line terminal-boot-4 text-[#F1EFEA]">
                            &gt; CHỜ ĐỊNH DANH CÔNG DÂN (CCCD) <span className="animate-pulse text-[#B72C32]">_</span>
                        </div>
                    </div>
                </div>

                <div className="space-y-3">
                    <div className="text-[11px] noir-mono uppercase tracking-widest text-[#8C8473]">
                        GHI CHÚ NGHIỆP VỤ
                    </div>
                    <div className="dossier-dashed p-3 text-xs noir-mono text-[#CA9A4E] leading-relaxed">
                        <strong className="text-[#F1EFEA]">TC-14 ·</strong> Sai thông tin luôn trả một thông báo chung, không lộ CCCD hay SĐT nào đã đăng ký.
                    </div>
                    <div className="dossier-dashed p-3 text-xs noir-mono text-[#CA9A4E] leading-relaxed">
                        <strong className="text-[#F1EFEA]">BẢO MẬT ·</strong> Công dân chỉ xem được trạng thái tin báo của chính mình (OWN).
                    </div>
                </div>
            </aside>

            {/* RIGHT CITIZEN AUTHENTICATION TERMINAL */}
            <main className="flex-1 flex flex-col items-center justify-center p-5 sm:p-10">
                <div className="w-full max-w-xl">
                    <div className="mb-3 flex justify-end">
                        <ThemeSwitcher />
                    </div>
                    <form onSubmit={submit} className="dossier-panel dossier-corners p-6 sm:p-8">
                        <div className="flex items-center justify-between border-b border-[#1E1B17] pb-3 mb-5 text-[11px] noir-mono">
                            <span className="text-[#968D7E]">01 / ĐỊNH DANH CÔNG DÂN</span>
                            <span className="text-[#B72C32] font-bold">NGUOI_DAN</span>
                        </div>

                        <h2 className="text-xl font-extrabold uppercase tracking-wide text-[#F1EFEA]">
                            {citizenMode === 'register'
                                ? 'ĐĂNG KÝ CÔNG DÂN MỚI'
                                : citizenMode === 'set_password'
                                  ? 'TẠO MẬT KHẨU CÁ NHÂN'
                                  : 'ĐĂNG NHẬP NGƯỜI DÂN'}
                        </h2>
                        <p className="mt-1 mb-5 text-xs text-[#968D7E]">
                            Dùng số CCCD đã đăng ký. Lần đầu sử dụng kích hoạt bằng OTP hoặc đăng ký tài khoản mới bên dưới.
                        </p>

                        {loi && (
                            <div
                                role="alert"
                                className="mb-4 border border-[#B72C32] bg-[#B72C32]/15 px-3.5 py-2.5 text-xs noir-mono text-[#F1EFEA]"
                            >
                                [ERR] {loi}
                            </div>
                        )}
                        {info && (
                            <div className="mb-4 border border-[#4FAE90] bg-[#4F817A]/15 px-3.5 py-2.5 text-xs noir-mono text-[#F1EFEA]">
                                [SYS] {info}
                            </div>
                        )}

                        <div className="space-y-4">
                            {citizenMode !== 'set_password' && citizenMode !== 'register' && (
                                <div>
                                    <label className="block text-[11px] noir-mono uppercase tracking-wider text-[#968D7E] mb-1.5">
                                        SỐ CCCD (12 SỐ)
                                    </label>
                                    <input
                                        className={inputCls}
                                        inputMode="numeric"
                                        maxLength={12}
                                        value={cccd}
                                        onChange={(e) => setCccd(e.target.value.replace(/\D/g, ''))}
                                        placeholder="079092000111"
                                        autoComplete="username"
                                    />
                                </div>
                            )}

                            {(citizenMode === 'password' || citizenMode === 'otp') && (
                                <div>
                                    <div className="text-[11px] noir-mono uppercase tracking-wider text-[#968D7E] mb-1.5">
                                        HÌNH THỨC ĐĂNG NHẬP
                                    </div>
                                    <div className="grid grid-cols-2 border border-[#2A2620] bg-[#0C0B0A]">
                                        <button
                                            type="button"
                                            onClick={() => { setCitizenMode('password'); setLoi(null); }}
                                            className={`py-2.5 text-xs noir-mono font-bold uppercase ${
                                                citizenMode === 'password'
                                                    ? 'bg-[#B72C32] text-[#F1EFEA]'
                                                    : 'bg-[#0C0B0A] text-[#968D7E] hover:text-[#F1EFEA]'
                                            }`}
                                        >
                                            MẬT KHẨU
                                        </button>
                                        <button
                                            type="button"
                                            onClick={() => { setCitizenMode('otp'); setLoi(null); }}
                                            className={`py-2.5 text-xs noir-mono font-bold uppercase border-l border-[#2A2620] ${
                                                citizenMode === 'otp'
                                                    ? 'bg-[#B72C32] text-[#F1EFEA]'
                                                    : 'bg-[#0C0B0A] text-[#968D7E] hover:text-[#F1EFEA]'
                                            }`}
                                        >
                                            OTP QUA SMS
                                        </button>
                                    </div>
                                </div>
                            )}

                            {citizenMode === 'password' && (
                                <>
                                    <div>
                                        <label className="block text-[11px] noir-mono uppercase tracking-wider text-[#968D7E] mb-1.5">
                                            MẬT KHẨU
                                        </label>
                                        <div className="relative">
                                            <input
                                                className={inputCls}
                                                type={showPass ? 'text' : 'password'}
                                                value={pass}
                                                onChange={(e) => setPass(e.target.value)}
                                                placeholder="••••••••••••"
                                                autoComplete="current-password"
                                            />
                                            <button
                                                type="button"
                                                onClick={() => setShowPass((v) => !v)}
                                                className="absolute right-3 top-2.5 bg-transparent border-0 text-xs noir-mono text-[#968D7E] hover:text-[#F1EFEA]"
                                            >
                                                {showPass ? 'ẨN' : 'HIỆN'}
                                            </button>
                                        </div>
                                    </div>

                                    <button
                                        type="submit"
                                        disabled={busy}
                                        className="w-full bg-[#B72C32] hover:bg-[#9c2227] py-3 text-xs noir-mono font-bold uppercase tracking-widest text-[#F1EFEA] noir-glow-red transition disabled:opacity-50"
                                    >
                                        {busy ? 'ĐANG XÁC THỰC...' : 'ĐĂNG NHẬP'}
                                    </button>

                                    <div className="grid grid-cols-1 sm:grid-cols-2 gap-2 pt-1">
                                        <button
                                            type="button"
                                            onClick={() => { setCitizenMode('otp'); setLoi(null); }}
                                            className="border border-[#2A2620] bg-[#151310] hover:border-[#CA9A4E] py-2.5 text-[11px] noir-mono uppercase tracking-wider text-[#F1EFEA]"
                                        >
                                            LẦN ĐẦU · KÍCH HOẠT BẰNG OTP
                                        </button>
                                        <button
                                            type="button"
                                            onClick={() => { setCitizenMode('register'); setLoi(null); }}
                                            className="border border-[#2A2620] bg-[#151310] hover:border-[#739B65] py-2.5 text-[11px] noir-mono uppercase tracking-wider text-[#F1EFEA]"
                                        >
                                            ĐĂNG KÝ TÀI KHOẢN MỚI
                                        </button>
                                    </div>
                                </>
                            )}

                            {citizenMode === 'otp' && (
                                <>
                                    <div className="flex gap-2">
                                        <input
                                            className={inputCls}
                                            inputMode="numeric"
                                            maxLength={6}
                                            value={otpCode}
                                            onChange={(e) => setOtpCode(e.target.value.replace(/\D/g, ''))}
                                            placeholder="MÃ OTP 6 SỐ"
                                        />
                                        <button
                                            type="button"
                                            disabled={busy || otpCountdown > 0}
                                            onClick={handleSendCitizenOtp}
                                            className="shrink-0 border border-[#C49A45] bg-[#151310] px-4 text-xs noir-mono font-bold text-[#CA9A4E] hover:bg-[#1E1B17] disabled:opacity-50"
                                        >
                                            {otpCountdown > 0 ? `${otpCountdown}S` : 'GỬI OTP'}
                                        </button>
                                    </div>
                                    {maskedPhone && (
                                        <p className="text-[11px] noir-mono text-[#4FAE90]">
                                            &gt; SĐT ĐÃ CHE: {maskedPhone} · HIỆU LỰC 2–5 PHÚT
                                        </p>
                                    )}
                                    <button
                                        type="submit"
                                        disabled={busy || !otpSent}
                                        className="w-full bg-[#B72C32] py-3 text-xs noir-mono font-bold uppercase tracking-widest text-[#F1EFEA] noir-glow-red disabled:opacity-50"
                                    >
                                        {busy ? 'ĐANG KIỂM TRA...' : 'XÁC THỰC OTP & ĐĂNG NHẬP'}
                                    </button>
                                </>
                            )}

                            {citizenMode === 'set_password' && (
                                <>
                                    <input
                                        className={inputCls}
                                        type="password"
                                        value={newPass}
                                        onChange={(e) => setNewPass(e.target.value)}
                                        placeholder="MẬT KHẨU MỚI (TỐI THIỂU 6 KÝ TỰ)"
                                    />
                                    <input
                                        className={inputCls}
                                        type="password"
                                        value={confirmNewPass}
                                        onChange={(e) => setConfirmNewPass(e.target.value)}
                                        placeholder="XÁC NHẬN MẬT KHẨU MỚI"
                                    />
                                    <button
                                        type="submit"
                                        disabled={busy}
                                        className="w-full bg-[#739B65] py-3 text-xs noir-mono font-bold uppercase tracking-widest text-[#060605]"
                                    >
                                        {busy ? 'ĐANG LƯU...' : 'LƯU MẬT KHẨU & VÀO HỆ THỐNG'}
                                    </button>
                                </>
                            )}

                            {citizenMode === 'register' && (
                                <>
                                    <input
                                        className={inputCls}
                                        inputMode="numeric"
                                        maxLength={12}
                                        value={cccd}
                                        onChange={(e) => setCccd(e.target.value.replace(/\D/g, ''))}
                                        placeholder="SỐ CCCD (12 CHỮ SỐ) *"
                                    />
                                    <input
                                        className={inputCls}
                                        value={hoTen}
                                        onChange={(e) => setHoTen(e.target.value)}
                                        placeholder="HỌ VÀ TÊN *"
                                    />
                                    <input
                                        className={inputCls}
                                        value={sdt}
                                        onChange={(e) => setSdt(e.target.value)}
                                        placeholder="SỐ ĐIỆN THOẠI *"
                                    />
                                    <input
                                        className={inputCls}
                                        value={email}
                                        onChange={(e) => setEmail(e.target.value)}
                                        placeholder="EMAIL (KHÔNG BẮT BUỘC)"
                                    />
                                    <input
                                        className={inputCls}
                                        type={showPass ? 'text' : 'password'}
                                        value={regPass}
                                        onChange={(e) => setRegPass(e.target.value)}
                                        placeholder="MẬT KHẨU (TỐI THIỂU 6 KÝ TỰ) *"
                                    />
                                    <button
                                        type="submit"
                                        disabled={busy}
                                        className="w-full bg-[#B72C32] py-3 text-xs noir-mono font-bold uppercase tracking-widest text-[#F1EFEA] noir-glow-red"
                                    >
                                        {busy ? 'ĐANG ĐĂNG KÝ...' : 'HOÀN TẤT ĐĂNG KÝ CÔNG DÂN'}
                                    </button>
                                    <button
                                        type="button"
                                        onClick={() => { setCitizenMode('password'); setLoi(null); }}
                                        className="w-full border border-[#2A2620] bg-[#060605] py-2.5 text-[11px] noir-mono uppercase text-[#968D7E] hover:text-[#F1EFEA]"
                                    >
                                        ← QUAY LẠI ĐĂNG NHẬP
                                    </button>
                                </>
                            )}
                        </div>
                    </form>

                    {/* Nút Báo Khẩn Cấp ngoài màn hình đăng nhập */}
                    <div className="mt-4 dossier-panel p-5 sm:p-6 border-[#B72C32] text-center">
                        <div>
                            <div className="text-xs noir-mono font-bold uppercase tracking-widest text-[#B72C32]">
                                TÌNH HUỐNG KHẨN CẤP TẠI HIỆN TRƯỜNG
                            </div>
                            <div className="mt-1 text-xs text-[#968D7E]">
                                Phát hiện sự việc nghiêm trọng cần hỗ trợ ngay lập tức.
                            </div>
                        </div>

                        <div className="mt-4 grid grid-cols-1 sm:grid-cols-2 gap-3">
                            <a
                                href="tel:113"
                                className="flex items-center justify-center border border-[#B72C32] bg-[#B72C32] px-5 py-3.5 text-sm noir-mono font-extrabold uppercase tracking-widest text-[#F1EFEA] noir-glow-red"
                            >
                                GỌI KHẨN 113
                            </a>
                            <button
                                type="button"
                                onClick={openSosPanel}
                                className="flex items-center justify-center border border-[#2A2620] bg-[#151310] px-5 py-3.5 text-sm noir-mono font-extrabold uppercase tracking-widest text-[#F1EFEA] hover:border-[#B72C32]"
                            >
                                {sosOpen ? 'ĐÓNG BÁO KHẨN' : 'BÁO KHẨN CẤP'}
                            </button>
                        </div>

                        {sosOpen && (
                            <div className="mt-4 border-t border-[#1E1B17] pt-3 space-y-2 text-xs noir-mono text-center">
                                <div className="text-[#F1EFEA]">
                                    <strong>TỌA ĐỘ GPS HIỆN TẠI:</strong>{' '}
                                    <span className="text-[#4FAE90]">{sosGps || 'Chưa xác định'}</span>
                                </div>
                                <p className="text-[#968D7E]">
                                    Để gửi ảnh hiện trường trực tiếp về đồn công an gần nhất, vui lòng đăng nhập CCCD hoặc kích hoạt OTP nhanh ở khung trên.
                                </p>
                            </div>
                        )}
                    </div>
                </div>
            </main>
        </div>
    );
}
