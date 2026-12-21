"""Unit & API integration tests cho Task 9.5 & 15.4 (ArcFace ONNX / Fallback Embedding & advisory flags)."""
import io
import numpy as np
from PIL import Image
from fastapi.testclient import TestClient

from main import app
from app.services.arcface_onnx import ARCFACE_DST_112, align_face_112
from app.services.feature_extraction import (
    EmbeddingResult,
    ImageEmbeddingExtractor,
    base64_to_embedding,
    bytes_to_embedding,
    embedding_to_base64,
    embedding_to_bytes,
)
from app.services.face_matching import (
    compare_images,
    compare_vectors,
    recommended_cosine_threshold_for,
)


def _make_png_bytes(color: tuple[int, int, int], pattern: str = "solid") -> bytes:
    arr = np.zeros((160, 160, 3), dtype=np.uint8)
    arr[:, :] = color
    if pattern == "stripes":
        for i in range(0, 160, 20):
            arr[i:i + 10, :] = (255 - color[0], 255 - color[1], 255 - color[2])
    elif pattern == "box":
        arr[40:120, 40:120] = (20, 200, 180)
    buf = io.BytesIO()
    Image.fromarray(arr).save(buf, format="PNG")
    return buf.getvalue()


def test_embedding_extraction_and_varbinary_roundtrip():
    extractor = ImageEmbeddingExtractor(backend="hybrid", embedding_dim=512)
    img = np.full((128, 128, 3), (40, 120, 200), dtype=np.uint8)
    res = extractor.extract(img, prefer_face=False)

    assert res.dimension == 512
    assert res.vector.shape == (512,)
    assert np.isclose(np.linalg.norm(res.vector), 1.0, atol=1e-4)

    # Roundtrip bytes (VARBINARY) & base64
    raw = embedding_to_bytes(res.vector)
    assert len(raw) == 512 * 4
    restored = bytes_to_embedding(raw)
    assert np.allclose(res.vector, restored, atol=1e-6)

    b64 = embedding_to_base64(res.vector)
    restored_b64 = base64_to_embedding(b64)
    assert np.allclose(res.vector, restored_b64, atol=1e-6)


def test_compare_identical_and_different_images():
    extractor = ImageEmbeddingExtractor(backend="hybrid", embedding_dim=512)
    img_a = np.zeros((160, 160, 3), dtype=np.uint8)
    img_a[20:140, 20:140] = (30, 80, 220)

    img_same = img_a.copy()
    img_diff = np.zeros((160, 160, 3), dtype=np.uint8)
    for y in range(0, 160, 16):
        img_diff[y:y + 8, :] = (240, 240, 20)

    same_res = compare_images(img_a, img_same, extractor, threshold=75.0, prefer_face=False)
    diff_res = compare_images(img_a, img_diff, extractor, threshold=75.0, prefer_face=False)

    assert same_res.similarity_score >= 99.9
    assert same_res.is_match is True
    assert same_res.match_level == "UuTien"
    assert diff_res.similarity_score < same_res.similarity_score


def test_face_embedding_and_compare_api_endpoints():
    png_a = _make_png_bytes((220, 40, 40), pattern="box")
    png_b = _make_png_bytes((220, 40, 40), pattern="box")
    png_c = _make_png_bytes((15, 220, 40), pattern="stripes")

    with TestClient(app) as client:
        # 1. Extract embedding API
        r_emb = client.post(
            "/api/v1/face/embedding",
            files={"file": ("a.png", png_a, "image/png")},
            data={"prefer_face": "false"},
        )
        assert r_emb.status_code == 200
        body_emb = r_emb.json()
        assert body_emb["success"] is True
        data_emb = body_emb["data"]
        assert data_emb["dimension"] == 512
        assert len(data_emb["embedding"]) == 512
        assert len(data_emb["embedding_base64"]) > 100

        # 2. Compare two images API (same image)
        r_cmp = client.post(
            "/api/v1/face/compare",
            files={
                "file_a": ("a.png", png_a, "image/png"),
                "file_b": ("b.png", png_b, "image/png"),
            },
            data={"threshold": "75", "prefer_face": "false"},
        )
        assert r_cmp.status_code == 200
        cmp_data = r_cmp.json()["data"]
        assert cmp_data["similarity_score"] >= 99.9
        assert cmp_data["is_match"] is True

        # 3. Compare different images
        r_diff = client.post(
            "/api/v1/face/compare",
            files={
                "file_a": ("a.png", png_a, "image/png"),
                "file_b": ("c.png", png_c, "image/png"),
            },
            data={"threshold": "75", "prefer_face": "false"},
        )
        assert r_diff.status_code == 200
        assert r_diff.json()["data"]["similarity_score"] < cmp_data["similarity_score"]

        # 4. Compare saved vectors via Base64 VARBINARY
        r_vec = client.post(
            "/api/v1/face/compare-vectors",
            json={
                "base64_a": data_emb["embedding_base64"],
                "base64_b": data_emb["embedding_base64"],
                "threshold": 80.0,
                "model_name": data_emb["model_name"],
            },
        )
        assert r_vec.status_code == 200
        vec_data = r_vec.json()["data"]
        assert vec_data["similarity_score"] >= 99.9
        assert vec_data["is_match"] is True
        assert vec_data["is_advisory_only"] is True
        assert "GỢI Ý" in vec_data["advisory_label"]
        assert "DVI" in vec_data["disclaimer"]


def test_advisory_flags_and_recommended_thresholds():
    vec = np.ones((512,), dtype=np.float32)
    vec /= np.linalg.norm(vec)

    arc_res = compare_vectors(
        vec_a=vec, vec_b=vec, threshold=75.0, model_name="insightface/buffalo_l/w600k_r50"
    )
    assert arc_res.is_advisory_only is True
    assert arc_res.advisory_label == "CHỈ MANG TÍNH GỢI Ý THAM KHẢO"
    assert arc_res.recommended_cosine_threshold == 0.50
    assert recommended_cosine_threshold_for("insightface/buffalo_sc/w600k_mbf") == 0.50
    assert recommended_cosine_threshold_for("hybrid-spatial-hog-512d") == 0.75


def test_compare_images_blocks_mismatched_embedding_spaces():
    class MixedExtractor:
        def __init__(self):
            self._calls = 0

        def extract(self, _bgr, prefer_face=True):
            self._calls += 1
            vec = np.ones((512,), dtype=np.float32)
            vec /= np.linalg.norm(vec)
            if self._calls == 1:
                return EmbeddingResult(
                    vector=vec, dimension=512, face_detected=True,
                    face_box=(10, 10, 90, 90), model_name="insightface/buffalo_l/w600k_r50",
                    aligned=True,
                )
            return EmbeddingResult(
                vector=vec, dimension=512, face_detected=False,
                face_box=None, model_name="hybrid-spatial-hog-512d",
                aligned=False, warning="Khong phat hien khuon mat",
            )

    dummy = np.zeros((100, 100, 3), dtype=np.uint8)
    res = compare_images(dummy, dummy, MixedExtractor(), threshold=40.0, prefer_face=True)
    assert res.similarity_score == 0.0
    assert res.is_match is False
    assert res.is_advisory_only is True
    assert res.model_name.startswith("mismatch:")
    assert any("khác không gian vector" in w for w in res.warnings)


def test_align_face_112_output_shape():
    img = np.full((240, 240, 3), 128, dtype=np.uint8)
    aligned = align_face_112(img, ARCFACE_DST_112 + 40.0)
    assert aligned.shape == (112, 112, 3)


def test_compare_api_reports_fallback_model_and_warning_when_no_face(monkeypatch):
    from app.core.config import get_settings
    from app.api.deps import get_embedding_extractor

    settings = get_settings()
    monkeypatch.setattr(settings, "embedding_backend", "hybrid")
    get_embedding_extractor.cache_clear()
    png = _make_png_bytes((200, 100, 60), pattern="box")
    try:
        with TestClient(app) as client:
            res = client.post(
                "/api/v1/face/compare",
                files={"file_a": ("a.png", png, "image/png"), "file_b": ("b.png", png, "image/png")},
                data={"prefer_face": "true"},
            )
            assert res.status_code == 200
            data = res.json()["data"]
            assert data["model_name"] == "hybrid-spatial-hog-512d"
            assert data["is_advisory_only"] is True
            assert data["aligned_a"] is False
            assert data["recommended_cosine_threshold"] == 0.75
    finally:
        get_embedding_extractor.cache_clear()
