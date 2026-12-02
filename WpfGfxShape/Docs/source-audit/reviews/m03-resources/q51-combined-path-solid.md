# M03/S/Q51 · 组合几何、路径与实色画刷

[映射及续接](q51-generated-member-map.md)。核 F097:5254–5628。`Table` 为 `__in_ecount(1) CMilSlaveHandleTable* pHandleTable`，命令为带 `__in_ecount(1)` 的 const 指针。共同合同：撤旧，按类型查可空句柄，非零无匹配报 MALFORMEDPACKET，失败再撤且仍通知；不回滚已写基值。

- [x] F097:M133 `HRESULT CMilCombinedGeometryDuce::ProcessUpdate(Table, const MILCMD_COMBINEDGEOMETRY* pCmd)`（5254 起）：Transform→CombineMode→Geometry1→Geometry2；两几何独立可空。非法变换时模式未写，非法几何时模式已写；本体不验证模式或执行布尔运算。
- [x] F097:M134 `HRESULT CMilCombinedGeometryDuce::RegisterNotifiers(Table)`（5351–5362）：变换→几何1→几何2，首错停。
- [x] F097:M135 `void CMilCombinedGeometryDuce::UnRegisterNotifiers()`（5364–5369）：同序撤三槽。
- [x] F097:M136 `CMilSlaveResource* CMilCombinedGeometryDuce::GetResource()`（5371–5374）：借出 this，不 AddRef。回接 [Q16 手写账](../../checklists/m03-resources/methods-q16.md)。
- [x] F097:M137 `HRESULT CMilPathGeometryDuce::ProcessUpdate(Table, const MILCMD_PATHGEOMETRY* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（5376–5464）：变换后写 FillRule 和 FiguresSize，非零仅检查不超过剩余载荷，复制后登记，再调手写 `ProcessUpdateCore`。不在生成段检查图元结构或尾长归零；登记或 Core 失败均解绑并释放，仍通知。
- [x] F097:M138 `HRESULT CMilPathGeometryDuce::RegisterNotifiers(Table)`（5466–5476）：只登记变换、传错。
- [x] F097:M139 `void CMilPathGeometryDuce::UnRegisterNotifiers()`（5478 起）：撤变换，释放自有 Figures 块并清指针、大小；F122/F123 手写留 Q64。
- [x] F097:M140 `HRESULT CMilSolidColorBrushDuce::ProcessUpdate(Table, const MILCMD_SOLIDCOLORBRUSH* pCmd)`（5491 起）：Opacity/Double→绝对 Transform→相对 Transform→Color/ColorResource。变换失败时 opacity 已写而 color 未写；无本地 alpha 钳制。
- [x] F097:M141 `HRESULT CMilSolidColorBrushDuce::RegisterNotifiers(Table)`（5607 起）：变换→相对变换→opacity→颜色，和解析次序不同，首错停。
- [x] F097:M142 `void CMilSolidColorBrushDuce::UnRegisterNotifiers()`（5621 起）：同登记次序撤四槽，F166/F167 手写留 Q88。

候选：沿 Q16 的 CombinedGeometry、Q40 的路径 ABI 与 `GeneratedBrushResources.cs` 入口比较验证位置、提交时点和实际消费；路径必须比较 Core 后的完整路径，不把生成段较少的检查当作入口已确认差异。10 生成定义、0 支持片；Q16 手写已审，转显式本体完成，Q64/Q88 部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。
