# C03-P16 异名标志槽原生读写与分支

Owner `M10-S2-C03` · [领取](c03-p15-data-pointer-borrow.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p16-next)。只计 C03 支持；路径相对 `WpfGfx/`。

- 写入边：`core/control/util/control.cpp:144–160` 映射读写视图后整体清零再写版本；`core/control/dll/exports.cs:288–306` 托管侧按布尔读写 `PurpleSoftwareFallback`，设置只写 1/0。以两个精确名字搜索本 `WpfGfx` 树，未见其他直名写入；不排除聚合、间接或外部写入。
- 原生消费均先查 `g_pMediaControl != NULL`，再读 `RecolorSoftwareRendering`：`core/hw/swfallback.cpp:630–650` 在扫描流水线后对当前单行调用 `TintARGBBitmap`；`core/sw/swlib/swpresentgdi.cpp:702–724` 在呈现前对源矩形着色；`core/sw/swlib/swsurfrt.cpp:2169–2188` 在返回位图源前调用 `TintBitmapSource`，随后仍给返回位图加引用。
- 与 P14 同序、P15 数据基址及上述条件相合，只支持“托管标记对应原生着色分支”的静态解释；不是启动软件回退的判据，也不证明在用偏移、目标构建可达性、实际绑定或同步。这些仍 `NeedsEvidence`，仅交叉引用各消费方法。

支持 +1、方法 +0／+0；C03 **47／47**，M10 **415／415**。C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P17：限核 `Attach`／`CanAttach` 两种节名前缀与原生创建、打开及版本检查的静态链，记录未定位边界；作为支持，不复计方法。
