# M10／A／A03-P11 位图纹理直接访问与唯一性令牌

<a id="a03-p11-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p11-next)领取 [P10 登记范围](a03-p10-bitmap-source-clip.md#a03-p11-bitmap-texture-access-scope)，仅审[第五窗](a03-remainder-fifth-window.md#a03-remainder-fifth-window)三个既有键。[原签名账](checklist-001.md#a03-p11-bitmap-texture-access) · [M10 权威账](index.md#a03-p11-local)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`：`A03a=core/api/api_brush.cpp`、`A03b=core/api/api_brush.h`。按原物理路径、限定签名及局部条件去重；三体无局部显式条件。`A03b:282–284` 是 `const override` 声明，仅配对；`STDMETHODIMP_(void)` 保留原拼写，不另作宏生成体计数。

<a id="a03-p11-get-token"></a>

- **`A03a:604–610` `STDMETHODIMP_(void) CMILBrushBitmap::GetUniquenessToken(__out_ecount(1) UINT *puToken) const`**：把 `GetUniqueCount()` 的当前 `UINT` 值写到 `*puToken`。要求调用方提供一个可写输出槽，体内不判空、不返回 HRESULT；不推进计数，不查询纹理对象自身的令牌，也不读取纹理内容。

<a id="a03-p11-get-texture"></a>

- **`A03b:372–375` `IWGXBitmapSource* CMILBrushBitmap::GetTextureNoAddRef() const`**：直接返回 `m_pTexture`，可为空；非空仍是借用的可变接口指针，不 `AddRef`、不转交引用、不延长寿命。读取不更新计数，经该指针改动纹理也不会由此入口反映到画刷的令牌（`:370`）。不同于 [P08 `GetBitmap`](a03-p08-bitmap-source.md#a03-p08-get-bitmap) 的 HRESULT／输出槽与成功 `AddRef` 合同。

<a id="a03-p11-set-texture"></a>

- **`A03b:378–382` `void CMILBrushBitmap::SetTextureNoAddRef(__in_ecount(1) IWGXBitmapSource *pTexture)`**：先调用一次 `UpdateUniqueCount()`，再直接赋给 `m_pTexture`；不对新值 `AddRef`、不对旧值 `Release`，无同指针短路，未作空检查；空值会被存入是本体行为，不代表标注承诺可空。不同于 [P08 `SetBitmap`](a03-p08-bitmap-source.md#a03-p08-set-bitmap) 的引用替换；结合 [P06 析构](a03-p06-bitmap-lifetime.md#a03-p06-dtor)会释放仍存的非空纹理，不能从本体推定借入指针的持有安排、恢复时机或安全配对。

直接支持仅回链，净增 0：`A03b:245–249` 指明 `CObjectUniqueness` 基类，`common/shared/ResourceCache.h:78–81` 核对 `const void` 接口声明；`common/shared/milcom.h:65–97` 的普通 `UINT` 计数从 1 起、更新时绕回跳过 `Invalid=0`。这是实例局部、可回绕的令牌，不是全局唯一编号；该片段没有同步或原子发布保证。不结转支持体、声明、调用者或其他组。

<a id="a03-p11-ne01"></a>

## 限深候选与待证

仅复核 [P06 的 K3 既有候选边](a03-p06-bitmap-lifetime.md#a03-p06-evidence)：`WpfGfxShape/Code/WpfGfxShape/Abi/NativeBitmapBrushLayout.cs:6–19` 有 `uint Uniqueness` 和 `nint Source`；同目录 `NativeImmediateSolidRealization.cs:36–91` 的位图创建用清零分配，未显式写 `Uniqueness`，并在写 `Source` 前调用源表槽 1。字段线索与创建时写入不证明令牌输出、初值和回绕策略，也不证明借用读取或不触碰引用计数的在位覆盖。未扩读候选槽表或消费者，不判缺实现或 ABI 等价。

三键状态为 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（有限静态）。有效配置、候选映射、生产调用与引用配对、双架构 ABI 仍留原 [A03-NE01](a03-solid-inventory.md#a03-solid-support)，不关闭。**+0 已定位／+3 有限静态 Reviewed**（1 CPP＋2 头）；A03 **115／36 → 115／39**（未审 **79 → 76**），M10 **150／71 → 150／74**。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p12-bitmap-border-opacity-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态索引](../../reviews/m01-av/index.md#m10-a03-p12-next)。A03-P12 位图边色与透明度，仅登记[第五窗](a03-remainder-fifth-window.md#a03-remainder-fifth-window)三个既有未审键：`A03b:391–394` `GetBorderColorRef`、`A03b:396–399` `SetOpacity`、`A03b:401–404` `GetOpacity`。拟核边色借用、透明度读写及计数边界；本包未读后继方法体，不结转、不勾 Reviewed。
