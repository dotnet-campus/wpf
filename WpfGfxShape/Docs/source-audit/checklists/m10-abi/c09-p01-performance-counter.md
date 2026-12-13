# C09-P01 性能计数器

Owner `M10-S2-C09` · [领取](c08-p01-control-common.md#next) · [原账](checklist-002.md#c09-task) · [权威账](index.md#c09-local) · [动态](../../reviews/m01-av/index.md#m10-c09-p01-next)。物理键 [C09a/C09b](../../inventory/m10-abi/files-002.md#L21)；窗口 `core/control/util/control.cpp:18–83` 与 `control.h:16–53`。

| 定义键 | 静态行为 |
|---|---|
| `C09a:29` `CPerformanceCounter(UINT)` ↔ h:38 | 采样间隔最少 1000 ms；仅在共享支持标志为真时取起始 QPC，计数与缓存速率清零。 |
| `C09a:55` `void CPerformanceCounter::Initialize()` ↔ h:36 | 查询 QPC 频率并存支持结果；`core/uce/partitionmanager.cpp:219–247` 为一个静态调用边。 |
| `C09a:65` `UINT CPerformanceCounter::GetCurrentRate()` ↔ h:42 | 支持 QPC 时将差值换算为毫秒；严格大于采样间隔才计算速率并重置采样点和计数，其他路径返回缓存。 |
| `C09b:40` `void CPerformanceCounter::Inc()` | 在头内仅递增实例计数器，不采样。 |

静态成员定义、三条配对声明和 `DEBUGCONTROL_VERSION` 宏不另计。两处 QPC 读数未在本体检查返回值；实际调用顺序、失败／溢出、同步及目标配置保留 `NeedsEvidence`，不将静态行为判为实际故障。

方法 +4／+4，C09 **4／4**，M10 **419／419**；C03 **47／47** 不变。C09 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C09-P02：核 `control.cpp:91–167` 的原生控制对象构造及映射创建初始化，参照 `control.h:116–130`；限两个定义，不展开附着或工厂。
