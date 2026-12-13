# A16-P19 位图目标取位图

Owner `M10-S2-A16` · [领取](a16-p18-load-resource.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p19-next)。仅 `A16:140`。

- 原 `core/api/exports.cpp:139–159`、`core/dll/wpfgfx.def:21`：临时 `IWGXBitmap*` 从空开始，先验目标，再调用 `GetBitmap`，成功后创建 WIC 包装器；失败经 Cleanup，统一释放临时引用。出口不预清或显式校验出参。`common/scanop/bitmapwrappers.cpp:343–358` 表明 wrapper 分配失败走 OOM，分配成功后 AddRef 再写出参。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/BitmapRenderTargetExports.cs:163–190`：同名出口先验目标与出参并清槽，槽 9 失败直接返回；成功后以 WIC IID 调临时位图槽 0，`finally` 释放临时引用。候选内部取 MIL 位图有适配器回退，但不能推及任意槽 9 实现。候选不是在该出口无条件新建原式包装器。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`。实际目标的槽 9、失败时临时指针合同、WIC 身份和引用寿命留原组；影响失败出参与已发布对象的可用性。另领从真实目标生产者、WIC 消费者与两架构绑定取证，不判等价。+0／+1，A16 **57／8**、M10 **353／304**。正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P20：仅 `:166` `MILRenderTargetBitmapClear` 的清屏、状态与接口清理。
