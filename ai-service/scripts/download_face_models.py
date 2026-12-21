"""Tai bo trong so InsightFace ONNX (chi trich 2 file SCRFD + ArcFace can dung).

Su dung:
    python scripts/download_face_models.py               # mac dinh: buffalo_l (~191 MB)
    python scripts/download_face_models.py --pack buffalo_sc  # ban nhe (~16 MB)
"""
import argparse
import logging
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT))

from app.core.config import get_settings
from app.services.arcface_onnx import FACE_MODEL_PACKS, download_face_model_pack


def main() -> int:
    logging.basicConfig(level=logging.INFO, format="%(levelname)s %(message)s")
    parser = argparse.ArgumentParser(description="Download InsightFace SCRFD + ArcFace ONNX weights.")
    parser.add_argument(
        "--pack",
        choices=sorted(FACE_MODEL_PACKS.keys()),
        default=get_settings().face_model_pack,
        help="Model pack to download: buffalo_l (accurate, default) or buffalo_sc (lightweight).",
    )
    parser.add_argument(
        "--dir",
        type=Path,
        default=get_settings().face_model_dir,
        help="Target directory (default: app/models/face_model).",
    )
    args = parser.parse_args()
    det, rec = download_face_model_pack(args.dir, args.pack)
    print(f"Ready: {det} ({det.stat().st_size / 1e6:.1f} MB), {rec} ({rec.stat().st_size / 1e6:.1f} MB)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
