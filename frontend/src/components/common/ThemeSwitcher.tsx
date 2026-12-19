import { useEffect, useState } from 'react';

const THEME_KEY = 'qltldt.theme';
const THEMES = [
    { id: 'control', label: 'CONTROL' },
    { id: 'magnus', label: 'MAGNUS' },
    { id: 'deus', label: 'DEUS' },
    { id: 'light', label: 'SÁNG' },
] as const;

type ThemeId = (typeof THEMES)[number]['id'];

export default function ThemeSwitcher() {
    const [theme, setTheme] = useState<ThemeId>(() => {
        const saved = localStorage.getItem(THEME_KEY) as ThemeId | null;
        return THEMES.some((t) => t.id === saved) ? (saved as ThemeId) : 'control';
    });

    useEffect(() => {
        document.documentElement.dataset.theme = theme;
        localStorage.setItem(THEME_KEY, theme);
    }, [theme]);

    return (
        <div className="flex border border-[var(--noir-border)] bg-[var(--noir-surface)]">
            {THEMES.map((t) => (
                <button
                    key={t.id}
                    type="button"
                    onClick={() => setTheme(t.id)}
                    className={`px-2.5 py-1 text-[10px] noir-mono font-bold uppercase transition ${
                        theme === t.id
                            ? 'bg-[var(--noir-accent)] text-[#F5F3EE]'
                            : 'bg-[var(--noir-surface)] text-[var(--noir-muted)] hover:text-[var(--noir-text)]'
                    }`}
                >
                    {t.label}
                </button>
            ))}
        </div>
    );
}
