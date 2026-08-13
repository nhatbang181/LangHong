# Database và Persistence Design

**Trạng thái:** Logical design; physical database chỉ được khóa bằng ADR  
**Ngày đối chiếu:** 2026-08-08  
**Nguyên tắc:** database lưu state dài hạn; không tham gia vòng lặp realtime 60 Hz.

## 1. Không có một database làm mọi việc

| Loại dữ liệu | Nguồn sự thật đề xuất | Đặc tính |
|---|---|---|
| Combat đang diễn ra | memory của dedicated server | tick nhanh, ephemeral, replay buffer ngắn |
| Match result/reward receipt | meta backend transactional store | unique, idempotent, audit được |
| Currency/inventory | Economy service hoặc SQL ledger | consistency cao, không cho client write |
| Farm/home/fish collection | PlayFab Entity/Profile data hoặc transactional DB | persistent, versioned aggregate |
| Friend/profile/moderation | social/meta store | privacy, query, retention |
| Party/presence/reservation | memory/Redis/Nakama presence | TTL ngắn, mất được và rebuild được |
| Replay lớn/ảnh evidence | object storage | compressed, checksum, lifecycle policy |
| Analytics | event pipeline/warehouse | append, eventual; không dùng trả lời gameplay transaction |

Không để client, Unity DGS hoặc analytics job kết nối database bằng credential rộng. Tất cả mutation persistent đi qua application command/backend boundary.

## 2. Các lựa chọn persistence

### Lựa chọn 1 — PlayFab managed data, chưa có DB riêng

**Dùng:** PlayFab Economy v2, Player/Entity data, Leaderboards/Statistics và Azure Functions C# qua CloudScript.

Ưu:

- gần như không có database operation/on-call lúc đầu;
- server authority bằng trusted C# function và PlayFab server/entity API;
- Economy v2 có idempotency, ETag, transaction history và atomic batch trong giới hạn API;
- Game Manager và SDK rút ngắn thời gian sản phẩm; đội đã có kinh nghiệm PlayFab/Azure.

Nhược:

- transaction/join/query đa aggregate không linh hoạt như SQL;
- query phụ thuộc index và dữ liệu chỉ query được theo khả năng dịch vụ;
- khó có ledger/reporting tùy chỉnh sâu;
- quota/throttling, eventual read consistency, meter PlayFab và chi phí Azure Functions cần theo dõi.

**Phù hợp:** Phase 0–creator alpha theo ADR-0008. Đây là baseline Accepted; không có nghĩa mọi domain phải bị ép vào một blob hoặc PlayFab MPS.

### Lựa chọn 2 — Managed PostgreSQL

**Dùng:** .NET modular monolith hoặc backend tùy chỉnh; Redis là optional.

Ưu:

- ACID transaction, unique constraint, foreign key và nhiều isolation level;
- phù hợp ledger, inventory, farm concurrency, social graph và support query;
- JSONB dùng được cho phần linh hoạt nhưng vẫn giữ core field typed;
- nhiều nhà cung cấp, dễ backup/export/migrate.

Nhược:

- phải sở hữu schema, migration, connection pool, backup/restore và performance;
- scale write một primary cần thiết kế đúng;
- serverless scale-to-zero có cold start; provisioned instance có chi phí cố định.

**Phù hợp:** custom-control hoặc khi PlayFab bắt đầu ép workaround transaction/reporting.

Nhà cung cấp có thể xem:

| Provider | Điểm khởi đầu hiện tại | Điểm cần kiểm tra |
|---|---|---|
| Neon | Free 100 CU-hour/project, 0.5 GB; Launch usage-based, scale-to-zero | cold start, region/latency, restore window, connection pooling |
| Supabase | Free 500 MB; Pro từ $25/tháng, gồm 8 GB và daily backup 7 ngày | project compute, direct API không được dùng làm game authority |
| AWS RDS PostgreSQL | instance truyền thống, Multi-AZ/backup ecosystem | chi phí cố định, region, DevOps AWS; free tier chỉ cho khách mới/thời hạn |
| Managed Postgres khác | chọn theo region/SLA/export | không phụ thuộc proprietary extension nếu muốn portability |

Giá là snapshot ngày đối chiếu và phải kiểm lại trước khi mua.

### Lựa chọn 3 — CockroachDB Cloud

Ưu:

- distributed SQL, transaction và multi-region;
- Basic usage-based scale-to-zero, free 50M RU + 10 GiB/tháng theo bảng giá hiện tại;
- phù hợp khi thật sự cần active geo-distribution.

Nhược:

- semantics/performance không hoàn toàn giống một PostgreSQL primary;
- transaction retry và locality design phức tạp;
- RU làm cost khó trực giác hơn ở giai đoạn đầu;
- multi-region write không tự chữa data model tệ.

**Phù hợp:** Nakama canonical deployment hoặc tải multi-region đã được chứng minh. Không chọn chỉ vì từ “scale”.

### Lựa chọn 4 — DynamoDB

Ưu:

- fully managed, on-demand, scale ngang lớn;
- TTL/stream/conditional write phù hợp ticket, receipt, presence hoặc event materialization;
- không quản lý connection pool/instance.

Nhược:

- phải biết access pattern và partition/sort key từ đầu;
- secondary index, hot partition, item size và transaction cost cần kỷ luật;
- join/ad-hoc support/economy reporting khó hơn SQL;
- thay đổi query có thể đòi duplicate data/index mới.

**Phù hợp:** service cụ thể có access pattern đơn giản ở quy mô lớn; **không khuyến nghị làm core database đầu tiên** cho economy + farm + social.

### Lựa chọn 5 — UGS managed data

UGS Cloud Save/Economy/Leaderboards + Cloud Code C# vẫn là phương án managed hợp lệ và tích hợp Unity tốt. Sau ADR-0008, UGS không còn là baseline persistence; chỉ đánh giá lại bằng ADR mới nếu PlayFab fail gate hoặc một capability Unity độc lập chứng minh lợi ích rõ.

**Phù hợp:** phương án rollback/challenger, không dual-write cùng domain với PlayFab.

## 3. Khuyến nghị theo bối cảnh

```text
Phase 0–creator alpha hiện tại?
  └─ PlayFab Economy v2 + Player/Entity data sau project-owned ports.

Có backend engineer và cần ledger/query tùy chỉnh sớm?
  └─ Managed PostgreSQL, modular monolith; chưa Redis nếu chưa có metric.

Cần game backend social/chat/storage open-source?
  └─ Nakama Hybrid + database được Heroic Labs hỗ trợ.

Cần managed fleet cùng hệ PlayFab?
  └─ benchmark PlayFab MPS với Edgegap; backend PlayFab không tự động khóa hosting.

Cần active multi-region write đã chứng minh?
  └─ đánh giá CockroachDB/DynamoDB bằng workload thật, không dự đoán.
```

## 4. Logical schema nếu dùng PostgreSQL

Mỗi domain sở hữu PostgreSQL schema riêng; module khác không viết trực tiếp table của nhau.

### Identity/Profile

```text
identity.players
  player_id UUID PK
  auth_subject TEXT UNIQUE
  status SMALLINT
  created_at TIMESTAMPTZ
  deleted_at TIMESTAMPTZ NULL

profile.player_profiles
  player_id UUID PK/FK
  display_name TEXT
  locale TEXT
  settings JSONB
  revision BIGINT
  updated_at TIMESTAMPTZ
```

PII/auth mapping tách khỏi public profile. Display name có normalized/indexed form và moderation state.

### Economy ledger

```text
economy.transactions
  transaction_id UUID PK
  idempotency_key UUID
  actor_id UUID
  operation_type TEXT
  reference_type TEXT
  reference_id TEXT
  status SMALLINT
  created_at TIMESTAMPTZ
  UNIQUE(actor_id, operation_type, idempotency_key)

economy.wallet_accounts
  account_id UUID PK
  owner_type SMALLINT
  owner_id UUID
  currency_id TEXT
  balance BIGINT
  revision BIGINT
  UNIQUE(owner_type, owner_id, currency_id)

economy.ledger_entries
  entry_id UUID PK
  transaction_id UUID FK
  account_id UUID FK
  delta BIGINT
  balance_after BIGINT
  created_at TIMESTAMPTZ

economy.inventory_stacks
  stack_id UUID PK
  player_id UUID
  item_id TEXT
  quantity BIGINT
  instance_data JSONB
  revision BIGINT
```

Invariant:

- currency dùng integer, không `float`;
- mỗi transaction cân bằng theo currency giữa player/system source/sink account;
- `balance` là projection được cập nhật cùng transaction; ledger append-only là audit;
- không sửa/xóa ledger; correction là compensating transaction;
- unique idempotency ngăn retry grant hai lần;
- inventory quantity không âm, item ID phải tồn tại trong catalog version hợp lệ.

### Match result

```text
combat.matches
  match_id UUID PK
  mode_id TEXT
  server_instance_id TEXT
  build_version TEXT
  ruleset_version TEXT
  started_at TIMESTAMPTZ
  ended_at TIMESTAMPTZ
  result_digest BYTEA
  verification_status SMALLINT
  reward_transaction_id UUID NULL

combat.match_participants
  match_id UUID FK
  player_id UUID
  slot SMALLINT
  result SMALLINT
  disconnect_code SMALLINT NULL
  summary JSONB
  PRIMARY KEY(match_id, player_id)
```

`match_id` unique là cổng chống reward trùng. Replay/blob lớn không đặt trong row; chỉ lưu object key, hash và retention class.

### Farming

```text
farming.farms
  farm_id UUID PK
  owner_id UUID UNIQUE
  level INT
  layout_version TEXT
  visit_policy SMALLINT
  revision BIGINT

farming.plots
  farm_id UUID
  plot_id SMALLINT
  crop_id TEXT NULL
  planted_at TIMESTAMPTZ NULL
  growth_duration_seconds INT NULL
  last_watered_at TIMESTAMPTZ NULL
  modifiers JSONB
  revision BIGINT
  PRIMARY KEY(farm_id, plot_id)

farming.neighbor_actions
  action_id UUID PK
  actor_id UUID
  owner_id UUID
  farm_id UUID
  target_type SMALLINT
  target_id TEXT
  action_type SMALLINT
  quantity INT
  created_at TIMESTAMPTZ
  UNIQUE(actor_id, action_id)
```

Không chạy timer/cron cho từng cây. Trạng thái chín được tính từ `server_now`, `planted_at`, ruleset snapshot và modifier khi read/action. Job chỉ phục vụ notification, cleanup hoặc materialized view.

`Hái Ké` khóa/compare revision của plot + quota liên quan trong một transaction, tạo neighbor action và economy transaction cùng idempotency reference.

### Fishing/Card/Social

- `fishing.encounters`: seed commitment, ruleset, expiry, status, result digest.
- `fishing.records`: best size/quality theo `(player_id, species_id)`.
- `card.matches`: server seed commitment, state/version, reward status; hidden hand không log public.
- `social.relationships`: canonical edge + state/privacy; block lookup có index hai chiều phù hợp.
- `moderation.reports/evidence`: retention và access role riêng; không trộn raw chat vào profile.

## 5. Idempotency, optimistic concurrency và transaction

### Pattern chuẩn

1. Insert/lookup idempotency receipt theo caller + operation + key.
2. Nếu completed, trả exact response đã lưu.
3. Nếu mới, load aggregate cùng revision.
4. Validate rule bằng server config/time.
5. Update với `WHERE revision = expected_revision` hoặc row lock hẹp.
6. Ghi transaction/ledger/outbox trong cùng DB transaction.
7. Commit; lưu response digest/read model.
8. Conflict/serialization failure retry bounded ở server, không đổi idempotency key.

Không dùng distributed lock làm lớp đúng đắn chính cho economy. PostgreSQL constraint/transaction/revision mới là truth; Redis lock nếu có chỉ giảm contention.

### Isolation

- `READ COMMITTED` + row version/unique constraint đủ cho command trên aggregate đơn giản.
- `REPEATABLE READ`/`SERIALIZABLE` dùng cho invariant nhiều row khi cần và phải có generalized retry cho SQLSTATE `40001`.
- Transaction giữ ngắn; không gọi HTTP/vendor API khi đang giữ DB transaction.

## 6. Transactional outbox/inbox

```text
platform.outbox_events
  event_id UUID PK
  aggregate_type TEXT
  aggregate_id TEXT
  event_type TEXT
  event_version INT
  payload JSONB
  created_at TIMESTAMPTZ
  published_at TIMESTAMPTZ NULL
  attempt_count INT

platform.inbox_receipts
  consumer TEXT
  event_id UUID
  processed_at TIMESTAMPTZ
  result_hash BYTEA
  PRIMARY KEY(consumer, event_id)
```

Mutation và outbox event commit atomically. Worker publish/retry; consumer inbox chống xử lý trùng. Không cần Kafka ngày đầu: worker poll `FOR UPDATE SKIP LOCKED` hoặc provider queue sau outbox là đủ. Chỉ thêm broker khi throughput/consumer count chứng minh.

## 7. Redis: khi nào có và không có

Được dùng cho:

- presence/party ephemeral TTL;
- session directory/reservation cache;
- rate-limit counter;
- short-lived catalog/read cache;
- pub/sub best-effort không phải audit.

Không được dùng làm nguồn sự thật cho:

- wallet/inventory/reward;
- ownership/farm harvest;
- ban/moderation decision dài hạn;
- match result duy nhất.

Mất toàn bộ Redis phải gây degraded/rebuild, không mất tài sản. Phase đầu có thể **không cần Redis** nếu UGS/Nakama đã xử lý presence/cache và Postgres load chưa chứng minh bottleneck.

## 8. Read model và cache

- Write model normalized theo invariant; UI nhận read model gọn theo screen.
- Cache key gồm environment + entity + version.
- Catalog/ruleset cache immutable theo version; đổi config tạo version mới.
- Profile/farm read có ETag/revision; stale read được chấp nhận theo feature spec, mutation thì không.
- Không cache authorization/block/privacy lâu hơn TTL rủi ro cho phép.

## 9. Index và partition

Index bắt đầu từ query thật:

- unique idempotency/reference;
- inventory `(player_id, item_id)`;
- farm owner/visit/query target;
- match player + ended time;
- moderation status + created time;
- outbox unpublished + created time.

Không partition table nhỏ. Chỉ xem xét range partition theo thời gian cho ledger/match/event/moderation log khi bảng lớn và retention/bulk delete cần. PostgreSQL khuyến nghị partitioning khi table đủ lớn để lợi ích vượt overhead; benchmark trước.

JSONB chỉ chứa modifier/metadata ít query hoặc schema tiến hóa. Currency, quantity, owner, status, time, revision và key query phải là column typed.

## 10. Backup, migration và disaster recovery

| Giai đoạn | RPO mục tiêu | RTO mục tiêu | Yêu cầu |
|---|---:|---:|---|
| Internal | 24 giờ | 1 ngày | automated backup, restore thử thủ công |
| Creator alpha | 1 giờ | 8 giờ | PITR nếu provider hỗ trợ, monthly restore drill |
| Soft launch | 15 phút | 4 giờ | PITR, encrypted backup, quarterly full drill |
| Production mature | theo SLO kinh doanh | theo SLO kinh doanh | multi-AZ, runbook/on-call, measured restore |

Migration dùng expand/contract:

1. thêm schema backward-compatible;
2. deploy writer/reader tương thích hai version;
3. backfill batch có checkpoint/metric;
4. chuyển read;
5. quan sát;
6. xóa schema cũ ở release sau.

Không chạy migration phá hủy cùng lúc deploy client bắt buộc. Seed production chỉ là catalog/config versioned; không chạy dev seed lên production.

## 11. Region và scale

- Bắt đầu một transactional primary ở region gần phần lớn người chơi Đông Nam Á sau đo RTT; không multi-primary sớm.
- Dedicated server không ghi DB trực tiếp; gọi meta endpoint cùng/near region hoặc durable ingress.
- Read replica chỉ cho read/report đã xác định; không đọc replica stale để validate transaction.
- Connection pool bắt buộc cho serverless/Cloud Code fan-out; đặt max connection theo DB capacity.
- Shard theo player chỉ khi vertical scale, index/query và partition đã không đủ; migration seam dựa `player_id`/aggregate owner từ đầu.

## 12. Security và privacy

- TLS in transit, encryption at rest, secret manager và rotation.
- Runtime role least privilege theo module; support write có audit và approval.
- PII/auth mapping tách schema/quyền; log chỉ player pseudonymous ID.
- Data export/delete workflow bao phủ DB, object storage và analytics theo retention policy.
- Client không nhận DB credential, service key hoặc direct write API dù provider có SDK thuận tiện.

## 13. Cổng chọn DB riêng

Chỉ chuyển khỏi managed game data khi spike chứng minh ít nhất một điều:

- transaction/invariant không thể biểu diễn an toàn;
- query/support/reporting bắt buộc không đạt;
- cost forecast cao hơn vận hành riêng cộng **chi phí nhân lực**;
- data ownership/compliance/region bắt buộc;
- export/migration/SLA của vendor không đạt.

Spike phải implement cùng ba workflow:

1. `GrantMatchReward` — idempotent ledger + result receipt.
2. `HarvestCrop`/`NeighborAction` — concurrent aggregate + server time.
3. `PurchaseItem` — debit/grant atomic + retry.

## 14. Nguồn chính thức

- ADR PlayFab baseline và nguồn chi tiết: [ADR-0008](../adr/ADR-0008-playfab-managed-meta-backend.md)
- PostgreSQL transaction isolation: https://www.postgresql.org/docs/current/transaction-iso.html
- PostgreSQL partitioning: https://www.postgresql.org/docs/current/ddl-partitioning.html
- PostgreSQL JSON types: https://www.postgresql.org/docs/current/datatype-json.html
- DynamoDB partition key design: https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/bp-partition-key-design.html
- Nakama authoritative storage: https://heroiclabs.com/docs/nakama/client-libraries/snippets/authoritative-write/
- PlayFab Economy V2 inventory: https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/inventory/items-and-inventory-overview
- PlayFab Economy V2 idempotency: https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/tutorials/idempotent-transactions-and-retries
- PlayFab Economy V2 concurrency: https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/tutorials/etags-and-concurrency-control
- Neon pricing: https://neon.com/pricing
- Supabase pricing: https://supabase.com/pricing
- CockroachDB pricing: https://www.cockroachlabs.com/pricing/
- RDS PostgreSQL pricing: https://aws.amazon.com/rds/postgresql/pricing/
