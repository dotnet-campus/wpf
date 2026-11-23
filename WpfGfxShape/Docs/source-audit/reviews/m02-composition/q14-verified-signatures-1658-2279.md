# Q14 / F025:1658–2279：绘制重载与裁剪栈

[进度](q14-expansion-progress.md) · [定义索引](q14-definition-index.md)。唯一 owner M02/C/Q14。原生 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。表中每行都有源码签名、开括号和末括号的定点读证，与 F026 已实读头部反查；不是方法审查。

| F025 定义范围 | 完整定义签名 | F026 配对 |
| --- | --- | --- |
| 1658–1707 | `HRESULT CDrawingContext::DrawDrawing(__in_ecount(1) CMilDrawingDuce *pDrawing, __in_ecount(1) const CMilRectF *prcDest)` | 294–297 |
| 1717–1827 | `HRESULT CDrawingContext::DrawVideo(__in_ecount(1) CMilSlaveVideo *pMediaClock, __in_ecount(1) const MilPointAndSizeD *prcDestinationBase, __in_ecount_opt(1) CMilSlaveRect *pDestRectAnimations)` | 95–99，virtual |
| 1837–1890 | `HRESULT CDrawingContext::DrawBitmap(__in_ecount(1) CMilSlaveResource *pBitmap, MilBitmapWrapMode::Enum wrapMode)` | 282–285，区别于 287–292 |
| 1899–2019 | `HRESULT CDrawingContext::DrawGlyphRun(__in_ecount_opt(1) CMilBrushDuce *pBrush, __in_ecount_opt(1) CGlyphRunResource *pGlyphRun)` | 101–104，virtual |
| 2036–2050 | `HRESULT CDrawingContext::DrawDrawing(__in_ecount_opt(1) CMilDrawingDuce *pDrawing)` | 106–108，virtual；不同于 1658 重载 |
| 2069–2080 | `HRESULT CDrawingContext::PushClip(__in_ecount_opt(1) CMilGeometryDuce *pClipGeometry)` | 113–115，virtual |
| 2101–2113 | `HRESULT CDrawingContext::PushImageEffect(__in_ecount_opt(1) CMilEffectDuce *pEffect, __in_ecount_opt(1) CRectF<CoordinateSpace::LocalRendering> const *prcBounds)` | 117–120，virtual |
| 2133–2145 | `HRESULT CDrawingContext::PushOpacityMask(__in_ecount_opt(1) CMilBrushDuce *pOpacityMask, __in_ecount_opt(1) CRectF<CoordinateSpace::LocalRendering> const *prcBounds)` | 129–132，virtual |
| 2157–2176 | `HRESULT CDrawingContext::PushClipRect(__in_ecount(1) CMilRectF const &clip)` | 386–388 |
| 2188–2211 | `HRESULT CDrawingContext::PushExactClip(__in_ecount(1) const MilRectF &rcClip, BOOL fPushState)` | 404–407，参数名 `clip` 不影响配对 |
| 2222–2239 | `HRESULT CDrawingContext::PushClipStackState()` | 370 |
| 2262–2279 | `VOID CDrawingContext::PopClip(BOOL fPopState)` | 408 |

**读证与缺口。** 直接读窗口 1658–1726、1810–1849、1870–1914、2010–2085、2098–2217（输出截断）、2222–2279。未读的 1727–1809、1850–1869、1915–2009 位于已确认方法的首尾之间，不作为内部无局部类/匿名体/宏的证据。另以 2086–2097、2218–2221 两个缩小窗口实读补齐定义间缺口，均为注释；此处没有新的文件级定义。已见 ETW 判断为运行分支；F025 后段条件索引命中不在此切片。头反查区分重载及 virtual，但不推断文件级自由函数不存在。

续做：继续 2295 `PushOpacity`（定义间注释自 2280 起），并完成独立于类名的全文件边界检查。未登记新定义或 Reviewed，未建批；四格 NotRun，Stage3GlobalLocked，正式门不动。
