# M03/G/Q19 · DashStyle 紧凑组账

[物理 F036/F037](../../inventory/m03-resources/files-001.md#L47) ↔ [原队列](../../plans/m03-resources/queue-001.md#L29) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q19-expansion)。源码根为 `WpfGfx/core/resources/`；F036 `DashStyle.cpp:1–74`、F037 `DashStyle.h:1–62` 全读。下列 methodId 以 M03 为前缀。

## `CMilDashStyleDuce`（hand-written）

**创建、类型、释放**

- [x] F037:M007 `CMilDashStyleDuce(__in_ecount(1) CComposition*)`（33–35）：构造不消费 composition，不显式初始化数据；普通分配初值与 CLEAR 绑定，不把空构造当初始化。
- [x] F037:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（41–44）：只接受 `TYPE_DASHSTYLE`，纯查询。
- [x] F036:M001 `CMilDashStyleDuce::~CMilDashStyleDuce()`（28–31；F037:37 `virtual`）：委托生成解绑，释放数组、归零长度并解除动画通知；空数组跳过释放。析构自身无锁或设备调用。

**笔消费**

- [x] F036:M002 `HRESULT CMilDashStyleDuce::SetDashes(__inout_ecount(1) CPlainPen *pPen)`（44–71；F037:56–57）：笔为必需借用，断言而非 HRESULT 空值校验；有动画读当前值，否则读内联 offset；先以 float 写 offset，再把数组及字节数折算后的元素数传给 helper。`pen.cpp:87` 是消费点；不保留笔，不接管数组，无本地锁或设备动作。M02 `geometry_api.cpp:49–113` 对奇数安全倍增、转 float 并调用 `SetDashArray`，空数组不调用后者，临时数组在 cleanup 归还。转换分配/下游失败传播 HRESULT，已写 offset 不由本体回滚。

**分配职责**（F037:31 调用点；`MemUtils.h:230–235` 为共享本体，不重计）

- [x] F037:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：普通零填充。
- [x] F037:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：数组零填充分配。
- [x] F037:M003 `inline void __cdecl operator delete(void* pv)`：普通同堆释放。
- [x] F037:M004 `inline void __cdecl operator delete[](void* pv)`：数组同堆释放。
- [x] F037:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：写零后返原址，不分配；容量与合法存储由调用者保证。
- [x] F037:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位释放把首址交 `WPFFree(ProcessHeap, pv)`，不使用第二参数。普通/数组均走 WPF 清零分配包装，释放包装不替代析构；数组/定位重载实际发射、异常配置和堆 ABI 未证。

**同类外置定义，物理归 Q51/F097**（接缝已读；不迁移、不预分配 methodId、不计 Q19）：`marshal_generated.cpp:6826–6913` `HRESULT CMilDashStyleDuce::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_DASHSTYLE* pCmd, __in_bcount(cbPayload) LPCVOID pPayload, UINT cbPayload)`；`:6915–6925` `HRESULT CMilDashStyleDuce::RegisterNotifiers(__in_ecount(1) CMilSlaveHandleTable *pHandleTable)`；`:6927–6938` `void CMilDashStyleDuce::UnRegisterNotifiers()`。生成更新先解绑、再查动画与复制数组；失败再解绑，进入本体的路径均通知。Q19 局部类批完成；整类进度仍**部分**，直至原队列到 Q51 对账这些定义。

## 非类支持与局部闭环

- S01/F036：PCH、计量根及数组计量（22–26、33）、注释与空白；`resources.vcxproj:72` 登记源。S02/F037：`resources.h:96` 包含，计量声明、工厂友元、配对声明和 `m_data`（59）；布局定义归 Q20/F038。两片静态记录，实际配置/布局待证；无自由函数、模板或额外本地定义。
- 候选 `GeneratedDrawingResources.cs:112–128` 有动画当前值、托管数组和提交依赖；与原先解绑/失败清理不同，候选要求 payload 长度完全相等，原本体仅检查所需部分不超过余量，原外层分派仍待证。`SoftwareStrokeDashes.cs:5–42` 证 float 缩窄、奇数重复及 phase 消费，不能证明所有进入条件和笔状态一致。待证：原实际分派/长度、失败通知及状态、动画解绑、空数组/奇偶/下游失败的描边消费，及真实堆/布局。无 Confirmed 或 NotImplemented 新判定。
- **局部静态对账**：F036 2 个外置、F037 2 个内联及 6 个类宏键，各唯一；F037 对 F036 和 F097 的声明不重计；S01/S02 另列。新增 known/Reviewed 各 10，仅为当前物理范围。正式门未勾，四格 NotRun，Stage3GlobalLocked。
