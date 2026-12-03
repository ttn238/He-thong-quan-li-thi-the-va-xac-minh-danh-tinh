import type { ReactNode } from 'react';
import { Navigate, Route, Routes } from 'react-router-dom';
import Login from '../pages/auth/Login';
import BodyProfile from '../pages/bodies/BodyProfile';
import UserDashboard from '../pages/dashboard/UserDashboard';
import AiResultPage from '../pages/identification/AiResultPage';
import UserManagement from '../pages/users/UserManagement';
import RoleManagement from '../pages/roles/RoleManagement';
import StorageManagement from '../pages/storage/StorageManagement';
import { BodyDetailPage, BodyListPage } from '../pages/bodies';
import MissingPersonManagement from '../pages/missing-persons/MissingPersonManagement';
import ReportIncident from '../pages/incidents/ReportIncident';
import { authService } from '../services/authService';

function RequireAuth({ children }: { children: ReactNode }) {
    return authService.getSession() ? <>{children}</> : <Navigate to="/login" replace />;
}

export default function AppRoutes() {
    return <Routes>
        <Route path="/login" element={<Login />} />
        <Route path="/dashboard" element={<RequireAuth><UserDashboard /></RequireAuth>} />
        <Route path="/bodies" element={<RequireAuth><BodyListPage /></RequireAuth>} />
        <Route path="/bodies/:id" element={<RequireAuth><BodyDetailPage /></RequireAuth>} />
        <Route path="/identification/ai-result" element={<RequireAuth><AiResultPage /></RequireAuth>} />
        <Route path="/identification/ai-result/:requestId" element={<RequireAuth><AiResultPage /></RequireAuth>} />
        <Route path="/users" element={<RequireAuth><UserManagement /></RequireAuth>} />
        <Route path="/admin/users" element={<RequireAuth><UserManagement /></RequireAuth>} />
        <Route path="/roles" element={<RequireAuth><RoleManagement /></RequireAuth>} />
        <Route path="/admin/roles" element={<RequireAuth><RoleManagement /></RequireAuth>} />
        <Route path="/storage" element={<RequireAuth><StorageManagement /></RequireAuth>} />
        <Route path="/storage/locations" element={<RequireAuth><StorageManagement /></RequireAuth>} />
        <Route path="/bodies/:id/images" element={<RequireAuth><BodyProfile /></RequireAuth>} />
        <Route path="/missing-persons" element={<RequireAuth><MissingPersonManagement /></RequireAuth>} />
        <Route path="/incidents/report" element={<RequireAuth><ReportIncident /></RequireAuth>} />
        <Route path="*" element={<Navigate to="/login" replace />} />
    </Routes>;
}
