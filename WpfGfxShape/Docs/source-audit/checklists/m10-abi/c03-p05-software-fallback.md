# C03-P05 两个软件回退标志

Owner `M10-S2-C03` · [领取](c03-p04-translucency-alpha.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p05-next)。窗口 `core/control/dll/exports.cs:268–306`。

- `C03:270` `bool PrimitiveSoftwareFallbackDisabled.get`：从 `_pFile` 所指结构读禁用字段，非零为真。
- `C03:278` `bool PrimitiveSoftwareFallbackDisabled.set`：只向禁用字段写 `UInt32` 的 1 或 0，不调用回退逻辑。
- `C03:290` `bool PurpleSoftwareFallback.get`：独立读取紫色标记字段，非零为真，不检查禁用标志。
- `C03:298` `bool PurpleSoftwareFallback.set`：只向紫色标记字段写 `UInt32` 的 1 或 0，不改变禁用标志。

两对访问器仅证独立字段直访，不证标记颜色、回退生效或二者在原生侧的优先级。原生消费者、布局、指针有效期、同步与实际绑定保留 `NeedsEvidence`。

方法 +4／+4，C03 **22／22**，M10 **390／390**；C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P06：`exports.cs:308–346`，核 `FantScalerDisabled` 与 `Draw3DDisabled` 两对访问器。
