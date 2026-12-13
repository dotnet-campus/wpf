# M10／A／A03 余片第七窗：仅定位

<a id="a03-remainder-seventh-window"></a>

唯一 owner `M10-S2-A03`。[原签名账](checklist-001.md#a03-remainder-seventh-window-located) · [M10 权威账](index.md#a03-remainder-local) · [动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-seventh-next)。新读仅 `A03a=core/api/api_brush.cpp:751–850`、`A03b=core/api/api_brush.h:511–559`；CPP 无前窗切断体，只回接 `A03b:510` 的 `Create` 声明，类归属沿[第六窗](a03-remainder-sixth-window.md#a03-remainder-sixth-window)既有记录。按物理路径、完整限定签名及局部条件去重。新键均为 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。

## 显式定义（6 键）

| 定义范围 | 完整签名 | 配对与闭合 |
|---|---|---|
| `A03a:761–776` | `void CMILBrushLinearGradient::SetLinePoints(__in_ecount(1) const MilPoint2F *pptBeginPoint, __in_ecount(1) const MilPoint2F *pptEndPoint)` | 闭合；第一窗 `A03b:132–135` 仅声明。 |
| `A03a:786–806` | `HRESULT CMILBrushLinearGradient::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | 闭合；第一窗 `A03b:122` 宏内声明不另计，也不与该调用点三个 COM 转发体混计。 |
| `A03a:819–823` | `CMILBrushRadialGradient::CMILBrushRadialGradient(__in_ecount_opt(1) CMILFactory *pFactory)` | 闭合；第二窗 `A03b:168` 仅声明。 |
| `A03a:832–834` | `CMILBrushRadialGradient::~CMILBrushRadialGradient()` | 闭合；第二窗 `A03b:169` 仅声明。 |
| `A03b:542–545` | `BrushTypes CMILBrushShaderEffect::GetType() const override` | 类内闭合。 |
| `A03b:547–550` | `BOOL CMILBrushShaderEffect::ObviouslyHasZeroAlpha() const override` | 类内闭合。 |

## 着色器画刷宏定义（9 键）

| 调用点 | 完整限定签名（保留 COM 声明宏） |
|---|---|
| `A03b:521` | `void * __cdecl CMILBrushShaderEffect::operator new(size_t cb)` |
| `A03b:521` | `void * __cdecl CMILBrushShaderEffect::operator new[](size_t cb)` |
| `A03b:521` | `void __cdecl CMILBrushShaderEffect::operator delete(void *pv)` |
| `A03b:521` | `void __cdecl CMILBrushShaderEffect::operator delete[](void *pv)` |
| `A03b:521` | `void * __cdecl CMILBrushShaderEffect::operator new(size_t cb, void *pv)` |
| `A03b:521` | `void __cdecl CMILBrushShaderEffect::operator delete(void *pv, void *)` |
| `A03b:525` | `CMILBrushShaderEffect::STDMETHOD_(ULONG, AddRef)(void)` |
| `A03b:525` | `CMILBrushShaderEffect::STDMETHOD_(ULONG, Release)(void)` |
| `A03b:525` | `CMILBrushShaderEffect::STDMETHOD(QueryInterface)(REFIID riid, void **ppvObject)` |

沿用[第二窗已核的宏文本](a03-p06-bitmap-lifetime.md#a03-remainder-second-window)：`MemUtils.h:221–227` 六个分配体；`core/api/api_base.h:45–48` → `common/shared/milcom.h:53–57` 三个 COM 转发体及一条 `HrFindInterface` 声明。仅计本类调用点的闭合定义，不重计共享模板、其他类实例或被调体。两表均无局部显式条件，不推导有效构建配置或 ABI。

## 不计项与未读边界

- `A03a:843–850` 的 factory 重载 `HRESULT CMILBrushRadialGradient::Create(CMILFactory *pFactory, CMILBrushRadialGradient **ppRadialGradientBrush)` 至窗末未闭合，不计；`A03b:162–164` 仅配对声明，`A03b:156–160` 的单参转发重载是第一窗旧键。
- `A03b:510–512` 的着色器 `Create` 本窗仅补齐声明。构造、析构、`HrFindInterface`、`ConfigurePass`、`GetBitmapToSampleSpaceTransform`、`PreparePass` 同为声明，不计。字段和类闭合不计；着色器类在 `:556` 闭合，本窗读至物理头文件末行 `:559`。
- 净增 **+15 已定位（6 显式：4 CPP＋2 头；9 宏体：6 分配＋3 COM）／+0 有限静态 Reviewed**。既有 67 个已定位未审键不重计、不标审；结转目标 A03 **104／22**（已定位未审 **82**），M10 **139／57**。`A03a:851–1081` 未读，只由动态索引登记后继。
- [A03-NE01](a03-solid-inventory.md#a03-solid-support) 留原组；余窗、有效配置、候选映射、生产绑定及 ABI 仍待证。A03 保持 `PendingExpansion`，完整方法分母 `Unknown / MethodInventoryIncomplete`，物理分母 51 组／70 文件；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
