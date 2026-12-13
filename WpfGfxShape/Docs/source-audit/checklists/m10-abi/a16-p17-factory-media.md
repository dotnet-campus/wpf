# A16-P17 工厂媒体播放器创建

Owner `M10-S2-A16` · [领取](a16-p16-factory-target.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p17-next)。仅 `A16:77`。

- 原 `core/api/exports.cpp:76–89`、`core/dll/wpfgfx.def:16`：工厂为空即 `E_INVALIDARG`，不触碰出参；非空则把事件代理、`bool` 和出参转发给工厂虚方法，经 `RRETURN` 转回结果；此包装器无显式出参校验、预清或引用调整。
- 限深候选 `WpfGfxShape/Code/WpfGfxShape/Abi/MediaExports.cs:9–23`：同名 Stdcall，`byte` 载布尔参数；先拒绝空出参（`E_POINTER`），再清槽，然后才判工厂。非空工厂不作虚分派，直接调用 `SystemMediaSource.Create`（`requireVideoOnly: true`），包装器把 OOM 与其他异常分别映射为 `0x8007000E`、`0x8000FFFF`。静态可见差别：双空时返回次序不同，工厂空且槽有效时有额外清槽。候选目标体不在本包。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`；实际调用方是否依赖上述边界、有效工厂分派差别及媒体/代理所有权仍留原组。后续另领核实际导入和生产路径、出参哨兵及两架构绑定；不判等价。+0／+1，A16 **57／6**、M10 **353／302**；正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P18：仅 `:112` `MILLoadResource` 的模块资源、失败与借用结果。
