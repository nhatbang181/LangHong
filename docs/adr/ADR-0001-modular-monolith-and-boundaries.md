# ADR-0001: Modular monolith với ranh giới hexagonal

**Trạng thái:** Accepted  
**Ngày:** 2026-08-08

## Bối cảnh

Game có combat realtime, social, farm, fishing, card và housing nhưng đội/chi phí ban đầu nhỏ. Microservices sớm làm tăng deploy, observability, consistency và on-call; code nguyên khối không ranh giới sẽ khóa chặt gameplay với SDK.

## Quyết định

Dùng modular monolith theo domain. Bên trong mỗi module tách Domain, Application, Contracts, Infrastructure và Presentation/ServerHost. Dependency hướng vào Domain/Application. SDK Unity/backend/network/provider chỉ tồn tại ở adapter/composition root.

## Hệ quả

- Build/deploy ban đầu đơn giản, test Domain không cần Unity Scene.
- Có thể thay PlayFab/Azure/hosting/network adapter mà không viết lại rule.
- Cần CI kiểm soát assembly dependency và review public API.
- Chỉ tách service khi có bottleneck/owner/SLO độc lập được đo.

## Migration/rollback

Module có contract versioned và data ownership rõ nên có thể tách từng capability bằng strangler pattern sau này.
