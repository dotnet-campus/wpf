# C03-P03 清理后备缓冲与脏区域支持

Owner `M10-S2-C03` · [领取](c03-p02-managed-factories.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p03-next)。只计 `core/control/dll/exports.cs:188–226` 的四个定义。

| 定义键 | 静态行为 |
|---|---|
| `C03:190` `bool ClearBackBufferBeforeRendering.get` | 将 `_pFile` 转成 `MediaControlFile*`，对应字段非零即真。 |
| `C03:198` `bool ClearBackBufferBeforeRendering.set` | 通过该指针向对应字段写 `UInt32` 的 1 或 0。 |
| `C03:210` `bool DisableDirtyRegionSupport.get` | 同样按字段是否非零取值，不反转禁用标志。 |
| `C03:218` `bool DisableDirtyRegionSupport.set` | 向禁用标志直接写 1 或 0，不改其他标志。 |

本窗只证局部读写，不证渲染侧实际清理或脏区域决策；访问器不显式判空、固定句柄或同步。原生字段布局、实际读写者、并发借用与模块绑定仍 `NeedsEvidence`。

方法 +4／+4，C03 **14／14**，M10 **382／382**；C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P04：`exports.cs:228–266`，仅核 `EnableTranslucentRendering` 与 `AlphaEffectsDisabled` 两对访问器。
