# Cross-deployable tests

Unity-local tests nằm trong `game/LangHong.Unity/Assets/_Project/Tests`. Folder này dành cho test cần nhiều deployable/artifact:

- `contract/`: schema/generator/compatibility;
- `network-lab/`: latency/jitter/loss/soak harness;
- `end-to-end/`: client/DGS/meta release candidate;
- `performance/`: artifact-level budget và capacity.

Không tạo folder rỗng; thêm test đầu tiên cùng harness và owner/readme.
