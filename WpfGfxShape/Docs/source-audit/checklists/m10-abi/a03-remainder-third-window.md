# M10／A／A03 余片第三窗：仅定位

<a id="a03-remainder-third-window"></a>

唯一 owner `M10-S2-A03`。[原签名账](checklist-001.md#a03-remainder-third-window-located) · [M10 权威账](index.md#a03-remainder-local) · [动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-third-next)。相对原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，新读仅 `A03a=core/api/api_brush.cpp:351–450`、`A03b=core/api/api_brush.h:231–300`；仅回接 `A03b:226–230`。键按原物理路径、限定签名及局部条件去重；以下均为 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`，不作有限静态审查。

## 显式定义（7 键）

| 定义范围 | 完整签名 | 闭合／条件 |
|---|---|---|
| `A03a:361–384` | `void CMILBrushBitmap::GetBitmapToSampleSpaceTransform(__in_ecount(1) const CMatrix<CoordinateSpace::BaseSampling,CoordinateSpace::Device> &matWorldToSampleSpace, __out_ecount(1) CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> &matBitmapToSampleSpace)` | 已闭合；仅体内 `:367–369` 为 `DBG`，外层定义不拆键。 |
| `A03a:400–409` | `void CMILBrushBitmap::GetBitmapToWorldSpaceTransform(__out_ecount(1) CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::BaseSampling> &matBitmapToWorldSpace) const` | 已闭合；仅体内 `:405–407` 为 `DBG`。 |
| `A03a:421–445` | `void CMILBrushBitmap::GetSourceClipSampleSpace(__in_ecount_opt(1) const CMatrix<CoordinateSpace::BaseSampling,CoordinateSpace::Device> *pmatWorldToSampleSpace, __out_ecount(1) CParallelogram *pSourceClipSampleSpace) const` | 已闭合；仅体内 `:427–429` 为 `DBG`。 |
| `A03b:231–239` | `void BitmapToXSpaceTransform::DbgSetXSpace(CoordinateSpaceId::Enum eCoordSpace)` | 只在 `:230–242` 的 `#if DBG` 下定义；第二窗未计，结构体在 `:243` 闭合。 |
| `A03b:254–258` | `static HRESULT CMILBrushBitmap::Create(CMILBrushBitmap **ppBrushBitmap)` | 已闭合；独立单参重载，经 `RRETURN` 调用既有三参 `Create`，包装宏不另计。 |
| `A03b:288–291` | `BrushTypes CMILBrushBitmap::GetType() const override` | 已闭合；无局部显式条件。 |
| `A03b:295–298` | `BOOL CMILBrushBitmap::ObviouslyHasZeroAlpha() const override` | 已闭合；无局部显式条件。 |

## 位图类宏定义（9 键）

| 调用点 | 完整限定签名（保留 COM 声明宏） |
|---|---|
| `A03b:275` | `void * __cdecl CMILBrushBitmap::operator new(size_t cb)` |
| `A03b:275` | `void * __cdecl CMILBrushBitmap::operator new[](size_t cb)` |
| `A03b:275` | `void __cdecl CMILBrushBitmap::operator delete(void *pv)` |
| `A03b:275` | `void __cdecl CMILBrushBitmap::operator delete[](void *pv)` |
| `A03b:275` | `void * __cdecl CMILBrushBitmap::operator new(size_t cb, void *pv)` |
| `A03b:275` | `void __cdecl CMILBrushBitmap::operator delete(void *pv, void *)` |
| `A03b:279` | `CMILBrushBitmap::STDMETHOD_(ULONG, AddRef)(void)` |
| `A03b:279` | `CMILBrushBitmap::STDMETHOD_(ULONG, Release)(void)` |
| `A03b:279` | `CMILBrushBitmap::STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` |

两处调用点均无局部显式条件。沿用[第二窗已核的宏文本](a03-p06-bitmap-lifetime.md#a03-remainder-second-window)：`shared/util/UtilLib/MemUtils.h:221–227` 给出 6 个分配体；`core/api/api_base.h:45–48` → `common/shared/milcom.h:53–57` 给出 3 个 COM 转发体及 1 条 `HrFindInterface` 声明。只记本类实例的文本定义，不重计共享模板、被调体，不推导有效构建配置或 ABI。

## 配对、截断与待证

- `A03b:261–265,269,270` 分别配对 P06 的 `A03a:176,155,171`；`:293` 配对第二窗已定位的 `A03a:234`。四条声明均不另计。`:279` 的 `HrFindInterface` 和 `:282–284` 的 `GetUniquenessToken` 仅见声明；结构体成员 `:228,241` 也不计。
- `A03a:447–450` 只见 `#if DBG` 与 `CMILBrushBitmap::DBGAssertWorldToSampleSpaceHasNotChanged` 注释线索，未见完整签名／体及条件闭合，不定位计键。`A03b:245` 开始的位图类至 `:300` 仍未闭合；只计表中已经闭合的独立定义，不推算剩余成员。
- 净增 **+16 已定位（7 显式：3 CPP＋4 头；9 宏体：6 分配＋3 COM）／+0 有限静态 Reviewed**。既有 30 个已定位未审键不重计、不标审。窗外 `A03a:451–1081`、`A03b:301–559` 未读；后继只以动态索引为准，本证据不另派。
- [A03-NE01](a03-solid-inventory.md#a03-solid-support) 留原组，余窗、有效配置、候选映射、生产绑定及 ABI 仍待证。A03 仍 `PendingExpansion`，完整方法分母 `Unknown / MethodInventoryIncomplete`，物理分母 51 组／70 文件；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
