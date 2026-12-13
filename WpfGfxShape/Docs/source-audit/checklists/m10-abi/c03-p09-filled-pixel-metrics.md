# C03-P09 填充像素读数

Owner `M10-S2-C03` · [领取](c03-p08-triangle-metrics.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p09-next)。方法窗口 `core/control/dll/exports.cs:420–454`；字段 :46–48 不计方法。

- `C03:422` `int PixelsFilledPerFrame.get`：将 `_pFile` 转为 `MediaControlFile*`，直接读当前填充像素字段并由 `UInt32` 转 `int`。
- `C03:434` `int PixelsFilledPerFrameMax.get`：读专用最大值字段并转换，不在此计算极值。
- `C03:446` `int PixelsFilledPerFrameCumulative.get`：读专用累计字段并转换，不在此累加、清零或换算为字节。

三个 getter 不同步取样，不验证读数范围或相互关系。像素计数口径、更新与复位、转换的编译配置、原生布局及借用期仍 `NeedsEvidence`。

方法 +3／+3，C03 **35／35**，M10 **403／403**；C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P10：`exports.cs:456–490`，核纹理更新当前、最大及累计三项只读访问器。
