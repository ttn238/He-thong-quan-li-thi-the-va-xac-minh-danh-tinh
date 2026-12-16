import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { get } from '../../services/api';
import { citizenService, type CitizenMatchResult, type CitizenProfile } from '../../services/citizenService';

interface BodyLite {
    maHoSoThiThe: number;
    gioiTinh?: string;
    tuoiUocLuong?: number;
    diaDiem?: string;
}

function ProtectedCitizenPhoto({ citizenId, alt }: { citizenId: number; alt: string }) {
    const [url, setUrl] = useState('');
    const [failed, setFailed] = useState(false);

    useEffect(() => {
        let cancelled = false;
        let objUrl = '';
        setUrl('');
        setFailed(false);
        citizenService.getPhotoBlob(citizenId).then((blob) => {
            if (cancelled) return;
            objUrl = URL.createObjectURL(blob);
            setUrl(objUrl);
        }).catch(() => {
            if (!cancelled) setFailed(true);
        });
        return () => {
            cancelled = true;
            if (objUrl) URL.revokeObjectURL(objUrl);
        };
    }, [citizenId]);

    if (failed) {
        return <div className="h-56 w-44 flex items-center justify-center text-xs text-slate-400">Không tải được ảnh</div>;
    }
    if (!url) {
        return <div className="h-56 w-44 flex items-center justify-center text-xs text-slate-400">Đang tải ảnh…</div>;
    }
    return <img src={url} alt={alt} className="h-56 w-44 object-cover rounded border border-slate-300 bg-white" />;
}

export default function CitizenRegistryPage() {
    const [citizens, setCitizens] = useState<CitizenProfile[]>([]);
    const [matches, setMatches] = useState<CitizenMatchResult[] | null>(null);
    const [bodies, setBodies] = useState<BodyLite[]>([]);
    const [selectedBodyId, setSelectedBodyId] = useState<string>('');
    const [selectedId, setSelectedId] = useState<number | null>(null);
    const [selectedDetail, setSelectedDetail] = useState<CitizenProfile | null>(null);
    const [keyword, setKeyword] = useState('');
    const [gioiTinh, setGioiTinh] = useState('Tất cả');
    const [trangThai, setTrangThai] = useState('Tất cả');
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState<string | null>(null);

    async function loadCitizens(kw = keyword, gt = gioiTinh, tt = trangThai) {
        setLoading(true);
        setError(null);
        setMatches(null);
        try {
            const list = await citizenService.getAll(kw, gt, tt);
            setCitizens(list);
            setSelectedId(list[0]?.maCongDan ?? null);
        } catch (err) {
            setError(err instanceof Error ? err.message : 'Không tải được kho hồ sơ công dân.');
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        void loadCitizens('', 'Tất cả');
        get<BodyLite[]>('/bodies').then((b) => {
            const list = Array.isArray(b) ? b : [];
            setBodies(list);
            if (list[0]) setSelectedBodyId(String(list[0].maHoSoThiThe));
        }).catch(() => {});
    }, []);

    async function runBodyMatch() {
        if (!selectedBodyId) return;
        setLoading(true);
        setError(null);
        try {
            const res = await citizenService.matchBody(Number(selectedBodyId));
            setMatches(res);
            if (res[0]) setSelectedId(res[0].maCongDan);
        } catch (err) {
            setError(err instanceof Error ? err.message : 'Lỗi đối chiếu kho công dân.');
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        if (!selectedId) {
            setSelectedDetail(null);
            return;
        }
        const fromList = citizens.find((c) => c.maCongDan === selectedId);
        if (fromList) {
            setSelectedDetail(fromList);
            return;
        }
        let cancelled = false;
        citizenService.getById(selectedId).then((item) => {
            if (!cancelled) setSelectedDetail(item);
        }).catch(() => {});
        return () => { cancelled = true; };
    }, [selectedId, citizens]);

    const selectedMatch = matches?.find((m) => m.maCongDan === selectedId) ?? null;
    const selectedCitizen = selectedDetail ?? (selectedMatch ? {
        maCongDan: selectedMatch.maCongDan,
        cccd: selectedMatch.cccd,
        hoTen: selectedMatch.hoTen,
        gioiTinh: selectedMatch.gioiTinh,
        chieuCao: selectedMatch.chieuCao,
        noiThuongTru: selectedMatch.noiThuongTru,
        dacDiemNhanDang: selectedMatch.dacDiemNhanDang,
        anhChanDung: selectedMatch.anhChanDung,
        nguoiLienHeKhanCap: selectedMatch.nguoiLienHeKhanCap,
        sdtLienHeKhanCap: selectedMatch.sdtLienHeKhanCap,
        trangThai: 'HoatDong',
        ngayTao: '',
    } : null);

    return (
        <div className="p-6 space-y-5">
            <div className="flex flex-wrap items-center justify-between gap-3">
                <div>
                    <h1 className="text-xl font-bold text-slate-900">Kho Hồ sơ Công dân (CCCD)</h1>
                    <p className="text-sm text-slate-500">
                        Tra cứu danh sách công dân có sẵn & đối chiếu nạn nhân chưa rõ tung tích khi chưa có tin báo mất tích.
                    </p>
                </div>
            </div>

            <div className="bg-white border border-slate-200 rounded-xl p-4 flex flex-wrap items-center gap-3">
                <input
                    value={keyword}
                    onChange={(e) => setKeyword(e.target.value)}
                    onKeyDown={(e) => e.key === 'Enter' && void loadCitizens()}
                    placeholder="Tìm CCCD, họ tên, quê quán, dấu hiệu nhận dạng..."
                    className="border border-slate-300 rounded-lg px-3 py-2 text-sm w-72"
                />
                <select
                    value={gioiTinh}
                    onChange={(e) => { setGioiTinh(e.target.value); void loadCitizens(keyword, e.target.value, trangThai); }}
                    className="border border-slate-300 rounded-lg px-3 py-2 text-sm"
                >
                    <option value="Tất cả">Tất cả giới tính</option>
                    <option value="Nam">Nam</option>
                    <option value="Nu">Nữ</option>
                </select>
                <select
                    value={trangThai}
                    onChange={(e) => { setTrangThai(e.target.value); void loadCitizens(keyword, gioiTinh, e.target.value); }}
                    className="border border-slate-300 rounded-lg px-3 py-2 text-sm"
                >
                    <option value="Tất cả">Tất cả trạng thái</option>
                    <option value="HoatDong">Hoạt động</option>
                    <option value="MatTich">Đang mất tích</option>
                    <option value="DaMat">Đã mất</option>
                </select>
                <button
                    type="button"
                    onClick={() => void loadCitizens()}
                    className="px-4 py-2 rounded-lg bg-blue-700 text-white text-sm font-medium hover:bg-blue-800"
                >
                    Tìm kiếm
                </button>
                {matches && (
                    <button
                        type="button"
                        onClick={() => { setKeyword(''); setGioiTinh('Tất cả'); setTrangThai('Tất cả'); void loadCitizens('', 'Tất cả', 'Tất cả'); }}
                        className="px-3 py-2 rounded-lg border border-slate-300 bg-white text-slate-700 text-sm font-medium hover:bg-slate-50"
                    >
                        Xem tất cả công dân
                    </button>
                )}

                <div className="h-6 w-px bg-slate-200 mx-1 hidden md:block" />

                <select
                    value={selectedBodyId}
                    onChange={(e) => setSelectedBodyId(e.target.value)}
                    className="border border-slate-300 rounded-lg px-3 py-2 text-sm max-w-xs"
                >
                    {bodies.map((b) => (
                        <option key={b.maHoSoThiThe} value={b.maHoSoThiThe}>
                            TT#{b.maHoSoThiThe} · {b.gioiTinh ?? '?'} · ~{b.tuoiUocLuong ?? '?'}t · {b.diaDiem ?? ''}
                        </option>
                    ))}
                </select>
                <button
                    type="button"
                    onClick={() => void runBodyMatch()}
                    disabled={!selectedBodyId || loading}
                    className="px-4 py-2 rounded-lg bg-teal-700 text-white text-sm font-medium hover:bg-teal-800 disabled:opacity-50"
                >
                    Đối chiếu với Thi thể
                </button>
            </div>

            {error && <div className="p-3 rounded-lg bg-red-50 text-red-700 text-sm border border-red-200">{error}</div>}

            <div className="grid grid-cols-1 lg:grid-cols-3 gap-5">
                <div className="lg:col-span-2 bg-white border border-slate-200 rounded-xl overflow-hidden">
                    <div className="px-4 py-3 border-b border-slate-200 flex flex-wrap items-center justify-between gap-2 text-sm font-semibold text-slate-700">
                        <span>
                            {matches ? `Top ${matches.length} công dân phù hợp nhất với thi thể TT#${selectedBodyId}` : `Danh sách công dân (${citizens.length})`}
                        </span>
                        {matches && selectedBodyId && (
                            <Link to={`/bodies/${selectedBodyId}`} className="text-xs font-semibold text-blue-700 hover:underline">
                                Xem chi tiết thi thể TT#{selectedBodyId} →
                            </Link>
                        )}
                    </div>
                    <div className="overflow-x-auto">
                        <table className="w-full text-sm">
                            <thead className="bg-slate-50 text-slate-600 text-left">
                                <tr>
                                    <th className="px-4 py-2.5">CCCD</th>
                                    <th className="px-4 py-2.5">Họ và tên</th>
                                    <th className="px-4 py-2.5">Giới tính</th>
                                    <th className="px-4 py-2.5">{matches ? 'Điểm khớp' : 'Nhóm máu'}</th>
                                    <th className="px-4 py-2.5">{matches ? 'Lý do khớp' : 'Thường trú'}</th>
                                </tr>
                            </thead>
                            <tbody className="divide-y divide-slate-100">
                                {(matches ?? citizens).map((row) => {
                                    const isSelected = row.maCongDan === selectedId;
                                    const m = matches ? (row as CitizenMatchResult) : null;
                                    const c = !matches ? (row as CitizenProfile) : null;
                                    return (
                                        <tr
                                            key={row.maCongDan}
                                            onClick={() => setSelectedId(row.maCongDan)}
                                            className={`cursor-pointer hover:bg-blue-50/50 ${isSelected ? 'bg-blue-50' : ''}`}
                                        >
                                            <td className="px-4 py-2.5 font-mono text-xs">{row.cccd}</td>
                                            <td className="px-4 py-2.5 font-medium text-slate-900">{row.hoTen}</td>
                                            <td className="px-4 py-2.5">{row.gioiTinh === 'Nu' ? 'Nữ' : (row.gioiTinh ?? '—')}</td>
                                            <td className="px-4 py-2.5 font-semibold text-teal-700">
                                                {m ? `${m.diemPhuHop.toFixed(1)}%` : (c?.nhomMau ?? '—')}
                                            </td>
                                            <td className="px-4 py-2.5 text-slate-600 truncate max-w-xs">
                                                {m ? m.lyDoKhop : (c?.noiThuongTru ?? '—')}
                                            </td>
                                        </tr>
                                    );
                                })}
                            </tbody>
                        </table>
                    </div>
                </div>

                <div className="bg-white border border-slate-200 rounded-xl p-4 space-y-4">
                    {selectedCitizen ? (
                        <>
                            <div className="flex justify-center bg-slate-50 rounded-lg p-3 border border-slate-200">
                                {selectedCitizen.anhChanDung ? (
                                    <ProtectedCitizenPhoto citizenId={selectedCitizen.maCongDan} alt={selectedCitizen.hoTen} />
                                ) : (
                                    <div className="h-56 w-44 flex items-center justify-center text-xs text-slate-400">
                                        Chưa có ảnh CCCD
                                    </div>
                                )}
                            </div>
                            <div className="space-y-1.5 text-sm">
                                <h2 className="text-base font-bold text-slate-900">{selectedCitizen.hoTen}</h2>
                                <p><span className="text-slate-500">CCCD:</span> <span className="font-mono">{selectedCitizen.cccd}</span></p>
                                <p><span className="text-slate-500">Ngày sinh:</span> {selectedCitizen.ngaySinh ? new Date(selectedCitizen.ngaySinh).toLocaleDateString('vi-VN') : '—'}</p>
                                <p><span className="text-slate-500">Chiều cao / Nhóm máu:</span> {selectedCitizen.chieuCao ?? '—'} cm · {selectedCitizen.nhomMau ?? '—'}</p>
                                <p><span className="text-slate-500">Quê quán:</span> {selectedCitizen.queQuan ?? '—'}</p>
                                <p><span className="text-slate-500">Thường trú:</span> {selectedCitizen.noiThuongTru ?? '—'}</p>
                                <p><span className="text-slate-500">Liên hệ khẩn cấp:</span> {selectedCitizen.nguoiLienHeKhanCap ?? '—'} ({selectedCitizen.sdtLienHeKhanCap ?? '—'})</p>
                                <div className="pt-2 border-t border-slate-100">
                                    <div className="text-xs font-semibold text-slate-500 uppercase">Dấu hiệu nhận dạng</div>
                                    <p className="text-slate-800 mt-1">{selectedCitizen.dacDiemNhanDang ?? 'Không có ghi chú'}</p>
                                </div>
                            </div>
                        </>
                    ) : (
                        <p className="text-sm text-slate-500">Chọn một công dân để xem thông tin chi tiết và ảnh thẻ CCCD.</p>
                    )}
                </div>
            </div>
        </div>
    );
}

