# C03-P02 托管工厂、错误转换与首个共享标志

Owner `M10-S2-C03` · [领取](c03-p01-managed-attach.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p02-next)。只核 `core/control/dll/exports.cs:145–186,592–606` 的五个定义。

| 定义键 | 静态行为 |
|---|---|
| `C03:151` `static MediaControl Attach(int)` | 直接构造 P01 的 `MediaControl(int)`，本层无检查或异常转换。 |
| `C03:160` `static bool CanAttach(int)` | 用不变区域格式生成 `MilCore-` 加进程 ID；调用导入、经 IFT 后返回 out 布尔。 |
| `C03:170` `bool ShowDirtyRegionOverlay.get` | 把 `_pFile` 强转为 `MediaControlFile*`，字段非零即真。 |
| `C03:178` `bool ShowDirtyRegionOverlay.set` | 通过同一指针写 `UInt32` 的 1 或 0，不读取旧值。 |
| `C03:596` `static void IFT(int)` | 非负 HRESULT 直接返回，负值转给 `Marshal.ThrowExceptionForHR`。 |

Attach 与 CanAttach 使用不同前缀（原 :141、:163）；仅定位 `core/uce/partitionmanager.cpp:239` 的 `wpfgfx_v0400-` 格式，不据此推断 CanAttach 的实际绑定或将命名差异定为缺陷。首对访问器未校验 `_pFile`、未显式固定 SafeHandle 或同步；有效布局、producer/consumer 与并发借用期仍待证。候选名称搜索边界沿用 P01，未定位不作缺实现判定。

方法 +5／+5，C03 局部 **10／10**，M10 **378／378**；映射、实际封送与绑定保留 `NeedsEvidence`，C03 `PendingExpansion`。正式分母与门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P03：从 `exports.cs:188` 起核 `ClearBackBufferBeforeRendering` 和 `DisableDirtyRegionSupport` 两对访问器，继续限批，不重复 `IFT`；共享布局另留同组。
