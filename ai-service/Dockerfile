FROM python:3.12-slim
ENV PYTHONDONTWRITEBYTECODE=1 PYTHONUNBUFFERED=1 PIP_NO_CACHE_DIR=1
WORKDIR /app
RUN apt-get update && apt-get install -y --no-install-recommends libglib2.0-0 libgomp1 \
    && rm -rf /var/lib/apt/lists/*
COPY requirements.txt .
RUN pip install --no-cache-dir --default-timeout=180 --retries 5 \
        --index-url https://download.pytorch.org/whl/cpu torch torchvision \
    && grep -v -E '^(vietocr|ultralytics)' requirements.txt > /tmp/req-base.txt \
    && pip install --no-cache-dir --default-timeout=180 --retries 5 -r /tmp/req-base.txt \
    && pip install --no-cache-dir --default-timeout=180 --retries 5 --no-deps "ultralytics>=8.3,<9.0" "vietocr>=0.3.13" \
    && pip install --no-cache-dir --default-timeout=180 --retries 5 matplotlib pyyaml requests scipy tqdm psutil polars ultralytics-thop einops gdown lmdb prefetch-generator \
    && rm -f /tmp/req-base.txt
COPY app ./app
COPY main.py ./main.py
EXPOSE 8000
CMD ["uvicorn", "main:app", "--host", "0.0.0.0", "--port", "8000"]
