# M03/S/Q51 · 基本形状与几何组生成成员

[归属及后继](q51-generated-member-map.md)。核 F097:4758–5253。`Table` 为 `__in_ecount(1) CMilSlaveHandleTable* pHandleTable`；命令为带 `__in_ecount(1)` 的 const 指针。共用先撤旧、非法非零句柄报 MALFORMEDPACKET、错误再撤且仍通知的合同；不回滚已写基值。

- [x] F097:M120 `HRESULT CMilLineGeometryDuce::ProcessUpdate(Table, const MILCMD_LINEGEOMETRY* pCmd)`（4758 起）：先可空 Transform，逐写 StartPoint、EndPoint 并解析可空 Point 动画；前一失败不写后一，不判退化线段。
- [x] F097:M121 `HRESULT CMilLineGeometryDuce::RegisterNotifiers(Table)`（4854 起）：变换→起点→终点，首错停止。
- [x] F097:M122 `void CMilLineGeometryDuce::UnRegisterNotifiers()`（4867 起）：同序撤三槽；回接 [Q50 手写](q50-line-geometry.md) F096。
- [x] F097:M123 `HRESULT CMilRectangleGeometryDuce::ProcessUpdate(Table, const MILCMD_RECTANGLEGEOMETRY* pCmd)`（4874 起）：变换先行，RadiusX/Y（Double）→Rect（RectResource）基值/可空动画；不对矩形或圆角尺寸作数值校验，F144/F145 手写待 Q75。
- [x] F097:M124 `HRESULT CMilRectangleGeometryDuce::RegisterNotifiers(Table)`（4990 起）：变换→两轴半径→Rect，首错停止。
- [x] F097:M125 `void CMilRectangleGeometryDuce::UnRegisterNotifiers()`（5004 起）：同序撤四槽。
- [x] F097:M126 `HRESULT CMilEllipseGeometryDuce::ProcessUpdate(Table, const MILCMD_ELLIPSEGEOMETRY* pCmd)`（5012 起）：与矩形同样先变换及两轴 Double，末项为 Center/PointResource，不是 Rect。失败不复原半径。
- [x] F097:M127 `HRESULT CMilEllipseGeometryDuce::RegisterNotifiers(Table)`（5128 起）：变换→两轴半径→Center，首错停止。
- [x] F097:M128 `void CMilEllipseGeometryDuce::UnRegisterNotifiers()`（5142 起）：同序撤四槽；回接 [Q31 手写](q31-ellipse-geometry.md) F059。
- [x] F097:M129 `HRESULT CMilGeometryGroupDuce::ProcessUpdate(Table, const MILCMD_GEOMETRYGROUP* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（5150 起）：变换合法后写 FillRule，调用 M001/M002 解析非空句柄的 Geometry 子表；本体无 FillRule 枚举或尾长归零检查，子表失败仍保留已写 FillRule。
- [x] F097:M130 `HRESULT CMilGeometryGroupDuce::RegisterNotifiers(Table)`（5224 起）：先变换再子项，首错传出。
- [x] F097:M131 `void CMilGeometryGroupDuce::UnRegisterNotifiers()`（5236 起）：先撤变换，有表才撤子项并释放，清指针和计数。
- [x] F097:M132 `CMilSlaveResource* CMilGeometryGroupDuce::GetResource()`（5249–5252）：借出 this，不 AddRef；回接 [Q37 手写](q37-geometry-group.md) F071。

候选沿 Q31 已定位 `GeneratedGeometryResources.cs:271–278` 的固定包长与先解析依赖入口、Q37 的 `GeneratedGeometryBounds.cs:46–52` 子项消费者对照。不能以候选能算 bounds 证明原生更新失败、FillRule、空子项和通知余额等价。13 定义、0 支持片；Q50/Q31/Q37 转显式本体完成，Q75 部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。
