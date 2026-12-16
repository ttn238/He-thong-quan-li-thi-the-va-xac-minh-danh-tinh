// Các chuỗi class Tailwind dùng lại nhiều lần trong thư mục ai-result (giữ nguyên bảng màu dự án)
export const S = {
    card: 'rounded-md border border-line bg-white p-4',
    cardWarn: 'rounded-md border border-amber-300 bg-amber-50 p-4',
    head: 'mb-2.5 flex flex-wrap items-center justify-between gap-2',
    title: 'm-0 text-[15px] font-semibold text-navy',
    muted: 'my-1 text-[13px] text-muted',
    tag: 'inline-flex items-center rounded-full bg-blue-100 px-2 py-0.5 text-xs font-medium text-navy',
    tagWarn: 'inline-flex items-center rounded-full bg-amber-100 px-2 py-0.5 text-xs font-medium text-amber-800',
    btn: 'cursor-pointer rounded border-0 bg-navy px-4 py-2 text-sm font-semibold text-white hover:bg-navy-dark disabled:cursor-not-allowed disabled:opacity-60',
    btnGhost: 'cursor-pointer rounded border border-navy bg-white px-4 py-2 text-sm font-semibold text-navy hover:bg-soft disabled:cursor-not-allowed disabled:opacity-60',
    link: 'cursor-pointer border-0 bg-transparent p-0 text-[13px] font-medium text-brand hover:underline',
    item: 'relative rounded-md border border-line bg-soft px-3 py-2.5 text-sm transition-colors',
    itemLow: 'relative rounded-md border border-amber-300 bg-amber-50 px-3 py-2.5 text-sm transition-colors',
    itemActive: 'ring-2 ring-brand bg-blue-50/70',
    kv: 'm-0 grid grid-cols-1 gap-x-3 gap-y-1.5 text-sm sm:grid-cols-[150px_1fr] [&>dt]:text-muted [&>dd]:m-0 [&>dd]:min-w-0 [&>dd]:break-words',
    state: 'rounded-md border border-line bg-white p-6 text-center',
    stepBadge: 'inline-flex items-center rounded-full bg-navy px-2.5 py-0.5 text-xs font-semibold text-white',
} as const;
