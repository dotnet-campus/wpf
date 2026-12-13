# M10／A／A03-P08 位图源引用读写

<a id="a03-p08-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p08-next)领取 [P07 登记范围](a03-p07-bitmap-tiling-wrap.md#a03-p08-bitmap-source-scope)，只审[第二窗已定位](a03-p06-bitmap-lifetime.md#a03-remainder-second-window)的两体。[原签名账](checklist-001.md#a03-p08-bitmap-source) · [M10 权威账](index.md#a03-p08-local)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，`A03a=core/api/api_brush.cpp`、`A03b=core/api/api_brush.h`。按原物理路径、限定签名及局部条件计键，两体无局部显式条件；`A03b:302–304,306–308` 仅配对，不另计。`GetBitmap` 的 `IN` 标注不改变本体写入输出槽的事实。

<a id="a03-p08-set-bitmap"></a>

- **`A03a:260–272` `HRESULT CMILBrushBitmap::SetBitmap(IWGXBitmapSource *pBitmapSource)`**：`ReplaceInterface` 的直接定义 `shared/util/UtilLib/UtilMisc.h:69` 显示顺序为旧值非空先 `Release`，赋值，随后新值非空才 `AddRef`。空输入是清除操作，不取新引用；非空输入不是消费调用方的引用，画刷另取一份。无同指针短路，也不是先保新后放旧：若同指针且旧持有恰是最后一份，不能依赖这条路径保活输入。正常控制流每次推进一次唯一性计数（包括同值或空到空）；返回 `S_OK`，本体没有指针验证或 HRESULT 失败分支。

<a id="a03-p08-get-bitmap"></a>

- **`A03a:274–302` `HRESULT CMILBrushBitmap::GetBitmap(IWGXBitmapSource **ppBitmapSource) const`**：空输出槽地址经 `MIL_THR(E_INVALIDARG)`，不解引用。有效槽先写 `NULL`；无存储源经 `MIL_THR(E_FAIL)`，保持空且不交接引用；有源则写源指针并对源 `AddRef` 一次，正常返回 `S_OK`，由调用方释放新增引用，画刷保留原持有。输出槽原有值不会被释放，非空地址的可写性不验证；不改存储源或唯一性计数。HRESULT 描述以诊断未截断的控制流为限。

支持边只回链，净增 0：[P06 持有与释放](a03-p06-bitmap-lifetime.md#a03-p06-evidence)、[P03 `MIL_THR` 诊断](a03-p03-com-identity-ref.md#宏分支与支持边界)、[A02 唯一性计数](a02-p07-gradient-properties.md#默认值来源与共享边仅回链不重审或计数)。不重审支持体，不推定实际 COM 目标、有效诊断配置或线程同步。

<a id="a03-p08-ne01"></a>

## 限深候选与待证

仅复核 [P06 的 K3 既有候选边](a03-p06-bitmap-lifetime.md#a03-p06-evidence)，相对 `WpfGfxShape/Code/WpfGfxShape/`：`Abi/NativeBitmapBrushLayout.cs:6–19` 的 `nint Source` 只是次基类相对布局线索；`Abi/NativeImmediateSolidRealization.cs:78–91` 在创建时先调用 source 的表槽 1（无预先判空），再保存到字段并交付 realization；未得到 realization 时释放已记录的源。`:122–134` 销毁时清字段、释放 brush 存储，随后释放保存的源及 owner。这些片段只显示创建／终止时的持有线索，未绑定在位替换（旧释放在先、空清除、同值与计数推进）或 HRESULT／输出槽读取（空槽、空源、成功新增引用）合同。未扩读候选消费者、表定义或其他候选根；不据此判缺实现或 ABI 等价。

两键为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。有效配置、候选映射、生产绑定与双架构 ABI 仍归 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。**+0 已定位／+2 有限静态 Reviewed**（2 CPP）；A03 **115／26 → 115／28**（已定位未审 **89 → 87**），M10 **150／61 → 150／63**。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p09-bitmap-transform-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态索引](../../reviews/m01-av/index.md#m10-a03-p09-next)。A03-P09 位图空间变换，仅登记[第二窗](a03-p06-bitmap-lifetime.md#a03-remainder-second-window) `A03a:313–350` `SetBitmapToXSpaceTransform`、[第三窗](a03-remainder-third-window.md#a03-remainder-third-window) `A03a:361–384` `GetBitmapToSampleSpaceTransform`、`A03a:400–409` `GetBitmapToWorldSpaceTransform` 三个已定位未审键；配对限 [第四窗](a03-remainder-fourth-window.md#a03-remainder-fourth-window) `A03b:320–324,326–329,331–333`。仅登记核对空间选择、组合／输出与 DBG 分支，直接支持只回链，不领取 DBG 辅助体、源裁剪、其他重载或其他组。本轮不读体、不计键、不勾 Reviewed。
