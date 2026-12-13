# C03-P06 Fant 缩放与 3D 绘制标志

Owner `M10-S2-C03` · [领取](c03-p05-software-fallback.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p06-next)。窗口 `core/control/dll/exports.cs:308–346`。

- `C03:310` `bool FantScalerDisabled.get`：`_pFile` 转结构指针后，读缩放禁用字段，非零即真。
- `C03:318` `bool FantScalerDisabled.set`：向缩放禁用字段直接写 `UInt32` 的 1 或 0，不选择算法。
- `C03:330` `bool Draw3DDisabled.get`：同样读取 3D 绘制禁用字段，非零即真。
- `C03:338` `bool Draw3DDisabled.set`：向 3D 绘制禁用字段直接写 `UInt32` 的 1 或 0，不调用绘制层。

没有本层指针检查、同步或显式句柄固定；实际算法或绘制分支、布局、借用期与绑定保留 `NeedsEvidence`。

方法 +4／+4，C03 **26／26**，M10 **394／394**；C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P07：从 `exports.cs:348` 起核 `FrameRate`、`DirtyRectAddRate` 与 `PercentElapsedTimeForComposition` 三个只读访问器。
