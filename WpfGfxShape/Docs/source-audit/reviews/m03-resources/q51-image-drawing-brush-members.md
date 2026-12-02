# M03/S/Q51 · ImageBrush 与 DrawingBrush 生成成员

[归属与续接](q51-generated-member-map.md)。核 F097:6083–6464，`Table` 表示 `__in_ecount(1) CMilSlaveHandleTable* pHandleTable`。共同读取顺序：先撤旧，写 opacity/查 Double 动画、查绝对与相对 Transform，写 viewport/viewbox units 和对应矩形基值并查各 Rect 动画，再写 stretch/tile/alignment/caching 和缓存阈值，最后查源。句柄可空，非法非零为 MALFORMEDPACKET；失败再撤且仍通知，不恢复旧基值/依赖，也不在此检验枚举或实现瓦片。

- [x] F097:M149 `HRESULT CMilImageBrushDuce::ProcessUpdate(Table, const MILCMD_IMAGEBRUSH* pCmd)`（6083–6246）：尾槽 `hImageSource` 查 TYPE_IMAGESOURCE；非法源时公共字段已写，源不会登记。
- [x] F097:M150 `HRESULT CMilImageBrushDuce::RegisterNotifiers(Table)`（6248–6262）：变换→相对变换→ImageSource→opacity→viewport→viewbox，首错停止。
- [x] F097:M151 `void CMilImageBrushDuce::UnRegisterNotifiers()`（6264–6272）：同登记次序撤六槽；[Q44 手写](q44-image-brush.md)已审。
- [x] F097:M152 `HRESULT CMilDrawingBrushDuce::ProcessUpdate(Table, const MILCMD_DRAWINGBRUSH* pCmd)`（6274–6437）：尾槽 `hDrawing` 查 TYPE_DRAWING，不能用图像源类别；其他字段顺序同上，不在此求 Drawing bounds。
- [x] F097:M153 `HRESULT CMilDrawingBrushDuce::RegisterNotifiers(Table)`（6439–6453）：变换→相对变换→Drawing→opacity→viewport→viewbox，首错停止。
- [x] F097:M154 `void CMilDrawingBrushDuce::UnRegisterNotifiers()`（6455–6463）：按同序撤六槽；[Q26 手写](q26-drawing-brush.md)已审。

候选 `GeneratedBrushResources.cs:224 起` 检查 140 字节、七个枚举、带各派生源谓词的依赖，并在提交前完成查找。与原生先撤、部分写入的行为不同；实际引用/通知和渲染回落待完整链证据。6 生成定义、0 支持片，Q44/Q26 显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
