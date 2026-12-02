# M03/B/Q88 · SolidColorBrush

[物理 F166/F167](../../inventory/m03-resources/files-003.md#L34) · [组任务](../../checklists/m03-resources/checklist-005.md#q88-expansion)。核实现至 72、头至 123；以下均归 `CMilSolidColorBrushDuce`。

### 颜色/透明度与实现（B01–B03）

- [x] F166:M001 `~CMilSolidColorBrushDuce()`（25–28）：析构委派生成解绑，缓存对象由本类成员持有。
- [x] F167:M007 `CMilSolidColorBrushDuce(CComposition* pComposition)`（31–35）：转基类构造后置 dirty。
- [x] F167:M008 `bool IsConstantOpaque()`（41–55）：只在两种动画指针都为空且基础 opacity 与 alpha 精确等于 1 时判真，不采样动画当前值。
- [x] F167:M009 `static HRESULT CreateFromColor(CMilSolidColorBrushDuce** ppSolidColorBrush, CComposition* pComposition, const MilColorF& color)`（62–83，独占 B02）：分配失败走 HRESULT，未写调用方输出；成功存色、设基础 opacity 为 1，AddRef 后交一份引用。
- [x] F166:M002 `HRESULT GetBrushRealizationInternal(const BrushContext* pBrushContext, CMILBrush** ppBrushRealizationNoRef)`（40–68，独占 B03）：先取有效 opacity，失败不更新缓存或输出；继而读取有效颜色，只乘 alpha，以该色更新成员缓存并返回借用指针，不读上下文。

### 类型与上下文（B04）

- [x] F167:M010 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（85–88）：本类型或基类判定。
- [x] F167:M011 `bool NeedsBounds(const BrushContext* pBrushContext) const`（90–95）：无条件 false。
- [x] F167:M012 `BOOL HasRealizationContextChanged(const BrushContext* pBrushContext) const`（110–116）：无条件 FALSE，与实现不消费上下文一致。

### 分配宏（B05–B06）

F167:29 是单一 `DECLARE_METERHEAP_CLEAR` 实例；按 [Q40 共享宏口径](q40-glyph-run-geometry-sink.md)计展开本体，不再计宏模板。

- [x] F167:M001 `void* operator new(size_t cb)`：计量进程堆单体零填充。
- [x] F167:M002 `void* operator new[](size_t cb)`：同堆数组零填充。
- [x] F167:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] F167:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] F167:M005 `void* operator new(size_t cb, void* pv)`：清提供的区间并返回原址。
- [x] F167:M006 `void operator delete(void* pv, void*)`：匹配定位构造失败的空释放，不接管该内存。

S01/F166：PCH、两项计量；S02/F167：计量 extern、友元、生成数据和缓存成员以及声明。析构与实现声明本地配对；更新及登记/撤销仅回连 [Q51/F097:M140–M142](q51-combined-path-solid.md)，不重审重计，数据布局留 Q20。共 14 手写定义、2 支持片，整类显式本体完成。候选需证明动画取值失败行为、alpha/opacity 次序、常量不透明判定及借用生命周期；此处不判实现等价。正式门未勾，四格 NotRun，Stage3GlobalLocked。
