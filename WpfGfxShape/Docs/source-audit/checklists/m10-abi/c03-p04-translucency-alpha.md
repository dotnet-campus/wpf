# C03-P04 半透明渲染与 Alpha 效果标志

Owner `M10-S2-C03` · [领取](c03-p03-backbuffer-dirty-region.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p04-next)。窗口 `core/control/dll/exports.cs:228–266`。

- `C03:230` `bool EnableTranslucentRendering.get`：由 `_pFile` 所指的 `MediaControlFile` 读取同名字段，非零即真。
- `C03:238` `bool EnableTranslucentRendering.set`：向同名字段写 `UInt32` 的 1 或 0，不触发本层其他操作。
- `C03:250` `bool AlphaEffectsDisabled.get`：按同名字段非零取值，未作逻辑反转。
- `C03:258` `bool AlphaEffectsDisabled.set`：只写禁用字段 1 或 0，不连带修改半透明渲染标志。

四体均直接转 `_pFile` 为 `MediaControlFile*`，没有本层判空、同步或显式保持句柄的操作。两字段最终消费者与原生布局、借用期、实际绑定仍 `NeedsEvidence`，不推断运行中的透明效果。

方法 +4／+4，C03 **18／18**，M10 **386／386**；C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P05：从 `exports.cs:268` 起核 `PrimitiveSoftwareFallbackDisabled` 与 `PurpleSoftwareFallback` 两对访问器。
