# M01 方法分页 001：CompositionNotifier

基准revision/hash=Unknown，owner=M01；本逻辑组InventoryComplete（手写显式定义），模块InventoryIncomplete。
原S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`，候选C=`WpfGfxShape/Code/WpfGfxShape/`。
所有原定位为S+CompositionNotifier.cpp，fileId=M01-F012；声明为F013=CompositionNotifier.h。
候选下表cs均为C+Core/Av/CompositionNotifier.cs。default无定义内显式#if，不是双架构实测。
本页8个唯一定义：构造1、析构1、普通成员6；声明/定义去重见[类型页](types-001.md)。
CandidateMapped=7、Unmapped=1、NeedsEvidence=0；Reviewed=8/本页已知8（仅可执行显式定义静态排查）；问题1（NeedsEvidence，Confirmed=0）；x86/x64=NotRun。模块方法分母Unknown。

| methodId | fileId+原类型/完整签名/定位/分支 | source | 候选路径/签名/定位 | mapping | review | finding | x86 | x64 | 批次 |
|---|---|---|---|---|---|---|---|---|---|
| M01-F012-M001 | F012 CompositionNotifier::CompositionNotifier(void) cpp:12–19；h:28–30；default | SourceLocated | cs:11–20 CompositionNotifier(Action raiseMediaNewFrame)，仅构造切片 | CandidateMapped | Reviewed | NoneRecorded | NotRun | NotRun | [B001](../../reviews/m01-av/M01-B001.md) |
| M01-F012-M002 | F012 CompositionNotifier::~CompositionNotifier(void) cpp:21–30；h:32–34；default | SourceLocated | Unmapped；GC/MediaInstance.Dispose不能自动对应析构 | Unmapped | Reviewed | Issue：I001 NeedsEvidence | NotRun | NotRun | [B002](../../reviews/m01-av/M01-B002.md) |
| M01-F012-M003 | F012 HRESULT CompositionNotifier::Init(__in MediaInstance* pMediaInstance) cpp:41–60；h:36–39；default | SourceLocated | cs:11–20及MediaInstance.cs:8–26，初始化连接切片，无同签名Init | CandidateMapped | Reviewed | Issue：I001 NeedsEvidence | NotRun | NotRun | [B003](../../reviews/m01-av/M01-B003.md) |
| M01-F012-M004 | F012 HRESULT CompositionNotifier::RegisterResource(__in CMilSlaveVideo* pCMilSlaveVideo) cpp:62–85；h:41–44；default | SourceLocated | cs:22–46 int RegisterResource(ICompositionVideoNotification resource) | CandidateMapped | Reviewed | Issue：I001 NeedsEvidence | NotRun | NotRun | [B004](../../reviews/m01-av/M01-B004.md) |
| M01-F012-M005 | F012 void CompositionNotifier::UnregisterResource(__in CMilSlaveVideo* pCMilSlaveVideo) cpp:87–104；h:46–49；default | SourceLocated | cs:48–62 void UnregisterResource(ICompositionVideoNotification resource) | CandidateMapped | Reviewed | Issue：I001 NeedsEvidence | NotRun | NotRun | [B005](../../reviews/m01-av/M01-B005.md) |
| M01-F012-M006 | F012 void CompositionNotifier::NotifyComposition(void) cpp:116–160；h:51–54；default | SourceLocated | cs:64–85 void NotifyComposition()；MediaInstance.cs:12事件注入 | CandidateMapped | Reviewed | Issue：I001 NeedsEvidence | NotRun | NotRun | [B006](../../reviews/m01-av/M01-B006.md) |
| M01-F012-M007 | F012 void CompositionNotifier::InvalidateLastCompositionSampleTime(void) cpp:170–195；h:56–59；default | SourceLocated | cs:87–99 void InvalidateLastCompositionSampleTime() | CandidateMapped | Reviewed | Issue：I001 NeedsEvidence | NotRun | NotRun | [B007](../../reviews/m01-av/M01-B007.md) |
| M01-F012-M008 | F012 void CompositionNotifier::NeedUIFrameUpdate(void) cpp:206–215；h:61–64；default | SourceLocated | cs:101–107 void NeedUIFrameUpdate() | CandidateMapped | Reviewed | Issue：I001 NeedsEvidence | NotRun | NotRun | [B008](../../reviews/m01-av/M01-B008.md) |

B001–B008 已静态交付；本批仅新增 M008。CandidateMapped/Reviewed 不表示 Verified 或等价，8/8 只指已知手写显式定义，不指 D01 定义闭包或模块覆盖。
[I001](../../issues/m01-av/M01-AV-I001.md) 为生命周期/初始化失败清理、在途快照及通知时序合同证据缺口，NeedsEvidence，非 Confirmed；析构 Unmapped 不等于 NotImplemented。
D001/D002 为 h:70–77 私有复制/赋值仅声明，当前不纳入可执行分母，跨文件定义位置 Unknown；core 文本搜索未见定义不证明全树无定义。宏/WPP、配置与 CandidateOnly 闭包仍待证，逐项见 [B008](../../reviews/m01-av/M01-B008.md) 和 [支持框](../../checklists/m01-av/methods-d01.md)。本组 InventoryComplete 仅限显式本地定义，完整闭包未完成，组/模块父不勾。
B009已单方法静态交付描述符构造，见[review](../../reviews/m01-av/M01-B009.md)及[D02完整18签名框/未知支持](../../checklists/m01-av/methods-d02.md)；未见描述符显式析构定义，不新造方法。
D02逐方法审查状态、批次与候选映射只引用[methods-002](methods-002.md)及[D02支持框](../../checklists/m01-av/methods-d02.md)；后续实体定位见[剩余实体规划](../../plans/m01-av/d02-remaining.md)，不在本页复制变动数字或下一批次。
累计进度及下一实体以[唯一真源索引](../../reviews/m01-av/index.md)为准；未枚举范围见[队列](../../plans/m01-av/queue.md)。全模块方法分母 Unknown / MethodInventoryIncomplete，不给覆盖率；D01/子域/模块父未完成，Stage3=GlobalLocked，直到全部审查完成。
