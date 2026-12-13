# M10／A／A03-P07 位图画刷平铺与环绕

<a id="a03-p07-evidence"></a>

唯一 owner `M10-S2-A03`。按[动态续接](../../reviews/m01-av/index.md#m10-a03-p07-next)领取[已登记范围](a03-remainder-tenth-window.md#a03-p07-bitmap-tiling-wrap)。[原签名账](checklist-001.md#a03-p07-bitmap-tiling-wrap) · [M10 权威账](index.md#a03-p07-local)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，`A03a=core/api/api_brush.cpp`、`A03b=core/api/api_brush.h`。仅审以下四个完整体；按原物理路径、完整限定签名及局部条件计键，均无局部显式编译条件。声明只配对：`A03b:293` 为 `override`，`:310–313` 为写入，`:315–318` 为双输出；无参重载是独立的头内定义。

<a id="a03-p07-may-need-tiling"></a>

- **`A03a:234–254` `bool CMILBrushBitmap::MayNeedNonPow2Tiling() const`**：只看 `m_WrapMode`；`FlipX`、`FlipY`、`FlipXY`、`Tile` 为 `true`，其余（含 `Extend`、`Border` 和未列值）为 `false`。不读取纹理、尺寸或重采样结果；`true` 表示可能需要，而非已测得纹理尺寸非二次幂。

<a id="a03-p07-set-wrap"></a>

- **`A03a:489–525` `HRESULT CMILBrushBitmap::SetWrapMode(MilBitmapWrapMode::Enum wrapMode, const MilColorF *pBorderColor)`**：初始 `S_OK`；仅 `Extend`、`FlipX`、`FlipY`、`FlipXY`、`Tile`、`Border` 写入 `m_WrapMode`。其他值经 `MIL_THR(E_INVALIDARG)` 置错并跳出 `switch`，保留旧模式，不跳过后续状态更新。若诊断不截断正常控制流，任一模式下均按值拷贝非空边色，或以 `CMilColorF()` 写入全零边色，再推进一次唯一性计数；无同值短路、不按模式跳过边色写入。`API_CHECK(hr)` 后返回 `hr`，故正常返回 `E_INVALIDARG` 并不表示没有副作用。

<a id="a03-p07-get-wrap-out"></a>

- **`A03a:527–547` `HRESULT CMILBrushBitmap::GetWrapMode(MilBitmapWrapMode::Enum *pWrapMode, MilColorF *pBorderColor) const`**：两个指针分别判空，先写模式，再按值写边色；任一个或两个均空都允许。`API_CHECK(hr)` 前后无本体的 HRESULT 失败分支，正常返回 `S_OK`；不验证非空地址的可写性，不变更画刷状态。

<a id="a03-p07-get-wrap-value"></a>

- **`A03b:385–388` `MilBitmapWrapMode::Enum CMILBrushBitmap::GetWrapMode() const`**：直接按值返回 `m_WrapMode`；不走双输出重载、没有边色输出、HRESULT 或状态写入。

支持边只回链，净增 0：[P01 默认颜色](a03-p01-create-lifetime.md#支持边不计定义)（`common/shared/pixelformatutils.h:56–71`）、[P03 HRESULT／DBG 诊断](a03-p03-com-identity-ref.md#宏分支与支持边界)、[A02 唯一性计数支持](a02-p07-gradient-properties.md)、[P06 位图初始化](a03-p06-bitmap-lifetime.md#a03-p06-ctor)（原默认 `Tile`、边色归零）。不重审支持体，不认定有效配置中的断言动作。

<a id="a03-p07-ne01"></a>

## 限深候选与待证

仅 K3 的 [P06 既有候选边](a03-p06-bitmap-lifetime.md#a03-p06-evidence)，相对 `WpfGfxShape/Code/WpfGfxShape/`：`Abi/NativeBitmapBrushLayout.cs:6–19` 是次基类相对布局线索，`Wrap` 为 `uint`、`Border` 为 `Vector4`；`Abi/NativeImmediateSolidRealization.cs:36–56` 见清零分配及环绕初始化：无映射时保持 `Border`，有映射时直接写入传入模式的 `uint` 表示（该参数默认 `Extend`）。这只是创建时的字段线索，与原默认 `Tile` 有别；未绑定四键的平铺谓词、模式验证／失败仍写边色与推进计数、双可空输出及无参访问。未读候选消费者、槽表或其他候选根，不将此差异或未绑定判为缺实现或 ABI 等价。

四键状态 `SourceLocated / NeedsEvidence(mapping) / Reviewed / NeedsEvidence(finding)`（仅有限静态）。[A03-NE01](a03-solid-inventory.md#a03-solid-support) 保留原归属及待证；有效配置、候选映射、生产绑定和双架构 ABI 不关闭。净增 **+0 已定位／+4 有限静态 Reviewed**（3 CPP＋1 头）；A03 **115／22 → 115／26**（已定位未审 **93 → 89**），M10 **150／57 → 150／61**。物理分母 51 组／70 文件，完整方法分母 `Unknown / MethodInventoryIncomplete`；A03 仍 `PendingExpansion`，正式门不动，x86 Managed／x64 Managed／x86 Native／x64 Native 均 `NotRun`，`Stage3=GlobalLocked`。

<a id="a03-p08-bitmap-source-scope"></a>

## 后继范围（仅登记，未启动）

唯一调度见[动态账](../../reviews/m01-av/index.md#m10-a03-p08-next)。A03-P08 位图源引用读写，仅[第二窗已定位的两个键](a03-p06-bitmap-lifetime.md#a03-remainder-second-window)：`A03a:260–272` `HRESULT CMILBrushBitmap::SetBitmap(IWGXBitmapSource *pBitmapSource)`、`A03a:274–302` `HRESULT CMILBrushBitmap::GetBitmap(IWGXBitmapSource **ppBitmapSource) const`。配对限 `A03b:302–304,306–308`，只登记核对输入／输出、引用交接及失败路径；支持回链，不扩进变换、其他重载、P01–P07 或其他组。本轮不读取这两体、不增定位、不勾 Reviewed。
