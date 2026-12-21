"""Dich vu so sanh vector dac trung va hinh anh khuon mat / thi the (Task 9.5, 9.6 & 15.4).

Moi ket qua so sanh luon gan co `is_advisory_only=True`, `advisory_label` va `disclaimer`
de khang dinh AI chi ho tro goi y tham khao, khong thay the ket luan phap ly / DVI.
"""
from __future__ import annotations

import numpy as np

from app.schemas.face_schema import (
    DEFAULT_ADVISORY_LABEL,
    DEFAULT_FACE_DISCLAIMER,
    FaceCompareResponse,
)
from app.services.feature_extraction import (
    ImageEmbeddingExtractor,
    base64_to_embedding,
)


def recommended_cosine_threshold_for(model_name: str) -> float:
    """Nguong cosine tham khao theo tung loai mo hinh (khong tron khac khong gian vector)."""
    if model_name.startswith("insightface/"):
        return 0.50
    return 0.75


def cosine_similarity(vec_a: np.ndarray | list[float], vec_b: np.ndarray | list[float]) -> float:
    """Tinh Cosine Similarity giua 2 vector trong khoang [-1.0, 1.0]."""
    a = np.asarray(vec_a, dtype=np.float32).reshape(-1)
    b = np.asarray(vec_b, dtype=np.float32).reshape(-1)
    if a.shape != b.shape or a.size == 0:
        raise ValueError(f"Kich thuoc 2 vector khong khop: {a.shape} vs {b.shape}")
    denom = float(np.linalg.norm(a) * np.linalg.norm(b))
    if denom < 1e-12:
        return 0.0
    sim = float(np.dot(a, b) / denom)
    return float(np.clip(sim, -1.0, 1.0))


def euclidean_distance(vec_a: np.ndarray | list[float], vec_b: np.ndarray | list[float]) -> float:
    """Tinh khoang cach Euclidean giua 2 vector."""
    a = np.asarray(vec_a, dtype=np.float32).reshape(-1)
    b = np.asarray(vec_b, dtype=np.float32).reshape(-1)
    if a.shape != b.shape or a.size == 0:
        raise ValueError(f"Kich thuoc 2 vector khong khop: {a.shape} vs {b.shape}")
    return float(np.linalg.norm(a - b))


def similarity_to_percentage(cos_sim: float) -> float:
    """Quy doi Cosine Similarity sang thang diem 0 - 100% (minh bach, khong phong dai diem)."""
    clamped = max(0.0, min(1.0, float(cos_sim)))
    return round(clamped * 100.0, 2)


def classify_match_level(score_pct: float) -> str:
    """Phan loai muc do phu hop tham khao theo nguong chuan cua he thong (90 / 75 / 50)."""
    if score_pct > 90.0:
        return "UuTien"
    if score_pct > 75.0:
        return "CanXacMinh"
    if score_pct > 50.0:
        return "CoKhaNang"
    return "Thap"


def compare_vectors(
    vec_a: np.ndarray | list[float] | None = None,
    vec_b: np.ndarray | list[float] | None = None,
    base64_a: str | None = None,
    base64_b: str | None = None,
    threshold: float = 75.0,
    face_detected_a: bool = False,
    face_detected_b: bool = False,
    aligned_a: bool = False,
    aligned_b: bool = False,
    model_name: str = "vector-compare",
    warnings: list[str] | None = None,
) -> FaceCompareResponse:
    """So sanh 2 vector dac trung (tu mang float hoac Base64 VARBINARY)."""
    a = np.asarray(vec_a, dtype=np.float32) if vec_a is not None else (
        base64_to_embedding(base64_a) if base64_a else None
    )
    b = np.asarray(vec_b, dtype=np.float32) if vec_b is not None else (
        base64_to_embedding(base64_b) if base64_b else None
    )
    if a is None or b is None:
        raise ValueError("Can cung cap du 2 vector (hoac base64) de so sanh")

    cos_sim = cosine_similarity(a, b)
    euc_dist = euclidean_distance(a, b)
    score_pct = similarity_to_percentage(cos_sim)
    return FaceCompareResponse(
        similarity_score=score_pct,
        cosine_similarity=round(cos_sim, 6),
        euclidean_distance=round(euc_dist, 6),
        is_match=score_pct >= threshold,
        confidence=round(score_pct / 100.0, 4),
        match_level=classify_match_level(score_pct),
        recommended_cosine_threshold=recommended_cosine_threshold_for(model_name),
        face_detected_a=face_detected_a,
        face_detected_b=face_detected_b,
        aligned_a=aligned_a,
        aligned_b=aligned_b,
        embedding_dim=int(a.size),
        model_name=model_name,
        is_advisory_only=True,
        advisory_label=DEFAULT_ADVISORY_LABEL,
        disclaimer=DEFAULT_FACE_DISCLAIMER,
        warnings=list(warnings or []),
    )


def compare_images(
    bgr_a: np.ndarray,
    bgr_b: np.ndarray,
    extractor: ImageEmbeddingExtractor,
    threshold: float = 75.0,
    prefer_face: bool = True,
) -> FaceCompareResponse:
    """Trich xuat embedding cho 2 anh va tinh do tuong dong.

    Neu 2 anh duoc trich xuat boi 2 mo hinh khac nhau (vd 1 anh thay mat bang ArcFace,
    1 anh khong thay mat nen fallback Hybrid), KHONG tinh dot-product cheo khong gian vector
    ma tra diem 0.0 kem canh bao ro rang.
    """
    emb_a = extractor.extract(bgr_a, prefer_face=prefer_face)
    emb_b = extractor.extract(bgr_b, prefer_face=prefer_face)

    warnings: list[str] = []
    for label, emb in (("A", emb_a), ("B", emb_b)):
        if emb.warning:
            warnings.append(f"Ảnh {label}: {emb.warning}")

    if emb_a.model_name != emb_b.model_name:
        warnings.append(
            f"Không thể đối chiếu trực tiếp giữa 2 mô hình khác không gian vector "
            f"({emb_a.model_name} vs {emb_b.model_name}). Vui lòng kiểm tra lại ảnh khuôn mặt."
        )
        return FaceCompareResponse(
            similarity_score=0.0,
            cosine_similarity=0.0,
            euclidean_distance=0.0,
            is_match=False,
            confidence=0.0,
            match_level="Thap",
            recommended_cosine_threshold=recommended_cosine_threshold_for(
                emb_a.model_name if emb_a.model_name.startswith("insightface/") else emb_b.model_name
            ),
            face_detected_a=emb_a.face_detected,
            face_detected_b=emb_b.face_detected,
            aligned_a=emb_a.aligned,
            aligned_b=emb_b.aligned,
            embedding_dim=int(emb_a.dimension),
            model_name=f"mismatch:{emb_a.model_name}|{emb_b.model_name}",
            is_advisory_only=True,
            advisory_label=DEFAULT_ADVISORY_LABEL,
            disclaimer=DEFAULT_FACE_DISCLAIMER,
            warnings=warnings,
        )

    return compare_vectors(
        vec_a=emb_a.vector,
        vec_b=emb_b.vector,
        threshold=threshold,
        face_detected_a=emb_a.face_detected,
        face_detected_b=emb_b.face_detected,
        aligned_a=emb_a.aligned,
        aligned_b=emb_b.aligned,
        model_name=emb_a.model_name,
        warnings=warnings,
    )
