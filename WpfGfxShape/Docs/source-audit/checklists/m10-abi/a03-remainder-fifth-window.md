# M10／A／A03 余片第五窗：仅定位

<a id="a03-remainder-fifth-window"></a>

唯一 owner `M10-S2-A03`。[原签名账](checklist-001.md#a03-remainder-fifth-window-located) · [M10 权威账](index.md#a03-remainder-local) · [动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-fifth-next)。相对原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，新读仅 `A03a=core/api/api_brush.cpp:551–650`、`A03b=core/api/api_brush.h:371–440`；仅回接 `A03a:549–550` 注释边界，头文件沿 `A03b:245` 起的位图类续接。按原物理路径、限定签名及局部条件去重；新键均为 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。

## 显式定义（8 键）

| 定义范围 | 完整签名 | 闭合／条件 |
|---|---|---|
| `A03a:557–602` | `HRESULT CMILBrushBitmap::SetSourceClipXSpace(BOOL fUseSourceClip, BOOL fSourceClipIsEntireSource, __in_ecount(1) const CParallelogram *pSourceClipXSpace DBG_COMMA_PARAM(XSpaceDefinition xSpaceDefinition) DBG_COMMA_PARAM(__in_ecount_opt(1) const CMILMatrix *pmatDBGWorldToSampleSpace))` | 定义非 `DBG` 限定；保留条件参数，体内 `#if DBG` 在 `:585` 闭合。配对 `A03b:337–343`，不按配置拆键。 |
| `A03a:604–610` | `STDMETHODIMP_(void) CMILBrushBitmap::GetUniquenessToken(__out_ecount(1) UINT *puToken) const` | 已闭合；返回类型拼写保留宏，非宏生成定义体。 |
| `A03b:372–375` | `IWGXBitmapSource* CMILBrushBitmap::GetTextureNoAddRef() const` | 已闭合，无局部显式条件。 |
| `A03b:378–382` | `void CMILBrushBitmap::SetTextureNoAddRef(__in_ecount(1) IWGXBitmapSource *pTexture)` | 已闭合，无局部显式条件。 |
| `A03b:385–388` | `MilBitmapWrapMode::Enum CMILBrushBitmap::GetWrapMode() const` | 已闭合；与第四窗的输出参数重载 `A03a:527` 签名不同。 |
| `A03b:391–394` | `__outro_ecount(1) const MilColorF &CMILBrushBitmap::GetBorderColorRef() const` | 已闭合，无局部显式条件。 |
| `A03b:396–399` | `void CMILBrushBitmap::SetOpacity(FLOAT opacity)` | 已闭合，无局部显式条件。 |
| `A03b:401–404` | `FLOAT CMILBrushBitmap::GetOpacity() const` | 已闭合，无局部显式条件。 |

## 边界与待证

- `A03b:407–411` 是第四窗 `A03a:458–486` 的 `DBG` 声明配对，不重计；`A03b:413–440` 为类成员区，无新方法体，位图类至窗末仍未闭合。
- `A03a:617–650` 的 `CMILBrushBitmapLocalSetterWrapper::Initialize` 在体内 `#if DBG`（`:647`）处截断，条件块与方法体均未闭合，不计。窗外 `A03a:651–1081`、`A03b:441–559` 未读，后继只由动态索引登记。
- 净增 **+8 已定位（2 CPP＋6 头；0 个仅 `DBG` 条件键，0 宏体）／+0 有限静态 Reviewed**。既有键不重计、不标审；A03 预计结转至 **82／22**（已定位未审 **60**），M10 至 **117／57**。
- [A03-NE01](a03-solid-inventory.md#a03-solid-support) 留原组；余窗、有效配置、候选映射、生产绑定及 ABI 仍待证。A03 仍 `PendingExpansion`，完整方法分母 `Unknown / MethodInventoryIncomplete`，物理分母 51 组／70 文件；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
