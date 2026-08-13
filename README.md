# Làng Hóng

Workspace tiền sản xuất cho game social farming + combat 2D mobile.

## Đọc trước khi làm

1. [AGENTS.md](AGENTS.md) — luật bắt buộc cho code, authority, UI và tài liệu.
2. [docs/START_HERE.md](docs/START_HERE.md) — context map bắt buộc cho agent/người mới.
3. [docs/status/CURRENT.md](docs/status/CURRENT.md) — current phase, decisions, next gates và sync state.
4. [docs/engineering/manual-setup-and-validation-guide.md](docs/engineering/manual-setup-and-validation-guide.md) — những bước Unity mà người dùng chủ động chạy.
5. [GAME_DESIGN_DOCUMENT.md](GAME_DESIGN_DOCUMENT.md) — product vision, gameplay và roadmap.
6. [docs/README.md](docs/README.md) — mục lục engineering documentation.
7. [docs/architecture/repository-and-folder-structure.md](docs/architecture/repository-and-folder-structure.md) — target monorepo/Unity/backend/deploy.
8. [docs/architecture/multiplayer-backend-options.md](docs/architecture/multiplayer-backend-options.md) — năm gói backend để đánh giá.
9. [docs/architecture/database-and-persistence-design.md](docs/architecture/database-and-persistence-design.md) — DB, ledger, outbox và migration.

## Trạng thái

Phase 0 foundation hiện pin Unity `6000.5.7f1` (Unity 6.5 Supported Update, không phải LTS) trên Universal 2D template, với pure simulation/contract, client/server composition root và script build. Source đã được merge offline; package resolve/compile/test/build trên project mới vẫn `PENDING USER-RUN`. Evidence Windows/EditMode cũ chỉ thuộc backup 6.3; Linux Dedicated Server module chưa cài. Xem [CURRENT](docs/status/CURRENT.md) và [ADR-0007](docs/adr/ADR-0007-unity-6-5-supported-update-adoption.md).

## Validation

Agent chỉ tự chạy static validation nhẹ. Unity refresh/compile/test/build do người dùng chủ động theo hướng dẫn:

```powershell
./tools/validation/validate-docs.ps1
./tools/validation/validate-repo.ps1
```
