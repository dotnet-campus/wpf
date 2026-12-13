# M10／A／A03 余片第六窗：仅定位

<a id="a03-remainder-sixth-window"></a>

唯一 owner `M10-S2-A03`。[原签名账](checklist-001.md#a03-remainder-sixth-window-located) · [M10 权威账](index.md#a03-remainder-local) · [动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-sixth-next)。相对原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，新读仅 `A03a=core/api/api_brush.cpp:651–750`、`A03b=core/api/api_brush.h:441–510`；仅回接 `A03a:617–650` 的 `Initialize`，头文件沿 `A03b:245` 起的位图类续接。按原物理路径、限定签名及局部条件去重；新键均为 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。

## 显式定义（7 键）

| 定义范围 | 完整签名 | 闭合／条件 |
|---|---|---|
| `A03a:617–657` | `void CMILBrushBitmapLocalSetterWrapper::Initialize(__in_ecount(1) CMILBrushBitmap *pBrushBitmap, __in_ecount(1) IWGXBitmapSource *pTexture, MilBitmapWrapMode::Enum wrapMode, __in_ecount(1) const CBaseMatrix *pmatBitmapToXSpace, XSpaceDefinition xSpaceDefinition DBG_COMMA_PARAM(__in_ecount_opt(1) const CMultiOutSpaceMatrix<CoordinateSpace::BaseSampling> *pmatDBGWorldToSampleSpace))` | 第五窗未计；本窗 `#if DBG` 在 `:656` 闭合，定义在 `:657` 闭合。保留条件参数，定义非 `DBG` 限定；配对 `A03b:484–491`。 |
| `A03a:659–663` | `CMILBrushBitmapLocalSetterWrapper::~CMILBrushBitmapLocalSetterWrapper()` | 已闭合；配对 `A03b:480`。 |
| `A03a:669–681` | `HRESULT CMILBrushBitmap::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | 已闭合；第三窗 `A03b:279` 宏所含声明只配对，不与宏内转发体混计。 |
| `A03a:694–697` | `CMILBrushLinearGradient::CMILBrushLinearGradient(__in_ecount_opt(1) CMILFactory *pFactory)` | 已闭合；第一窗 `A03b:113` 声明只配对。 |
| `A03a:706–708` | `CMILBrushLinearGradient::~CMILBrushLinearGradient()` | 已闭合；第一窗 `A03b:114` 声明只配对。 |
| `A03a:717–749` | `HRESULT CMILBrushLinearGradient::Create(CMILFactory *pFactory, CMILBrushLinearGradient **ppLinearGradientBrush)` | 已闭合；第一窗 `A03b:108–110` 声明只配对，不重计 `A03b:102–106` 已定位的无 factory 转发重载。 |
| `A03b:463–478` | `CMILBrushBitmapLocalSetterWrapper::CMILBrushBitmapLocalSetterWrapper(__in_ecount(1) CMILBrushBitmap *pBrushBitmap, __in_ecount(1) IWGXBitmapSource *pTexture, MilBitmapWrapMode::Enum wrapMode, __in_ecount(1) const CBaseMatrix *pmatBitmapToXSpace, XSpaceDefinition xSpaceDefinition DBG_COMMA_PARAM(__in_ecount_opt(1) const CMultiOutSpaceMatrix<CoordinateSpace::BaseSampling> *pmatDBGWorldToSampleSpace))` | 已闭合；保留声明及调用里的条件参数，不按配置拆键，转发调用不另计。 |

## 边界与待证

- `A03b:441–453` 是位图类成员、friend 声明及 `DBG` 字段；当前位图类在 `:453` 闭合，包装类在 `:494` 闭合。声明、字段、类闭合和 `A03b:500` 的 `MtExtern` 计量声明均不另计。
- `A03b:502` 起 `CMILBrushShaderEffect` 跨窗，`:510` 的 `static HRESULT Create(` 仅有截断签名，未见定义体，不计。`A03a:750` 为空行，无跨窗方法；窗外 `A03a:751–1081`、`A03b:511–559` 未读，后继只由动态索引登记。
- 净增 **+7 已定位（6 CPP＋1 头；0 个仅 `DBG` 条件键，0 宏体）／+0 有限静态 Reviewed**。既有 60 个已定位未审键不重计、不标审；A03 预计结转至 **89／22**（已定位未审 **67**），M10 至 **124／57**。
- [A03-NE01](a03-solid-inventory.md#a03-solid-support) 留原组；不改变余窗、有效配置、候选映射、生产绑定及 ABI 的待证状态。A03 仍 `PendingExpansion`，完整方法分母 `Unknown / MethodInventoryIncomplete`，物理分母 51 组／70 文件；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
