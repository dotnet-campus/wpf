# M03/V/Q45 · ImageDrawing

[物理 F086/F087](../../inventory/m03-resources/files-002.md#L23) · [队列](../../plans/m03-resources/queue-002.md#L16) · [组任务](../../checklists/m03-resources/checklist-003.md#q45-expansion)。全读 `ImageDrawing.cpp:1–50`、`.h:1–66`，沿 Q36/Q39 同合同计键。

- [x] F086:M001 `HRESULT CMilImageDrawingDuce::Draw(__in_ecount(1) CDrawingContext *pDrawingContext)`（26–48）：断言上下文，应用渲染状态后将借用源、矩形基值地址及可空动画转给 `DrawImage`（`drawingcontext.cpp:1302`），传播 HRESULT。不自行求现值或持有额外引用。
- [x] F087:M007 `CMilImageDrawingDuce(__in_ecount(1) CComposition* pComposition)`（33–36）：仅构造 Drawing 基类。
- [x] F087:M008 `virtual ~CMilImageDrawingDuce()`（38）：生成解绑，不重计其本体。
- [x] F087:M009 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（42–45）：本类或基类。

F087:31 CLEAR，沿 Q36 共用模板：

- [x] F087:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：同堆零填充。
- [x] F087:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F087:M003 `inline void __cdecl operator delete(void* pv)`：同堆释放。
- [x] F087:M004 `inline void __cdecl operator delete[](void* pv)`：同堆数组释放。
- [x] F087:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清给定区间，返原址。
- [x] F087:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造失败释放。

S01/F086：PCH、计量；S02/F087：计量 extern、友元、字段、声明，布局归 Q20。类限定名搜索定位生成 `marshal_generated.cpp:7271 ProcessUpdate、7347 RegisterNotifiers、7359 UnRegisterNotifiers`，留 Q51/F097。本类不与 Drawing 纯虚或生成本体重计。

候选复用 Q27 所读 `GeneratedDrawingInstructions.cs:46–52`：无 slots 跳过，否则取动画或基值并发 DrawImage 指令。待沿 Q47 与实际渲染消费核空源、动画矩形、渲染状态及 HRESULT，不由候选定位断定等价。

本地 1 外置＋3 内联＋6 宏＝10 定义、2 支持片，整类部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。
