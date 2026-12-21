<div align="center">

**TRƯỜNG ĐẠI HỌC GIAO THÔNG VẬN TẢI PHÂN HIỆU TẠI TP. HỒ CHÍ MINH**

*[Chèn Logo Trường ĐH GTVT Phân hiệu tại TP.HCM]*

**KHOA KỸ THUẬT CÔNG NGHỆ - BỘ MÔN CÔNG NGHỆ THÔNG TIN**

**BÁO CÁO BÀI TẬP LỚN**

**HỌC PHẦN: LẬP TRÌNH TRỰC QUAN**

**ĐỀ TÀI: QUẢN LÝ THI THỂ VÀ XÁC MINH DANH TÍNH**

</div>

| Giảng viên hướng dẫn: | *(Điền tên Giảng viên hướng dẫn)* |
| MSSV: | 6551071060 |
| Sinh viên thực hiện: | TRẦN THẢO NƯƠNG (Nhóm trưởng) – Nguyễn Hữu Khoa – Nguyễn Ngọc Ngà – Ngọc Tú – SV 6551071094 |
| Lớp: | CQ.65.CNTT |
| Học kỳ: | Học kỳ 1 - Năm học 2026-2027 |

*(Ngắt trang)*

<div align="center">

**TRƯỜNG ĐẠI HỌC GIAO THÔNG VẬN TẢI PHÂN HIỆU TẠI TP. HỒ CHÍ MINH**

*[Chèn Logo Trường ĐH GTVT Phân hiệu tại TP.HCM]*

**KHOA KỸ THUẬT CÔNG NGHỆ - BỘ MÔN CÔNG NGHỆ THÔNG TIN**

**BÁO CÁO BÀI TẬP LỚN**

**HỌC PHẦN: LẬP TRÌNH TRỰC QUAN**

**ĐỀ TÀI: QUẢN LÝ THI THỂ VÀ XÁC MINH DANH TÍNH**

</div>

| Giảng viên hướng dẫn: | *(Điền tên Giảng viên hướng dẫn)* |
| MSSV: | 6551071060 |
| Sinh viên thực hiện: | TRẦN THẢO NƯƠNG (Nhóm trưởng) – Nguyễn Hữu Khoa – Nguyễn Ngọc Ngà – Ngọc Tú – SV 6551071094 |
| Lớp: | CQ.65.CNTT |
| Học kỳ: | Học kỳ 1 - Năm học 2026-2027 |

*(Ngắt trang)*

# LỜI MỞ ĐẦU

Trong bối cảnh chuyển đổi số quốc gia theo tinh thần Đề án 06 của Chính phủ và tiến trình xây dựng Cơ sở dữ liệu quốc gia về dân cư, Cơ sở dữ liệu Căn cước của Bộ Công an Việt Nam, công tác tiếp nhận tin báo người mất tích, quản lý hồ sơ tử thi chưa rõ danh tính và xác minh nhân thân giữ vai trò đặc biệt quan trọng. Đây không chỉ là nhiệm vụ nghiệp vụ phục vụ công tác điều tra, quản lý trật tự an toàn xã hội của lực lượng Công an nhân dân mà còn mang ý nghĩa nhân đạo sâu sắc trong việc giúp các gia đình sớm tìm lại được người thân thất lạc.

Tuy nhiên, công tác quản trị và xử lý hồ sơ tử thi vô danh tại nhiều đơn vị cơ sở, nhà xác bệnh viện và cơ quan chức năng hiện nay vẫn gặp nhiều khó khăn khi hồ sơ còn phân tán giữa sổ sách ghi chép thủ công, tệp tin rời rạc và thiếu sự liên thông dữ liệu tức thời giữa hiện trường với cơ quan tiếp nhận. Thực trạng này đã dẫn đến nhiều bất cập nghiêm trọng: dữ liệu người mất tích và hồ sơ thi thể khó đối chiếu chéo nhanh chóng; tin báo hiện trường từ người dân thiếu tọa độ GPS chính xác và thông tin vật chứng; thao tác nhập liệu giấy tờ tùy thân, biển số xe tốn nhiều công sức; việc quản lý ngăn lạnh lưu trữ dễ xảy ra nhầm lẫn sức chứa; và thiếu cơ chế kiểm soát phân quyền chặt chẽ nhằm bảo vệ tuyệt đối hình ảnh nhạy cảm của tử thi.

Xuất phát từ đòi hỏi cấp thiết của thực tiễn, nhóm chúng em đã lựa chọn đề tài: **"Phân tích, thiết kế và xây dựng Hệ thống Quản lý Thi thể và Xác minh Danh tính"** cho bài tập lớn học phần Lập trình trực quan. Đề tài được nhóm triển khai bài bản theo mô hình quản lý dự án Agile trên Jira gồm **14 Epic (QLTT-1 đến QLTT-14)**, vận dụng phương pháp luận phân tích hướng cấu trúc (BFD 7 nhánh chức năng, DFD Mức 0, Mức 1 và Mức 2 bảo toàn thông tin) kết hợp mô hình hóa dữ liệu quan hệ (ERD 27 thực thể, RDM, chuẩn hóa 3NF), từ đó hiện thực hóa thành giải pháp phần mềm tích hợp gồm ứng dụng **Desktop WinForms (.NET 10)** dành cho cán bộ nội bộ, cổng **Web Responsive / PWA (React + TypeScript)** dành cho người dân, **CSDL SQL Server** với cơ chế phân quyền RBAC 3 lớp và **Microservice AI (Python FastAPI)** hỗ trợ nhận diện vật thể YOLOv8n, OCR tiếng Việt và so khớp hình ảnh 512 chiều theo nguyên tắc **AI chỉ gợi ý xác suất, con người quyết định cuối cùng**.

Nhóm chúng em xin bày tỏ lòng biết ơn sâu sắc đến Giảng viên hướng dẫn học phần Lập trình trực quan đã tận tình truyền đạt kiến thức chuyên môn quý báu, đóng góp những ý kiến định hướng khoa học sâu sắc giúp nhóm hoàn thiện bài tập lớn này một cách bài bản và đúng chuẩn mực học thuật.

*(Ngắt trang)*

# NHẬN XÉT CỦA GIẢNG VIÊN HƯỚNG DẪN

........................................................................................................................................

........................................................................................................................................

........................................................................................................................................

........................................................................................................................................

........................................................................................................................................

........................................................................................................................................

........................................................................................................................................

Tp. Hồ Chí Minh, ngày ...... tháng ...... năm 2026.

| Giảng viên hướng dẫn |
| *(Ký và ghi rõ họ tên)* |

*(Ngắt trang)*

# MỤC LỤC

- LỜI MỞ ĐẦU
- NHẬN XÉT CỦA GIẢNG VIÊN HƯỚNG DẪN
- DANH MỤC HÌNH ẢNH VÀ SƠ ĐỒ
- DANH MỤC BẢNG BIỂU
- DANH MỤC CÁC TỪ VIẾT TẮT
- CHƯƠNG 1: TỔNG QUAN VỀ CƠ SỞ KHẢO SÁT
  - 1.1. Giới thiệu về đơn vị/cơ sở nơi khảo sát
    - 1.1.1. Bối cảnh khảo sát và định hướng chuyển đổi số
    - 1.1.2. Hiện trạng và các điểm nghẽn trong công tác quản lý
    - 1.1.3. Mục tiêu và giải pháp của hệ thống thông tin mới
  - 1.2. Sơ đồ tổ chức của cơ sở khảo sát
    - 1.2.1. Mô hình tổ chức phân cấp 5 vai trò nghiệp vụ
    - 1.2.2. Phân định chức năng và nhiệm vụ cụ thể của từng cấp
- CHƯƠNG 2: CƠ SỞ LÝ THUYẾT
  - 2.1. Phương pháp luận phân tích hướng cấu trúc
    - 2.1.1. Biểu đồ phân rã chức năng (BFD)
    - 2.1.2. Biểu đồ luồng dữ liệu (DFD) và ký pháp Gane & Sarson
  - 2.2. Phương pháp luận thiết kế cơ sở dữ liệu quan hệ
    - 2.2.1. Mô hình thực thể liên kết (ERD)
    - 2.2.2. Quy tắc chuyển đổi từ mô hình ERD sang mô hình quan hệ
  - 2.3. Lý thuyết chuẩn hóa dữ liệu
    - 2.3.1. Phụ thuộc hàm và các dạng dị thường dữ liệu
    - 2.3.2. Các dạng chuẩn cơ bản (1NF, 2NF, 3NF, BCNF)
  - 2.4. Phương pháp thu thập và phân tích thông tin hiện trạng
  - 2.5. Kiến trúc công nghệ, nền tảng trực quan và Trí tuệ nhân tạo ứng dụng
- CHƯƠNG 3: PHÂN TÍCH HỆ THỐNG
  - 3.1. Mô tả bài toán
    - 3.1.1. Phân hệ quản lý tài khoản, phân quyền RBAC và nhật ký hệ thống
    - 3.1.2. Phân hệ tiếp nhận tin báo hiện trường và phân tích ảnh AI
    - 3.1.3. Phân hệ quản lý hồ sơ thi thể và kho lưu trữ ngăn lạnh nhà xác
    - 3.1.4. Phân hệ quản lý hồ sơ người mất tích và tra cứu công khai
    - 3.1.5. Phân hệ đối sánh đa tiêu chí AI Matching và xác minh danh tính
    - 3.1.6. Phân hệ phê duyệt, bàn giao thi thể và thống kê báo cáo
  - 3.2. Sơ đồ phân cấp chức năng BFD
  - 3.3. Bảng phân tích xác định tiến trình, tác nhân và hồ sơ
  - 3.4. Biểu đồ luồng dữ liệu (DFD)
    - 3.4.1. Biểu đồ luồng dữ liệu mức ngữ cảnh (Mức 0)
    - 3.4.2. Biểu đồ luồng dữ liệu mức đỉnh (Mức 1)
    - 3.4.3. Biểu đồ luồng dữ liệu mức dưới đỉnh (Mức 2)
- CHƯƠNG 4: THIẾT KẾ HỆ THỐNG
  - 4.1. Thiết kế cơ sở dữ liệu
    - 4.1.1. Các thực thể và thuộc tính
    - 4.1.2. Xây dựng mô hình thực thể liên kết (ERD)
    - 4.1.3. Chuyển từ mô hình ERD sang mô hình dữ liệu quan hệ
    - 4.1.4. Chuẩn hóa dữ liệu và ràng buộc toàn vẹn nâng cao
  - 4.2. Xây dựng chương trình
    - 4.2.1. Thiết kế giao diện chính
    - 4.2.2. Thiết kế giao diện cập nhật dữ liệu
    - 4.2.3. Thiết kế giao diện xử lý dữ liệu
- KẾT LUẬN VÀ KIẾN NGHỊ
- TÀI LIỆU THAM KHẢO

# DANH MỤC HÌNH ẢNH VÀ SƠ ĐỒ

- Hình 1.1: Sơ đồ cơ cấu tổ chức phân cấp quản lý và xử lý hồ sơ xác minh danh tính
- Hình 3.1: Sơ đồ phân cấp chức năng BFD (Business Function Diagram) toàn hệ thống
- Hình 3.2: Biểu đồ luồng dữ liệu DFD mức ngữ cảnh (Mức 0)
- Hình 3.3: Biểu đồ luồng dữ liệu DFD mức đỉnh (Mức 1)
- Hình 3.4: DFD mức 2 - Tiến trình 3.0: Tiếp nhận Tin báo & Phân tích AI
- Hình 3.5: DFD mức 2 - Tiến trình 4.0: Quản lý Hồ sơ Thi thể & Kho lưu trữ
- Hình 3.6: DFD mức 2 - Tiến trình 6.0: Đối sánh, Xác minh & Phê duyệt danh tính
- Hình 4.1: Sơ đồ mô hình thực thể liên kết ERD (Entity Relationship Diagram)
- Hình 4.2: Giao diện chính - Đăng nhập hệ thống trên WinForms (`FrmLogin`)
- Hình 4.3: Giao diện chính - Bảng điều khiển tổng quan & Biểu đồ (`FrmDashboard` / `FrmBieuDoDashboard`)
- Hình 4.4: Giao diện chính - Cổng Web Responsive / PWA tiếp nhận tin báo và tìm người thân
- Hình 4.5: Giao diện cập nhật - Tiếp nhận tin báo & Chọn tọa độ GPS (`FrmTiepNhanTinBao`, `FrmGpsPicker`)
- Hình 4.6: Giao diện cập nhật - Quản lý hồ sơ thi thể & Phân bổ ngăn lạnh (`FrmQuanLyThiThe`, `FrmPhanViTriThiThe`)
- Hình 4.7: Giao diện xử lý - Phân tích hình ảnh AI 3 bước (`FrmKetQuaAI`)
- Hình 4.8: Giao diện xử lý - Đối sánh đa tiêu chí & Thẩm tra xác minh (`FrmDoiSanhXacMinh`, `FrmXacMinhDanhTinh`)
- Hình 4.9: Giao diện xử lý - Bàn giao thi thể & Xuất báo cáo tổng hợp (`FrmBanGiaoThiThe`, `FrmThongKeBaoCao`)

# DANH MỤC BẢNG BIỂU

- Bảng 1.1: Tổng hợp hiện trạng và các điểm nghẽn trong công tác quản lý hồ sơ tử thi và người mất tích
- Bảng 1.2: Phân định chức năng và nhiệm vụ cụ thể theo từng cấp quản lý (RBAC)
- Bảng 1.3: Bảng tổng hợp phân công công việc theo thành viên và Epic trên Jira
- Bảng 2.1: Bộ ký pháp biểu đồ luồng dữ liệu theo tiêu chuẩn Gane & Sarson
- Bảng 3.1: Thuyết minh chi tiết các chức năng nghiệp vụ trên sơ đồ BFD
- Bảng 3.2: Ma trận phân tích xác định tiến trình, tác nhân và hồ sơ dữ liệu
- Bảng 4.1: Danh mục 27 thực thể trong cơ sở dữ liệu hệ thống `QL_XACMINHTHITHE`
- Bảng 4.2: Đặc tả chi tiết các thuộc tính, kiểu dữ liệu và ràng buộc các thực thể cốt lõi
- Bảng 4.3: Thống kê các mối quan hệ và bản số (Cardinality) giữa các thực thể
- Bảng 4.4: Danh mục các ràng buộc toàn vẹn nâng cao và Triggers kiểm soát nghiệp vụ

# DANH MỤC CÁC TỪ VIẾT TẮT

| Từ viết tắt | Thuật ngữ tiếng Anh | Ý nghĩa / Diễn giải tiếng Việt |
| AI | Artificial Intelligence | Trí tuệ nhân tạo hỗ trợ trích xuất và đối sánh dữ liệu |
| API | Application Programming Interface | Giao diện lập trình ứng dụng trao đổi dữ liệu RESTful |
| BFD | Business Function Diagram | Biểu đồ phân rã chức năng nghiệp vụ |
| CCCD | — | Căn cước công dân (mã định danh 12 chữ số) |
| CLIP | Contrastive Language-Image Pre-training | Mô hình học sâu trích xuất vector đặc trưng hình ảnh 512 chiều |
| CSDL | Database | Cơ sở dữ liệu |
| DFD | Data Flow Diagram | Biểu đồ luồng dữ liệu |
| EF Core | Entity Framework Core | Thư viện ánh xạ đối tượng - quan hệ trên nền tảng .NET |
| ERD | Entity Relationship Diagram | Mô hình quan hệ thực thể |
| FK | Foreign Key | Khóa ngoại trong bảng dữ liệu quan hệ |
| GPS | Global Positioning System | Hệ thống định vị toàn cầu xác định tọa độ hiện trường |
| JWT | JSON Web Token | Chuẩn mã thông báo xác thực phiên làm việc |
| OCR | Optical Character Recognition | Nhận dạng ký tự quang học trên giấy tờ và biển số xe |
| 1NF / 2NF / 3NF | First/Second/Third Normal Form | Dạng chuẩn 1, dạng chuẩn 2, dạng chuẩn 3 trong chuẩn hóa dữ liệu |
| PBKDF2 | Password-Based Key Derivation Function 2 | Thuật toán băm mật khẩu an toàn kèm muối (Salt) |
| PK | Primary Key | Khóa chính định danh duy nhất của bảng |
| PWA | Progressive Web App | Ứng dụng web tiến bộ hỗ trợ chụp ảnh và định vị trên di động |
| RBAC | Role-Based Access Control | Mô hình kiểm soát truy cập dựa trên vai trò và phạm vi dữ liệu |
| RDM | Relational Data Model | Mô hình dữ liệu quan hệ logic |
| SQL | Structured Query Language | Ngôn ngữ truy vấn dữ liệu có cấu trúc |
| STROBE | STRuctured Observation of the Environment | Kỹ thuật quan sát môi trường thực tế có cấu trúc |
| YOLO | You Only Look Once | Mô hình học sâu phát hiện đối tượng thời gian thực (YOLOv8n) |

*(Ngắt trang)*

# CHƯƠNG 1: TỔNG QUAN VỀ CƠ SỞ KHẢO SÁT

## 1.1. Giới thiệu về đơn vị/cơ sở nơi khảo sát

### 1.1.1. Bối cảnh khảo sát và định hướng chuyển đổi số

Trong bối cảnh triển khai Đề án 06 của Chính phủ về phát triển ứng dụng dữ liệu dân cư, định danh và xác thực điện tử phục vụ chuyển đổi số quốc gia, cùng với việc ban hành Luật Căn cước số 26/2023/QH15, Bộ Công an Việt Nam đã xây dựng và vận hành Cơ sở dữ liệu quốc gia về dân cư, Cơ sở dữ liệu Căn cước và từng bước mở rộng Ngân hàng dữ liệu Gen (ADN) phục vụ công tác quản lý xã hội và nhân đạo. Trong cấu trúc phối hợp liên ngành tại địa phương, lực lượng Công an (Cảnh sát Quản lý hành chính về trật tự xã hội, Cảnh sát hình sự), cơ quan Pháp y, Nhà xác bệnh viện/trung tâm bảo quản và chính quyền cơ sở giữ vai trò nòng cốt trong việc tiếp nhận tin báo người mất tích, xử lý tử thi chưa rõ danh tính và tổ chức xác minh, bàn giao cho thân nhân.

Quy trình nghiệp vụ thực tế tại các đơn vị chức năng thường bao gồm 3 khối công việc liên kết chặt chẽ:

- **Khối Tiếp nhận hiện trường & Tin báo dân sự:** Tiếp nhận thông tin từ người dân đi đường hoặc thân nhân báo tin về tai nạn, phát hiện tử thi vô danh hoặc trình báo người thân mất tích kèm hình ảnh, đặc điểm nhận dạng, địa điểm và thời gian xảy ra vụ việc.
- **Khối Quản lý nhà xác & Bảo quản lưu trữ:** Tiếp nhận tử thi, thu giữ và niêm phong tư trang, đồ vật cá nhân, phương tiện liên quan; sắp xếp bảo quản vào các khu vực/ngăn lạnh phù hợp; theo dõi điều chuyển và thực hiện thủ tục bàn giao khi có quyết định hợp lệ.
- **Khối Giám định, Đối sánh & Xác minh danh tính:** Tổng hợp đặc điểm nhân trắc học, bóc tách giấy tờ tùy thân (CCCD/CMND), biển số xe, đối chiếu chéo hồ sơ tử thi vô danh với cơ sở dữ liệu người mất tích để trình cấp chỉ huy phê duyệt kết luận nhân thân.

### 1.1.2. Hiện trạng và các điểm nghẽn trong công tác quản lý

Khảo sát thực tế quy trình phối hợp giữa cơ quan tiếp nhận tin báo, đơn vị điều tra và bộ phận quản lý nhà xác cho thấy phương thức quản lý truyền thống còn phân tán, phụ thuộc nhiều vào sổ sách giấy, biên bản rời rạc và nhập liệu thủ công. Điều này gây ra 5 nhóm điểm nghẽn nghiêm trọng được tổng hợp trong bảng sau:

Bảng 1.1: Tổng hợp hiện trạng và các điểm nghẽn trong công tác quản lý hồ sơ tử thi và người mất tích

| Nội dung khảo sát | Phương thức hiện tại | Bất cập & Điểm nghẽn thực tế |
| :--- | :--- | :--- |
| Tiếp nhận tin báo hiện trường | Gọi điện thoại / Trình báo trực tiếp / Nhắn tin | Thiếu tọa độ GPS chính xác, thiếu ảnh hiện trường tức thời, dễ sai lệch địa danh hành chính |
| Lưu trữ hồ sơ thi thể & mất tích | Sổ khám nghiệm giấy / File Excel cục bộ | Dữ liệu rời rạc giữa các đơn vị, khó tra cứu chéo đặc điểm nhận dạng (sẹo, hình xăm, chiều cao) |
| Trích xuất giấy tờ & tang vật | Đọc mắt thường và nhập tay thông tin CCCD, biển số | Tốn nhiều thời gian, dễ sai sót ký tự, không tự chuẩn hóa được địa chỉ hành chính |
| Quản lý ngăn lạnh nhà xác | Sổ theo dõi bàn giao viết tay / Bảng ghi chú | Khó kiểm soát sức chứa thực tế của từng ngăn lạnh, dễ xếp nhầm hoặc thiếu lịch sử điều chuyển |
| Bảo mật ảnh & Kiểm soát phê duyệt | Chia sẻ file nội bộ qua nhóm chat / USB | Nguy cơ lộ lọt hình ảnh tử thi nhạy cảm; thiếu cơ chế tách bạch người lập và người phê duyệt |

### 1.1.3. Mục tiêu và giải pháp của hệ thống thông tin mới

Trước thực trạng trên, nhóm đã thiết kế và xây dựng **Hệ thống Quản lý Thi thể và Xác minh Danh tính (`QL_XACMINHTHITHE`)** nhằm số hóa toàn diện quy trình nghiệp vụ với 5 mục tiêu cụ thể:

- **Chuẩn hóa & Tập trung hóa Dữ liệu (3NF):** Xây dựng cơ sở dữ liệu quan hệ thống nhất trên Microsoft SQL Server gồm 27 bảng, kiểm soát chuyển trạng thái bằng Máy trạng thái (`fn_ChuyenTrangThaiHopLe`) và lưu vết mọi thao tác vào Nhật ký hệ thống bất biến (`NhatKyHeThong`).
- **Tách biệt giao diện theo đối tượng sử dụng:** Phát triển ứng dụng Desktop WinForms (.NET 10) đảm nhận ~80% nghiệp vụ chuyên sâu cho cán bộ nội bộ, kết hợp cổng Web Responsive / PWA (React + TypeScript) cho phép người dân chụp ảnh nhanh, tự động bắt tọa độ GPS gửi tin báo và khai báo tìm người thân.
- **Tích hợp AI hỗ trợ quyết định đa mô hình:** Xây dựng Microservice Python FastAPI tích hợp `YOLOv8n` nhận diện vật thể/màu sắc, `RapidOCR / PaddleOCR / VietOCR` bóc tách CCCD và biển số xe, `Nominatim` chuẩn hóa tọa độ địa chỉ, và `OpenCLIP / Hybrid Spatial-HOG 512d` tính độ tương đồng Cosine hình ảnh.
- **Tuân thủ nguyên tắc pháp lý – đạo đức:** AI chỉ cung cấp điểm số gợi ý xác suất (%), tuyệt đối không tự động kết luận danh tính; quyết định cuối cùng thuộc về Cán bộ có thẩm quyền và bắt buộc người phê duyệt khác người lập xác minh.
- **Bảo vệ tuyệt đối dữ liệu nhạy cảm:** Áp dụng phân quyền RBAC 3 lớp theo phạm vi (`ALL`, `PARTIAL`, `OWN`) và cờ `LaNhayCam` nhằm chặn hoàn toàn người dân hoặc đối tượng không có thẩm quyền tiếp cận ảnh thi thể.

## 1.2. Sơ đồ tổ chức của cơ sở khảo sát

### 1.2.1. Mô hình tổ chức phân cấp 5 vai trò nghiệp vụ

Cơ cấu tổ chức vận hành và phân quyền trong Hệ thống Quản lý Thi thể và Xác minh Danh tính được thiết lập theo mô hình 5 nhóm tác nhân chặt chẽ từ cấp quản trị, lãnh đạo phê duyệt đến cán bộ chuyên trách và người dân:

*[Chèn Hình 1.1: Sơ đồ cơ cấu tổ chức phân cấp quản lý và xử lý hồ sơ xác minh danh tính — Cấp 1: Quản trị hệ thống (ADMIN); Cấp 2: Lãnh đạo phê duyệt (CONG_AN_DUYET); Cấp 3: Cán bộ Công an / Điều tra viên (CONG_AN); Cấp 4: Cán bộ Nhà xác / Lưu trữ (NHA_XAC); Cấp 5: Người dân / Thân nhân (NGUOI_DAN)]*

### 1.2.2. Phân định chức năng và nhiệm vụ cụ thể của từng cấp

Nhằm đảm bảo an toàn thông tin, chống leo thang đặc quyền và quy trách nhiệm rõ ràng, các vai trò được phân định quyền hạn chi tiết theo chuẩn `AuthorizationPolicies.cs` và bảng `VaiTro_Quyen`:

Bảng 1.2: Phân định chức năng và nhiệm vụ cụ thể theo từng cấp quản lý (RBAC)

| Cấp bậc / Đối tượng | Vai trò hệ thống (Role) | Quyền hạn và Nhiệm vụ cụ thể trên phần mềm | Phạm vi dữ liệu |
| :--- | :--- | :--- | :--- |
| Quản trị viên hệ thống | `ADMIN` | Quản lý tài khoản (tạo, sửa, khóa/mở khóa, đặt lại mật khẩu), cấu hình ma trận phân quyền RBAC (`VaiTro_Quyen`), quản lý danh mục & kho lưu trữ, xem tin báo/xác minh/audit log và xuất báo cáo tổng hợp. Không trực tiếp phê duyệt xác minh hay bàn giao thi thể. | `ALL` (Quản trị & Giám sát) |
| Lãnh đạo phê duyệt | `CONG_AN_DUYET` | Nắm giữ toàn bộ quyền nghiệp vụ của `CONG_AN` và quyền đặc biệt `VERIFICATION:APPROVE` để phê duyệt hoặc bác bỏ kết luận xác minh danh tính cuối cùng (không tự duyệt hồ sơ do chính mình lập xác minh). | `ALL` (Nghiệp vụ & Phê duyệt) |
| Cán bộ Công an / Điều tra | `CONG_AN` | Tiếp nhận & xác nhận tin báo; lập/cập nhật hồ sơ thi thể và hồ sơ người mất tích; quản lý đồ vật cá nhân; xếp vị trí lưu trữ; chạy đối sánh AI; lập hồ sơ thẩm tra xác minh và lập biên bản bàn giao. | `ALL` (Nghiệp vụ điều tra) |
| Cán bộ Nhà xác / Lưu trữ | `NHA_XAC` | Quản lý sơ đồ ngăn lạnh (`ViTriLuuTru`), tiếp nhận và điều chuyển vị trí thi thể, quản lý đồ vật cá nhân và thực hiện bàn giao thi thể. Xem hồ sơ thi thể, ảnh và báo cáo ở mức giới hạn. Không truy cập hồ sơ người mất tích hay đối sánh AI. | `ALL` (Kho, Đồ vật, Bàn giao) / `PARTIAL` (Thi thể, Ảnh) |
| Người dân / Thân nhân | `NGUOI_DAN` | Gửi tin báo sự việc (ẩn danh hoặc định danh kèm ảnh và GPS), khai báo & cập nhật hồ sơ tìm người mất tích của bản thân, tra cứu công khai và theo dõi tiến độ. Cấm tuyệt đối xem ảnh nhạy cảm của thi thể. | `OWN` (Chỉ dữ liệu của chính mình) |

Quá trình phát triển dự án được tổ chức trên Jira qua **14 Epic (QLTT-1 đến QLTT-14)** với sự phân công cụ thể cho 5 thành viên:

Bảng 1.3: Bảng tổng hợp phân công công việc theo thành viên và Epic trên Jira

| Thành viên (Assignee Jira) | Epic phụ trách chính | Các mảng kỹ thuật & nghiệp vụ đảm nhận |
| :--- | :--- | :--- |
| Nguyễn Hữu Khoa (`huu khoa`) | EPIC 1, EPIC 2, EPIC 13 | Kiến trúc hệ thống, Use Case, Activity, Class Diagram, API Spec; Tài khoản & RBAC, bảng `HinhAnh`; Quản lý thi thể & lịch sử di chuyển; Biểu đồ Dashboard, Docker & Deployment. |
| Trần Thảo Nương (`6551071060`) | EPIC 3, EPIC 14 | Quy trình nghiệp vụ tổng thể, DFD; Thiết kế ERD & triển khai trọn bộ CSDL SQL Server; Login & RBAC, Face Matching (9.6), Xử lý ca không xác định (9.11), Export báo cáo (11.4), Test DB (12.1), Tổng hợp báo cáo. |
| Nguyễn Ngọc Ngà | EPIC 4, EPIC 5, EPIC 6 | Phạm vi đề tài, Sequence Diagram; Login UI, Hash mật khẩu PBKDF2, Tiếp nhận tin báo, Image API, tích hợp YOLOv8 & CLIP/Image Embedding (9.5), Lịch sử Case (11.2), Đánh giá khả thi triển khai (13.2), Báo cáo AI (14.6). |
| Ngọc Tú (`Ngoctus`) | EPIC 8, EPIC 9, EPIC 11 | Danh sách chức năng, bảng `NguoiMatTich`, Seed Data; tích hợp PaddleOCR/VietOCR; Hồ sơ người mất tích, Thuật toán Matching (9.1), Candidate (9.3), Công an xác nhận (9.9); Action Log (11.1), Thống kê (11.3), Kiểm thử & Fix Bug. |
| Thành viên `6551071094` | EPIC 7, EPIC 10, EPIC 12 | BFD, bảng `TinBao`; khung FastAPI AI Service, Object Detection, chuẩn hóa JSON; Quản lý kho/vị trí lưu trữ; Similarity Score (9.2), Gộp điểm (9.7), UI Xác minh (9.8); Các màn hình UI & Kiểm thử API/Frontend. |

*(Ngắt trang)*

# CHƯƠNG 2: CƠ SỞ LÝ THUYẾT

## 2.1. Phương pháp luận phân tích hướng cấu trúc

Phương pháp phân tích hướng cấu trúc (Structured Analysis) tiếp cận hệ thống từ tổng thể đến chi tiết (Top-Down Decomposition), tập trung làm rõ dòng di chuyển dữ liệu và các tiến trình biến đổi thông tin độc lập với công nghệ cài đặt vật lý.

### 2.1.1. Biểu đồ phân rã chức năng (BFD)

Biểu đồ phân cấp chức năng (Business Function Diagram - BFD) mô hình hóa theo dạng cây thứ bậc các chức năng nghiệp vụ của hệ thống từ mức tổng quát đến các chức năng lá chi tiết. Tên mỗi chức năng tuân thủ cấu trúc **Động từ + Bổ ngữ** (ví dụ: *Tiếp nhận tin báo*, *Lập hồ sơ thi thể*, *Chạy đối sánh AI*), giúp bao quát đầy đủ phạm vi bài toán, tránh trùng lặp hoặc bỏ sót nghiệp vụ.

### 2.1.2. Biểu đồ luồng dữ liệu (DFD) và ký pháp Gane & Sarson

Biểu đồ luồng dữ liệu (Data Flow Diagram - DFD) mô tả sự vận chuyển dữ liệu giữa tác nhân ngoài, tiến trình xử lý và kho lưu trữ dữ liệu theo chuẩn ký pháp Gane & Sarson:

Bảng 2.1: Bộ ký pháp biểu đồ luồng dữ liệu theo tiêu chuẩn Gane & Sarson

| Thành phần DFD | Ký hiệu Gane & Sarson | Quy tắc đặt tên | Ý nghĩa và Vai trò trong hệ thống |
| :--- | :--- | :--- | :--- |
| Tiến trình (Process) | Hình chữ nhật bo tròn góc, có vạch ngăn số thứ tự | Động từ + Bổ ngữ | Biến đổi dữ liệu đầu vào (Input) thành dữ liệu đầu ra (Output) theo quy tắc nghiệp vụ |
| Luồng dữ liệu (Data Flow) | Đường mũi tên có hướng | Danh từ + Tính từ | Chỉ hướng di chuyển của gói dữ liệu giữa tiến trình, tác nhân và kho dữ liệu |
| Kho dữ liệu (Data Store) | Hai đường thẳng song song (hình hộp hở cạnh) | Danh từ (Tên thực thể) | Lưu trữ dữ liệu lâu dài phục vụ việc đọc và ghi của các tiến trình |
| Tác nhân ngoài (External Entity) | Hình chữ nhật nét đậm | Danh từ (Tên đối tượng) | Đối tượng người dùng hoặc hệ thống bên ngoài cung cấp hoặc nhận dữ liệu |

Biểu đồ được phân rã qua 3 cấp độ: **DFD Mức ngữ cảnh (Mức 0)**, **DFD Mức đỉnh (Mức 1)** và **DFD Mức dưới đỉnh (Mức 2)**, bảo đảm nghiêm ngặt **Quy tắc cân bằng luồng (Balancing Rule)** khi phân rã từ mức trên xuống mức dưới.

## 2.2. Phương pháp luận thiết kế cơ sở dữ liệu quan hệ

### 2.2.1. Mô hình thực thể liên kết (ERD)

Mô hình thực thể liên kết (Entity Relationship Diagram - ERD) biểu diễn cấu trúc dữ liệu ở mức khái niệm thông qua 3 thành phần: **Thực thể (Entity)**, **Thuộc tính (Attribute)** (gồm khóa chính PK, thuộc tính đơn, thuộc tính suy diễn) và **Mối quan hệ (Relationship)** với bản số (Cardinality) Một - Một (1:1), Một - Nhiều (1:N) hoặc Nhiều - Nhiều (M:N).

### 2.2.2. Quy tắc chuyển đổi từ mô hình ERD sang mô hình quan hệ

Quá trình chuyển đổi từ ERD sang Mô hình dữ liệu quan hệ (RDM) tuân thủ chuẩn đại số quan hệ:
1. Mỗi thực thể mạnh chuyển thành một bảng quan hệ với khóa chính tương ứng.
2. Mối quan hệ 1:N được chuyển bằng cách đưa khóa chính ở phía đầu Một sang làm khóa ngoại (FK) ở phía đầu Nhiều.
3. Mối quan hệ M:N (ví dụ giữa `VaiTro` và `QuyenHeThong`, hoặc giữa `HoSoThiThe` và `HoSoNguoiMatTich` thông qua kết quả đối sánh) được tách thành bảng trung gian mới chứa cặp khóa ngoại tham chiếu hai bảng gốc.
4. Mối quan hệ 1:1 (như giữa `XacMinh` và `PheDuyet`) được cài đặt bằng khóa ngoại kèm ràng buộc duy nhất (`UNIQUE`) nhằm đảm bảo mỗi hồ sơ xác minh có tối đa một quyết định phê duyệt.

## 2.3. Lý thuyết chuẩn hóa dữ liệu

### 2.3.1. Phụ thuộc hàm và các dạng dị thường dữ liệu

Chuẩn hóa dữ liệu nhằm loại bỏ dư thừa thông tin và triệt tiêu 3 dạng dị thường thao tác: **Dị thường thêm mới (Insertion Anomaly)**, **Dị thường xóa (Deletion Anomaly)** và **Dị thường sửa đổi (Update Anomaly)**.

### 2.3.2. Các dạng chuẩn cơ bản (1NF, 2NF, 3NF, BCNF)

- **Dạng chuẩn 1 (1NF):** Mọi thuộc tính trong bảng đều chứa giá trị đơn nguyên tố (Atomic), không chứa thuộc tính đa trị hay nhóm lặp.
- **Dạng chuẩn 2 (2NF):** Đạt 1NF và mọi thuộc tính không khóa phụ thuộc hàm đầy đủ vào toàn bộ khóa chính.
- **Dạng chuẩn 3 (3NF):** Đạt 2NF và không tồn tại phụ thuộc hàm bắc cầu giữa các thuộc tính không khóa.
- **Dạng chuẩn BCNF:** Mọi phụ thuộc hàm $X \rightarrow Y$ đều có $X$ là siêu khóa.

## 2.4. Phương pháp thu thập và phân tích thông tin hiện trạng

Nhóm kết hợp 4 kỹ thuật thu thập yêu cầu:
- **Phỏng vấn (Interviews):** Trao đổi mô phỏng quy trình nghiệp vụ tiếp nhận tin báo, khám nghiệm, lưu trữ ngăn lạnh và phê duyệt bàn giao.
- **Phân tích tài liệu (Document Analysis):** Nghiên cứu các quy định liên quan đến Luật Căn cước 2023, Đề án 06, quy trình quản lý nhà xác và biểu mẫu bàn giao tử thi.
- **Bảng hỏi & Khảo sát kịch bản người dùng (Questionnaires):** Đánh giá tính tiện lợi của tính năng chụp ảnh nhanh kèm định vị GPS đối với người dân đi đường.
- **Quan sát có cấu trúc (STROBE):** Phân tích luồng dữ liệu thực tế từ lúc tiếp nhận ảnh hiện trường đến khi đối chiếu ra quyết định cuối cùng.

## 2.5. Kiến trúc công nghệ, nền tảng trực quan và Trí tuệ nhân tạo ứng dụng

Hệ thống được thiết kế theo kiến trúc đa tầng kết hợp Microservice:
- **Tầng Cơ sở dữ liệu (SQL Server 2022):** Cài đặt trọn bộ **27 bảng**, **6 Views**, **22 Stored Procedures**, **12 Functions** và **hệ thống Triggers** kiểm soát Máy trạng thái, sức chứa kho và Audit Log Append-Only.
- **Tầng Giao diện Lập trình trực quan Desktop (`.NET 10 WinForms`):** Đảm nhận ~80% nghiệp vụ nội bộ với `DeathManagement.WinForms` và thư viện lõi `DeathManagement.Core` (EF Core + Repository + `AccessControl` + `PermissionUi`), chuẩn hóa giao diện Navy `#0F2B4D` & Gold và biểu đồ GDI+.
- **Tầng Backend Web API & Cổng Web PWA:** `DeathManagement.API` và `DeathManagement.ImageApi` cung cấp REST API xác thực JWT; `frontend/` (React 19 + TypeScript + Vite) hỗ trợ người dân chụp ảnh nhanh, lấy GPS và tra cứu trực tuyến.
- **Tầng Trí tuệ nhân tạo (`ai-service` - Python 3.12 FastAPI):** Tích hợp `YOLOv8n` (nhận diện vật thể & màu sắc HSV), `RapidOCR / PaddleOCR / VietOCR` (trích xuất văn bản, bóc tách CCCD, nhận diện biển số xe), `Nominatim` (chuẩn hóa địa chỉ & tọa độ) và `OpenCLIP ViT-B-32 / Hybrid Spatial-HOG 512d` (tính Cosine Similarity so khớp khuôn mặt/hình ảnh).

*(Ngắt trang)*

# CHƯƠNG 3: PHÂN TÍCH HỆ THỐNG

## 3.1. Mô tả bài toán

Hệ thống Quản lý Thi thể và Xác minh Danh tính (`QL_XACMINHTHITHE`) được phân rã thành **7 phân hệ nghiệp vụ cốt lõi** (tương ứng với 7 nhánh trên sơ đồ BFD và 7 tiến trình `1.0` – `7.0` trên DFD mức 1):

### 3.1.1. Phân hệ quản lý tài khoản, phân quyền RBAC và nhật ký hệ thống

Quản lý toàn bộ định danh người dùng theo 5 vai trò (`ADMIN`, `CONG_AN`, `CONG_AN_DUYET`, `NHA_XAC`, `NGUOI_DAN`). Mật khẩu được băm bằng PBKDF2-SHA256 kèm Salt (`sp_DangNhap`, `sp_DangKyTaiKhoan`, `sp_DoiMatKhau`); khi đăng nhập sai 5 lần liên tiếp, tài khoản tự động bị khóa tạm 15 phút (`KhoaDenLuc`). Quản trị viên quản lý danh sách tài khoản, khóa/mở khóa có lý do (`sp_KhoaMoKhoaTaiKhoan`), cấu hình ma trận quyền theo cặp `Resource:Action` và phạm vi `ALL/PARTIAL/OWN` (`sp_PhanQuyenVaiTro`), đồng thời tra cứu toàn bộ nhật ký hoạt động bất biến (`NhatKyHeThong`) và lịch sử đăng nhập (`LichSuDangNhap`).

### 3.1.2. Phân hệ tiếp nhận tin báo hiện trường và phân tích ảnh AI

Người dân (ẩn danh hoặc đăng nhập vai trò `NGUOI_DAN` qua Web PWA) hoặc Cán bộ Công an (qua WinForms `FrmTiepNhanTinBao`) gửi tin báo sự việc kèm loại tin báo, mức độ ưu tiên, mô tả, ảnh hiện trường và tọa độ GPS (`sp_TaoTinBao` tự sinh mã `TB000001`). Ảnh tải lên được kiểm tra Magic Bytes, tính `HashMD5` chống trùng (`sp_ThemHinhAnh`) và gửi sang `ai-service` để phân tích 3 bước (`FrmKetQuaAI`): nhận diện vật thể & màu sắc (YOLOv8n), trích xuất văn bản/CCCD (RapidOCR/PaddleOCR/VietOCR), nhận diện biển số xe (`PhuongTien`) và chuẩn hóa địa chỉ từ OCR (`KetQuaOCR`). Cán bộ xác nhận xử lý tin báo qua `sp_XuLyTinBao`.

### 3.1.3. Phân hệ quản lý hồ sơ thi thể và kho lưu trữ ngăn lạnh nhà xác

Từ tin báo hoặc tiếp nhận trực tiếp, cán bộ lập hồ sơ tử thi (`sp_LapHoSoThiThe`) ghi nhận thời gian/địa điểm phát hiện, giới tính, tuổi ước lượng, chiều cao, đặc điểm nhận dạng (`DacDiemNhanDang`), đồ vật cá nhân thu giữ (`DoVatCaNhan`) và vector đặc trưng khuôn mặt (`HoSoThiThe.KhuonMat VARBINARY`). Cán bộ Nhà xác/Công an quản lý danh mục khu vực và ngăn lạnh (`ViTriLuuTru`), phân bổ hoặc điều chuyển vị trí lưu giữ (`sp_XepViTri`). Trigger `trg_LichSuLuuTru_KiemTra` kiểm tra nghiêm ngặt sức chứa tối đa của từng ngăn lạnh trước khi xếp chỗ; ảnh gắn với hồ sơ thi thể tự động bật cờ `LaNhayCam = 1` và bị ẩn hoàn toàn đối với người dân (`sp_LayHinhAnhTheoHoSo`).

### 3.1.4. Phân hệ quản lý hồ sơ người mất tích và tra cứu công khai

Thân nhân (`NGUOI_DAN`) hoặc Cán bộ Công an (`CONG_AN`) khởi tạo hồ sơ người mất tích (`HoSoNguoiMatTich`) gồm họ tên, ngày sinh, giới tính, thời gian/nơi mất tích, hoàn cảnh vụ việc, thông tin thân nhân (`NguoiThan`), đặc điểm nhận dạng và ảnh chân dung. Người dân chỉ được xem, sửa hồ sơ do chính mình tạo (`ScopeOwn`) và theo dõi tiến độ tìm kiếm; Cán bộ có thể tìm kiếm, lọc đa tiêu chí và cập nhật trạng thái (`DangTimKiem` → `CoHoSoNghiVan` → `DaTimThay` → `DaDong`).

### 3.1.5. Phân hệ đối sánh đa tiêu chí AI Matching và xác minh danh tính

Hệ thống chạy đối sánh tự động giữa một hồ sơ thi thể với danh sách hồ sơ người mất tích đang tìm kiếm (`sp_ChayDoiSanh`). Điểm số tổng hợp kết hợp **Điểm dữ liệu SQL (`fn_TongDiem`: 60%)** gồm thông tin cơ bản (`fn_DiemCoBan`), địa điểm (`fn_DiemDiaDiem`), thời gian (`fn_DiemThoiGian`) và **Điểm hình ảnh AI (`Cosine Similarity` từ vector 512d: 40%)** (nếu thiếu ảnh thì lấy 100% điểm dữ liệu). Kết quả được phân ngưỡng gợi ý (`fn_MucDo`): `> 90%` (*Ưu tiên xác minh*), `> 75%` (*Cần xác minh*), `> 50%` (*Có khả năng*), lưu vào bảng `DoiSanh` để cán bộ thẩm tra trên màn hình đối chiếu song song (`FrmDoiSanhXacMinh`, `FrmXacMinhDanhTinh`).

### 3.1.6. Phân hệ phê duyệt, bàn giao thi thể và thống kê báo cáo

Sau khi cán bộ `CONG_AN` lập hồ sơ xác minh (`sp_TaoXacMinh`) và đưa ra kết luận (`sp_KetLuanXacMinh`), Lãnh đạo `CONG_AN_DUYET` thực hiện phê duyệt (`sp_DuyetKetLuan`). Trigger `trg_PheDuyet_KiemTra` đảm bảo người phê duyệt bắt buộc phải khác người lập xác minh. Khi được phê duyệt đồng ý, hệ thống chuyển trạng thái thi thể sang `DaXacDinh`, người mất tích sang `DaTimThay` và cho phép lập biên bản bàn giao cho thân nhân (`sp_LapBanGiao`, `sp_BuocBanGiao`, `sp_DongHoSoThiThe`). Nếu không tìm thấy ứng viên phù hợp, hồ sơ chuyển sang `TiepTucLuuGiu` để chờ đối sánh bổ sung. Phân hệ báo cáo tổng hợp số liệu qua `v_BangDieuKhien`, truy vết dòng thời gian vụ việc (Case Timeline) và xuất báo cáo Excel/CSV chuẩn UTF-8 with BOM hoặc mẫu in ấn.

## 3.2. Sơ đồ phân cấp chức năng BFD

Sơ đồ phân rã chức năng (BFD) của hệ thống được thiết kế theo cấu trúc hình cây 2 tầng gồm **7 nhóm chức năng chính** (tương ứng tiến trình `1.0` đến `7.0` trên DFD mức 1) và **28 chức năng nghiệp vụ chi tiết**:

*[Chèn Hình 3.1: Sơ đồ phân cấp chức năng BFD (Business Function Diagram) toàn hệ thống gồm 7 nhánh: 1. Quản trị TK & Phân quyền; 2. Cổng thông tin & Hồ sơ mất tích; 3. Tiếp nhận Tin báo & Phân tích AI; 4. Quản lý Thi thể & Kho lưu trữ; 5. Đối sánh & Xác minh danh tính; 6. Phê duyệt & Bàn giao thi thể; 7. Nhật ký, Thông báo & Báo cáo]*

Bảng 3.1: Thuyết minh chi tiết các chức năng nghiệp vụ trên sơ đồ BFD

| Mã CN | Tên chức năng nghiệp vụ trên BFD | Ý nghĩa nghiệp vụ & Thủ tục / Truy vấn thực thi | Vai trò được phân quyền thực hiện |
| :--- | :--- | :--- | :--- |
| 1.1 | Đăng nhập / Đăng xuất / Đổi mật khẩu | Xác thực PBKDF2-SHA256 (`sp_DangNhap`), khóa tạm 15 phút khi sai 5 lần, ghi `LichSuDangNhap`, đổi mật khẩu (`sp_DoiMatKhau`) | Tất cả 5 vai trò |
| 1.2 | Quản lý tài khoản người dùng | Tạo, sửa, khóa/mở khóa tài khoản có lý do (`sp_KhoaMoKhoaTaiKhoan`), đặt lại mật khẩu | `ADMIN` |
| 1.3 | Cấu hình ma trận phân quyền RBAC | Thiết lập quyền `Resource:Action` và phạm vi `ALL/PARTIAL/OWN` (`sp_PhanQuyenVaiTro`) | `ADMIN` |
| 2.1 | Đăng ký & Khai báo người mất tích | Người dân tự đăng ký (`sp_DangKyTaiKhoan`), khai báo hồ sơ mất tích & thông tin `NguoiThan` | `NGUOI_DAN`, `CONG_AN` |
| 2.2 | Tra cứu & Theo dõi hồ sơ mất tích | Tìm kiếm, lọc hồ sơ theo địa bàn/đặc điểm; người dân theo dõi hồ sơ của mình (`ScopeOwn`) | `NGUOI_DAN` (OWN), `CONG_AN` |
| 2.3 | Cập nhật đặc điểm nhận dạng & Ảnh | Bổ sung sẹo, hình xăm, chiều cao và ảnh chân dung phục vụ trích xuất vector 512d | `NGUOI_DAN` (OWN), `CONG_AN` |
| 3.1 | Gửi tin báo hiện trường (Web/Desktop) | Tiếp nhận tin báo kèm tọa độ GPS và ảnh (`sp_TaoTinBao` tự sinh mã `TBxxxxxx`) | `NGUOI_DAN` (Ẩn danh/Định danh), `CONG_AN` |
| 3.2 | Xác nhận & Xử lý tin báo | Kiểm tra độ xác thực tin báo, chuyển trạng thái xử lý (`sp_XuLyTinBao`) | `CONG_AN`, `CONG_AN_DUYET` |
| 3.3 | Phân tích ảnh AI (YOLO, OCR, Biển số) | Gọi `ai-service` nhận diện vật thể, bóc tách CCCD/biển số (`KetQuaOCR`, `PhuongTien`), chuẩn hóa địa chỉ | `CONG_AN`, `CONG_AN_DUYET` |
| 4.1 | Lập & Cập nhật hồ sơ thi thể | Tiếp nhận tử thi (`sp_LapHoSoThiThe`), ghi đặc điểm cơ thể và trích xuất vector `KhuonMat` | `CONG_AN`, `NHA_XAC` (`PARTIAL`) |
| 4.2 | Quản lý hình ảnh bảo mật & Đồ vật | Lưu ảnh với cờ `LaNhayCam = 1` (`sp_ThemHinhAnh`), ẩn với người dân; quản lý `DoVatCaNhan` | `CONG_AN`, `NHA_XAC` |
| 4.3 | Quản lý kho ngăn lạnh & Xếp vị trí | Quản lý `ViTriLuuTru`, xếp/điều chuyển thi thể (`sp_XepViTri`), kiểm tra sức chứa bằng Trigger | `NHA_XAC`, `CONG_AN`, `ADMIN` (Kho) |
| 4.4 | Đóng & Mở lại hồ sơ thi thể | Đóng hồ sơ sau bàn giao (`sp_DongHoSoThiThe`) hoặc mở lại khi có tình tiết mới (`sp_MoLaiHoSoThiThe`) | `CONG_AN`, `CONG_AN_DUYET` |
| 5.1 | Chạy thuật toán đối sánh dữ liệu | Quét cặp hồ sơ thi thể – mất tích (`sp_ChayDoiSanh`), chấm điểm `fn_TongDiem` & `fn_MucDo` | `CONG_AN`, `CONG_AN_DUYET` |
| 5.2 | So khớp hình ảnh AI (Vector 512d) | Tính Cosine Similarity giữa vector ảnh thi thể và ảnh người mất tích qua `ai-service` | `CONG_AN`, `CONG_AN_DUYET` |
| 5.3 | Lập hồ sơ thẩm tra xác minh | Tạo biên bản xác minh (`sp_TaoXacMinh`), đối chiếu minh chứng nhân thân và kết luận (`sp_KetLuanXacMinh`) | `CONG_AN`, `CONG_AN_DUYET` |
| 5.4 | Xử lý trường hợp chưa xác định | Chuyển hồ sơ thi thể sang `TiepTucLuuGiu` để giữ trong hàng đợi đối sánh lại | `CONG_AN`, `CONG_AN_DUYET` |
| 6.1 | Phê duyệt kết luận xác minh | Lãnh đạo phê duyệt hoặc từ chối (`sp_DuyetKetLuan`), Trigger cấm tự duyệt | Chỉ `CONG_AN_DUYET` |
| 6.2 | Lập & Thực hiện bàn giao thi thể | Lập biên bản (`sp_LapBanGiao`), cập nhật từng bước bàn giao (`sp_BuocBanGiao`) | `CONG_AN`, `NHA_XAC` |
| 7.1 | Xem thông báo tự động | Nhận và đánh dấu đã đọc thông báo hệ thống (`sp_TaoThongBao`) | Mọi tài khoản đăng nhập |
| 7.2 | Giám sát Nhật ký & Lịch sử Case | Tra cứu `NhatKyHeThong` (Append-Only) và dòng thời gian lịch sử từng vụ việc | `ADMIN`, `CONG_AN` |
| 7.3 | Thống kê Dashboard & Xuất báo cáo | Hiển thị biểu đồ KPI (`v_BangDieuKhien`) và xuất file Excel/CSV (UTF-8 BOM) / mẫu in | `ADMIN`, `CONG_AN`, `NHA_XAC` (`PARTIAL`) |

## 3.3. Bảng phân tích xác định tiến trình, tác nhân và hồ sơ

Bảng 3.2: Ma trận phân tích xác định tiến trình, tác nhân và hồ sơ dữ liệu

| Mã TT | Tên tiến trình (DFD Mức 1) | Tác nhân kích hoạt / Nhận kết quả | Dữ liệu đầu vào (Input) | Kho dữ liệu đọc / ghi (D1 – D6) | Dữ liệu đầu ra (Output) |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `1.0` | Quản trị Tài khoản & RBAC | Tất cả 5 vai trò, `ADMIN` | Thông tin đăng nhập, đổi mật khẩu, thông tin tạo/khóa TK, cấu hình quyền vai trò | D1 (`TaiKhoanNguoiDung`, `VaiTro`, `QuyenHeThong`, `VaiTro_Quyen`, `LichSuDangNhap`, `ThamSoHeThong`) | Token JWT & Claims RBAC, danh sách tài khoản, ma trận phân quyền |
| `2.0` | Quản lý Hồ sơ Người mất tích | `NGUOI_DAN`, `CONG_AN`, `CONG_AN_DUYET` | Thông tin người mất tích, thân nhân, đặc điểm nhận dạng, ảnh chân dung, từ khóa tìm kiếm | D2 (`HoSoNguoiMatTich`, `NguoiThan`, `DacDiemNhanDang`, `HinhAnh`), D6 (`ThongBao`) | Hồ sơ người mất tích, danh sách tra cứu (`ScopeOwn`/`ALL`), trạng thái tìm kiếm |
| `3.0` | Tiếp nhận Tin báo & Phân tích AI | `NGUOI_DAN`, `CONG_AN`, `CONG_AN_DUYET`, `AI Service` | Thông tin tin báo, tọa độ GPS, ảnh hiện trường, lệnh phân tích AI (YOLO/OCR/Biển số) | D3 (`TinBao`, `LoaiTinBao`, `TepTinBao`, `KetQuaOCR`, `PhuongTien`, `HinhAnh`, `TepTin`), D6 (`ThongBao`) | Mã tin báo (`TBxxxxxx`), kết quả bóc tách CCCD/biển số/tọa độ, trạng thái xử lý |
| `4.0` | Quản lý Thi thể & Kho lưu trữ | `CONG_AN`, `CONG_AN_DUYET`, `NHA_XAC`, `ADMIN` | Thông tin tử thi, đặc điểm cơ thể, ảnh thi thể (`LaNhayCam`), đồ vật, lệnh xếp/chuyển ngăn lạnh | D4 (`HoSoThiThe`, `DacDiemNhanDang`, `DoVatCaNhan`, `LoaiDoVat`, `ViTriLuuTru`, `LichSuLuuTru`, `HinhAnh`) | Hồ sơ thi thể, hiện trạng ngăn lạnh (`v_TinhTrangViTri`), danh mục tang vật |
| `5.0` | Đối sánh, Xác minh & Phê duyệt | `CONG_AN`, `CONG_AN_DUYET`, `AI Service` | Lệnh chạy đối sánh, vector 512d, biên bản thẩm tra xác minh, quyết định phê duyệt/từ chối | D5 (`DoiSanh`, `XacMinh`, `PheDuyet`), D4 (`HoSoThiThe`), D2 (`HoSoNguoiMatTich`), D6 (`ThongBao`) | Danh sách ứng viên nghi vấn (>50%, >75%, >90%), kết luận xác minh, quyết định phê duyệt |
| `6.0` | Bàn giao thi thể | `CONG_AN`, `CONG_AN_DUYET`, `NHA_XAC` | Thông tin người nhận bàn giao, giấy tờ đối chiếu, trạng thái từng bước bàn giao | D5 (`BanGiao`, `PheDuyet`), D4 (`HoSoThiThe`, `LichSuLuuTru`), D6 (`ThongBao`) | Biên bản bàn giao hoàn tất, giải phóng vị trí ngăn lạnh, đóng hồ sơ |
| `7.0` | Nhật ký, Thông báo & Báo cáo | `ADMIN`, `CONG_AN`, `CONG_AN_DUYET`, `NHA_XAC`, `NGUOI_DAN` | Bộ lọc thời gian/địa bàn, yêu cầu truy vết Case, lệnh xuất Excel/CSV, thao tác đọc thông báo | D6 (`NhatKyHeThong`, `ThongBao`), đọc tổng hợp D1–D5 | Biểu đồ Dashboard (`v_BangDieuKhien`), dòng thời gian Case, file báo cáo xuất ra |

## 3.4. Biểu đồ luồng dữ liệu (DFD)

### 3.4.1. Biểu đồ luồng dữ liệu mức ngữ cảnh (Mức 0)

Biểu đồ luồng dữ liệu mức ngữ cảnh gồm tiến trình duy nhất `0 Hệ thống Quản lý Thi thể và Xác minh Danh tính` tương tác với 5 tác nhân người dùng (`ADMIN`, `CONG_AN`, `CONG_AN_DUYET`, `NHA_XAC`, `NGUOI_DAN`) và tác nhân ngoài `AI Service`:

*[Chèn Hình 3.2: Biểu đồ luồng dữ liệu DFD mức ngữ cảnh (Mức 0)]*

Thuyết minh các luồng dữ liệu mức ngữ cảnh:
1. **Luồng `NGUOI_DAN` ↔ Hệ thống:** Gửi yêu cầu đăng ký/đăng nhập, tin báo nhanh kèm ảnh & GPS, hồ sơ tìm người mất tích và thông tin thân nhân; nhận kết quả tra cứu công khai, trạng thái tin báo/hồ sơ (`ScopeOwn`) và thông báo tự động (không bao gồm ảnh thi thể).
2. **Luồng `CONG_AN` ↔ Hệ thống:** Gửi lệnh xử lý tin báo, lập/cập nhật hồ sơ thi thể & người mất tích, tải ảnh & chạy phân tích AI, xếp vị trí lưu trữ, chạy đối sánh, lập biên bản thẩm tra xác minh và lập phiếu bàn giao; nhận danh sách hồ sơ, kết quả AI, danh sách ứng viên đối sánh và báo cáo thống kê.
3. **Luồng `CONG_AN_DUYET` ↔ Hệ thống:** Ngoài các luồng nghiệp vụ của `CONG_AN`, gửi quyết định phê duyệt hoặc từ chối kết luận xác minh (`VERIFICATION:APPROVE`); nhận hồ sơ xác minh chờ duyệt và báo cáo tổng hợp.
4. **Luồng `NHA_XAC` ↔ Hệ thống:** Gửi thông tin quản lý ngăn lạnh, tiếp nhận/điều chuyển vị trí thi thể, cập nhật đồ vật cá nhân và thực hiện bàn giao; nhận sơ đồ tình trạng vị trí lưu trữ và thông tin thi thể ở phạm vi `PARTIAL`.
5. **Luồng `ADMIN` ↔ Hệ thống:** Gửi lệnh tạo/khóa tài khoản, cấu hình ma trận phân quyền RBAC, quản lý danh mục & kho lưu trữ; nhận danh sách tài khoản, nhật ký hệ thống (`NhatKyHeThong`) và báo cáo tổng hợp.
6. **Luồng `AI Service` ↔ Hệ thống:** Nhận tệp ảnh/vector từ hệ thống để thực hiện YOLOv8n, OCR, Geocoding và trích xuất embedding 512d; trả về JSON kết quả phân tích và điểm tương đồng Cosine.

### 3.4.2. Biểu đồ luồng dữ liệu mức đỉnh (Mức 1)

Biểu đồ DFD mức đỉnh phân rã tiến trình `0` thành **7 tiến trình con (`1.0` đến `7.0`)** và **6 nhóm kho dữ liệu (`D1` đến `D6`)**, bảo toàn 100% các luồng vào/ra từ mức ngữ cảnh:

*[Chèn Hình 3.3: Biểu đồ luồng dữ liệu DFD mức đỉnh (Mức 1) — 7 tiến trình (1.0 – 7.0) & 6 kho dữ liệu (D1 – D6)]*

Thuyết minh ánh xạ đầy đủ **27 bảng CSDL** vào 6 kho dữ liệu (`D1` – `D6`):
- **D1 — Kho Hệ thống & Phân quyền (6 bảng):** `VaiTro`, `QuyenHeThong`, `VaiTro_Quyen`, `ThamSoHeThong`, `TaiKhoanNguoiDung`, `LichSuDangNhap`.
- **D2 — Kho Người mất tích (3 bảng):** `HoSoNguoiMatTich`, `NguoiThan`, `DacDiemNhanDang` (và liên kết ảnh `HinhAnh`).
- **D3 — Kho Tin báo & Kết quả AI (6 bảng):** `LoaiTinBao`, `TinBao`, `TepTinBao`, `TepTin`, `KetQuaOCR`, `PhuongTien`.
- **D4 — Kho Thi thể & Lưu trữ (6 bảng):** `HoSoThiThe`, `LoaiDoVat`, `DoVatCaNhan`, `ViTriLuuTru`, `LichSuLuuTru`, `HinhAnh`.
- **D5 — Kho Đối sánh, Xác minh & Bàn giao (4 bảng):** `DoiSanh`, `XacMinh`, `PheDuyet`, `BanGiao`.
- **D6 — Kho Giám sát & Thông báo (2 bảng):** `NhatKyHeThong`, `ThongBao`.

Tổng cộng 6 kho dữ liệu (`D1`–`D6`) bao phủ chính xác **27/27 bảng vật lý** trong cơ sở dữ liệu `QL_XACMINHTHITHE`.

### 3.4.3. Biểu đồ luồng dữ liệu mức dưới đỉnh (Mức 2)

Phân rã chi tiết 3 tiến trình nghiệp vụ trọng tâm:
- **Tiến trình `3.0`: Tiếp nhận Tin báo & Phân tích AI (`3.1` – `3.4`):** `3.1` Tạo tin báo mới kèm GPS; `3.2` Lưu ảnh & kiểm tra `HashMD5`; `3.3` Gửi ảnh sang AI Service (YOLOv8n, OCR CCCD, OCR Biển số, Geocoding); `3.4` Xác nhận & xử lý tin báo.
  *[Chèn Hình 3.4: DFD mức 2 - Tiến trình 3.0: Tiếp nhận Tin báo & Phân tích AI]*
- **Tiến trình `4.0`: Quản lý Hồ sơ Thi thể & Kho lưu trữ (`4.1` – `4.4`):** `4.1` Lập & cập nhật hồ sơ thi thể + vector `KhuonMat`; `4.2` Quản lý ảnh nhạy cảm & đồ vật cá nhân; `4.3` Xếp & điều chuyển vị trí ngăn lạnh (kiểm tra sức chứa); `4.4` Đóng / Mở lại hồ sơ thi thể.
  *[Chèn Hình 3.5: DFD mức 2 - Tiến trình 4.0: Quản lý Hồ sơ Thi thể & Kho lưu trữ]*
- **Tiến trình `5.0`: Đối sánh, Xác minh & Phê duyệt (`5.1` – `5.4`):** `5.1` Chạy đối sánh dữ liệu SQL (`sp_ChayDoiSanh`); `5.2` So khớp vector ảnh 512d (`Cosine Similarity`); `5.3` Thẩm tra lập biên bản xác minh (`sp_TaoXacMinh`, `sp_KetLuanXacMinh`); `5.4` Phê duyệt kết luận (`sp_DuyetKetLuan`) hoặc chuyển hàng đợi `TiepTucLuuGiu`.
  *[Chèn Hình 3.6: DFD mức 2 - Tiến trình 5.0: Đối sánh, Xác minh & Phê duyệt danh tính]*

*(Ngắt trang)*

# CHƯƠNG 4: THIẾT KẾ HỆ THỐNG

## 4.1. Thiết kế cơ sở dữ liệu

### 4.1.1. Các thực thể và thuộc tính

Căn cứ trên các yêu cầu nghiệp vụ đã phân tích tại Chương 3, cơ sở dữ liệu `QL_XACMINHTHITHE` được thiết kế gồm **27 bảng thực thể** trong `02_create_tables.sql`:

Bảng 4.1: Danh mục 27 thực thể trong cơ sở dữ liệu hệ thống `QL_XACMINHTHITHE`

| STT | Tên thực thể | Khóa chính (PK) | Ý nghĩa và Phạm vi lưu trữ nghiệp vụ |
| :---: | :--- | :--- | :--- |
| 1 | `VaiTro` | `MaVaiTro` | Danh mục 5 vai trò hệ thống (`ADMIN`, `CONG_AN`, `CONG_AN_DUYET`, `NHA_XAC`, `NGUOI_DAN`) |
| 2 | `QuyenHeThong` | `MaQuyen` | Danh mục quyền chi tiết theo cặp `Resource` và `Action` |
| 3 | `VaiTro_Quyen` | `MaVaiTro, MaQuyen` | Bảng phân quyền vai trò kèm phạm vi dữ liệu (`ALL`, `PARTIAL`, `OWN`) |
| 4 | `ThamSoHeThong` | `MaThamSo` | Tham số cấu hình động (trọng số đối sánh `MATCH_W_*`, ngưỡng điểm, khóa tài khoản) |
| 5 | `TaiKhoanNguoiDung` | `MaTaiKhoan` | Tài khoản đăng nhập, mật khẩu băm, CCCD, SĐT, đơn vị, số lần sai, thời hạn khóa |
| 6 | `LichSuDangNhap` | `MaLichSu` | Nhật ký từng lần đăng nhập (thời gian, IP, kết quả thành công/thất bại) |
| 7 | `LoaiTinBao` | `MaLoaiTin` | Danh mục phân loại tin báo sự việc |
| 8 | `TinBao` | `MaTinBao` | Tin báo hiện trường kèm cột tính toán `MaTin` (`TB000001`), tọa độ GPS, trạng thái |
| 9 | `TepTinBao` | `MaTep` | Tệp đính kèm tin báo |
| 10 | `HoSoThiThe` | `MaHoSoThiThe` | Hồ sơ tử thi: thời gian/địa điểm phát hiện, nhân trắc học, vector `KhuonMat` |
| 11 | `DacDiemNhanDang` | `MaDacDiem` | Đặc điểm riêng biệt (vết sẹo, hình xăm, dị tật) gắn với hồ sơ thi thể hoặc mất tích |
| 12 | `HoSoNguoiMatTich` | `MaHoSoMatTich` | Hồ sơ người mất tích: họ tên, ngày sinh, giới tính, hoàn cảnh, nơi mất tích |
| 13 | `NguoiThan` | `MaNguoiThan` | Thông tin thân nhân liên hệ gắn với hồ sơ người mất tích |
| 14 | `TepTin` | `MaTep` | Quản lý tệp tài liệu chung |
| 15 | `KetQuaOCR` | `MaOCR` | Kết quả trích xuất văn bản, thông tin CCCD, tọa độ địa chỉ từ AI Service |
| 16 | `PhuongTien` | `MaPhuongTien` | Thông tin phương tiện, biển số xe chuẩn hóa liên quan vụ việc |
| 17 | `LoaiDoVat` | `MaLoaiDoVat` | Danh mục phân loại đồ vật cá nhân |
| 18 | `DoVatCaNhan` | `MaDoVat` | Tư trang, vật phẩm thu giữ kèm theo thi thể |
| 19 | `ViTriLuuTru` | `MaViTri` | Danh mục khu vực, ngăn lạnh nhà xác và sức chứa tối đa |
| 20 | `LichSuLuuTru` | `MaLichSuLuuTru` | Lịch sử tiếp nhận và điều chuyển ngăn lạnh của từng thi thể |
| 21 | `DoiSanh` | `MaDoiSanh` | Kết quả đối sánh cặp `(MaHoSoThiThe, MaHoSoMatTich)`, điểm thành phần, điểm tổng, mức độ |
| 22 | `XacMinh` | `MaXacMinh` | Biên bản thẩm tra xác minh của cán bộ Công an kèm minh chứng |
| 23 | `PheDuyet` | `MaPheDuyet` | Quyết định phê duyệt hoặc từ chối cuối cùng của Lãnh đạo (`CONG_AN_DUYET`) |
| 24 | `BanGiao` | `MaBanGiao` | Biên bản bàn giao thi thể cho thân nhân và tiến trình từng bước |
| 25 | `HinhAnh` | `MaHinhAnh` | Metadata ảnh (`DuongDan`, `HashMD5` chống trùng, cờ `LaNhayCam` bảo vệ ảnh thi thể) |
| 26 | `NhatKyHeThong` | `MaNhatKy` | Nhật ký kiểm toán hệ thống theo cơ chế Append-Only (cấm sửa/xóa) |
| 27 | `ThongBao` | `MaThongBao` | Thông báo tự động gửi tới tài khoản người dùng |

Bảng 4.2: Đặc tả chi tiết các thuộc tính, kiểu dữ liệu và ràng buộc các thực thể cốt lõi

| Tên bảng | Tên thuộc tính | Kiểu dữ liệu | Ràng buộc | Diễn giải ý nghĩa |
| :--- | :--- | :--- | :--- | :--- |
| `TaiKhoanNguoiDung` | `MaTaiKhoan` | `BIGINT IDENTITY` | `PK, NOT NULL` | Mã định danh tài khoản tự tăng |
| `TaiKhoanNguoiDung` | `TenDangNhap` | `VARCHAR(80)` | `UQ, NOT NULL` | Tên đăng nhập duy nhất (hoặc số CCCD) |
| `TaiKhoanNguoiDung` | `MatKhauHash` | `VARCHAR(300)` | `NOT NULL` | Mật khẩu băm PBKDF2-SHA256 kèm Salt |
| `TaiKhoanNguoiDung` | `TrangThai` | `NVARCHAR(30)` | `DEFAULT N'HoatDong'` | `HoatDong`, `Khoa`, `KhoaTam` |
| `TinBao` | `MaTinBao` | `BIGINT IDENTITY` | `PK, NOT NULL` | Mã tin báo tự tăng |
| `TinBao` | `MaTin` | `AS ('TB' + ...)` | `PERSISTED` | Mã hiển thị tự sinh dạng `TB000001` |
| `HoSoThiThe` | `MaHoSoThiThe` | `BIGINT IDENTITY` | `PK, NOT NULL` | Mã hồ sơ thi thể |
| `HoSoThiThe` | `KhuonMat` | `VARBINARY(MAX)` | `NULL` | Vector đặc trưng 512 chiều (`2048 bytes`) |
| `HoSoThiThe` | `TrangThai` | `NVARCHAR(30)` | `CHECK` | `ChuaXacDinh`, `DangXacMinh`, `DaXacDinh`, `TiepTucLuuGiu`, `DaBanGiao`, `DaDong` |
| `HoSoNguoiMatTich` | `MaHoSoMatTich` | `BIGINT IDENTITY` | `PK, NOT NULL` | Mã hồ sơ người mất tích |
| `HoSoNguoiMatTich` | `TrangThai` | `NVARCHAR(30)` | `CHECK` | `DangTimKiem`, `CoHoSoNghiVan`, `DaTimThay`, `DaDong` |
| `HinhAnh` | `HashMD5` | `VARCHAR(64)` | `NULL` | Mã băm MD5 phát hiện tệp ảnh trùng lặp |
| `HinhAnh` | `LaNhayCam` | `BIT` | `NOT NULL, DEFAULT 0` | Cờ `1` đối với ảnh thi thể (ẩn với người dân) |
| `DoiSanh` | `DiemTongHop` | `DECIMAL(5,2)` | `CHECK 0..100` | Điểm tương đồng tổng hợp đa tiêu chí (%) |
| `NhatKyHeThong` | `MaNhatKy` | `BIGINT IDENTITY` | `PK, NOT NULL` | Khóa chính nhật ký kiểm toán Append-Only |

### 4.1.2. Xây dựng mô hình thực thể liên kết (ERD)

*[Chèn Hình 4.1: Sơ đồ mô hình thực thể liên kết ERD (Entity Relationship Diagram) gồm 27 thực thể của CSDL `QL_XACMINHTHITHE`]*

Bảng 4.3: Thống kê các mối quan hệ và bản số (Cardinality) giữa các thực thể

| Thực thể 1 | Mối quan hệ | Thực thể 2 | Bản số | Ý nghĩa nghiệp vụ |
| :--- | :--- | :--- | :---: | :--- |
| `VaiTro` | Phân quyền | `QuyenHeThong` | `(0,N) - (0,N)` | Một vai trò có nhiều quyền và ngược lại (qua `VaiTro_Quyen`) |
| `VaiTro` | Cấp cho | `TaiKhoanNguoiDung` | `(1,1) - (0,N)` | Mỗi tài khoản thuộc một vai trò xác định |
| `TaiKhoanNguoiDung` | Ghi nhận | `LichSuDangNhap` | `(1,1) - (0,N)` | Mỗi tài khoản có nhiều lượt lịch sử đăng nhập |
| `TinBao` | Khởi tạo | `HoSoThiThe` | `(0,1) - (0,N)` | Từ một tin báo có thể lập hồ sơ thi thể liên quan |
| `HoSoThiThe` | Lưu giữ tại | `ViTriLuuTru` | `(0,N) - (0,N)` | Theo dõi quá trình lưu giữ và điều chuyển qua `LichSuLuuTru` |
| `HoSoThiThe` | Có đồ vật | `DoVatCaNhan` | `(1,1) - (0,N)` | Một hồ sơ thi thể có thể kèm theo nhiều tư trang, vật chứng |
| `HoSoNguoiMatTich` | Có thân nhân | `NguoiThan` | `(1,1) - (0,N)` | Một hồ sơ mất tích ghi nhận nhiều thông tin người thân liên hệ |
| `HoSoThiThe` | Đối sánh với | `HoSoNguoiMatTich` | `(0,N) - (0,N)` | Đối sánh chéo nhiều - nhiều lưu tại bảng trung gian `DoiSanh` |
| `DoiSanh` | Thẩm tra qua | `XacMinh` | `(1,1) - (0,N)` | Cặp đối sánh nghi vấn được cán bộ lập hồ sơ xác minh |
| `XacMinh` | Được duyệt bởi | `PheDuyet` | `(1,1) - (0,1)` | Mỗi hồ sơ xác minh có tối đa 1 quyết định phê duyệt cuối cùng |
| `HoSoThiThe` | Bàn giao qua | `BanGiao` | `(1,1) - (0,1)` | Hồ sơ thi thể đã xác định danh tính được lập biên bản bàn giao |

### 4.1.3. Chuyển từ mô hình ERD sang mô hình dữ liệu quan hệ

Áp dụng các quy tắc chuyển đổi đại số quan hệ, 27 thực thể được ánh xạ thành lược đồ quan hệ logic hoàn chỉnh (PK gạch chân trong đặc tả SQL, FK tham chiếu qua `03_constraints.sql`). Các mối quan hệ M:N được tách qua bảng trung gian `VaiTro_Quyen` và `DoiSanh`; các thực thể danh mục (`VaiTro`, `LoaiTinBao`, `LoaiDoVat`, `ViTriLuuTru`) được tách độc lập để tránh lặp dữ liệu.

### 4.1.4. Chuẩn hóa dữ liệu và ràng buộc toàn vẹn nâng cao

- **Đạt chuẩn 1NF:** Toàn bộ thuộc tính trong 27 bảng đều là giá trị đơn nguyên tố; không gộp nhiều đặc điểm nhận dạng hay nhiều ảnh vào một cột chuỗi mà tách thành `DacDiemNhanDang` và `HinhAnh`.
- **Đạt chuẩn 2NF:** Các bảng sử dụng khóa chính đơn tự tăng (`IDENTITY`) hoặc khóa tổ hợp (`VaiTro_Quyen`), mọi thuộc tính không khóa phụ thuộc hoàn toàn vào khóa chính.
- **Đạt chuẩn 3NF:** Không tồn tại phụ thuộc bắc cầu giữa các thuộc tính không khóa (ví dụ thông tin phân loại tin báo, loại đồ vật, thông số ngăn lạnh đều lưu ở bảng danh mục riêng).

Hệ thống cài đặt **6 Views** (`05_views.sql`), **22 Stored Procedures** (`06_procedures.sql`), **12 Functions** (`07_functions.sql`) và **13 Triggers cùng cụm `trg_Audit_*`** (`08_triggers.sql`):

Bảng 4.4: Danh mục các ràng buộc toàn vẹn nâng cao và Triggers kiểm soát nghiệp vụ

| Tên Trigger / Hàm / Ràng buộc | Bảng áp dụng | Loại sự kiện | Quy tắc nghiệp vụ kiểm soát trong SQL Server |
| :--- | :--- | :--- | :--- |
| `trg_TinBao_KiemTra` | `TinBao` | `AFTER INSERT, UPDATE` | Kiểm soát chuyển trạng thái hợp lệ qua `fn_ChuyenTrangThaiHopLe` |
| `trg_HoSoThiThe_KiemTra` | `HoSoThiThe` | `AFTER INSERT, UPDATE` | Chặn chuyển trạng thái sai quy trình vòng đời hồ sơ thi thể |
| `trg_HoSoMatTich_KiemTra` | `HoSoNguoiMatTich` | `AFTER INSERT, UPDATE` | Chặn chuyển trạng thái sai quy trình hồ sơ người mất tích |
| `trg_LichSuLuuTru_KiemTra` | `LichSuLuuTru` | `AFTER INSERT, UPDATE` | Kiểm tra ngăn lạnh còn chỗ trống (không vượt quá sức chứa tối đa) |
| `trg_PheDuyet_KiemTra` | `PheDuyet` | `AFTER INSERT, UPDATE` | Bắt buộc người phê duyệt (`CONG_AN_DUYET`) phải khác người lập xác minh |
| `trg_NhatKy_ChiThem` | `NhatKyHeThong` | `INSTEAD OF UPDATE, DELETE` | Cấm tuyệt đối việc chỉnh sửa hoặc xóa nhật ký kiểm toán hệ thống |
| `trg_Audit_*` | 12 bảng nghiệp vụ | `AFTER INSERT, UPDATE, DELETE` | Tự động ghi vết người thao tác, thời gian và đối tượng tác động vào `NhatKyHeThong` |

## 4.2. Xây dựng chương trình

### 4.2.1. Thiết kế giao diện chính

Hệ thống được triển khai đồng bộ trên hai nền tảng giao diện kết nối chung API và CSDL SQL Server:
- **Giao diện Đăng nhập & Bảng điều khiển WinForms (`FrmLogin.cs`, `FrmDashboard.cs`, `FrmBieuDoDashboard.cs`):** Thiết kế theo tông màu chuẩn ngành Navy `#0F2B4D` & Gold (`UITheme.cs`), tự động ẩn/hiện menu theo quyền (`PermissionUi.cs`), hiển thị các thẻ chỉ số KPI (`MortuaryKpiStrip.cs`) và biểu đồ thống kê GDI+.
  *[Chèn Hình 4.2: Giao diện chính - Đăng nhập hệ thống trên WinForms (`FrmLogin`)]*
  *[Chèn Hình 4.3: Giao diện chính - Bảng điều khiển tổng quan & Biểu đồ (`FrmDashboard` / `FrmBieuDoDashboard`)]*
- **Cổng Web Responsive / PWA dành cho Người dân (`frontend/`):** Xây dựng bằng React 19 + TypeScript + Vite, hỗ trợ người dân mở camera điện thoại chụp ảnh nhanh, tự động lấy tọa độ GPS gửi tin báo hiện trường và tra cứu hồ sơ người mất tích.
  *[Chèn Hình 4.4: Giao diện chính - Cổng Web Responsive / PWA tiếp nhận tin báo và tìm người thân]*

### 4.2.2. Thiết kế giao diện cập nhật dữ liệu

- **Giao diện Tiếp nhận tin báo & Chọn tọa độ GPS (`FrmTiepNhanTinBao.cs`, `FrmGpsPicker.cs`):** Cho phép cán bộ nhập tin báo, chọn loại tin báo, mức độ ưu tiên, ghim tọa độ hiện trường và đính kèm ảnh tang vật.
  *[Chèn Hình 4.5: Giao diện cập nhật - Tiếp nhận tin báo & Chọn tọa độ GPS (`FrmTiepNhanTinBao`, `FrmGpsPicker`)]*
- **Giao diện Quản lý Hồ sơ thi thể & Phân bổ ngăn lạnh (`FrmQuanLyThiThe.cs`, `FrmLapHoSoThiThe.cs`, `FrmPhanViTriThiThe.cs`):** Cho phép cập nhật thông tin nhân trắc học, đặc điểm nhận dạng, đồ vật cá nhân và xếp vị trí vào sơ đồ ngăn lạnh nhà xác.
  *[Chèn Hình 4.6: Giao diện cập nhật - Quản lý hồ sơ thi thể & Phân bổ ngăn lạnh]*

### 4.2.3. Thiết kế giao diện xử lý dữ liệu

- **Giao diện Phân tích hình ảnh AI 3 bước (`FrmKetQuaAI.cs`):** Kết nối tới `ai-service` (FastAPI cổng `8000`) để chạy YOLOv8n nhận diện vật thể/màu sắc, OCR bóc tách CCCD/biển số xe, chuẩn hóa địa chỉ và lưu kết quả vào hồ sơ. Hỗ trợ cơ chế fallback sang `RapidOCR` và `hybrid-spatial-hog-512d` khi chạy trên máy CPU không có GPU rời.
  *[Chèn Hình 4.7: Giao diện xử lý - Phân tích hình ảnh AI 3 bước (`FrmKetQuaAI`)]*
- **Giao diện Đối sánh đa tiêu chí & Thẩm tra xác minh (`FrmDoiSanhXacMinh.cs`, `FrmXacMinhDanhTinh.cs`):** Hiển thị danh sách ứng viên nghi vấn theo ngưỡng (>50%, >75%, >90%), đối chiếu song song (Side-by-Side) 2 hồ sơ cùng 4 thanh điểm thành phần (`CoBan`, `DiaDiem`, `ThoiGian`, `HinhAnh`) và trình cấp chỉ huy phê duyệt.
  *[Chèn Hình 4.8: Giao diện xử lý - Đối sánh đa tiêu chí & Thẩm tra xác minh]*
- **Giao diện Bàn giao thi thể & Xuất báo cáo (`FrmBanGiaoThiThe.cs`, `FrmThongKeBaoCao.cs`):** Quản lý quy trình bàn giao cho thân nhân, đóng hồ sơ và xuất báo cáo thống kê ra file Excel/CSV chuẩn UTF-8 with BOM hoặc mẫu in ấn.
  *[Chèn Hình 4.9: Giao diện xử lý - Bàn giao thi thể & Xuất báo cáo tổng hợp]*

*(Ngắt trang)*

# KẾT LUẬN VÀ KIẾN NGHỊ

## 1. Kết quả đạt được của đề tài

Sau quá trình nghiên cứu, khảo sát và triển khai theo lộ trình 14 Epic trên Jira, đề tài **"Hệ thống Quản lý Thi thể và Xác minh Danh tính"** đã đạt được các kết quả quan trọng sau:
- **Hoàn thiện mô hình phân tích cấu trúc bảo toàn thông tin:** Xây dựng đầy đủ sơ đồ BFD với 7 nhóm chức năng chính và 22 chức năng chi tiết; thiết lập ma trận phân quyền RBAC chuẩn cho 5 vai trò theo 3 phạm vi (`ALL`, `PARTIAL`, `OWN`); hoàn thành hệ thống biểu đồ DFD từ mức ngữ cảnh (Mức 0), mức đỉnh (Mức 1 với 7 tiến trình và 6 kho dữ liệu `D1`–`D6` bao phủ đủ 27 bảng) đến mức dưới đỉnh (Mức 2).
- **Thiết kế cơ sở dữ liệu quan hệ chuẩn hóa 3NF:** Xây dựng mô hình ERD với 27 thực thể liên kết, triển khai trên Microsoft SQL Server gồm 27 bảng, 6 Views, 22 Stored Procedures, 12 Functions và hệ thống Triggers kiểm soát Máy trạng thái, sức chứa ngăn lạnh, quy tắc người phê duyệt khác người lập xác minh và Audit Log Append-Only.
- **Tích hợp phân hệ Trí tuệ nhân tạo hỗ trợ quyết định:** Xây dựng Microservice Python FastAPI tích hợp `YOLOv8n`, `RapidOCR / PaddleOCR / VietOCR`, `Nominatim Geocoding` và trích xuất vector 512 chiều (`OpenCLIP / Hybrid Spatial-HOG`) tính độ tương đồng Cosine, hoạt động ổn định trên cả môi trường CPU thông thường và giữ vững nguyên tắc con người ra quyết định cuối cùng.
- **Hiện thực hóa giải pháp phần mềm đa nền tảng hoàn chỉnh:** Kết hợp ứng dụng Desktop WinForms (`.NET 10`) phục vụ cán bộ chuyên trách (~80% nghiệp vụ), cổng Web Responsive / PWA (React + TypeScript) phục vụ người dân gửi tin báo nhanh kèm GPS, nút **KHẨN CẤP 1-chạm (GPS + Camera + gọi 113/115 + định tuyến cơ quan gần nhất không cần đăng nhập)**, tra cứu tin báo công khai và nhãn trạng thái trung tính (~20% nghiệp vụ).
- **Kết quả kiểm thử thực tế trên hệ thống:**
  - **Backend & Nghiệp vụ (.NET 10 xUnit):** `339/339` test cases đạt (`dotnet test tests/backend/DeathManagement.Tests/DeathManagement.Tests.csproj`).
  - **Frontend Web Cổng Công dân:** `npx tsc --noEmit` (0 lỗi), `npm run build` thành công, `6/6` test cases luồng Cổng Công dân đạt (`node --test tests/frontend/citizenPortal.test.mjs`).
  - **Sơ đồ thiết kế bổ sung:** Đã hoàn thiện sơ đồ kiến trúc (`docs/architecture/system-architecture.md`), sơ đồ hoạt động (`docs/activity/emergency-and-citizen-flow.md`), sơ đồ lớp (`docs/class-diagram/domain-and-api-classes.md`) và sơ đồ tuần tự (`docs/sequence/emergency-sos-sequence.md`).

## 2. Những hạn chế còn tồn tại

- **Phạm vi dữ liệu thử nghiệm:** Hệ thống hiện mới kiểm thử trên bộ dữ liệu mô phỏng (`Seed Data`), chưa kết nối trực tiếp tới Cơ sở dữ liệu quốc gia về dân cư hoặc hệ thống giám định ADN thực tế.
- **Điều kiện ảnh đầu vào:** Mô hình so khớp hình ảnh 2D hiện đạt hiệu quả tốt trên ảnh chân dung và vật chứng rõ nét, chưa xử lý các trường hợp ảnh tử thi biến dạng hoặc phân hủy nặng.

## 3. Hướng phát triển và kiến nghị mở rộng

- **Kết nối định danh điện tử VNeID:** Tích hợp API xác thực VNeID để tự động đồng bộ thông tin công dân khi người dân trình báo mất tích hoặc làm thủ tục nhận thân nhân.
- **Bổ sung dữ liệu sinh trắc học chuyên sâu:** Mở rộng cơ sở dữ liệu lưu trữ và đối sánh vân tay, hồ sơ nha khoa và chỉ số ADN.
- **Triển khai hạ tầng tập trung:** Đóng gói và triển khai hệ thống qua Docker/Kubernetes trên máy chủ bảo mật nội bộ để liên thông dữ liệu giữa các đơn vị Công an, Pháp y và Nhà xác trên phạm vi rộng.

*(Ngắt trang)*

# TÀI LIỆU THAM KHẢO

[1]. Nguyễn Văn Ba, *Phân tích và thiết kế hệ thống thông tin*, NXB Đại học Quốc gia Hà Nội, 2006.

[2]. Đỗ Trung Tuấn, *Cơ sở dữ liệu*, NXB Giáo dục, Hà Nội, 2008.

[3]. Abraham Silberschatz, Henry F. Korth, S. Sudarshan, *Database System Concepts (7th Edition)*, McGraw-Hill Higher Education, 2019.

[4]. Gene Sarson, Trish Sarson, *Structured Systems Analysis: Tools and Techniques*, Prentice Hall, 1979.

[5]. National Institute of Standards and Technology (NIST), *Role Based Access Control (RBAC) Standard - INCITS 359*, 2012.

[6]. Microsoft Corporation, *.NET Windows Forms, ASP.NET Core & SQL Server Technical Documentation*, Microsoft Learn, 2025.

[7]. Ultralytics, *YOLOv8 Object Detection & Vision AI Documentation*, https://docs.ultralytics.com/, 2024.

[8]. PaddlePaddle & VietOCR Authors, *PaddleOCR & VietOCR Transformer-based Vietnamese OCR Documentation*, GitHub, 2024.

[9]. Alec Radford et al. (OpenAI), *Learning Transferable Visual Models From Natural Language Supervision (CLIP)*, ICML, 2021.

[10]. Bộ Công an Việt Nam & Quốc hội nước CHXHCN Việt Nam, *Luật Căn cước số 26/2023/QH15 và Tài liệu triển khai Đề án 06/CP về Cơ sở dữ liệu quốc gia về dân cư*, 2023–2026.
