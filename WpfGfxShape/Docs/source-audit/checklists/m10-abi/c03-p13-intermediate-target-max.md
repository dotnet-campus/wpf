# C03-P13 中间渲染目标最大值

Owner `M10-S2-C03` · [领取](c03-p12-render-target-counts.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p13-next)。方法窗口 `core/control/dll/exports.cs:552–590`。

- `C03:554` `int HardwareIntermediateRenderTargetsMax.get`：从 `_pFile` 所指结构读硬件最大值字段并由 `UInt32` 转 `int`。
- `C03:562` `int HardwareIntermediateRenderTargetsMax.set`：把传入 `int` 转为 `UInt32` 后直写同一字段；不比较旧值、不求最大值。
- `C03:574` `int SoftwareIntermediateRenderTargetsMax.get`：读取独立的软件最大值字段并转换，不读取当前值。
- `C03:582` `int SoftwareIntermediateRenderTargetsMax.set`：执行同样的转换并直写软件最大值字段；不连带修改硬件字段。

无显式负值检查、溢出上下文、同步或句柄固定；不推断负值运行结果或外部复位约定。:62、:66 的当前值字段不是本窗访问器；:596 的 `IFT` 已在 P02 计数。实际生产者、布局、借用期及编译配置仍 `NeedsEvidence`。

方法 +4／+4，C03 **47／47**，M10 **415／415**；C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P14：核 `exports.cs:30–74` 的托管共享结构与原生 `MediaControlFile` 定义对照，作为布局支持包，不复计方法；实际布局和借用期不凭字段名闭环。
