import type { ReactNode } from 'react';
import { Navigate, Route, Routes } from 'react-router-dom';
import CitizenNoirLayout from '../layouts/CitizenNoirLayout';
import Login from '../pages/auth/Login';
import ChangePassword from '../pages/auth/ChangePassword';
import CitizenDashboard from '../pages/dashboard/CitizenDashboard';
import MissingPersonManagement from '../pages/missing-persons/MissingPersonManagement';
import ReportIncident from '../pages/incidents/ReportIncident';
import TrackIncidentPage from '../pages/incidents/TrackIncidentPage';
import NotificationsPage from '../pages/notifications/NotificationsPage';
import { authService } from '../services/authService';

function RequireAuth({ children }: { children: ReactNode }) {
    return authService.getSession() ? <>{children}</> : <Navigate to="/login" replace />;
}

function PublicOnly({ children }: { children: ReactNode }) {
    return authService.getSession() ? <Navigate to="/dashboard" replace /> : <>{children}</>;
}

/**
 * Web Frontend tối giản: 100% Cổng Công dân PWA theo Noir / Brutalist UI Kit.
 */
export default function AppRoutes() {
    return (
        <Routes>
            <Route path="/" element={<Navigate to="/dashboard" replace />} />
            <Route path="/login" element={<PublicOnly><Login /></PublicOnly>} />

            <Route element={<CitizenNoirLayout />}>
                <Route path="/incidents/report" element={<ReportIncident />} />
                <Route path="/incidents/track" element={<TrackIncidentPage />} />

                <Route
                    path="/dashboard"
                    element={<RequireAuth><CitizenDashboard /></RequireAuth>}
                />
                <Route
                    path="/notifications"
                    element={<RequireAuth><NotificationsPage /></RequireAuth>}
                />
                <Route
                    path="/missing-persons"
                    element={<RequireAuth><MissingPersonManagement /></RequireAuth>}
                />
                <Route
                    path="/change-password"
                    element={<RequireAuth><ChangePassword /></RequireAuth>}
                />
                <Route
                    path="*"
                    element={
                        <div className="dossier-panel dossier-corners p-8 text-center">
                            <div className="text-3xl font-extrabold noir-mono text-[#B72C32]">404</div>
                            <div className="mt-2 text-sm font-bold uppercase text-[#F1EFEA]">
                                KHÔNG TÌM THẤY TRANG
                            </div>
                            <p className="mt-1 text-xs noir-mono text-[#968D7E]">
                                Đường dẫn không tồn tại trên Cổng Công dân PWA.
                            </p>
                        </div>
                    }
                />
            </Route>
        </Routes>
    );
}
