# Backend

Meta backend baseline là PlayFab + Azure Functions C# theo [ADR-0008](../docs/adr/ADR-0008-playfab-managed-meta-backend.md). Hosting dedicated server vẫn qua provider adapter và không bị khóa vào PlayFab MPS. Chưa tạo solution/service giả trước khi có feature/contract consumer.

Artifact đầu tiên ở đây sẽ được thêm khi Phase 0 cần auth/session/result-persistence contract. Mọi project backend phải giữ Domain/Application độc lập vendor, cô lập PlayFab/Azure trong Infrastructure/Host và dùng schema trong `/contracts` cho boundary xuyên deployable.
