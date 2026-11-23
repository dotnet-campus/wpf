# C04 方法库存 001

源前缀见[types](types-c04.md)。methodId统一M01-F050-Mnnn；声明只去重、不另计。source=SourceLocated；候选均CandidateOnly / NeedsEvidence，A/B实际路径见types。

| ID | 完整签名 | cpp完整体 / h声明 | 候选入口或待证 | review |
|---|---|---|---|---|
| M001 | PresenterWrapper::PresenterWrapper(__in UINT id) | 9–19 / 10–12 | A VideoComposition(Action)9–13；B GeneratedMediaPlayerResource(IVideoCompositionOwner)44–48；映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M001.md) |
| M002 | PresenterWrapper::~PresenterWrapper(void) | 21–28 / 14–16 | B IVideoSurfaceRenderer.Release声明23；生命周期映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M002.md) |
| M003 | HRESULT PresenterWrapper::Init(void) | 30–37 / 18–21 | A构造9–13、B构造44–48；锁初始化映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M003.md) |
| M004 | void PresenterWrapper::BeginScrub(void) | 39–61 / 27–30 | A/B排程状态映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M004.md) |
| M005 | void PresenterWrapper::EndScrub(void) | 63–85 / 32–35 | A/B排程状态映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M005.md) |
| M006 | void PresenterWrapper::BeginFakePause(void) | 87–108 / 37–40 | A/B假暂停映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M006.md) |
| M007 | void PresenterWrapper::EndFakePause(void) | 110–132 / 42–45 | A/B假暂停映射NeedsEvidence | Reviewed（有限静态）；[报告/N01](../../reviews/m01-av/M01-C04-M007.md) |

本页known7、Reviewed7（M001–M007），NotReviewed0；[真实框](../../checklists/m01-av/methods-c04-001.md)。无报告即不勾。父支持/配置/映射Unknown未勾；NotRun；Stage3GlobalLocked。
