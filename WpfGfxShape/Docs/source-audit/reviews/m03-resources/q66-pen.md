# M03/G/Q66 · Pen

[物理 F126/F127](../../inventory/m03-resources/files-002.md#L63) · [组任务](../../checklists/m03-resources/checklist-004.md#q66-expansion)。全读 `pen.cpp:1–110`、`pen.h:1–101`。

- [x] F126:M001 `CMilPenDuce::~CMilPenDuce()`（25–28）：调用已审生成解绑。
- [x] F126:M002 `HRESULT CMilPenDuce::GetPen(__deref_out_ecount(1) CMilPenRealization **ppRealization)`（42–109）：先清输出，dirty 才重置实现、写帽/join/miter、按动画优先取厚度并窄化，按 DashStyle 设置或用 Solid。dash 失败可留部分 pen 状态但输出仍空、dirty 未清；成功发布借用成员并清 dirty，非 dirty 直接复用。
- [x] F127:M001 `CMilPenRealization::CMilPenRealization()`（26–29）：以 Reset 初始化空借用槽。
- [x] F127:M002 `CPlainPen *CMilPenRealization::GetPlainPen()`（31）：借出 pen。
- [x] F127:M003 `CMilSlaveResource *CMilPenRealization::GetBrush()`（32）：借出 brush。
- [x] F127:M004 `void CMilPenRealization::Reset()`（35–39）：两槽清空，不释放引用。
- [x] F127:M005 `void CMilPenRealization::SetPlainPen(CPlainPen *pPen)`（41）：只存指针。
- [x] F127:M006 `void CMilPenRealization::SetBrush(CMilSlaveResource *pBrush)`（42）：只存指针。
- [x] F127:M007 `void* CMilPenDuce::operator new(size_t cb)`（55）：CLEAR 同堆零填充。
- [x] F127:M008 `void* CMilPenDuce::operator new[](size_t cb)`（55）：同堆零填充数组。
- [x] F127:M009 `void CMilPenDuce::operator delete(void* pv)`（55）：同堆释放。
- [x] F127:M010 `void CMilPenDuce::operator delete[](void* pv)`（55）：同堆数组释放。
- [x] F127:M011 `void* CMilPenDuce::operator new(size_t cb, void* pv)`（55）：清指定区间返原址。
- [x] F127:M012 `void CMilPenDuce::operator delete(void* pv, void*)`（55）：定位失败匹配释放；完整宏限定见 Q40。
- [x] F127:M013 `CMilPenDuce::CMilPenDuce(__in_ecount(1) CComposition*)`（57–60）：置 dirty，不存 composition。
- [x] F127:M014 `__override virtual bool CMilPenDuce::IsOfType(MIL_RESOURCE_TYPE type) const`（66–69）：仅 Pen。
- [x] F127:M015 `override BOOL CMilPenDuce::OnChanged(CMilSlaveResource *pSender, NotificationEventArgs::Flags e)`（86–93）：置 dirty 并返回 TRUE，不区分发件者/标志。

S01/F126：PCH 与三项计量（含 CMilPenData，非执行定义）；S02/F127：声明、友元和状态/生成数据字段。回接 [Q51 M166–M168](q51-pen-drawing-members.md)，不重审重计。候选沿 `GeneratedDrawingResources.cs:130` 及 Q19/M04，待核动画厚度、失败重试、缓存视图寿命及描边消费。17 本地定义（Pen 11、Realization 6）、2 支持片，两类显式本体完成。正式门未勾，四格 NotRun，Stage3GlobalLocked。
