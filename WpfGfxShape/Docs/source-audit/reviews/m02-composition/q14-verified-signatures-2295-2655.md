# Q14 / F025:2295–2655：透明度、变换及引导线栈

[展开进度](q14-expansion-progress.md) · [定义索引](q14-definition-index.md)。唯一 owner M02/C/Q14。原生 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。仅核签名、定义首尾和头反查，不代表方法体审查或方法批交付。

| F025 定义 | 完整定义签名 | F026 声明 |
| --- | --- | --- |
| 2295–2317 | `HRESULT CDrawingContext::PushOpacity(__in_ecount(1) const double &opacity, __in_ecount_opt(1) CMilSlaveDouble *pOpacityAnimation)` | 124–127，virtual |
| 2330–2355 | `HRESULT CDrawingContext::PushTransform(__in_ecount_opt(1) CMilTransformDuce *pTransform)` | 134–136，virtual |
| 2383–2400 | `HRESULT CDrawingContext::PushTransform(__in_ecount(1) const CMILMatrix *pTransform, bool multiply)` | 385；`true` 默认值仅声明，不与资源重载合并 |
| 2431–2447 | `HRESULT CDrawingContext::PushTransformPostOffset(float rPostOffsetX, float rPostOffsetY)` | 171–174 |
| 2461–2484 | `HRESULT CDrawingContext::PushTransformStackStateAndInvalidate()` | 369 |
| 2510–2524 | `VOID CDrawingContext::PopTransform()` | 162 |
| 2539–2573 | `HRESULT CDrawingContext::PushGuidelineCollection(__in_ecount_opt(1) CMilGuidelineSetDuce *pGuidelines)` | 143–145，virtual |
| 2587–2628 | `HRESULT CDrawingContext::PushGuidelineCollection(__in_ecount_opt(1) CGuidelineCollection *pGuidelineCollection, __out_ecount(1) bool &fNeedMoreCycles)` | 138–141，virtual |
| 2639–2655 | `VOID CDrawingContext::PopGuidelineCollection()` | 164 |

直接读窗口 2280–2343、2351–2394、2395–2517（截断边界以 2517–2532 补齐）、前轮已读 2533–2599、2620–2682。2280–2294 和本切片各已确认定义之间的空隙均落在窗口内，是注释/空白。未读的 2344–2350、2600–2619 均在已确认定义首尾之内，不宣称这些内部行没有局部类、匿名体或宏，也不宣称全文件检查已完成。此处名称索引仅提供入口，头反查避免同名误合并；运行条件不另计定义。

下一定点：F025:2666 `PushEffects`，其签名已见于 2666–2674，收尾尚未复核。未登记定义计数、Reviewed 或方法批；正式门未勾、四格 NotRun、Stage3GlobalLocked。
