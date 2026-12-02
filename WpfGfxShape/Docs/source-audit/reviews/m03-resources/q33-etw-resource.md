# M03/S/Q33 · ETW Resource 类组账

[物理 F062/F063](../../inventory/m03-resources/files-001.md#L73) · [原队列](../../plans/m03-resources/queue-001.md#L43) · [组任务](../../checklists/m03-resources/checklist-002.md#q33-expansion)。全读 `etwresource.cpp:1–93`、`etwresource.h:1–69`。键前缀 M03。

## 注册、更新和输出

- [x] F062:M001 `HRESULT CSlaveEtwEventResource::Initialize()`（30–37）：调用基类初始化而不取其返回值，AddRef composition，再登记 this，转发登记 HRESULT；不在本体回滚，待核工厂失败析构路径。
- [x] F062:M002 `CSlaveEtwEventResource::~CSlaveEtwEventResource()`（43–47）：先从 composition 移除再释放 composition；`composition.cpp:1170–1201` 的登记表不在此 AddRef，移除容许未登记项。
- [x] F062:M003 `HRESULT CSlaveEtwEventResource::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable *pHandleTable, __in_ecount(1) const MILCMD_ETWEVENTRESOURCE* pCmd)`（53–71）：每次覆盖 ID，非零才置待输出，零不清标志。非零更新后、输出前再收零可使下次输出使用零 ID；未使用 handle table，返回 S_OK，解包不归本体。
- [x] F062:M004 `VOID CSlaveEtwEventResource::OutputEvent()`（77–90）：待输出才调用 `EventWriteWClientUceResponse` 并清标志，不据写入结果重试；`composition.cpp:2073–2089` 在 flush 中逐项调用，不等同 ETW 实际已采集。
- [x] F063:M007 `CSlaveEtwEventResource(__in_ecount(1) CComposition* pComposition)`（30–33）：保存指针，构造本体不 AddRef；标志和 ID 无显式初始化，普通分配由 CLEAR 清零。
- [x] F063:M008 `__override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（43–46）：仅匹配 TYPE_ETWEVENTRESOURCE。

F063:28 CLEAR 实例，`MemUtils.h:230–235` 共享定义不重计：

- [x] F063:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`：计量堆零填充。
- [x] F063:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆零填充数组。
- [x] F063:M003 `inline void __cdecl operator delete(void* pv)`：同堆归还。
- [x] F063:M004 `inline void __cdecl operator delete[](void* pv)`：同堆归还数组。
- [x] F063:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：清零给定区间，返原址。
- [x] F063:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配定位构造失败释放。

## 支持和待证

- S01/F062：PCH、计量、ETW 落点引用；S02/F063：计量 extern、友元、声明、状态字段。实际 ETW provider/配置归支持待证，不在此计生成写入器；原 WpfGfx 限域搜 `CSlaveEtwEventResource::` 无其他本类方法定义，无 Q51 待挂。
- 候选限 `WpfGfxShape/Code` 搜 `EtwEventResource|WClientUceResponse`：仅见 `GeneratedProtocol.cs:41,210` 命令和类型，以及 `GeneratedValueResources.cs:319` 通用资源工厂；这些不是更新、flush 或 provider 的证据。不判缺实现，沿 Q70 和实际目标继续验证 provider、更新合并（非零→零）、flush 次序及登记失败引用余额。
- 4 外置＋2 内联＋6 宏＝12 定义、2 支持片。显式本体静态对账闭合；正式门未勾，四格 NotRun，Stage3GlobalLocked。
