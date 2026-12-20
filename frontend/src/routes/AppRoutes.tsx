import type { ReactNode } from 'react';
import { Navigate, Route, Routes } from 'react-router-dom';
import { AdminLayout, LayoutStatusNotice, MainLayout, OfficerLayout } from '../layouts';
import Login from '../pages/auth/Login';
import ChangePassword from '../pages/auth/ChangePassword';
import BodyProfile from '../pages/bodies/BodyProfile';
import UserDashboard from '../pages/dashboard/UserDashboard';
import AiResultPage from '../pages/identification/AiResultPage';
import MatchingPage from '../pages/identification/MatchingPage';
import RoleManagement from '../pages/roles/RoleManagement';
import AuditLogPage from '../pages/audit/AuditLogPage';
import CaseHistoryPage from '../pages/audit/CaseHistoryPage';
import ReportsPage from '../pages/reports/ReportsPage';
import StorageManagement from '../pages/storage/StorageManagement';
import { BodyDetailPage, BodyListPage } from '../pages/bodies';
import MissingPersonManagement from '../pages/missing-persons/MissingPersonManagement';
import CitizenRegistryPage from '../pages/citizens/CitizenRegistryPage';
import IncidentListPage from '../pages/incidents/IncidentListPage';
import IncidentDetailPage from '../pages/incidents/IncidentDetailPage';
import ReportIncident from '../pages/incidents/ReportIncident';
import TrackIncidentPage from '../pages/incidents/TrackIncidentPage';
import VerificationHistoryPage from '../pages/verification/VerificationHistoryPage';
import VerificationSessionPage from '../pages/verification/VerificationSessionPage';
import HandoverPage from '../pages/handover/HandoverPage';
import UserManagement from '../pages/users/UserManagement';
import ObjectsPage from '../pages/objects/ObjectsPage';
import NotificationsPage from '../pages/notifications/NotificationsPage';
import { authService } from '../services/authService';

function RequireAuth({ children }: { children: ReactNode }) {
    return authService.getSession() ? <>{children}</> : <Navigate to="/login" replace />;
}

function PublicOnly({ children }: { children: ReactNode }) {
    return authService.getSession() ? <Navigate to="/dashboard" replace /> : <>{children}</>;
}

export default function AppRoutes() {
    return (
        <Routes>
            <Route path="/login" element={<PublicOnly><Login /></PublicOnly>} />

            {/* Khu vực chung cho mọi vai trò đã đăng nhập */}
            <Route element={<RequireAuth><MainLayout /></RequireAuth>}>
                <Route path="/dashboard" element={<UserDashboard />} />
                <Route path="/change-password" element={<ChangePassword />} />
                <Route path="/missing-persons" element={<MissingPersonManagement />} />
                <Route path="/incidents/report" element={<ReportIncident />} />
                <Route path="/incidents/track" element={<TrackIncidentPage />} />
                <Route path="/notifications" element={<NotificationsPage />} />
                <Route
                    path="*"
                    element={
                        <LayoutStatusNotice
                            code="404"
                            title="Không tìm thấy trang"
                            description="Đường dẫn bạn yêu cầu không tồn tại trong hệ thống hoặc đã được chuyển sang phân hệ khác."
                        />
                    }
                />
            </Route>

            {/* Khu vực nghiệp vụ Cán bộ (ADMIN, CONG_AN, CONG_AN_DUYET, NHA_XAC) */}
            <Route element={<RequireAuth><OfficerLayout /></RequireAuth>}>
                <Route path="/incidents" element={<IncidentListPage />} />
                <Route path="/citizens" element={<CitizenRegistryPage />} />
                <Route path="/incidents/:id" element={<IncidentDetailPage />} />
                <Route path="/bodies" element={<BodyListPage />} />
                <Route path="/bodies/:id" element={<BodyDetailPage />} />
                <Route path="/bodies/:id/images" element={<BodyProfile />} />
                <Route path="/storage" element={<StorageManagement />} />
                <Route path="/storage/locations" element={<StorageManagement />} />
                <Route path="/identification/ai-result" element={<AiResultPage />} />
                <Route path="/identification/ai-result/:requestId" element={<AiResultPage />} />
                <Route path="/identification/matching" element={<MatchingPage />} />
                <Route path="/verifications" element={<VerificationSessionPage />} />
                <Route path="/verifications/:maXacMinh" element={<VerificationSessionPage />} />
                <Route path="/verifications/history" element={<VerificationHistoryPage />} />
                <Route path="/handover" element={<HandoverPage />} />
                <Route path="/objects" element={<ObjectsPage />} />
                <Route path="/case-history" element={<CaseHistoryPage />} />
                <Route path="/reports" element={<ReportsPage />} />
            </Route>

            {/* Khu vực Quản trị hệ thống (ADMIN) */}
            <Route element={<RequireAuth><AdminLayout /></RequireAuth>}>
                <Route path="/users" element={<UserManagement />} />
                <Route path="/admin/users" element={<UserManagement />} />
                <Route path="/roles" element={<RoleManagement />} />
                <Route path="/admin/roles" element={<RoleManagement />} />
                <Route path="/audit-logs" element={<AuditLogPage />} />
                <Route path="/admin/audit-logs" element={<AuditLogPage />} />
            </Route>
        </Routes>
    );
}
