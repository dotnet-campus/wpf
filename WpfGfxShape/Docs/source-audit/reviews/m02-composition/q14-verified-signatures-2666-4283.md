# Q14 / F025:2666–4283：图层、效果与渲染选项

[进度](q14-expansion-progress.md) · [索引](q14-definition-index.md)。唯一 owner M02/C/Q14。原生 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。只核已定位定义首尾、头声明和间隙；不计静态方法审查。

| F025 定义 | 完整签名 | F026 反查 |
| --- | --- | --- |
| 2666–2767 | `HRESULT CDrawingContext::PushEffects(__in_ecount(1) const DOUBLE &rOpacity, __in_ecount_opt(1) CMilGeometryDuce *pGeometryMask, __in_ecount_opt(1) CMilBrushDuce *pOpacityMaskBrush, __in_ecount_opt(1) CMilEffectDuce *pEffect, __in_ecount_opt(1) CRectF<CoordinateSpace::LocalRendering> const *pSurfaceBoundsLocalSpace)` | 152–158 |
| 2785–2922 | `HRESULT CDrawingContext::PopEffects()` | 166 |
| 2933–2999 | `HRESULT CDrawingContext::CreateAndFillLayer(__in_ecount(1) CMilSlaveResource *pFillBrush, __in_ecount(1) const CRectF<CoordinateSpace::LocalRendering> *pSurfaceBoundsLocalSpace, __out_ecount(1) CLayer *pLayer)` | 446–450 |
| 3012–3015 | `HRESULT CDrawingContext::PushNoModificationLayer()` | 410 |
| 3030–3542 | `HRESULT CDrawingContext::PushLayer(CLayer layer, __in_ecount_opt(1) const CRectF<CoordinateSpace::LocalRendering> *pSurfaceBoundsLocalSpace, bool fForceIntermediate)` | 411，默认 false 仅声明 |
| 3556–3684 | `HRESULT CDrawingContext::PopLayer(__out_ecount(1) CLayer* pLayer)` | 412 |
| 3694–3737 | `static HRESULT CDrawingContext::SetupEffectTransform(__in_ecount(1) CMilEffectDuce *pEffect, __in_ecount(1) const CRectF<CoordinateSpace::LocalRendering> *pSurfaceBoundsLocalSpace, __in_ecount(1) CRectF<CoordinateSpace::PageInPixels> *prcClip, __in_ecount(1) const CMatrix<CoordinateSpace::LocalRendering,CoordinateSpace::PageInPixels> *pWorldTransform, __out_ecount(1) CMILMatrix &scaleMatrix, __out_ecount(1) CMILMatrix &restMatrix, __out_ecount(1) CRectF<CoordinateSpace::PageInPixels> &surfaceBoundsWorldSpace)` | 493–501，static 仅声明 |
| 3747–3806 | `HRESULT CDrawingContext::CalculateEffectTextureLimits(__in UINT uTextureWidthIn, __in UINT uTextureHeightIn, __out UINT &uTextureWidthOut, __out UINT &uTextureHeightOut, __out float &uScaleX, __out float &uScaleY)` | 503–510 |
| 3816–3883 | `HRESULT CDrawingContext::DrawEffectLayer(CLayer layer)` | 414 |
| 3895–4104 | `HRESULT CDrawingContext::DrawLayer(CLayer layer, __inout_ecount_opt(1) IMILEffectList *pEffectList)` | 413 |
| 4126–4141 | `HRESULT CDrawingContext::PushOffset(float offsetX, float offsetY)` | 372 |
| 4152–4240 | `HRESULT CDrawingContext::PushRenderOptions(__in_ecount(1) const MilRenderOptions* pRenderOptions)` | 160 |
| 4251–4283 | `HRESULT CDrawingContext::PopRenderOptions()` | 168 |

读证：上轮 2656–2682 已见 PushEffects 签名；本轮直读 2760–2798、2905–2952、2986–3050、3519–3573、3660–3712、3725–3764、3790–3830、3864–3910、4091–4167、4230–4298。上述定义之间的间隙均落在实读窗口内，为注释/空白；未读行均处于已列方法内。候选索引中本段未出现预处理分支，本轮实读仅见运行分流和清理宏，不作为内部无条件编译或无局部类、匿名体的证明。未发现新增独立局部定义；全文件非类名检查仍待完成。大体如 PushLayer 的未读内部留作边界补证及后续正式方法审查，不称已覆盖。

下一定点 cpp:4298 `Pop`；前次已有 4298 开头及 4341–4345 的 DBG / else 分支读证。未登记定义分母、Reviewed、方法 ID 或批。正式门不动、四格 NotRun、Stage3GlobalLocked。
