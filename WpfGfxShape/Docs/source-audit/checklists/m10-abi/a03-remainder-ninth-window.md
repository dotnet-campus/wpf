# M10／A／A03 余片第九窗：仅定位

<a id="a03-remainder-ninth-window"></a>

唯一 owner `M10-S2-A03`。[原签名账](checklist-001.md#a03-remainder-ninth-window-located) · [M10 权威账](index.md#a03-remainder-local) · [动态索引](../../reviews/m01-av/index.md#m10-a03-remainder-ninth-next)。新读仅 `A03a=core/api/api_brush.cpp:951–1050`；第八窗末定义已闭合，无回接。`A03b=core/api/api_brush.h` 无新读，声明配对沿用[第七窗记录](a03-remainder-seventh-window.md#a03-remainder-seventh-window)。

## 显式定义（5 键）

| 定义范围 | 完整限定签名 | 配对与闭合 |
|---|---|---|
| `A03a:958–964` | `CMILBrushShaderEffect::CMILBrushShaderEffect(__in CMilEffectDuce *pShaderEffect)` | 闭合；头文件构造声明不另计。 |
| `A03a:972–974` | `CMILBrushShaderEffect::~CMILBrushShaderEffect()` | 空体闭合；头文件析构声明不另计。 |
| `A03a:982–1002` | `HRESULT CMILBrushShaderEffect::Create(__in CMilEffectDuce *pShaderEffect, __deref_out CMILBrushShaderEffect **ppShaderEffectBrush)` | 闭合；`A03b:510–512` 是第七窗已记录的声明，不另计。 |
| `A03a:1011–1019` | `HRESULT CMILBrushShaderEffect::ConfigurePass(__in const CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::BaseSampling> &matBitmapToBaseSamplingSpace)` | 闭合；头文件声明不另计。 |
| `A03a:1029–1035` | `void CMILBrushShaderEffect::GetBitmapToSampleSpaceTransform(__in const CMatrix<CoordinateSpace::BaseSampling,CoordinateSpace::Device> &matBaseSamplingToSampleSpace, __out CMatrix<CoordinateSpace::RealizationSampling,CoordinateSpace::Device> *pMatBitmapToBaseSamplingSpace)` | 闭合；头文件声明不另计。 |

按物理路径、完整限定签名及局部条件去重；五个定义均无局部显式条件，新键均为 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。第七窗已定位的着色器画刷头内定义及宏体不重计，不推导有效构建配置或 ABI。

## 增量与未读边界

- 净增 **+5 已定位（5 CPP 显式体、0 头、0 宏体、0 个仅 `DBG` 条件键）／+0 有限静态 Reviewed**。既有 86 个已定位未审键不重计、不标审；结转目标 A03 **113／22**（已定位未审 **91**），M10 **148／57**。
- `A03a:1043–1050` 的 `HRESULT CMILBrushShaderEffect::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` 在窗末仍未闭合，不计；头中仅声明亦不计。`A03a:1051–1081` 未读，[第十窗](../../reviews/m01-av/index.md#m10-a03-remainder-tenth-next)仅登记，只允许回接该切断体的 `A03a:1043–1050`。`A03b` 已在第七窗读至物理末行 `:559`。
- [A03-NE01](a03-solid-inventory.md#a03-solid-support) 留原组；余窗、有效配置、候选映射、生产绑定及 ABI 仍待证。A03 保持 `PendingExpansion`，完整方法分母 `Unknown / MethodInventoryIncomplete`，物理分母 51 组／70 文件；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
