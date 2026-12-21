import { describe, it } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const frontendSrc = path.resolve(__dirname, '../../frontend/src');

function readSrc(relPath) {
  return fs.readFileSync(path.join(frontendSrc, relPath), 'utf8');
}

describe('Web Cổng Công dân (~20%) - Routes, Khẩn cấp & Nhãn trung tính', () => {
  it('yêu cầu đăng nhập cho /dashboard và mở công khai /incidents/report, /incidents/track', () => {
    const routes = readSrc('routes/AppRoutes.tsx');
    const publicSection = routes.split('<Route element={<CitizenNoirLayout />}>')[1] ?? '';
    assert.ok(publicSection.includes('<RequireAuth><CitizenDashboard /></RequireAuth>'));
    assert.ok(publicSection.includes('<Route path="/incidents/report" element={<ReportIncident />} />'));
    assert.ok(publicSection.includes('<Route path="/incidents/track" element={<TrackIncidentPage />} />'));
    assert.ok(!publicSection.includes('<RequireAuth><ReportIncident'));
    assert.ok(!publicSection.includes('<RequireAuth><TrackIncidentPage'));
  });

  it('tích hợp nút KHẨN CẤP 1-chạm (GPS + Camera + 113/115) tại Login, Dashboard và ReportIncident', () => {
    const sos = readSrc('components/common/EmergencySosButton.tsx');
    const login = readSrc('pages/auth/Login.tsx');
    const dashboard = readSrc('pages/dashboard/CitizenDashboard.tsx');
    const report = readSrc('pages/incidents/ReportIncident.tsx');

    assert.ok(sos.includes('navigator.geolocation.getCurrentPosition'));
    assert.ok(sos.includes('tel:113'));
    assert.ok(sos.includes('tel:115'));
    assert.ok(sos.includes('capture="environment"'));
    assert.ok(sos.includes('submitEmergency'));

    assert.ok(login.includes('<EmergencySosButton'));
    assert.ok(dashboard.includes('<EmergencySosButton'));
    assert.ok(report.includes('<EmergencySosButton'));
  });

  it('đảm bảo 4 nút chính hiển thị ngay trên Dashboard', () => {
    const dashboard = readSrc('pages/dashboard/CitizenDashboard.tsx');
    assert.ok(dashboard.includes('BÁO TIN HIỆN TRƯỜNG'));
    assert.ok(dashboard.includes('BÁO NGƯỜI MẤT TÍCH'));
    assert.ok(dashboard.includes('TRA CỨU HỒ SƠ'));
  });

  it('đã thay thế các nhãn trạng thái nhạy cảm phía người dân sang ngôn từ trung tính', () => {
    const missingTypes = readSrc('types/MissingPerson.ts');
    assert.ok(!missingTypes.includes('Có hồ sơ nghi vấn'));
    assert.ok(!missingTypes.includes('Đã tìm thấy'));
    assert.ok(!missingTypes.includes('Đã xác định'));
    assert.ok(missingTypes.includes('Đang đối chiếu thông tin'));
    assert.ok(missingTypes.includes('Đã hoàn tất xác minh'));
  });

  it('incidentService hỗ trợ submitEmergency, submitIncident và track công khai', () => {
    const svc = readSrc('services/incidentService.ts');
    assert.ok(svc.includes("'/incidents/emergency'"));
    assert.ok(svc.includes("'/incidents/with-images'"));
    assert.ok(svc.includes("'/incidents/track'"));
  });

  it('TrackIncidentPage không còn hiển thị form xử lý nội bộ của cán bộ', () => {
    const track = readSrc('pages/incidents/TrackIncidentPage.tsx');
    assert.ok(!track.includes('InlineEditor'));
    assert.ok(!track.includes('incidentService.process'));
  });
});
