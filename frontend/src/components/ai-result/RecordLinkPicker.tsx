import { useId, useMemo, useState } from 'react';
import type { LinkableRecordOption } from './useAiResult';
import { formatLinkedRecordLabel, isValidManualRecordCode } from './aiResultUtils';

interface RecordLinkPickerProps {
    value: string;
    onChange: (nextValue: string) => void;
    options: LinkableRecordOption[];
    loading: boolean;
    loadError?: string | null;
    emptyOptionLabel: string;
    searchPlaceholder?: string;
    allowManualCode?: boolean;
    onManualValidityChange?: (valid: boolean) => void;
}

export default function RecordLinkPicker({
    value,
    onChange,
    options,
    loading,
    loadError,
    emptyOptionLabel,
    searchPlaceholder = 'VD: #1, Nhật Tân, tai nạn…',
    allowManualCode = false,
    onManualValidityChange,
}: RecordLinkPickerProps) {
    const searchId = useId();
    const selectId = useId();
    const manualId = useId();

    const [search, setSearch] = useState('');
    const [manualError, setManualError] = useState<string | null>(null);

    const filteredOptions = useMemo(() => {
        const q = search.trim().toLowerCase();
        if (!q) return options;
        return options.filter(
            (o) => o.label.toLowerCase().includes(q) || o.value.toLowerCase().includes(q),
        );
    }, [options, search]);

    const bodyOptions = useMemo(() => filteredOptions.filter((o) => o.group === 'body'), [filteredOptions]);
    const incidentOptions = useMemo(() => filteredOptions.filter((o) => o.group === 'incident'), [filteredOptions]);

    const trimmedValue = value.trim();
    const hasExactOption = trimmedValue ? options.some((o) => o.value.toLowerCase() === trimmedValue.toLowerCase()) : false;
    const matchedOptionValue = trimmedValue
        ? (options.find((o) => o.value.toLowerCase() === trimmedValue.toLowerCase())?.value ?? trimmedValue)
        : '';

    const handleManualChange = (nextRaw: string) => {
        onChange(nextRaw);
        const valid = isValidManualRecordCode(nextRaw);
        setManualError(valid ? null : 'Định dạng chưa đúng. Hãy nhập Body#<số> hoặc TinBao#<số> (VD: Body#1).');
        onManualValidityChange?.(valid);
    };

    const handleSelectChange = (nextValue: string) => {
        setManualError(null);
        onManualValidityChange?.(true);
        onChange(nextValue);
    };

    return (
        <div className="space-y-2">
            <div className="grid gap-2 sm:grid-cols-[minmax(0,0.8fr)_minmax(0,1.2fr)]">
                <div>
                    <label htmlFor={searchId} className="block text-xs font-medium text-muted">
                        Tìm nhanh theo mã hoặc tên/địa điểm
                    </label>
                    <input
                        id={searchId}
                        type="text"
                        value={search}
                        onChange={(e) => setSearch(e.target.value)}
                        placeholder={searchPlaceholder}
                        className="mt-1 w-full rounded border border-line bg-white px-2.5 py-1.5 text-sm"
                    />
                </div>
                <div>
                    <label htmlFor={selectId} className="block text-xs font-medium text-muted">
                        Chọn hồ sơ thi thể hoặc tin báo
                    </label>
                    <select
                        id={selectId}
                        value={matchedOptionValue}
                        onChange={(e) => handleSelectChange(e.target.value)}
                        disabled={loading}
                        className="mt-1 w-full rounded border border-line bg-white px-2.5 py-1.5 text-sm"
                    >
                        <option value="">
                            {loading ? 'Đang tải danh sách hồ sơ…' : emptyOptionLabel}
                        </option>
                        {trimmedValue && !hasExactOption && (
                            <option value={trimmedValue}>
                                {formatLinkedRecordLabel(trimmedValue)} (chọn ngoài danh sách)
                            </option>
                        )}
                        {!loading && search.trim() && filteredOptions.length === 0 && (
                            <option value="" disabled>
                                Không tìm thấy hồ sơ khớp từ khóa &ldquo;{search.trim()}&rdquo;
                            </option>
                        )}
                        {bodyOptions.length > 0 && (
                            <optgroup label="Hồ sơ thi thể">
                                {bodyOptions.map((o) => (
                                    <option key={o.value} value={o.value}>{o.label}</option>
                                ))}
                            </optgroup>
                        )}
                        {incidentOptions.length > 0 && (
                            <optgroup label="Tin báo sự việc">
                                {incidentOptions.map((o) => (
                                    <option key={o.value} value={o.value}>{o.label}</option>
                                ))}
                            </optgroup>
                        )}
                    </select>
                </div>
            </div>

            {loadError && (
                <p role="alert" className="m-0 text-xs text-amber-800">
                    {loadError}
                </p>
            )}

            {allowManualCode && (
                <details className="pt-0.5 text-xs text-muted">
                    <summary className="cursor-pointer select-none font-medium text-brand hover:underline">
                        Nhập mã hồ sơ thủ công (khi không thấy trong danh sách)
                    </summary>
                    <div className="mt-2">
                        <label htmlFor={manualId} className="block text-xs text-muted">
                            Định dạng hợp lệ: <code className="text-navy">Body#1</code> hoặc <code className="text-navy">TinBao#5</code>
                        </label>
                        <input
                            id={manualId}
                            value={value}
                            onChange={(e) => handleManualChange(e.target.value)}
                            maxLength={120}
                            placeholder="VD: Body#1 hoặc TinBao#5"
                            className="mt-1 block w-full rounded border border-line bg-white px-2.5 py-1.5 text-sm"
                        />
                        {manualError && (
                            <p role="alert" className="mt-1 text-xs font-medium text-red-700">
                                {manualError}
                            </p>
                        )}
                    </div>
                </details>
            )}
        </div>
    );
}
