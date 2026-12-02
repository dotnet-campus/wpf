# M03/I/Q28 · DrawingImage 类组账

[物理 F052/F053](../../inventory/m03-resources/files-001.md#L63) ↔ [队列](../../plans/m03-resources/queue-001.md#L38) ↔ [组任务](../../checklists/m03-resources/checklist-002.md#q28-expansion)。承接已核读的 `drawingimage.cpp:1–69`、`drawingimage.h:1–74`；原类 `CMilDrawingImageDuce` 整类部分，键前缀 M03。

## F052 · 边界与绘制

- [x] M001 `__override HRESULT CMilDrawingImageDuce::GetBounds(__in_ecount_opt(1) CContentBounder* pBounder, __out_ecount(1) CMilRectF *prcBounds)`（28–45；F053:44–47）：输出指针有断言，`CHECKPTRARG` 拒绝空 bounder（虽标 opt）；借用 drawing 调 bounder 并传播 HRESULT；自身不为无 drawing 特判或承诺失败时清空输出。
- [x] M002 `__override HRESULT CMilDrawingImageDuce::Draw(__in_ecount(1) CDrawingContext *pDC, MilBitmapWrapMode::Enum wrapMode)`（56–68；F053:39–42）：忽略 wrapMode，drawing 非空是断言前提，直接虚派发至 drawing 并传播 HRESULT；不转移所有权。调用方须维持引用及前置条件。

## F053 · 状态和寿命

- [x] M007 `CMilDrawingImageDuce(__in_ecount(1) CComposition* pComposition)`（25）：空本体、不使用 composition，普通分配依赖 CLEAR。
- [x] M008 `virtual ~CMilDrawingImageDuce()`（26–30）：调用生成解绑；不在本批重计其定义。
- [x] M009 `__override virtual bool HasContent() const`（34–37）：只判 drawing 指针；非空不保证正面积或可绘制。
- [x] M010 `__override virtual HRESULT GetResolution(__out_ecount(1) double *dDpiX, __out_ecount(1) double *dDpiY) const`（49–57）：两轴固定 96，返回 S_OK；输出地址有效为前置条件。
- [x] M011 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（59–62）：本类类型或 ImageSource 基类。

F053:23 CLEAR 实例，共享 `MemUtils.h:230–235` 不重计，实际数组及定位构造异常路径待证：

- [x] M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：同堆零填充。
- [x] M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] M003 `inline void __cdecl operator delete(void* pv)`：归还计量堆。
- [x] M004 `inline void __cdecl operator delete[](void* pv)`：数组归还计量堆。
- [x] M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零调用方区间并返回原址。
- [x] M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造失败，同堆释放。

## 支持、生成与验收待证

- S01/F052：12 PCH、14–16 计量及注释；S02/F053：14 extern 计量、友元、声明及 `_Data` 占位，布局归 Q20/F038；无额外自由函数/类型。实际构建绑定和布局待证。
- 原 WpfGfx 类限定名搜索除 F052 外只见 Q51/F097 `marshal_generated.cpp:3955 ProcessUpdate、4011 RegisterNotifiers、4022 UnRegisterNotifiers`，回接 F053:64–70，三者不计。
- 候选搜索限 `WpfGfxShape/Code` 中 `DrawingImage`：`GeneratedDrawingImageResource.cs:27–51` 验证四字节引用并提交依赖，终结时清引用；`GeneratedImageContentBounds.cs:121–143` 解析 drawing 指令，过滤空边界再累积目标矩形；`GeneratedVisualRenderer.cs:899` 为消费候选。原生是借用 bounder/虚调，不能据候选定位认定等价；待对照空引用、非零原点、失败传播、96 DPI/换算及生命周期。
- 2 外置＋5 内联＋6 宏＝13 个定义，2 个支持片；不增 Confirmed/NotImplemented。正式门未勾，四格 NotRun，Stage3GlobalLocked。
