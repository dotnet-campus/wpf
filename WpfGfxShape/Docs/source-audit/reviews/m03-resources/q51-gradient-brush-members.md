# M03/S/Q51 · 线性与径向渐变生成成员

[归属与续接](q51-generated-member-map.md)。核 F097:5629–6082。`Table` 为 `__in_ecount(1) CMilSlaveHandleTable* pHandleTable`，命令为带 `__in_ecount(1)` 的 const 指针。两类先撤旧；解析 opacity/可空 Double 动画、绝对/相对 Transform，再写插值、映射和平铺扩展枚举。非零句柄不匹配拒绝。色标非零才检查剩余载荷与 `sizeof(MilGradientStop)` 整倍数，再分配复制；本体不检查尾长归零或枚举值。失败再撤、仍通知，不复原基值。

- [x] F097:M143 `HRESULT CMilLinearGradientBrushDuce::ProcessUpdate(Table, const MILCMD_LINEARGRADIENTBRUSH* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（5629–5799）：公共字段之后写 StartPoint→EndPoint 并查各自可空 Point 动画，最后取色标。非法起点动画时不写终点；色标失败时基值可能均已更新。
- [x] F097:M144 `HRESULT CMilLinearGradientBrushDuce::RegisterNotifiers(Table)`（5801–5815）：绝对→相对→opacity→起点→终点，首错停止；不登记色标。
- [x] F097:M145 `void CMilLinearGradientBrushDuce::UnRegisterNotifiers()`（5817–5832）：撤两变换后释放色标并清指针/大小，再撤 opacity、起终点。回接 [Q49 手写](q49-linear-gradient-brush.md)。
- [x] F097:M146 `HRESULT CMilRadialGradientBrushDuce::ProcessUpdate(Table, const MILCMD_RADIALGRADIENTBRUSH* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（5834–6044）：公共字段后为 Center(Point)→RadiusX/Y(Double)→GradientOrigin(Point)，均先写基值再查可空动画，最后色标；本体不拒负半径。
- [x] F097:M147 `HRESULT CMilRadialGradientBrushDuce::RegisterNotifiers(Table)`（6046–6062）：绝对→相对→opacity→中心→双轴半径→原点，首错停止。
- [x] F097:M148 `void CMilRadialGradientBrushDuce::UnRegisterNotifiers()`（6064–6081）：先两变换、中间清色标，再按登记次序撤五动画。F142/F143 手写留 Q74。

候选 `GeneratedBrushResources.cs:150–196` 检验枚举、声明大小等于整个尾部并在提交前解析依赖；线性提交回调写参数 `Value`，径向传空回调，不据此断定径向渲染缺失。实际查消费、失败通知及缓冲/引用余额。6 定义、0 支持片；Q49 显式本体完成，Q74 部分，正式门未勾，四格 NotRun，Stage3GlobalLocked。
