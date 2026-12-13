# M10／A／A03 余片第四窗：仅定位

<a id="a03-remainder-fourth-window"></a>

唯一 owner `M10-S2-A03`。[原签名账](checklist-001.md#a03-remainder-fourth-window-located) · [M10 权威账](index.md#a03-remainder-local) · [动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-fourth-next)。相对原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，新读仅 `A03a=core/api/api_brush.cpp:451–550`、`A03b=core/api/api_brush.h:301–370`；仅回接 `A03a:447–450`。沿用按原物理路径、限定签名及局部条件去重；下列新键均为 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。

## 显式定义（6 键）

| 定义范围 | 完整签名 | 闭合／条件 |
|---|---|---|
| `A03a:458–486` | `void CMILBrushBitmap::DBGAssertWorldToSampleSpaceHasNotChanged(__in_ecount_opt(1) const CMatrix<CoordinateSpace::BaseSampling,CoordinateSpace::Device> *pmatWorldToSampleSpace) const` | 方法体于 `:486` 闭合，回接 `:447` 的 `#if DBG` 至 `:487` 闭合；第三窗未计，本窗计 1 个条件键。 |
| `A03a:489–525` | `HRESULT CMILBrushBitmap::SetWrapMode(MilBitmapWrapMode::Enum wrapMode, const MilColorF *pBorderColor)` | 已闭合，无局部显式条件；配对 `A03b:310–313`。 |
| `A03a:527–547` | `HRESULT CMILBrushBitmap::GetWrapMode(MilBitmapWrapMode::Enum *pWrapMode, MilColorF *pBorderColor) const` | 已闭合，无局部显式条件；配对 `A03b:315–318`。 |
| `A03b:345–350` | `BOOL CMILBrushBitmap::HasSourceClip() const` | 已闭合，无局部显式条件。 |
| `A03b:352–356` | `BOOL CMILBrushBitmap::SourceClipIsEntireSource() const` | 已闭合，无局部显式条件。 |
| `A03b:358–364` | `const CParallelogram *CMILBrushBitmap::GetSourceClipWorldSpace() const` | 已闭合，无局部显式条件。 |

## 配对、边界与待证

- `A03b:302–304,306–308,320–324` 分别配对[第二窗](a03-p06-bitmap-lifetime.md#a03-remainder-second-window)已定位的 `A03a:260,274,313`；`A03b:326–329,331–333,366–369` 分别配对[第三窗](a03-remainder-third-window.md#a03-remainder-third-window)已定位的 `A03a:361,400,421`。六条既有配对和两条 wrap 声明均不另计。`A03b:337–343` 的 `SetSourceClipXSpace` 只见声明；参数中的 `DBG_COMMA_PARAM` 不产生定义键。
- `A03a:549–550` 仅见下一注释开头，未见签名或方法体，不抢计。`A03b:245` 起的位图类至 `:370` 仍未闭合；本窗只计表中已闭合的独立定义，不推算余部。
- 净增 **+6 已定位（3 CPP＋3 头，其中 1 个 `DBG` 条件键；0 宏体）／+0 有限静态 Reviewed**。既有 46 个已定位未审键不重计、不标审；窗外 `A03a:551–1081`、`A03b:371–559` 未读，后继只由动态索引登记。
- [A03-NE01](a03-solid-inventory.md#a03-solid-support) 留原组，余窗、有效配置、候选映射、生产绑定及 ABI 仍待证。A03 仍 `PendingExpansion`，完整方法分母 `Unknown / MethodInventoryIncomplete`，物理分母 51 组／70 文件；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
