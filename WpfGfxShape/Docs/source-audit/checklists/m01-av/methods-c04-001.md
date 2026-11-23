# C04 完整签名真实框 001

methodId前缀M01-F050；[库存及声明/定义位置](../../inventory/m01-av/methods-c04-001.md)。勾选仅代表独立报告全文写后回读的有限静态Reviewed。

- [x] M001 `PresenterWrapper::PresenterWrapper(__in UINT id)` — Reviewed（有限静态）；[独立报告及N01](../../reviews/m01-av/M01-C04-M001.md)已全文写后回读；映射NeedsEvidence。
- [x] M002 `PresenterWrapper::~PresenterWrapper(void)` — Reviewed（有限静态）；[独立报告及N01](../../reviews/m01-av/M01-C04-M002.md)已全文回读；映射CandidateOnly / NeedsEvidence。
- [x] M003 `HRESULT PresenterWrapper::Init(void)` — Reviewed（有限静态）；[独立报告及N01](../../reviews/m01-av/M01-C04-M003.md)已全文回读；映射CandidateOnly / NeedsEvidence。
- [x] M004 `void PresenterWrapper::BeginScrub(void)` — Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M004.md)已全文回读；CandidateOnly / NeedsEvidence。
- [x] M005 `void PresenterWrapper::EndScrub(void)` — Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M005.md)已全文回读；CandidateOnly / NeedsEvidence。
- [x] M006 `void PresenterWrapper::BeginFakePause(void)` — Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M006.md)已全文回读；CandidateOnly / NeedsEvidence。
- [x] M007 `void PresenterWrapper::EndFakePause(void)` — Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M007.md)已写后全文回读；CandidateOnly / NeedsEvidence。

- [ ] 支持/实际配置/包含链：Unknown。
- [ ] 候选逐方法映射及问题验收：NeedsEvidence。
- [ ] C04/M01/全部13模块第二阶段父验收：Unknown。

x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。
