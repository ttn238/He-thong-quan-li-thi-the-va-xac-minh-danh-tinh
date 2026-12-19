const DB_NAME = 'deathmgmt-offline-queue';
const STORE_NAME = 'pendingIncidents';
const DB_VERSION = 1;

export interface OfflineIncidentDraft {
    id: string;
    createdAt: string;
    maLoaiTinBao: number;
    tieuDe: string;
    noiDung: string;
    thoiGianXayRa: string;
    diaDiem: string;
    latitude?: number;
    longitude?: number;
    mucDoUuTien: string;
    anDanh: boolean;
    hoTenNguoiBao?: string;
    soDienThoaiNguoiBao?: string;
    files: { name: string; type: string; buffer: ArrayBuffer }[];
}

function openDb(): Promise<IDBDatabase> {
    return new Promise((resolve, reject) => {
        const req = indexedDB.open(DB_NAME, DB_VERSION);
        req.onupgradeneeded = () => {
            const db = req.result;
            if (!db.objectStoreNames.contains(STORE_NAME)) {
                db.createObjectStore(STORE_NAME, { keyPath: 'id' });
            }
        };
        req.onsuccess = () => resolve(req.result);
        req.onerror = () => reject(req.error);
    });
}

export const offlineIncidentQueue = {
    async enqueue(draft: OfflineIncidentDraft): Promise<void> {
        const db = await openDb();
        await new Promise<void>((resolve, reject) => {
            const tx = db.transaction(STORE_NAME, 'readwrite');
            tx.objectStore(STORE_NAME).put(draft);
            tx.oncomplete = () => resolve();
            tx.onerror = () => reject(tx.error);
        });
        db.close();
    },

    async getAll(): Promise<OfflineIncidentDraft[]> {
        const db = await openDb();
        const items = await new Promise<OfflineIncidentDraft[]>((resolve, reject) => {
            const tx = db.transaction(STORE_NAME, 'readonly');
            const req = tx.objectStore(STORE_NAME).getAll();
            req.onsuccess = () => resolve((req.result as OfflineIncidentDraft[]) ?? []);
            req.onerror = () => reject(req.error);
        });
        db.close();
        return items;
    },

    async remove(id: string): Promise<void> {
        const db = await openDb();
        await new Promise<void>((resolve, reject) => {
            const tx = db.transaction(STORE_NAME, 'readwrite');
            tx.objectStore(STORE_NAME).delete(id);
            tx.oncomplete = () => resolve();
            tx.onerror = () => reject(tx.error);
        });
        db.close();
    },
};
