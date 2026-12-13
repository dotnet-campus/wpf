# C09-P06 ARGB 位图着色

Owner `M10-S2-C09` · [领取](c09-p05-per-frame-counters.md#next) · [原账](checklist-002.md#c09-task) · [权威账](index.md#c09-local) · [动态](../../reviews/m01-av/index.md#m10-c09-p06-next)。`core/control/util/control.cpp:360–417` 对 `control.h:145–150`。

`C09a:361` `void CMediaControl::TintARGBBitmap(ARGB*, UINT, UINT, UINT)`：仅在指针非空、步长是 ARGB 元素大小的倍数且行宽容纳得下时进入，按步长跨行，按宽度逐个通过 `GpCC` 访问像素。若绿为零且红蓝相等、红至少 102、alpha 至少 85，则保留；其余像素取 `(r+g+b)/5+102` 同时写红蓝，绿清零，alpha 取 `a*2/3+85`。在所核循环内不填行尾。函数未按实际分配长度验证整个缓冲区；颜色别名布局、调用者缓冲区合同及生效配置仍 `NeedsEvidence`。消费边参见 C03-P16，不复计。

方法 +1／+1，C09 **15／15**，M10 **430／430**；C03 **47／47** 不变。C09 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C09-P07：对账 C09a/C09b 方法和非方法边，核 `control.h:16–20,62–105,119–123,163–166` 的版本、原生布局与状态槽；只计支持，不关闭运行时待证。
