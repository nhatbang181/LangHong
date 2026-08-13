# ADR-0003: UGS managed meta và hosting qua provider adapter

**Trạng thái:** Superseded bởi [ADR-0008](ADR-0008-playfab-managed-meta-backend.md)  
**Ngày:** 2026-08-08

> ADR này giữ lại lịch sử quyết định UGS ban đầu. Current truth là ADR-0008; không triển khai mới theo stack bên dưới.

## Bối cảnh

Ngân sách ban đầu thấp, cần auth/save/economy/config/social nhanh nhưng realtime phải chạy authoritative dedicated server. Unity đã kết thúc hỗ trợ trực tiếp Multiplay Hosting cũ từ 31/03/2026.

## Quyết định

- UGS Authentication + Cloud Code C# + Cloud Save + Economy + Remote Config cho meta.
- Friends/Leaderboards/Vivox khi phase cần.
- Access Control chặn client ghi dữ liệu có giá trị; command đi qua Cloud Code/server.
- Dedicated server Linux đặt qua interface provider. Public spike ưu tiên Edgegap PAYG; benchmark lại PlayFab/GameLift/private fleet trước soft launch.
- Không viết microservice/custom database ở Phase 0–1.

## Hệ quả

Free tier và managed service giảm DevOps; đổi lại có quota, vendor dependency và request cost. Billing alert/hard cohort cap bắt buộc trước alpha.

## Migration/rollback

Nếu trigger trong `cost-and-scaling.md` xảy ra, mở ADR cho .NET 10 LTS modular monolith + PostgreSQL. Domain/Application contract giữ độc lập UGS để chuyển từng capability.
