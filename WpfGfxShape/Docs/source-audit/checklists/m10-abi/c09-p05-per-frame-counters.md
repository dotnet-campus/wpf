# C09-P05 逐帧计数与峰值更新

Owner `M10-S2-C09` · [领取](c09-p04-control-lifetime.md#next) · [原账](checklist-002.md#c09-task) · [权威账](index.md#c09-local) · [动态](../../reviews/m01-av/index.md#m10-c09-p05-next)。`core/control/util/control.cpp:319–354` 对 `control.h:131–133,143`。

- `C09a:320` `void CMediaControl::UpdateMaxValuePair(DWORD*, DWORD*)`：先读当前值与峰值作比较，仅在前者更大时交换写入峰值；随后总是交换清零当前槽。比较与交换不是单一原子事务，且峰值写入处再次读取当前槽。
- `C09a:341` `void CMediaControl::UpdatePerFrameCounters()`：取得映射 `_data`，先处理硬件、后处理软件中间目标的峰值／当前两对字段，不复位其他统计。注释旧名 `ResetPerFrameCounters` 不是另一个定义。

这补充了 C03-P13 的两个最大值字段的静态原生更新路径；未证明所有调用、清零并发、对齐或托管复位协议，均保留 `NeedsEvidence`。

方法 +2／+2，C09 **14／14**，M10 **429／429**；C03 **47／47** 不变。C09 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C09-P06：核 `control.cpp:360–417` 的 `TintARGBBitmap`，对照 `control.h:145–150`；限一个定义，布局与文件对账另包。
