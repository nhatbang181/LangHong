# Dedicated server deployment

Target là Unity `6000.5.7f1` Linux Dedicated Server, headless, không Presentation/UI. Server foundation được setup từ Phase 0 nhưng chỉ chạy local; Dockerfile/provider manifests chưa được tạo vì máy hiện thiếu Linux Dedicated Server Build Support và chưa có server binary contract thật.

Gate trước khi thêm deployment artifact:

1. người dùng cài module Linux Dedicated Server cho Unity `6000.5.7f1` qua Unity Hub;
2. batch build thành công với `-buildTarget Linux64 -standaloneBuildSubtarget Server`;
3. verify assembly graph không kéo Presentation;
4. local process smoke/health/shutdown pass;
5. đo CPU/memory/artifact layout để viết container contract thật.

Các bước trên không cần cloud account hoặc paid capacity. Sau gate, khi có task deploy riêng, image phải non-root, config/secret inject ngoài image, structured stdout, ready/live probes và graceful drain như [production architecture](../../docs/architecture/production-readiness-and-delivery.md).
