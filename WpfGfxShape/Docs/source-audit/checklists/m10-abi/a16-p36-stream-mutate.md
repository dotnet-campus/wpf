# A16-P36 流复制、设长、提交与回滚

Owner `M10-S2-A16` · [领取](a16-p35-stream-io.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p36-next)。仅 `:789`、`:804`、`:812`、`:820`。

原 `core/api/exports.cpp:788–823`：CopyTo 把目标与 64 位长度交回调，读量和写量为空时各用独立局部槽，不自行复制或验证目标；SetSize 原样传长度，Commit 原样传标志，Revert 仅传成员描述符地址。四者都转回回调 HRESULT，无本地事务实现。

限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/ManagedStreamExports.cs:139–163` 保留各自转发和两个独立可选槽，捕获异常返回 `Unexpected`。未据此判断目标流引用、短复制或提交持久性。

四键 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。回调实现、失败后的数据与读写量、实际布局/绑定留原组；另领从描述符和实际目标流核取。+0／+4，A16 **57／45**、M10 **353／341**。正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P37：`:826`、`:836`、`:846`、`:854`、`:862`，锁区、解锁、克隆与两个能力查询。
