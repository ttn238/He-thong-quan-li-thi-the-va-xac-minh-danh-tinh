import React from 'react';
import { StorageMovementTimeline } from '../../features/body/StorageMovementTimeline';

interface StorageHistoryModalProps {
  bodyId: number | null;
  onClose: () => void;
}

export const StorageHistoryModal: React.FC<StorageHistoryModalProps> = ({ bodyId, onClose }) => {
  if (!bodyId) return null;

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/60 backdrop-blur-xs p-4"
      onClick={onClose}
    >
      <div
        className="bg-slate-50 rounded-xl shadow-2xl w-full max-w-3xl max-h-[85vh] flex flex-col overflow-hidden border border-slate-200"
        onClick={(e) => e.stopPropagation()}
      >
        <div className="bg-[#0f2b4d] text-white px-5 py-3.5 flex items-center justify-between">
          <div>
            <h3 className="text-base font-bold">Lịch sử di chuyển ngăn — Hồ sơ #{bodyId}</h3>
            <p className="text-xs text-amber-300">
              Theo dõi các lần xếp ngăn và điều chuyển vị trí trong nhà xác
            </p>
          </div>
          <button
            type="button"
            onClick={onClose}
            className="text-slate-300 hover:text-white text-xl leading-none"
          >
            &times;
          </button>
        </div>

        <div className="p-4 overflow-y-auto">
          <StorageMovementTimeline bodyId={bodyId} />
        </div>
      </div>
    </div>
  );
};

export default StorageHistoryModal;
