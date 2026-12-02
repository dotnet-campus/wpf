# M03/S/Q51 · 笔与单体绘制资源

[归属及续接](q51-generated-member-map.md)。核 F097:6940–7458。`Table` 为带 SAL 的 `CMilSlaveHandleTable* pHandleTable`。共用先撤旧、非零查错报 MALFORMEDPACKET、失败再撤且仍通知，不回滚已写基值。各命令 pCmd 为 `__in_ecount(1)` const 指针。

- [x] F097:M166 `HRESULT CMilPenDuce::ProcessUpdate(Table, const MILCMD_PEN* pCmd)`（6940）：可空 Brush→厚度基值及 Double 动画→首末帽、dash 帽、join、miter→可空 DashStyle。不校验枚举或钳厚度，尾槽错误时上述标量已写。
- [x] F097:M167 `HRESULT CMilPenDuce::RegisterNotifiers(Table)`（7041）：Brush→DashStyle→厚度动画，首错停止。
- [x] F097:M168 `void CMilPenDuce::UnRegisterNotifiers()`（7054）：同序撤三槽；手写待 Q66/F126–F127。
- [x] F097:M169 `HRESULT CMilGeometryDrawingDuce::ProcessUpdate(Table, const MILCMD_GEOMETRYDRAWING* pCmd)`（7061）：可空 Brush→Pen→Geometry，前错即停，无标量或绘制。
- [x] F097:M170 `HRESULT CMilGeometryDrawingDuce::RegisterNotifiers(Table)`（7157）：同序登记三槽。
- [x] F097:M171 `void CMilGeometryDrawingDuce::UnRegisterNotifiers()`（7170）：同序撤三槽；[Q36 手写](q36-geometry-drawing.md)已审。
- [x] F097:M172 `HRESULT CMilGlyphRunDrawingDuce::ProcessUpdate(Table, const MILCMD_GLYPHRUNDRAWING* pCmd)`（7177）：可空 GlyphRun→foreground Brush；仅依赖替换，非 glyph 创建。
- [x] F097:M173 `HRESULT CMilGlyphRunDrawingDuce::RegisterNotifiers(Table)`（7253）：GlyphRun→Brush，首错停。
- [x] F097:M174 `void CMilGlyphRunDrawingDuce::UnRegisterNotifiers()`（7265）：同序撤两槽；[Q39 手写](q39-glyph-run-drawing.md)已审。
- [x] F097:M175 `HRESULT CMilImageDrawingDuce::ProcessUpdate(Table, const MILCMD_IMAGEDRAWING* pCmd)`（7271）：查可空 ImageSource 后才写 Rect，再查可空 Rect 动画；动画非法时 Rect 已写，源非法时 Rect 未写。
- [x] F097:M176 `HRESULT CMilImageDrawingDuce::RegisterNotifiers(Table)`（7347）：ImageSource→Rect 动画。
- [x] F097:M177 `void CMilImageDrawingDuce::UnRegisterNotifiers()`（7359）：同序撤两槽；[Q45 手写](q45-image-drawing.md)已审。
- [x] F097:M178 `HRESULT CMilVideoDrawingDuce::ProcessUpdate(Table, const MILCMD_VIDEODRAWING* pCmd)`（7365）：与 ImageDrawing 同形，但首槽为可空 TYPE_MEDIAPLAYER，不是图像源；随后 Rect 与对应动画，错误不触发视频 Draw。
- [x] F097:M179 `HRESULT CMilVideoDrawingDuce::RegisterNotifiers(Table)`（7441）：Player→Rect 动画，首错停。
- [x] F097:M180 `void CMilVideoDrawingDuce::UnRegisterNotifiers()`（7453 起）：同序撤两槽，F190/F191 手写待 Q100。

候选 `GeneratedDrawingResources.cs:130,172–200` 是各状态更新入口；继续沿 Q27 的指令消费核空引用、动画和失败通知，不以候选找到类型证明等价。15 定义、0 支持片，Q36/Q39/Q45 显式本体完成、Q66/Q100 部分。四格 NotRun，Stage3GlobalLocked。
