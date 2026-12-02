# M03/V/Q39 · GlyphRunDrawing 类组账

[物理 F074/F075](../../inventory/m03-resources/files-002.md#L11) · [队列](../../plans/m03-resources/queue-002.md#L10) · [组任务](../../checklists/m03-resources/checklist-002.md#q39-expansion)。全读 `GlyphRunDrawing.cpp:1–58`、`GlyphRunDrawing.h:1–75`。

- [x] F074:M001 `HRESULT CMilGlyphRunDrawingDuce::Draw(__in_ecount(1) CDrawingContext *pDrawingContext)`（35–56）：断言上下文有效，先应用渲染状态，再借用 foreground brush/glyph run 交给 `DrawGlyphRun`（`drawingcontext.cpp:1900`），透传 HRESULT；本体不检查资源是否为空、不转移引用。
- [x] F075:M007 `CMilGlyphRunDrawingDuce(__in_ecount(1) CComposition* pComposition)`（42–45）：转发 Drawing 基类，无其他显式赋值。
- [x] F075:M008 `virtual ~CMilGlyphRunDrawingDuce()`（47）：调用生成解绑，不重计解绑本体。
- [x] F075:M009 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（51–54）：本类型或 Drawing 基类。

F075:40 CLEAR，沿用 [Q36](q36-geometry-drawing.md) 分配合同；共享宏本体不重计：

- [x] F075:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：同堆零填充分配。
- [x] F075:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F075:M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] F075:M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还数组。
- [x] F075:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零给定区间，返回原址。
- [x] F075:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造失败释放。

- S01/F074：PCH、计量；S02/F075：计量 extern、友元、声明及字段，布局归 Q20/F038。原 WpfGfx 类限定名搜索另见 Q51/F097 `marshal_generated.cpp:7177 ProcessUpdate、7253 RegisterNotifiers、7265 UnRegisterNotifiers`；仅回挂，不计。
- 候选复用 [Q27](q27-drawing-group.md) 所读 `GeneratedDrawingInstructions.cs:40–44`：空 slots 不发指令，否则按 glyph/brush 顺序组装。未证目标状态应用、空依赖时原生对照、字体缓存和实际绘制，留 Q41/M07 与目标消费者核对。
- 1 外置＋3 内联＋6 宏＝10 定义、2 支持片；整类部分。正式门未勾，四格 NotRun，Stage3GlobalLocked。
