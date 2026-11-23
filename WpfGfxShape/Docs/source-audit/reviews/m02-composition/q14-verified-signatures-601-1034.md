# Q14 / F025:601–1034：签名与定义边界核对

[展开进度](q14-expansion-progress.md) · [定义索引](q14-definition-index.md)。唯一 owner M02/C/Q14。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/uce/`。仅按定义首尾、声明和限定词核对，不表示方法体审查，不分配方法 ID、不改变分母。

| F025 `drawingcontext.cpp` 定义 | 完整签名 | F026 `drawingcontext.h` 配对 |
| --- | --- | --- |
| 601–638 | `HRESULT CDrawingContext::DrawLine(__in_ecount(1) const MilPoint2D &point0, __in_ecount(1) const MilPoint2D &point1, __in_ecount_opt(1) CMilPenDuce *pPen, __in_ecount_opt(1) CMilSlavePoint *point0Animations, __in_ecount_opt(1) CMilSlavePoint *point1Animations)` | 46–52，virtual |
| 658–713 | `HRESULT CDrawingContext::DrawRectangle(__in_ecount(1) const MilPointAndSizeD &rect, __in_ecount_opt(1) CMilPenDuce *pPen, __in_ecount_opt(1) CMilBrushDuce *pBrush, __in_ecount_opt(1) CMilSlaveRect *pRectAnimations)` | 54–59，virtual；区别于 305–308 的颜色/浮点矩形重载 |
| 736–811 | `HRESULT CDrawingContext::DrawRoundedRectangle(__in_ecount(1) const MilPointAndSizeD &rect, __in_ecount(1) const double &radiusX, __in_ecount(1) const double &radiusY, __in_ecount_opt(1) CMilPenDuce *pPen, __in_ecount_opt(1) CMilBrushDuce *pBrush, __in_ecount_opt(1) CMilSlaveRect *pRectangleAnimations, __in_ecount_opt(1) CMilSlaveDouble *pRadiusXAnimations, __in_ecount_opt(1) CMilSlaveDouble *pRadiusYAnimations)` | 61–70，virtual |
| 833–874 | `HRESULT CDrawingContext::DrawEllipse(__in_ecount(1) const MilPoint2D &center, __in_ecount(1) const double &radiusX, __in_ecount(1) const double &radiusY, __in_ecount_opt(1) CMilPenDuce *pPen, __in_ecount_opt(1) CMilBrushDuce *pBrush, __in_ecount_opt(1) CMilSlavePoint *pCenterAnimations, __in_ecount_opt(1) CMilSlaveDouble *pRadiusXAnimations, __in_ecount_opt(1) CMilSlaveDouble *pRadiusYAnimations)` | 72–81，virtual |
| 885–941 | `HRESULT CDrawingContext::DrawGeometry(__in_ecount_opt(1) CMilBrushDuce *pBrush, __in_ecount_opt(1) CMilPenDuce *pPen, __in_ecount_opt(1) CMilGeometryDuce *pGeometry)` | 83–87，virtual |
| 952–1000 | `HRESULT CDrawingContext::GetStrokeBounds(__in_ecount(1) IShapeData const *pShapeData, __in_ecount(1) CPlainPen const *pPen, __out_ecount(1) CMilRectF &bounds) const` | 430–435 |
| 1008–1034 | `HRESULT GetPenAndItsBrush(__in_ecount(1) CMilPenDuce *pPen, __out_ecount(1) CPlainPen **ppPen, __out_ecount(1) CMilBrushDuce **ppBrush)` | 文件级自由函数，不能并入类成员或按缺少配对声明排除 |

验证范围：直接读签名和收尾窗口；`DrawRectangle` / `DrawGeometry` 已见的 ETW 检查为运行条件，不能当成预处理生成另一个定义。用全 UCE 目录的列首可调用文本筛选，排除含 `CDrawingContext::` 的行，交叉定位 F025 1009 的自由函数并实读 1008–1034。其余 F025 命中为诊断/计量宏（14、15）和伴随成员签名的 SAL 返回声明（247、6046）。此筛选不覆盖缩进签名、跨行或宏生成、局部体，不作无遗漏证明。

续接：从 1044 的 DrawShape 开始定点确认剩余 F025 定义及配对，并补足不依赖类名的边界检查；在双文件全量清点完成前不登记计数或方法批。正式门不动、四格 NotRun、Stage3GlobalLocked。
