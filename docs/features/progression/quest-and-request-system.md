# Quest và Request — objective projection linh hoạt

**Owner:** LiveOpsProgression module  
**Trạng thái:** Accepted — bounded foundation  
**Phase:** Phase 0 foundation; content rollout theo feature phase  
**Module:** LiveOpsProgression  
**ADR liên quan:** [ADR-0001](../../adr/ADR-0001-modular-monolith-and-boundaries.md), [ADR-0010](../../adr/ADR-0010-event-fed-quest-objective-projection.md)  
**Canonical owner cho:** quest/request state, objective progress, claim boundary và chống FOMO  
**Last reviewed:** 2026-08-13

## 1. Vấn đề và kết quả mong muốn

Quest phải giúp người chơi thấy “tiếp theo làm gì” và nối farm/fishing/combat/social vào mục tiêu dài hạn, nhưng không biến game thành checklist bắt chơi mode họ ghét. Hệ đầu tiên phải project được harvest/catch contribution data-driven, giữ progress qua save/replay và không grant reward hai lần.

## 2. Non-goals

- Không làm dialogue graph/cutscene/NPC schedule, procedural story hoặc full season pass trong foundation.
- Không có `QuestManager` đọc trực tiếp state/repository của module khác.
- Không dùng client progress/result làm authority cho economy.
- Không bắt đăng nhập mỗi ngày, không làm cây/quest chính hết hạn ngắn và không khóa story sau độ khó câu cá/combat.

## 3. Player flow

Người chơi xem Bản Tin/NPC/request → chọn/pin tối đa một số objective vừa đủ UI → chơi hoạt động mình muốn → typed domain event được adapter chuyển thành contribution → HUD tăng progress → quest Complete nhưng chưa tự grant → người chơi Claim/turn-in → backend transaction trao reward và mở thay đổi tiếp theo.

Ba lớp content:

- **Request ngắn:** 1–3 objective, gợi ý hoạt động trong phiên, có lựa chọn tương đương.
- **Quest chain:** nhiều bước có cốt truyện/nhân vật, không hết hạn gấp.
- **World project/collection:** tiến độ dài làm Farm/Chợ/Aquarium/làng đổi hình vĩnh viễn.

Cultural content rule:

- quest dùng cây/cá/con vật/nghề/xe/đồ/map candidate phải link về evidence/content entry trong [Vietnam content atlas](../../../references/culture/vietnam-material-culture-and-asset-system.md#15-vietnam-content-graph--biến-nhiều-đồ-việt-thành-gameplay);
- pitch phải có một quyết định/quan sát/nghi thức ngoài `collect N`, và một NPC/prop/route/ambience/world state đổi nhìn thấy được;
- content entry cần ít nhất hai connection có ý nghĩa; không sản xuất vật “đặc sản Việt” chỉ để làm objective đếm;
- title/summary/objective/hint/turn-in là full Localization entry theo [Vietnamese Localization & Voice Guide](../../product/vietnamese-localization-and-voice-guide.md), không nối count/item/NPC name trong UI;
- protected species, sacred/community object hoặc regional stereotype không được dùng làm trophy/reward/punchline.

Social/home quest quality bar:

- quest nhà không bắt đầu bằng “đặt N món”. Mỗi arc phải làm không gian đổi nghĩa: sửa chiếc radio của ngoại, bày mâm cơm đón người đi xa, treo chiến lợi phẩm có câu chuyện hoặc mở một góc kỷ niệm cho NPC;
- quest social ưu tiên **cùng làm một việc** thay vì “gửi N lời mời/kết bạn N người”. Contribution hợp lệ đến từ visit/activity/paired interaction đã hoàn thành, không từ spam request/message/like;
- mọi objective bắt buộc bạn thật phải có đường solo/NPC tương đương cho main progression. Optional friendship/Tri Kỷ quest có thể yêu cầu consent hai bên nhưng reward chỉ cosmetic/kỷ niệm, không power hoặc currency faucet đáng kể;
- shared quest pin `relationship/sharedMemoryId` opaque qua contribution adapter; LiveOpsProgression không đọc friend/DM/home repository;
- khi hủy kết bạn/Tri Kỷ, shared quest dừng nhận contribution và chuyển sang `Paused/ClosedByRelationship`; reward đã claim không bị thu hồi, personal memory đã sở hữu không bị xóa;
- một social quest chain tốt đi qua `gợi chuyện → chọn chuẩn bị → cùng thực hiện → NPC/nhà/xóm phản ứng → giữ vật kỷ niệm`, không kết thúc ở popup claim.

## 4. Rule và edge case

| Tình huống | Rule | Phản hồi người chơi |
|---|---|---|
| Event phù hợp nhiều objective | mỗi objective matching được cộng theo definition, có cap target | HUD nhóm update, không spam popup |
| Cùng event giao lại | dedup theo event/instance/definition version | không cộng hai lần |
| Event đến khác thứ tự | objective cộng dồn cho kết quả giống nhau | eventual HUD update |
| Quest chưa Active/hết window | không cộng trừ khi definition cho retroactive rõ ràng | trạng thái lý do/refresh |
| Đạt target | status Complete; không tự grant reward | CTA Claim/Turn in |
| Claim timeout/retry | idempotent, trả cùng ledger result | loading/retry, không nhân đôi |
| Definition đổi | instance pin version; migration explicit | không reset thầm lặng |
| Không thích một mode | main progression có alternate objective/request | reroll/đổi hướng không paywall |
| Objective social cần bạn nhưng không có ai online | main path có NPC/solo alternate; optional bond quest giữ chờ không FOMO | gợi ý alternate, không thúc spam invite |
| Friend/Tri Kỷ relation kết thúc | revoke future contribution, resolve theo policy definition; không clawback reward | trạng thái trung tính, link chọn hướng mới |
| Visit/message/request lặp để farm | chỉ server-verified completion contribution, dedup/cap theo pair/activity/window | không tăng progress; không spam lỗi |

State: `Available → Active → Completed → Claimed`; `Expired/Cancelled` là terminal riêng. Foundation pure projector chỉ xử lý `Active` và progress; activation/window/claim/persistence thuộc Application/backend.

## 5. Authority và trust boundary

- Client gửi intent: accept/pin/claim/reroll và UI acknowledgement.
- Trusted source gửi: typed event/contribution đã xác minh từ Farming/Fishing/Combat/Social.
- Backend xác minh: actor, event ID/source version, quest definition/window/cap, instance version và reward reference.
- Backend quyết định: persisted progress/status, claim result, inventory/economy grant và world unlock.
- Client được predict: progress animation từ trusted response/local no-value proof.
- Không tin từ client: amount/metric/event timestamp, completed flag, reward ID/quantity hoặc claim result.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| quest/objective/metric/subject ID | LiveOpsProgression contracts/catalog | versioned ruleset | alias/migration; không reuse ID | content deploy |
| target, filter, window, alternate group | LiveOpsProgression | remote ruleset | definition version pinned | có |
| reward reference | Economy catalog | server ruleset | economy version + ledger | có |
| instance status/progress/version | Progression persistence | local save/backend | schema migration | không live |
| title/body/hint | Localization | string table | localization version | có |
| icon/presentation | UI content | prefab/Addressables | content version | cosmetic |

Pure Domain dùng typed ID, integer amount và immutable snapshots. Text/asset/reward payload không nằm trong quest engine.

## 7. Module/API/event

- Domain: `QuestDefinition`, `QuestObjectiveDefinition`, `QuestProgressState`, `QuestProgressEngine`, `ObjectiveProgressSignal`.
- Application dự kiến: activate/query/apply contribution/claim/reroll; inbox, repository, economy grant và telemetry ports.
- Source adapters: typed `CropHarvestedV1`, `FishCaughtV1`, `MatchCompletedV1`, `ZoneDiscoveredV1`, `HomeVisitCompletedV1`, `FurnitureInteractionCompletedV1`, `SharedActivityCompletedV1` → normalized contribution V1.
- Không dependency ngược từ source module; composition root nối handler.
- Event claim dự kiến: `QuestCompletedV1`, `QuestRewardClaimedV1`.

## 8. UI/UX

- Author trong Editor: Bản Tin screen, request card item prefab, quest detail, pinned objective HUD, complete/claim/error state.
- NPC overhead indicator/offer priority và post-quest reaction chỉ là projection theo [NPC interaction spec](../narrative/npc-interaction-and-quest-presence.md); quest state/claim truth vẫn ở module này.
- Dynamic list chỉ instantiate/pool authored item prefab; không build hierarchy/style runtime.
- Mặc định hiển thị ít mục có ý nghĩa; không red-dot mọi nơi. Có filter theo thời gian/hoạt động và alternate choice dễ hiểu.
- Accessibility: progress không chỉ bằng màu; text co giãn/localization; touch/safe-area đúng chuẩn.

## 9. Online, failure và reconnect

- Contribution delivery at-least-once + inbox dedup; claim có idempotency key/ledger transaction.
- Offline local proof lưu schema version; online chỉ queue intent/event được phép và reconcile theo server.
- Stale definition/protocol chặn mutation, refresh catalog; không tự map ID gần giống.
- Rate limit accept/reroll/claim; cap contribution, detect impossible amount và audit high-value quest.
- Khi projection chậm, HUD hiển thị syncing; không cho client tự sửa progress.

## 10. Telemetry và chi phí

- Câu hỏi: quest giúp khám phá hay tạo chore; người chơi có bị ép mode/quan hệ họ không muốn; social quest có tạo chơi chung thật hay chỉ spam?
- Metric: accept/complete/claim, time-to-complete, drop-off theo objective, alternate/reroll, unclaimed reward, completion theo preferred mode; social objective còn đo invite-to-activity/visit conversion, repeat pair, solo/NPC alternate use và report/block correlation.
- Cost: source events, inbox/dedup storage, projection writes, config delivery và ledger transaction; không emit event theo frame.
- Guardrail: tỷ lệ hoàn thành progression chính không phụ thuộc một difficulty profile hoặc activity bắt buộc.

## 11. Test và acceptance criteria

- [x] Pure test source cho matching, subject filter, cap, completion và terminal-state no-op.
- [ ] Application atomic inbox + expected-version commit dedup sống qua process restart; out-of-order delivery cho cùng result. Domain không giữ event ID vô hạn.
- [ ] Farm harvest + fish catch đi qua typed adapter end-to-end.
- [ ] Completed không grant; duplicate claim trả cùng transaction/không double item.
- [ ] Definition version migration/rollback và active-instance pin được test.
- [ ] UI loading/empty/offline/expired/syncing/claim failure pass prefab QA.
- [ ] Playtest chứng minh Bản Tin giảm “không biết làm gì” nhưng không tăng cảm giác bắt làm việc.
- [ ] Social/home quest không tăng từ friend request, DM, like hoặc visit spam; duplicate pair/activity/window bị dedup/cap.
- [ ] Main quest có social beat vẫn hoàn thành được bằng NPC/solo alternate; hủy friend/Tri Kỷ không làm mất reward đã claim.

Application/contracts/persistence/UI/backend chưa implement; evidence tương ứng `PENDING USER-RUN/CI`.

## 12. Rollout

Dev definitions chỉ đọc local signals → internal request board → creator alpha với low-value reward → percentage rollout. Kill switch tắt definition/claim theo version nhưng giữ inbox để điều tra; không xóa progress im lặng.

## 13. Docs phải cập nhật khi merge

- [x] GDD/research, ADR-0010, module README, feature/index/CURRENT/changelog
- [x] Pure projection Domain + unit-test source
- [ ] Contracts/Application/inbox/claim/backend/UI khi implement
- [ ] Google Docs — `SYNC PENDING`
- [x] Static validation pass sau change set
