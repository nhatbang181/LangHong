# ADR-0005: Monorepo và một Unity project cho client/server

**Trạng thái:** Proposed; chấp nhận khi scaffold gate pass  
**Ngày:** 2026-08-08

## Bối cảnh

Đội ban đầu nhỏ nhưng phải build mobile client, Linux Dedicated Server, Cloud Code và content/config. Nhiều repo hoặc tách Unity client/server project sẽ tăng contract drift và nhân đôi simulation; một project không boundary lại dễ kéo UI vào server.

## Quyết định đề xuất

- Một monorepo chứa `game`, `backend`, `contracts`, `config`, `deploy`, `tools`, `tests`, `docs` và `references`.
- Một Unity project build cả client và Dedicated Server.
- Module feature-first dưới `Assets/_Project/Modules` với `Domain/Application/Contracts/Infrastructure/Presentation/Server/Tests`.
- `.asmdef` + CI dependency validation cấm Server reference Presentation.
- Contract xuyên deployable lấy schema trong `/contracts` làm nguồn sự thật.
- Module ổn định có thể chuyển dần thành local UPM package mà giữ namespace/contract.

## Phương án không chọn

- Nhiều Unity project client/server: duplicate asset/config/simulation và drift.
- Package-per-domain ngay ngày đầu: ceremony chưa đem lại đủ giá trị.
- Multi-repo/microservices: release/contract/CI overhead vượt quy mô đội.

## Cổng xác nhận

ADR thành `Accepted` khi:

1. Android/Editor client build chạy Bootstrap.
2. Linux server build không có Presentation/UI dependency.
3. Pure Domain unit test chạy ngoài Scene.
4. Contract generation/compatibility test pass.
5. FishNet/Fusion spike dùng chung simulation contract.

## Migration

Nếu module/package/team lớn lên, chuyển module sang local UPM package trong cùng monorepo trước. Chỉ tách repo khi có owner, quyền truy cập hoặc release cadence độc lập.

