# M06 L-platform：F133 平台适配整责

<a id="l-platform-review"></a>

[组](checklist-004.md#l-platform-task) · [原队列](../../plans/m06-effects/queue-002.md#L42) · [物理 F133](../../inventory/m06-effects/files-003.md#L56)。核 `core/fxjit/Platform/Platform.cpp:1–288`，只登记两类型在 F133 的定义；不重计公共头声明、外组内联或调用者。

## 当前编译会话

- [x] F133:M001 `void WarpPlatform::BeginCompile(CProgram* pProgram)` · 37–41：保存借用指针；不加锁、不判空或拒绝覆盖。
- [x] F133:M002 `void WarpPlatform::EndCompile()` · 52–56：清全局指针，不销毁对象、不解锁。
- [x] F133:M003 `CProgram* WarpPlatform::GetCurrentProgram()` · 68–72：读全局，不增引用，空态可返回空。
- [x] F133:M004 `CProgram* __STDCALL CJitterSupport::GetCurrentProgram()` · 84–88：同一全局的另一接口，调用约定按源码，实际 ABI 待证。

`Collector/jitteraccess.cpp:45–81` 提供调用边：进入先取得锁、创建成功后登记；退出取对象、清登记、销毁非空对象并释放锁。局部失败返回不能证明所有外层配对已验收；会话并发、销毁和失败收尾留 L-PLATFORM-NE01。

## 分配与释放适配

- [x] F133:M005 `HRESULT __STDCALL CJitterSupport::CodeAllocate(UINT32 cbSize, UINT8** ppAddress)` · 100–110：向输出写系统代码区分配结果，失败走项目 OOM 路径；不检查输出指针，注释中的对齐要求不是方法内检查。
- [x] F133:M006 `void __STDCALL CJitterSupport::CodeFree(void* pAddress)` · 120–124：委托系统释放，不传播返回状态。
- [x] F133:M007 `UINT8* __STDCALL CJitterSupport::MemoryAllocate(UINT32 cbSize, UINT32& cbActualSize)` · 134–154：进程堆分配，成功回报所请求大小，失败回报零并返回空，不作清零保证。
- [x] F133:M008 `void __STDCALL CJitterSupport::MemoryFree(void* pAddress)` · 164–168：委托同堆释放，无独立状态。
- [x] F133:M009 `void* WarpPlatform::AllocateMemory(size_t numBytes)` · 178–182：带独立跟踪标签的进程堆分配，直接返回结果。
- [x] F133:M010 `void WarpPlatform::FreeMemory(void* pAddress)` · 192–196：对应同堆释放，不作分配来源校验。

`Compiler/program.cpp:1475` 是代码区分配的可见消费者；不重审 JIT 生成器。代码区与普通堆不可互代；目标工具链、实际权限/对齐与配对寿命留 L-PLATFORM-NE02。

## 诊断与锁

- [x] F133:M011 `void WarpPlatform::TraceMessage(const unsigned short* pzTraceMessage)` · 206–215：`DBG` 时输出消息和换行，其他配置无动作，不返回状态。
- [x] F133:M012 `void WarpPlatform::AssertMessage(const unsigned short* pzCondition, const unsigned short* pzFile, unsigned nLine)` · 225–235：`DBG` 时触发固定断言文本，不转发三项上下文；否则为空体。
- [x] F133:M013 `WarpPlatform::LockHandle WarpPlatform::CreateLock()` · 238–257：先分配锁存储，再初始化；分配失败返回空，初始化失败的返回分支没有局部释放。是否触发及外部策略留 NE01。
- [x] F133:M014 `void WarpPlatform::DeleteLock(LockHandle h)` · 259–268：对非空句柄删除临界区后释放内存；不验证是否仍有持锁者。
- [x] F133:M015 `void WarpPlatform::AcquireLock(LockHandle h)` · 270–276：断言后调用系统进入，断言不构成空句柄恢复。
- [x] F133:M016 `void WarpPlatform::ReleaseLock(LockHandle h)` · 278–284：断言后调用系统离开，不在本体验证持锁线程或配对。

## 非方法与候选

F133:14–23 的 PCH、Windows 头、警告设置、全局程序指针及两个计量标签均是支持，不计新定义；F134 项与 F135/F136 回链 [L-build／L-pch](index.md#l-build-local)。公共声明见 `Public/JitterSupport.h:31–35`、`Public/warpplatform.h`；F133 无自由定义，只有两个诊断体内的显式 DBG 分支。候选根 `WpfGfxShape/Code/WpfGfxShape` 实查 `\bWarpPlatform\b|\bCJitterSupport\b|\bJitterAccess\b` 无匹配，不排除异名或外部路径，不判等价或未实现。

原 owner M06 L-platform：NE01 核会话与锁所有权、错误收尾及诊断配置；NE02 核同目标配置的平台 ABI、分配/释放绑定及 C5 实际候选消费。未验证实际产物或运行；静态 Reviewed 和登记定义各净增 16，F133 未展开本地定义差集为零，正式组门不勾。
