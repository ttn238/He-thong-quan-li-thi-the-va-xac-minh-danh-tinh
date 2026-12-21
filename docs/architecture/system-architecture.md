# Kiến Trúc Tổng Thể Hệ Thống (80% WinForms/Backend/AI — 20% Web Cổng Công dân)

```mermaid
flowchart TB
    subgraph Client_80["80% Nghiệp vụ nội bộ — Desktop WinForms (.NET 10)"]
        WF["DeathManagement.WinForms<br/>17+ màn hình nghiệp vụ, RBAC, Lưu trữ, Bàn giao, Báo cáo"]
    end

    subgraph Client_20["20% Cổng Công dân PWA — Web React + Vite"]
        WEB["Frontend Web (localhost:5173 / Docker :3000)<br/>Nút KHẨN CẤP 1-chạm (GPS + Camera + 113/115)<br/>Báo tin hiện trường, Báo mất tích, Tra cứu công khai"]
    end

    subgraph Backend["Tầng API & Nghiệp vụ (.NET 10)"]
        CORE["DeathManagement.API (:5000)<br/>17 Controllers, JWT + RBAC,<br/>NearestAgencyHelper, Public & Emergency Endpoints"]
        IMG["DeathManagement.ImageApi (:5001)<br/>AI Gateway & JWT Auth Proxy"]
    end

    subgraph AI["AI Service (Python FastAPI :8000)"]
        OCR["Document / Plate OCR<br/>(RapidOCR + VietOCR)"]
        YOLO["Object & Color Detection<br/>(YOLOv8n + OpenCV)"]
        FACE["Face / Image Embedding<br/>(512d Cosine Similarity)"]
        GEO["Geocoding<br/>(OSM Nominatim)"]
    end

    DB[("SQL Server 2022<br/>QL_XACMINHTHITHE<br/>Tables, Views, SPs, Triggers")]

    WF --> DB
    WF --> AI
    WEB -->|"/api/*"| CORE
    WEB -->|"/api/v1/identification/images/*"| IMG
    CORE --> DB
    CORE --> AI
    IMG --> AI
```
