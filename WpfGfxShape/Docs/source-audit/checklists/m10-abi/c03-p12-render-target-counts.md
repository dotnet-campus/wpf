# C03-P12 软件与硬件渲染目标数

Owner `M10-S2-C03` · [领取](c03-p11-video-memory-metrics.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p12-next)。方法窗口 `core/control/dll/exports.cs:528–550`，字段 :58–59 不计方法。

- `C03:530` `int SoftwareRenderTargets.get`：从 `_pFile` 所指结构取 `NumSoftwareRenderTargets`，将 `UInt32` 显式转为 `int`。
- `C03:542` `int HardwareRenderTargets.get`：读取独立的 `NumHardwareRenderTargets` 并转换，不读中间目标计数或其最大值。

两体不枚举目标、不自行计数，也不建立同一时点快照。原生统计范围与更新边、溢出配置、映射布局和借用期仍 `NeedsEvidence`。

方法 +2／+2，C03 **43／43**，M10 **411／411**；C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P13：`exports.cs:552–590`，核硬件及软件中间渲染目标最大值的两对访问器；:596 的 `IFT` 已计，不重复。
