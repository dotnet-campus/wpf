# M03/I/Q24 · DoubleBufferedBitmap 类组账

[物理 F045/F046](../../inventory/m03-resources/files-001.md#L56) ↔ [原队列](../../plans/m03-resources/queue-001.md#L34) ↔ [任务](../../checklists/m03-resources/checklist-002.md#q24-expansion)。`doublebufferedbitmapres.cpp:1–323`、`.h:1–94` 全读；键前缀 M03。

## `CMilSlaveDoubleBufferedBitmap`（手写；整类已完成静态对账）

**寿命与查询**

- [x] F045:M001 `CMilSlaveDoubleBufferedBitmap::CMilSlaveDoubleBufferedBitmap(__in CComposition* comp)`（20–25；F046:28）：显式置空 bitmap，不消费 comp，不初始化 `m_useBackBuffer`；已登记读路径先判 bitmap 非空，成功更新设置选择位。
- [x] F045:M002 `CMilSlaveDoubleBufferedBitmap::~CMilSlaveDoubleBufferedBitmap()`（27–32；F046:30 virtual）：先归还持有接口再调用空解绑，无本地设备操作。
- [x] F046:M007 `override virtual bool HasContent() const`（38–41）：只查 bitmap 指针；F046:M008 `override virtual bool IsOfType(MIL_RESOURCE_TYPE type) const`（66–69）：本类型或基类。无引用变动。
- [x] F045:M009 `HRESULT CMilSlaveDoubleBufferedBitmap::RegisterNotifiers(CMilSlaveHandleTable *pHandleTable)`（299–306；F046:71 `STDMETHOD`）：无子项，固定 S_OK，不用表。F045:M010 `void CMilSlaveDoubleBufferedBitmap::UnRegisterNotifiers()`（318–321；F046:73 override virtual）：空体，不释放 bitmap。

**读取、绘制与元数据**

- [x] F045:M003 `HRESULT CMilSlaveDoubleBufferedBitmap::Draw(__in_ecount(1) CDrawingContext *pDC, __in MilBitmapWrapMode::Enum wrapMode)`（44–60；F046:43–46）：借用 this 委托 DrawBitmap，转发 wrap 及 HRESULT，无本地引用或绘制。
- [x] F045:M004 `HRESULT CMilSlaveDoubleBufferedBitmap::GetBounds(__in_ecount_opt(1) CContentBounder *pBounder, __out_ecount(1) CMilRectF *prcBounds)`（73–100；F046:48–51）：空对象写空矩形并成功；非空只取前缓冲、转发 bounds 结果，cleanup 放引用，忽略 bounder/选择位。
- [x] F045:M005 `HRESULT CMilSlaveDoubleBufferedBitmap::GetResolution(__out_ecount(1) double *dDpiX, __out_ecount(1) double *dDpiY) const`（112–136；F046:53–56）：空对象 `WGXERR_NOTINITIALIZED`，未写 DPI；否则取前缓冲查询并归还引用，底层失败传播。
- [x] F045:M006 `HRESULT CMilSlaveDoubleBufferedBitmap::GetBitmapSource(__deref_out_ecount_opt(1) IWGXBitmapSource **ppIWGXBitmapSource)`（147–173；F046:58–60）：空对象写 NULL；非空根据选择位取可能转换的后缓冲或前缓冲，向调用者交出返回接口；本体返回 S_OK，输出槽不可省。实际格式转换和取得引用的下游归软件 bitmap owner。

**协议更新与复制**

- [x] F045:M007 `HRESULT CMilSlaveDoubleBufferedBitmap::ProcessUpdate(__in_ecount(1) CMilSlaveHandleTable* pHandleTable, __in_ecount(1) const MILCMD_DOUBLEBUFFEREDBITMAP* pCmd)`（187–236；F046:79–82）：零指针在改槽前拒绝，仍走空解绑与通知；非零先释放旧接口，再接管传输引用（本地不 AddRef），设置选择位并调空登记，进入本体各返回路径均通知。
- [x] F045:M008 `HRESULT CMilSlaveDoubleBufferedBitmap::ProcessCopyForward(__in_ecount(1) CMilSlaveHandleTable const *pHandleTable, __in_ecount(1) const MILCMD_DOUBLEBUFFEREDBITMAP_COPYFORWARD* pCmd)`（250–287；F046:84–87）：无对象 NOTINITIALIZED、使用后缓冲 E_FAIL；否则复制脏区并仅在成功后通知。进入本体所有退出路径尝试 SetEvent 再 CloseHandle；不推定包进入前的拒绝也处理句柄。锁、复制和设备行为在下游。

**分配**（F046:26；共享 `MemUtils.h:222–227` 不重计）

- [x] F046:M001 `__allocator inline __bcount(cb) void* __cdecl operator new(size_t cb)`；F046:M002 `__allocator inline __bcount(cb) void* __cdecl operator new[](size_t cb)`：同堆分配不承诺清零。
- [x] F046:M003 `inline void __cdecl operator delete(void* pv)`；F046:M004 `inline void __cdecl operator delete[](void* pv)`：同堆释放，不替代析构。
- [x] F046:M005 `inline __bcount(cb) void* __cdecl operator new(size_t cb, __bcount(cb) void* pv)`：返原址，不写；F046:M006 `inline void __cdecl operator delete(void* pv, void*)`：匹配清理把首址交堆，实际重载、异常配置与 ABI 待证。

## 归属、支持与待证

- S01/F045：PCH:13、计量:15、注释与间隔，`resources.vcxproj:76` 登记。S02/F046：`resources.h:153` 包含，前置/友元、`STDMETHOD` 声明和字段配对；无自由函数、模板或条件定义。类限定名在原 WpfGfx 仅命中 F045 十个定义；无待回挂的生成本体，候选和原包分派不入类。
- C6 `GeneratedDoubleBufferedBitmapResource.cs:23–82` 候选按 slot pin/retire 管理，零输入提前返回而不走原本体通知；候选有效复制包 finally 处理事件。待证：真实包入口及架构句柄、借用/活动租约与替换顺序、转换/复制和通知消费者，不推等价或缺实现。
- **局部闭环**：10 外置、2 内联、6 类宏键唯一；两支持片另列。新增 known/Reviewed 各 18；正式门未勾，四格 NotRun，Stage3GlobalLocked。
