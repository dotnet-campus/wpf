# M01 A04 完整显式方法清单 001

[真实queue A04/F041](../../plans/m01-av/queue-a.md) · [类型/支持枚举](types-a04.md) · [逐签名框](../../checklists/m01-av/methods-a04.md)。S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`，C=`WpfGfxShape/Code/WpfGfxShape/`；revision/hash Unknown。全文S+MediaInstance.inl:1–25共2个显式定义；所属MediaInstance类在A03/F040，声明/定义与包含者去重。无本地宏定义或条件分支；继承宏/配置闭包Unknown。

| methodId | fileId/类型/完整签名/定义/声明/分支 | source | 候选切片 | mapping | review | finding | x86 | x64 | 批次 |
|---|---|---|---|---|---|---|---|---|---|
| M01-F041-M001 | F041 inline CompositionNotifier& MediaInstance::GetCompositionNotifier(void)；inl:6–14 / F040 h:58–62；default（无本地#if） | SourceLocated | C+Core/Av/MediaInstance.cs:12,17 Notifier getter；候选局部切片 | CandidateMapped | Reviewed | NeedsEvidence：I008 | NotRun | NotRun | [M001](../../reviews/m01-av/M01-A04-M001.md) |
| M01-F041-M002 | F041 inline CMediaEventProxy& MediaInstance::GetMediaEventProxy(void)；inl:16–24 / F040 h:52–56；default（无本地#if） | SourceLocated | C+Core/Av/MediaInstance.cs:11,16 Events getter；局部身份映射，活跃消费/寿命合同待证 | CandidateMapped | Reviewed | NeedsEvidence：I008 | NotRun | NotRun | [M002](../../reviews/m01-av/M01-A04-M002.md) |

展开时known新增2、Reviewed新增0；M001既有独立review、方法框、inventory及I008实际回读后先补索引199→200，不计本轮新审。随后仅M002独立review先落盘完整回读，再勾方法框并同步本行，本轮新增1项200→201。当前A04 known2，Reviewed2、NotReviewed0；M01累计Reviewed201 / known201；完整M01方法分母Unknown，不使用known代替模块覆盖。候选属性位置不是等价证明；CandidateOnly全量Unknown，未推NotImplemented。宏/支持门独立未勾，完整配置闭包未完成。小批依定义顺序M001再M002，各单方法；当前与后续唯一调度以[review索引](../../reviews/m01-av/index.md)为准。

x86/x64/托管NotRun；Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。只写审查文档，不修复。
