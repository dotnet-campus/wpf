# C03-P15 数据指针桥接与映射借用边界

Owner `M10-S2-C03` · [领取](c03-p14-shared-layout.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p15-next)。只计支持；以下均相对 `core/control/`。

| 静态边 | 证据 |
|---|---|
| 数据而非映射头 | `util/control.h:119–123` 区分版本与 `_data`；`util/control.cpp:309–313` 返回 `&(_pFile->_data)`，不复制或新分配。 |
| 原生出口 | `dll/exports.cpp:60–75` 排除空对象或空出参槽，成功边把 getter 返回值写入 `void**`，未返回映射基址。 |
| 托管接收 | `dll/exports.cs:114–117,120,131–144` 使用 `MediaControlHandle` 和 `out IntPtr`；构造先保存句柄，再把出参存入 `_pFile`，两次调用均经 `IFT`。 |
| 释放边界 | `exports.cs:91–95,110–112` 的 `ReleaseHandle` 转原生释放；`exports.cpp:55–58` 删除对象；`control.cpp:295–303` 解除视图、关闭映射句柄。 |

静态边表明数据指针借用映射、未转移视图所有权；后续属性直接解引用，不在每次读写时显式保持句柄。本包不认定实际绑定、生效打包、跨调用 GC／并发生命期或字段同步已验证；这些与实际封送保留 `NeedsEvidence`。C02、C09 定义仅交叉引用，不重复纳入。

支持 +1、方法 +0／+0；C03 **47／47**，M10 **415／415**。C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P16：限核异名槽 `PurpleSoftwareFallback`／`RecolorSoftwareRendering` 的原生写入、消费及适用分支，作为 C03 支持，不复计方法。
