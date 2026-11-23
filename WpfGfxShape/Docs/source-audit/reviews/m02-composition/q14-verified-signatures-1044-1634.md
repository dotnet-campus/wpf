# Q14 / F025:1044–1634：签名与定义边界核对

[展开进度](q14-expansion-progress.md) · [定义索引](q14-definition-index.md)。唯一 owner M02/C/Q14。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。定点实读首尾并与已读 F026 头声明配对；不表示方法体审查，不登记计数或方法 ID。

| F025 `drawingcontext.cpp` 定义 | 完整签名 | F026 头声明 |
| --- | --- | --- |
| 1044–1144 | `HRESULT CDrawingContext::DrawShape(__in_ecount(1) IShapeData *pShapeData, __in_ecount_opt(1) CMilBrushDuce *pFill, __in_ecount_opt(1) CMilPenDuce *pPen)` | 299–303 |
| 1156–1223 | `HRESULT CDrawingContext::FillOrStrokeShape(BOOL fFillShape, __in_ecount(1) IShapeData *pShapeData, __in_ecount(1) const MilPointAndSizeD *pBrushSizingBounds, __in_ecount(1) const CMilRectF *pWorldSpaceBounds, __in_ecount_opt(1) CPlainPen *pPlainPen, __in_ecount(1) CMilSlaveResource *pBrush)` | 421–428 |
| 1232–1290 | `HRESULT CDrawingContext::FillAndStrokeShapeForBounds(__in_ecount(1) IShapeData *pShapeData, __in_ecount_opt(1) CMilBrushDuce *pBrush, __in_ecount_opt(1) CMilPenDuce *pPen)` | 438–443 |
| 1301–1373 | `HRESULT CDrawingContext::DrawImage(__in_ecount_opt(1) CMilSlaveResource *pImage, __in_ecount(1) const MilPointAndSizeD *prcDestinationBase, __in_ecount_opt(1) CMilSlaveRect *pDestRectAnimations)` | 89–93，virtual |
| 1398–1502 | `HRESULT CDrawingContext::DrawBitmap(__in_ecount(1) IWGXBitmapSource *pIBitmapSource, __in_ecount(1) const MilRectF *prcSource, __in_ecount(1) const MilRectF *prcDest, float opacity)` | 287–292；不是 282–285 的资源重载 |
| 1521–1561 | `void CDrawingContext::GetClippedWorldSpaceBounds(__in_ecount(1) CRectF<CoordinateSpace::LocalRendering> const *pBoundsInLocalSpace, __out_ecount(1) CRectF<CoordinateSpace::PageInPixels> *pAAInflatedClippedBoundsWorld)` | 398–401；1506 的注释名称不同，不另计 |
| 1572–1634 | `HRESULT CDrawingContext::FillShapeWithBitmap(__in_ecount(1) IWGXBitmapSource *pIWGXBitmapSource, __in_ecount(1) const CMatrix<CoordinateSpace::BaseSampling,CoordinateSpace::LocalRendering> *pTextureToLocalTransform, __in_ecount(1) CShapeBase *pShape, __in_ecount_opt(1) IMILEffectList *pEffectList, MilBitmapWrapMode::Enum wrapMode)` | 310–316；默认 Extend 仅声明 |

仅复核上述定义首尾；未把中间未读行或正则未命中当作无遗漏证明。已见的 IsBounding、ETW 等为运行分流。下一定点为 cpp:1658 `DrawDrawing`；仍须补全后续签名及非类名边界交叉检查。未审、未建批。正式门不动、四格 NotRun、Stage3GlobalLocked。
