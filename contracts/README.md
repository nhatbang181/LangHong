# Cross-deployable contracts

`contracts/` là source of truth cho dữ liệu đi qua client, dedicated server và meta backend. Không đặt Unity type, entity nội bộ hoặc vendor SDK type ở đây.

- `realtime/`: packet/input/state schema cho network spike.
- `api/`, `events/`, `save/`: chỉ tạo khi có consumer thật.
- `generated/`: output máy sinh với header `do not edit`; chưa tạo cho tới khi generator đầu tiên chạy.

Compatibility rules nằm trong [repository structure](../docs/architecture/repository-and-folder-structure.md). Hai schema đầu tiên chỉ là contract test fixture cho Phase 0, chưa phải wire format được chốt; ADR-0002 sẽ quyết định serializer/transport.
