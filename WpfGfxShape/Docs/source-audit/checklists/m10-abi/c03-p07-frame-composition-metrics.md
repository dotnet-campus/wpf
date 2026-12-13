# C03-P07 帧率、脏矩形与合成时间读数

Owner `M10-S2-C03` · [领取](c03-p06-fant-draw3d.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p07-next)。方法窗口 `core/control/dll/exports.cs:348–382`，字段参照 :38–40，不计方法。

- `C03:350` `int FrameRate.get`：把 `_pFile` 转为 `MediaControlFile*`，读对应 `UInt32` 后显式转 `int`；本层不计算帧率。
- `C03:362` `int DirtyRectAddRate.get`：同样只读对应字段并转 `int`，本层不累加或重置。
- `C03:374` `int PercentElapsedTimeForComposition.get`：只读对应字段并转 `int`，本层不归一化也不钳到 0–100。

三体未显式指定 checked 或 unchecked，未检查字段范围、取样同步或映射有效性。实际编译溢出配置、原生生产方、统计单位／周期、布局及借用期仍 `NeedsEvidence`。

方法 +3／+3，C03 **29／29**，M10 **397／397**；C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P08：`exports.cs:384–418`，核三角形当前、最大及累计三项只读访问器。
