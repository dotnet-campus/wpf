# C03-P10 纹理更新读数

Owner `M10-S2-C03` · [领取](c03-p09-filled-pixel-metrics.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p10-next)。方法窗口 `core/control/dll/exports.cs:456–490`，字段 :50–52 不计方法。

- `C03:458` `int TextureUpdatesPerFrame.get`：把 `_pFile` 转为 `MediaControlFile*`，直接读当前字段并由 `UInt32` 转 `int`。
- `C03:470` `int TextureUpdatesPerFrameMax.get`：读独立最大值字段并转换，不计算或更新峰值。
- `C03:482` `int TextureUpdatesPerFrameCumulative.get`：读独立累计字段并转换，不累加或清零。

本层无联合快照和范围检查；实际写入、统计范围和复位规则、溢出配置、共享布局与借用期仍 `NeedsEvidence`。

方法 +3／+3，C03 **38／38**，M10 **406／406**；C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P11：`exports.cs:492–526`，核显存当前、最大及最小三项只读访问器。
