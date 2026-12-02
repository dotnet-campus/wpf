# M03/V/Q36 · GeometryDrawing 类组账

[物理 F068/F069](../../inventory/m03-resources/files-001.md#L79) · [队列](../../plans/m03-resources/queue-001.md#L46) · [组任务](../../checklists/m03-resources/checklist-002.md#q36-expansion)。全读 `GeometryDrawing.cpp:1–50`、`GeometryDrawing.h:1–66`。

- [x] F068:M001 `HRESULT CMilGeometryDrawingDuce::Draw(__in_ecount(1) CDrawingContext *pDrawingContext)`（26–48；F069:56–58）：断言有效上下文，先 ApplyRenderState，再借用 brush、pen、geometry 调 DrawGeometry 并转发 HRESULT；不接管引用。该下游在 `drawingcontext.cpp:886–933` 仅有 shape 时执行绘制，并把 BADNUMBER 转 S_OK；不是本类另做错误降级。
- [x] F069:M007 `CMilGeometryDrawingDuce(__in_ecount(1) CComposition* pComposition)`（33–36）：转交 Drawing 基类，无额外显式赋值。
- [x] F069:M008 `virtual ~CMilGeometryDrawingDuce()`（38）：调用生成解绑，不重计其定义。
- [x] F069:M009 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（42–45）：本类型或基类。

F069:31 CLEAR 实例，共享 `MemUtils.h:230–235` 不重计，实际配置待证：

- [x] F069:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：计量堆零填充。
- [x] F069:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F069:M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] F069:M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还数组。
- [x] F069:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零调用者区间，返原址。
- [x] F069:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造失败释放。

- S01/F068：PCH、计量及注释；S02/F069：计量 extern、友元、声明、生成字段，布局归 Q20/F038。无额外执行定义。
- 原 WpfGfx 限域类限定名搜索显示 F069:47–54 三条生成外置 `ProcessUpdate`、`RegisterNotifiers`、`UnRegisterNotifiers` 归 Q51/F097 `marshal_generated.cpp:7061,7157,7170`。组内不计，整类部分。
- 候选复用 [Q27 已核的遍历入口](q27-drawing-group.md)：`GeneratedDrawingInstructions.cs:34–38` 对 `GeneratedGeometryDrawingResource` 按 slots 发出 DrawGeometry 指令或空跳过，不证明相同的状态应用、fill/stroke 消费或 BADNUMBER 过滤。沿 Q34/Q66 及实际目标验证空资源组合、失败传播和描边状态；不判缺实现。
- 1 外置＋3 内联＋6 宏＝10 定义、2 支持片。正式门未勾，四格 NotRun，Stage3GlobalLocked。
