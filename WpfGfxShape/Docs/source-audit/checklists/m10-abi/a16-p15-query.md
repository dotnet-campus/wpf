# A16-P15 接口查询

Owner `M10-S2-A16` · [领取](a16-p14-refcount.md#next) · [签名账](checklist-001.md#a16-task) · [权威账](index.md#a16-local) · [动态](../../reviews/m01-av/index.md#m10-a16-p15-next)。仅 `A16:32`。

- 原 `core/api/exports.cpp:31–51` 与 `shared/util/UtilLib/instrumentationapi.h:659–673`：先验对象、再验出参指针，空值经 Cleanup 返回 `E_INVALIDARG`；因此对象为空时即使出参有效也不会清槽。均有效才将出参置空，转发 `REFIID` 给虚 `QueryInterface`，经 `RRETURN` 返回其 HRESULT；包装器不在调用后再次清槽，也不自行加引用。`core/dll/wpfgfx.def:12` 为名称证据。
- 候选 `WpfGfxShape/Code/WpfGfxShape/Abi/ComIdentityExports.cs:17–23`：同名 Stdcall，先验对象和出参，然后置零并传 `Guid*` 到槽 0，直接回 `int`；不额外验证 IID 指针。本包未展开实际对象的 IID 支持、失败写槽或引用平衡。

`SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`；原组仍待实际导入和 DLL 绑定、对象身份及成功引用/失败出参证据，影响接口协商；后续另领，按实际调用对象与两架构调用链核取。不判等价。+0／+1，A16 **57／3**、M10 **353／299**；正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 A16-P16：只核 `:54`、`:94` 两个工厂位图渲染目标创建包装器；媒体播放器另批。
