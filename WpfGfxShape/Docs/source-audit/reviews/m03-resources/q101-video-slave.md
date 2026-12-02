# M03/I/Q101 · VideoSlave

[物理 F192/F193](../../inventory/m03-resources/files-003.md#L60) · [组任务](../../checklists/m03-resources/checklist-005.md#q101-expansion)。实现至 300、头至 94，均属 `CMilSlaveVideo`。

- [x] B01 F192:M001 `CMilSlaveVideo(CComposition* pComposition)`（35–42）：保存 composition，两个接口置空，直通知关、采样时刻 -1。
- [x] B02 F192:M002 `~CMilSlaveVideo()`（49–65，独占）：先结束合成；有 provider 才依次撤 provider 资源登记及设备视频登记，最后释放 provider；不传播撤销 HRESULT。
- [x] B01 F192:M003 `bool NewFrame()`（75–89）：仅直通知打开才调度合成，返回该标志，不证明帧已显示。
- [x] B01 F192:M004 `void InvalidateLastCompositionSampleTime()`（91–98）：只重置采样时刻为 -1。
- [x] B03 F192:M005 `HRESULT BeginComposition(bool displaySetChanged, bool* pbFrameReady)`（113–159，独占）：先结束上轮，再取当前 renderer；有 renderer 时转发屏幕变更、同步通道标志及采样时刻。正常路径写 ready；内部失败可跳过该写入，清理断言但对外固定 S_OK，已取得的 renderer 留供结束路径释放。
- [x] B04 F192:M006 `HRESULT EndComposition()`（171–194，独占）：有当前 renderer 才委派，统一释放并清引用；内部失败只经断言、对外固定 S_OK。
- [x] B05 F192:M007 `HRESULT GetSurfaceRenderer(IAVSurfaceRenderer** ppSurfaceRenderer)`（196–208）：检查输出指针，通过 SetInterface 复制当前引用，可无 renderer。
- [x] B05 F192:M008 `HRESULT PrivateGetSurfaceRenderer(IAVSurfaceRenderer** ppSurfaceRenderer)`（215–237）：无 provider 则写空成功，有则转交所取引用；失败释放局部引用，不写输出。
- [x] B06 F192:M009 `HRESULT ProcessUpdate(CMilSlaveHandleTable* pHandleTable, const MILCMD_MEDIAPLAYER* pVideo)`（244–297，独占）：先写直通知标志，再检查携入的 media 并查询 provider。已有 provider 时只接受同一指针；初次先接管 provider，再登记设备与资源。失败不原位回滚已写标志、provider 或已完成登记，依析构清理；统一释放携入 media 引用及未转交的 provider。句柄表未用，命令入口与引用传输另证。
- [x] B01 F193:M007 `bool IsOfType(MIL_RESOURCE_TYPE type) const`（39–42）：只认 TYPE_MEDIAPLAYER。

F193:31 为 `DECLARE_METERHEAP_ALLOC` 单一调用，沿 [Q99 ALLOC 口径](q99-value-resource.md)：

- [x] B07 F193:M001 `void* operator new(size_t cb)`：计量进程堆分配，不请求清零。
- [x] B07 F193:M002 `void* operator new[](size_t cb)`：同堆数组分配，不请求清零。
- [x] B07 F193:M003 `void operator delete(void* pv)`：同堆释放单体。
- [x] B07 F193:M004 `void operator delete[](void* pv)`：同堆释放数组。
- [x] B08 F193:M005 `void* operator new(size_t cb, void* pv)`：直接返址，不清区间。
- [x] B08 F193:M006 `void operator delete(void* pv, void*)`：定位失败匹配释放，调用 WPFFree。

S01/F192：PCH 与计量；S02/F193：extern、接口前置、友元、配对声明和状态字段。无 Q51 回挂；M01 provider、合成调度器与 Q100 消费者仅作依赖。16 定义、2 支持片，显式本体完成。候选对照仍须证明通知模式、失败时 ready 输出契约，以及首次登记部分失败的实际清理。正式门未勾，四格 NotRun，Stage3GlobalLocked。
