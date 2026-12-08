import { useAuth } from '../../hooks/useAuth';
import authHelper from '../../features/auth/authHelper';
import CitizenDashboard from './CitizenDashboard';
import OfficerDashboard from './OfficerDashboard';
import AdminDashboard from './AdminDashboard';

export default function UserDashboard() {
  const { user } = useAuth();
  if (!user) return null;

  if (authHelper.isCitizen()) {
    return <CitizenDashboard />;
  }

  if (authHelper.isAdmin()) {
    return <AdminDashboard />;
  }

  return <OfficerDashboard />;
}
