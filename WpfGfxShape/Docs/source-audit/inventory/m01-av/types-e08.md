# M01 E08 文件/类型及声明去重

来源：[真实queue-e E08](../../plans/m01-av/queue-e.md)。原根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；候选根 `WpfGfxShape/Code/WpfGfxShape/Core/Av/`。
F055=`SampleQueue.inl` 1–116全文直接核读；不是仅沿用E07“六inline”估计。[方法短页](methods-e08.md) · [完整签名框](../../checklists/m01-av/methods-e08.md) · [唯一进度](../../reviews/m01-av/index.md)。

## 类型/定义及唯一owner

F055无新增类、枚举、模板、lambda或自由函数；六个类外inline定义均属于F054声明的SampleQueue，两个TranslateViewState按参数类型区分重载。返回/参数嵌套类型在清单完整限定；static来自头声明，定义的/*static*/是注释，不另造方法。

F054 `SampleQueue.h` 190–206、242–258直接核对应六个static inline声明；284包含F055，不产生第二owner。F054仅声明，F053 `samplequeue.cpp` 的25个定义仍归E07；其调用及E07-M025必要局部读到的helper不算E08独立Reviewed。声明/定义逐项位置见方法短页，六个唯一ID为M01-F055-M001–M006，物理定义顺序编号，不按头声明顺序编号。

StateViewLogicalSample字段及StateView见F054:145–157；kSamples/时间与索引哨兵见122–131；msc_bitsPerField/msc_fieldMask见279–280。这些类型/常量不是方法，不新增known。F055没有本地#if、生成方法宏或其他可执行体；Assert出现在M002/M005体内，不新增方法。宏展开、DBG/发行、外部包含/构建配置及跨配置支持Unknown/NeedsEvidence；无本地#if不等于所有配置行为一致。

## 清单与验收边界

- [x] F055全文核实六个定义及F054声明去重、配置边界登记；仅清单展开。
- [ ] 六个方法独立Reviewed；逐项以完整签名框及报告为准。
- [ ] candidate逐项映射、文件支持/配置验收：Unknown/NeedsEvidence。
- [ ] E08、M01及全部13模块第二阶段父验收：Unknown/NeedsEvidence。

候选入口沿真实queue-e：IndependentVideoFrameOwner.cs、IndependentVideoPlaybackOwner.cs，仅探索入口NeedsEvidence，未凭字段或名称映射原位域/视图/哨兵。六项NotReviewed，CandidateOnly/NeedsEvidence、Confirmed0；清单读取不算静态方法审查。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。x86/x64/托管NotRun，不判Equivalent/NotImplemented/确认偏差，不修复。Stage3GlobalLocked至全部13模块第二阶段全部完成且另获授权。唯一串行，无子委派、终端脚本、源码修改、运行或artifacts整理。
