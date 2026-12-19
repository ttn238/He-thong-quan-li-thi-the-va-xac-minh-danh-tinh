# MA TRẬN PHÂN QUYỀN & KIỂM SOÁT TRUY CẬP 2 LỚP (QLTT-131)

- **Mã Jira:** QLTT-131 — `(RÀ SOÁT) Phân quyền & Kiểm soát truy cập`
- **Người thực hiện:** Nguyễn Ngọc Ngà
- **Nguyên tắc cốt lõi:** *"Đúng người – Đúng vai trò – Đúng phạm vi dữ liệu"* từ tầng API Controller (Lớp 1) đến tầng Service / EF Core Interceptor (Lớp 2) và Database (`fn_CoQuyen`, Triggers).

---

## 1. Kiến trúc kiểm soát truy cập 2 lớp

| Lớp kiểm tra | Thành phần thực thi | Mục đích chống lọt quyền |
|---|---|---|
| **Lớp 1 (API Controller)** | `[Authorize]` + `[RequirePermission]` / `[RequireAnyPermission]` ([RequirePermissionAttribute.cs](../../backend/src/DeathManagement.API/Security/RequirePermissionAttribute.cs)) | Chặn ngay tại HTTP pipeline (trả `401` nếu chưa đăng nhập, `403` nếu thiếu claim `RESOURCE:ACTION:SCOPE`). |
| **Lớp 2 (Service & Interceptor)** | `AccessControl.Require*`, `AccessControl.RequireOwnerOrAll`, [AuthorizationSaveChangesInterceptor.cs](../../backend/src/DeathManagement.API/Services/AuthorizationSaveChangesInterceptor.cs) | Bảo vệ khi gọi nội bộ giữa các service/WinForms không đi qua HTTP, kiểm tra phạm vi `OWN` / `PARTIAL` và State Machine. |
| **Lớp 3 (Database)** | `fn_CoQuyen`, `trg_PheDuyet_KiemTra`, `trg_NhatKy_ChiThem` | Chống tự phê duyệt kết luận của chính mình và bảo toàn log `NhatKyHeThong` Append-Only. |

---

## 2. Ma trận phân quyền toàn bộ API (`Controller -> Role -> RESOURCE:ACTION:SCOPE`)

| Controller / Nhóm API | Endpoint tiêu biểu | Quyền yêu cầu | `ADMIN` | `CONG_AN` | `CONG_AN_DUYET` | `NHA_XAC` | `NGUOI_DAN` |
|---|---|---|---|---|---|---|---|
| **UserController** | `GET/POST/PUT /api/v1/users`, lock, reset-password | `ACCOUNT:VIEW/CREATE/UPDATE` | `ALL` | ❌ (chỉ `/me`) | ❌ (chỉ `/me`) | ❌ (chỉ `/me`) | ❌ (chỉ `/me`) |
| **RoleController** | `GET/PUT /api/v1/roles` | `PERMISSION:VIEW/UPDATE` | `ALL` | ❌ | ❌ | ❌ | ❌ |
| **AuditLogController** | `GET /api/v1/audit-logs`, `login-history` | `AUDIT:VIEW` + `RequireAdmin` | `ALL` | ❌ | ❌ | ❌ | ❌ |
| **BodyController** | `GET /api/v1/bodies` | `BODY:VIEW` | `ALL` | `ALL` | `ALL` | `PARTIAL` | ❌ |
| **BodyController** | `POST /api/v1/bodies` | `BODY:CREATE` | ❌ | `ALL` | `ALL` | ❌ | ❌ |
| **BodyController** | `PUT/PATCH /api/v1/bodies/{id}`, `close`, `reopen` | `BODY:UPDATE` | ❌ | `ALL` | `ALL` | `PARTIAL` | ❌ |
| **BodyController** | `DELETE /api/v1/bodies/{id}` | `BODY:DELETE` | `ALL` | ❌ | ❌ | ❌ | ❌ |
| **MissingPersonController** | `GET /api/v1/missing-persons` | `MISSING_PERSON:VIEW` | ❌ | `ALL` | `ALL` | ❌ | `OWN` |
| **MissingPersonController** | `POST/PUT/PATCH /api/v1/missing-persons` | `MISSING_PERSON:CREATE/UPDATE` | ❌ | `ALL` | `ALL` | ❌ | `OWN` |
| **IncidentController** | `GET/POST/PUT /api/v1/incidents` | `INCIDENT:VIEW/CREATE/UPDATE` | `VIEW:ALL` | `ALL` | `ALL` | ❌ | `OWN` |
| **IncidentController** | `POST /api/v1/incidents/{id}/process` | `INCIDENT:CONFIRM` | ❌ | `ALL` | `ALL` | ❌ | ❌ |
| **IdentificationController** | `POST /api/v1/identification/match`, `GET candidates` | `MATCHING:VIEW/CREATE` | `VIEW/UPDATE` | `ALL` | `ALL` | ❌ | ❌ |
| **VerificationController** | `GET /api/v1/verifications/history` | `VERIFICATION:VIEW` | `ALL` | `ALL` | `ALL` | ❌ | ❌ |
| **VerificationController** | `POST /api/v1/verifications`, `POST /{id}/conclude` | `VERIFICATION:CREATE/CONFIRM` | ❌ | `ALL` | `ALL` | ❌ | ❌ |
| **VerificationController** | `POST /api/v1/verifications/{id}/approve` | `VERIFICATION:APPROVE` | ❌ | ❌ | **`ALL` (Duy nhất)** | ❌ | ❌ |
| **HandoverController** | `GET/POST /api/v1/handovers`, `inspect`, `deliver`, `confirm` | `HANDOVER:VIEW/CREATE/UPDATE/HANDOVER/CONFIRM` | ❌ | `ALL` | `ALL` | `ALL` | ❌ |
| **StorageController** | `GET/POST/PUT /api/v1/storage-locations`, `zones` | `STORAGE:VIEW/CREATE/UPDATE/DELETE` | `ALL` | `V,U` | `V,U` | `V,C,U` | ❌ |
| **ObjectController** | `GET/POST/PUT/DELETE /api/v1/objects` | `OBJECT:VIEW/CREATE/UPDATE/DELETE` | ❌ | `V,C,U` | `V,C,U` | `V,C,U` | ❌ |
| **ReportController** | `GET /api/v1/reports/statistics`, `dashboard-charts` | `REPORT:VIEW` / `VERIFICATION:APPROVE` | `ALL` | `ALL` | `ALL` | `PARTIAL` | ❌ |
| **CaseHistoryController** | `GET /api/v1/case-history/timeline` | `BODY:VIEW` / `INCIDENT:VIEW` / `AUDIT:VIEW` | `ALL` | `ALL` | `ALL` | `PARTIAL` | `OWN` |
| **NotificationController** | `GET/PATCH /api/v1/notifications` | `[Authorize]` + `MaTaiKhoan == UserId` | `OWN` | `OWN` | `OWN` | `OWN` | `OWN` |

---

## 3. Các chốt chặn nghiệp vụ nhạy cảm đã kiểm chứng

1. **Chỉ `CONG_AN_DUYET` mới có quyền `VERIFICATION:APPROVE`:** `ADMIN`, `CONG_AN`, `NHA_XAC`, `NGUOI_DAN` đều bị chặn ở cả Layer 1 (`[RequirePermission("VERIFICATION", "APPROVE")]`) và Layer 2 (`AccessControl.Require`).
2. **Ngăn chặn leo thang dọc (Vertical Privilege Escalation):** Vai trò thấp hơn (`NGUOI_DAN`, `NHA_XAC`, `CONG_AN`) không có `ACCOUNT:*`, `PERMISSION:*`, `AUDIT:VIEW` nên bị từ chối `403` khi gọi API quản trị.
3. **Ngăn chặn leo thang ngang / IDOR (Horizontal Privilege Escalation):** `NGUOI_DAN` mang phạm vi `ScopeOwn`, bị kiểm tra `MaNguoiTao == UserId` tại `MissingPersonService`, `AuthorizationSaveChangesInterceptor`, và `MaTaiKhoan == UserId` tại `NotificationController`.
4. **Bảo vệ tài khoản `ADMIN` duy nhất & chống tự nâng/hạ quyền:** `UserService` và `RoleService` chặn tự khóa, tự xóa, và hạ quyền Admin cuối cùng của hệ thống.
