import React, { useState, useEffect, useRef } from 'react';
import { MissingPersonFilterParams, GENDER_OPTIONS, STATUS_OPTIONS } from '../../types/MissingPerson';

const SEARCH_DEBOUNCE_MS = 300;

interface MissingPersonFilterDrawerProps {
  onFilterChange: (filters: MissingPersonFilterParams) => void;
  isLoading?: boolean;
}

const MissingPersonFilterDrawer: React.FC<MissingPersonFilterDrawerProps> = ({ onFilterChange, isLoading }) => {
  const [keyword, setKeyword] = useState('');
  const [gioiTinh, setGioiTinh] = useState('');
  const [trangThai, setTrangThai] = useState('');
  const [noiMatTich, setNoiMatTich] = useState('');
  const [tuNgay, setTuNgay] = useState('');
  const [denNgay, setDenNgay] = useState('');
  const [filterAge, setFilterAge] = useState(false);
  const [tuTuoi, setTuTuoi] = useState(0);
  const [denTuoi, setDenTuoi] = useState(100);
  const [drawerOpen, setDrawerOpen] = useState(false);

  const buildFilters = (): MissingPersonFilterParams => ({
    keyword: keyword.trim() || undefined,
    gioiTinh: gioiTinh || undefined,
    trangThai: trangThai || undefined,
    noiMatTich: noiMatTich.trim() || undefined,
    tuNgay: tuNgay || undefined,
    denNgay: denNgay || undefined,
    tuTuoi: filterAge ? tuTuoi : undefined,
    denTuoi: filterAge ? denTuoi : undefined,
    page: 1,
  });

  const debounceTimerRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const lastEmittedKeywordRef = useRef<string>('');
  const buildFiltersRef = useRef(buildFilters);
  const onFilterChangeRef = useRef(onFilterChange);
  buildFiltersRef.current = buildFilters;
  onFilterChangeRef.current = onFilterChange;

  useEffect(() => {
    const trimmed = keyword.trim();
    if (trimmed === lastEmittedKeywordRef.current) {
      return;
    }

    if (debounceTimerRef.current) {
      clearTimeout(debounceTimerRef.current);
    }

    debounceTimerRef.current = setTimeout(() => {
      debounceTimerRef.current = null;
      lastEmittedKeywordRef.current = trimmed;
      onFilterChangeRef.current(buildFiltersRef.current());
    }, SEARCH_DEBOUNCE_MS);

    return () => {
      if (debounceTimerRef.current) {
        clearTimeout(debounceTimerRef.current);
        debounceTimerRef.current = null;
      }
    };
  }, [keyword]);

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    if (debounceTimerRef.current) {
      clearTimeout(debounceTimerRef.current);
      debounceTimerRef.current = null;
    }
    lastEmittedKeywordRef.current = keyword.trim();
    onFilterChange(buildFilters());
  };

  const handleReset = () => {
    if (debounceTimerRef.current) {
      clearTimeout(debounceTimerRef.current);
      debounceTimerRef.current = null;
    }
    lastEmittedKeywordRef.current = '';
    setKeyword('');
    setGioiTinh('');
    setTrangThai('');
    setNoiMatTich('');
    setTuNgay('');
    setDenNgay('');
    setFilterAge(false);
    setTuTuoi(0);
    setDenTuoi(100);
    onFilterChange({ page: 1 });
  };

  const activeFilterCount = [
    keyword, gioiTinh, trangThai, noiMatTich, tuNgay, denNgay, filterAge ? 'age' : ''
  ].filter(Boolean).length;

  return (
    <div className="bg-white rounded-xl shadow-sm border border-slate-200 mb-4">
      {/* Filter Bar luôn hiển thị */}
      <form onSubmit={handleSearch}>
        <div className="p-4 flex flex-wrap items-center gap-3">
          {/* Tìm kiếm từ khóa */}
          <div className="flex-1 min-w-[180px]">
            <input
              type="text"
              aria-label="Tìm kiếm hồ sơ người mất tích"
              className="w-full px-3 py-2 border border-slate-200 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
              placeholder="🔍 Tìm họ tên, nơi mất tích, đặc điểm, tên/SĐT thân nhân..."
              value={keyword}
              onChange={e => setKeyword(e.target.value)}
            />
          </div>

          {/* Giới tính */}
          <select
            className="px-3 py-2 border border-slate-200 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 min-w-[130px]"
            value={gioiTinh}
            onChange={e => setGioiTinh(e.target.value)}
          >
            {GENDER_OPTIONS.map(o => (
              <option key={o.value} value={o.value}>{o.label}</option>
            ))}
          </select>

          {/* Trạng thái */}
          <select
            className="px-3 py-2 border border-slate-200 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 min-w-[160px]"
            value={trangThai}
            onChange={e => setTrangThai(e.target.value)}
          >
            {STATUS_OPTIONS.map(o => (
              <option key={o.value} value={o.value}>{o.label}</option>
            ))}
          </select>

          {/* Nút mở Drawer nâng cao */}
          <button
            type="button"
            onClick={() => setDrawerOpen(v => !v)}
            className={`px-4 py-2 rounded-lg border text-sm font-medium flex items-center gap-1.5 transition ${drawerOpen ? 'bg-blue-50 border-blue-400 text-blue-700' : 'border-slate-200 text-slate-600 hover:bg-slate-50'}`}
          >
            <span>⚙ Lọc nâng cao</span>
            {activeFilterCount > 0 && (
              <span className="bg-blue-600 text-white text-xs font-bold px-1.5 py-0.5 rounded-full">{activeFilterCount}</span>
            )}
            <span className="text-xs">{drawerOpen ? '▲' : '▼'}</span>
          </button>

          {/* Nút Tìm kiếm */}
          <button
            type="submit"
            disabled={isLoading}
            className="px-5 py-2 bg-blue-600 text-white rounded-lg text-sm font-medium hover:bg-blue-700 transition disabled:opacity-50"
          >
            {isLoading ? 'Đang tải...' : 'Tìm kiếm'}
          </button>

          {/* Nút Đặt lại */}
          <button
            type="button"
            onClick={handleReset}
            disabled={isLoading}
            className="px-4 py-2 border border-slate-200 text-slate-600 rounded-lg text-sm hover:bg-slate-50 transition disabled:opacity-50"
          >
            🔄 Đặt lại
          </button>
        </div>

        {/* Drawer nâng cao */}
        {drawerOpen && (
          <div className="border-t border-slate-100 px-4 py-4 bg-slate-50 rounded-b-xl">
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {/* Nơi mất tích */}
              <div>
                <label className="block text-xs font-semibold text-slate-600 mb-1">📍 Nơi mất tích (Tỉnh/TP, Quận/Huyện)</label>
                <input
                  type="text"
                  className="w-full px-3 py-2 border border-slate-200 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  placeholder="VD: Hà Nội, Quận Hoàn Kiếm..."
                  value={noiMatTich}
                  onChange={e => setNoiMatTich(e.target.value)}
                />
              </div>

              {/* Khoảng thời gian mất tích */}
              <div>
                <label className="block text-xs font-semibold text-slate-600 mb-1">📅 Mất tích từ ngày</label>
                <input
                  type="date"
                  className="w-full px-3 py-2 border border-slate-200 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  value={tuNgay}
                  onChange={e => setTuNgay(e.target.value)}
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-slate-600 mb-1">📅 Đến ngày</label>
                <input
                  type="date"
                  className="w-full px-3 py-2 border border-slate-200 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                  value={denNgay}
                  onChange={e => setDenNgay(e.target.value)}
                />
              </div>

              {/* Lọc độ tuổi */}
              <div className="md:col-span-2 lg:col-span-3">
                <label className="flex items-center gap-2 text-xs font-semibold text-slate-600 mb-2 cursor-pointer select-none">
                  <input
                    type="checkbox"
                    checked={filterAge}
                    onChange={e => setFilterAge(e.target.checked)}
                    className="w-4 h-4 rounded text-blue-600"
                  />
                  🎂 Lọc theo khoảng độ tuổi
                </label>

                {filterAge && (
                  <div className="flex items-center gap-4 mt-2">
                    <div className="flex items-center gap-2">
                      <label className="text-sm text-slate-600">Từ</label>
                      <input
                        type="number"
                        min={0}
                        max={120}
                        value={tuTuoi}
                        onChange={e => setTuTuoi(Number(e.target.value))}
                        className="w-20 px-2 py-1.5 border border-slate-200 rounded-lg text-sm text-center focus:outline-none focus:ring-2 focus:ring-blue-500"
                      />
                      <label className="text-sm text-slate-600">tuổi đến</label>
                      <input
                        type="number"
                        min={0}
                        max={120}
                        value={denTuoi}
                        onChange={e => setDenTuoi(Number(e.target.value))}
                        className="w-20 px-2 py-1.5 border border-slate-200 rounded-lg text-sm text-center focus:outline-none focus:ring-2 focus:ring-blue-500"
                      />
                      <label className="text-sm text-slate-600">tuổi</label>
                    </div>

                    {/* Visual range bar */}
                    <div className="flex-1 relative">
                      <div className="h-2 bg-slate-200 rounded-full">
                        <div
                          className="h-2 bg-blue-500 rounded-full transition-all"
                          style={{
                            marginLeft: `${(tuTuoi / 120) * 100}%`,
                            width: `${((denTuoi - tuTuoi) / 120) * 100}%`,
                          }}
                        />
                      </div>
                      <div className="flex justify-between text-xs text-slate-400 mt-1">
                        <span>0</span>
                        <span>30</span>
                        <span>60</span>
                        <span>90</span>
                        <span>120</span>
                      </div>
                    </div>
                  </div>
                )}
              </div>
            </div>
          </div>
        )}
      </form>
    </div>
  );
};

export default MissingPersonFilterDrawer;
