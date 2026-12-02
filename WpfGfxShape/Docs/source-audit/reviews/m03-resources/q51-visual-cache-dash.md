# M03/S/Q51 · VisualBrush、BitmapCacheBrush、DashStyle

[归属与续接](q51-generated-member-map.md)。F097:6465–6939。`Table` = 带 `__in_ecount(1)` 的 `CMilSlaveHandleTable* pHandleTable`；命令参数为同注解的 const 指针。共同撤旧、失败再撤、成功与失败均通知；非法非零句柄报 MALFORMEDPACKET，不恢复旧基值。

- [x] F097:M155 `HRESULT CMilVisualBrushDuce::ProcessUpdate(Table, const MILCMD_VISUALBRUSH* pCmd)`（6465 起）：与 Image/DrawingBrush 共同读取 opacity、两变换、viewport/viewbox 动画与铺放/缓存字段；末槽为可空 TYPE_VISUAL，非法时此前字段已写。
- [x] F097:M156 `HRESULT CMilVisualBrushDuce::RegisterNotifiers(Table)`（6630 起）：两变换→Visual→opacity→viewport→viewbox，首错停。
- [x] F097:M157 `void CMilVisualBrushDuce::UnRegisterNotifiers()`（6646 起）：同序撤六槽。
- [x] F097:M158 `CMilSlaveResource* CMilVisualBrushDuce::GetResource()`（6656 起）：借出 this。F200/F201 手写另归 Q105。
- [x] F097:M159 `HRESULT CMilBitmapCacheBrushDuce::GeneratedProcessUpdate(Table, const MILCMD_BITMAPCACHEBRUSH* pCmd)`（6661–6795）：先写 opacity 并解析 Double 动画和两变换，再查可空 BitmapCache/内部 Visual。缓存配对及失败处理须看 [Q04 手写入口](q04-bitmap-cache-brush.md)，本生成段不执行配对。
- [x] F097:M160 `HRESULT CMilBitmapCacheBrushDuce::RegisterNotifiers(Table)`（6797–6810）：两变换→BitmapCache→内部目标→opacity，首错停。
- [x] F097:M161 `void CMilBitmapCacheBrushDuce::UnRegisterNotifiers()`（6812–6819）：同序撤五槽，不等同手写缓存解绑。
- [x] F097:M162 `CMilSlaveResource* CMilBitmapCacheBrushDuce::GetResource()`（6821–6824）：借出 this，不加引用；Q04 手写本体已审。
- [x] F097:M163 `HRESULT CMilDashStyleDuce::ProcessUpdate(Table, const MILCMD_DASHSTYLE* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`（6826 起）：写 offset 并查可空 Double 动画；非零 DashesSize 须不越余长且整 DOUBLE，才分配复制；无尾长耗尽或 dash 数值校验。
- [x] F097:M164 `HRESULT CMilDashStyleDuce::RegisterNotifiers(Table)`（6915 起）：仅 offset 动画。
- [x] F097:M165 `void CMilDashStyleDuce::UnRegisterNotifiers()`（6927 起）：先释放自有 dash 块，清指针/大小，再撤 offset。回接 [Q19 手写](q19-dash-style.md)。

候选 `GeneratedBrushResources.cs:224 起、251–255`：VisualBrush 使用共用校验后提交路径；缓存画刷需比较手写 wrapper 与实际缓存消费，不仅比较生成入口。DashStyle 候选见 `GeneratedDrawingResources.cs:112`，尾长及失败余额待证。11 定义、0 支持片，Q04/Q19 显式本体完成，Q105 部分。四格 NotRun，Stage3GlobalLocked。
