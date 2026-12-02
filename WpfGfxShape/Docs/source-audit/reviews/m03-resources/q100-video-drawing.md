# M03/V/Q100 · VideoDrawing

[物理 F190/F191](../../inventory/m03-resources/files-003.md#L58) · [组任务](../../checklists/m03-resources/checklist-005.md#q100-expansion)。实现至 50、头至 66；均属 `CMilVideoDrawingDuce`。

- [x] B01 F191:M007 `CMilVideoDrawingDuce(CComposition* pComposition)`（33–36）：仅转发绘图基类构造。
- [x] B01 F191:M008 `~CMilVideoDrawingDuce()`（38）：内联委派生成解绑。
- [x] B01 F191:M009 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（42–45）：本类型或绘图基类识别。
- [x] B02 F190:M001 `HRESULT Draw(CDrawingContext* pDrawingContext)`（26–47，独占）：上下文非空为断言；先应用渲染状态，再把播放器、基础矩形地址和矩形动画交给 DrawVideo，传播其 HRESULT。本体不采样矩形或取帧、不额外持有播放器引用；失败不撤先前状态应用。

F191:31 按 [Q40 CLEAR 口径](q40-glyph-run-geometry-sink.md)计本地实例：

- [x] B03 F191:M001 `void* operator new(size_t cb)`：计量进程堆单体零填充。
- [x] B03 F191:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] B03 F191:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] B03 F191:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] B04 F191:M005 `void* operator new(size_t cb, void* pv)`：清区间返址。
- [x] B04 F191:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放，不接管内存。

S01/F190：PCH、计量及绘图桥调用边界；S02/F191：extern、友元、声明和生成字段。三条外置声明回连 [Q51/F097:M178–M180](q51-pen-drawing-members.md)，不重审重计；布局归 Q20。10 定义、2 支持片，显式本体完成。候选仍须证明播放器/空帧、矩形动画及绘制失败消费；Q101、M01 和绘图上下文只作依赖，不扩审。正式门未勾，四格 NotRun，Stage3GlobalLocked。
