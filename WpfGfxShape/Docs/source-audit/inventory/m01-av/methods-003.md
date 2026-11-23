# M01 方法分页003：D03 StateThread

[类型/宏及配置证据](types-003.md) · [全部独立签名框](../../checklists/m01-av/methods-d03.md) · [唯一进度及续接](../../reviews/m01-av/index.md) · [前页](methods-002.md)

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；C=`WpfGfxShape/Code/WpfGfxShape/`。
F060=S+StateThread.cpp:1–939；F061=S+StateThread.h:1–229，全文核读。以下cpp/h均指这两个文件。
E=C+Core/Av/StateThread.cs:1–171，全文；P=C+Core/Av/MediaEventProxy.cs:40–155仅作提交/处置映射反证（B038实际补读40–84）。
声明定义合并，F060-M001–M024按定义顺序，F061-M001–M012按宏调用点及展开顺序；不改D01/D02编号。
已知定义36=具名24+宏inline12，另仅声明5。完整配置/生成分母Unknown，模块MethodInventoryIncomplete。
下表全为SourceLocated，分支default（原两文件无显式#if），x86/x64/托管均NotRun；default不等于所有配置。映射为静态定位线索，不是等价结论。

## 显式定义

| methodId（M01-前缀） | 完整原签名 | cpp定义；h声明 | 候选实际符号/证据 | mapping | review/finding |
|---|---|---|---|---|---|
| F060-M001 | CStateThreadItem::CStateThreadItem(void) | 37–42；40–42 | E:9–12接口无构造；E:14唯一所有权说明；P:110 EventItem主构造非同合同 | UnmappedNeedsEvidence | Reviewed / Issue I003；[B025](../../reviews/m01-av/M01-B025.md) |
| F060-M002 | CStateThreadItem::~CStateThreadItem(void) | 44–49；44–46 | E:9 IDisposable、E:156–157/164调用Dispose；P:135–146派生处置非空基析构 | UnmappedNeedsEvidence | Reviewed / Issue I003；[B026](../../reviews/m01-av/M01-B026.md) |
| F060-M003 | HRESULT CStateThreadItem::Init(void) | 51–58；48–51 | E:9–12无Init；P:110主构造非独立基初始化；原wmpstateengine.cpp:1399调用空成功基体 | UnmappedNeedsEvidence | Reviewed / Issue I003；[B027](../../reviews/m01-av/M01-B027.md) |
| F060-M004 | virtual void CStateThreadItem::Cancel(void) | 70–76；53–57 | E:156–157/164正常及退出Dispose；P:114–118入口失效非独立Cancel；原cpp:529–553锁外Cancel后独立Release | NeedsEvidence | Reviewed / Issue I003；[B028](../../reviews/m01-av/M01-B028.md) |
| F060-M005 | virtual bool CStateThreadItem::IsAnOwner(__in IUnknown *pIUnknown) | 88–96；59–63 | E:9–12无owner筛选；P:110–146入口失效非IUnknown身份查询 | UnmappedNeedsEvidence | Reviewed / Issue I003；[B029](../../reviews/m01-av/M01-B029.md) |
| F060-M006 | static HRESULT CStateThread::Initialize(void) | 101–115；92–96 | E:17、19锁字段及33–72延迟Acquire非DLL双锁Init；支持门待证 | NeedsEvidence | Reviewed / NoneRecorded；[B030](../../reviews/m01-av/M01-B030.md) |
| F060-M007 | static void CStateThread::FinalShutdown(void) | 128–156；98–102 | E:109–114清槽锁外Release；88–107归零/Join；关闭接入待证 | CandidateMapped | Reviewed / Issue I003；[B031](../../reviews/m01-av/M01-B031.md) |
| F060-M008 | static HRESULT CStateThread::CreateApartmentThread(__deref_out CStateThread **ppStateThread) | 168–184；104–108 | E:14事件分支、33–72单槽Acquire；候选Code搜索CreateApartmentThread无命中，非缺实现证明 | NeedsEvidence | Reviewed / Issue I003；[B032](../../reviews/m01-av/M01-B032.md) |
| F060-M009 | static HRESULT CStateThread::CreateEventThread(__deref_out CStateThread **ppStateThread) | 196–212；110–114 | E:33–72 Acquire；MediaEventProxy.cs:28–39调用及失败proxy引用回收 | CandidateMapped | Reviewed / Issue I003；[B033](../../reviews/m01-av/M01-B033.md) |
| F060-M010 | static HRESULT CStateThread::CreateStateThread(__in CCriticalSection *pCritSec, __deref_inout CStateThread **ppGlobalThread, __deref_out CStateThread **ppStateThread) | 222–263；152–158 | E:33–72 Acquire；双槽/锁、引用转移、成功时点及失败清理待证 | CandidateMapped | Reviewed / Issue I003；[B034](../../reviews/m01-av/M01-B034.md) |
| F060-M011 | HRESULT STDMETHODCALLTYPE CStateThread::QueryInterface(__in REFIID riid, __deref_out void **ppv) | 278–304；121–124 STDMETHOD | E:15–171无COM查询入口；33–72 Acquire非IID分派 | UnmappedNeedsEvidence | Reviewed / Issue I003；[B035](../../reviews/m01-av/M01-B035.md) |
| F060-M012 | ULONG STDMETHODCALLTYPE CStateThread::AddRef() | 318–332；126 STDMETHOD_ | E:64–70 Acquire内_references++，返回HRESULT非旧计数；无独立AddRef | NeedsEvidence | Reviewed / Issue I003；[B036](../../reviews/m01-av/M01-B036.md) |
| F060-M013 | ULONG STDMETHODCALLTYPE CStateThread::Release() | 345–384；128 STDMETHOD_ | E:88–114 void Release/FinalShutdown及161–168清理；归零清槽/等待合同待证 | CandidateMapped | Reviewed / Issue I003；[B037](../../reviews/m01-av/M01-B037.md) |
| F060-M014 | HRESULT CStateThread::AddItem(__in CStateThreadItem *pStateThreadItem) | 398–440；130–133 | E:75–86入队/退出拒绝、148–168消费清理；P:46–70单次新建提交；去重/重排队与引用合同待证 | CandidateMapped | Reviewed / Issue I003；[B038](../../reviews/m01-av/M01-B038.md) |
| F060-M015 | bool CStateThread::ReleaseItem(__in CStateThreadItem *pStateThreadItem) | 456–482；135–138 | E:15–171无按项移除；P:115–146入口失效/延迟处置非解链；原Unlink不清queued | UnmappedNeedsEvidence | Reviewed / Issue I003；[B039](../../reviews/m01-av/M01-B039.md) |
| F060-M016 | DWORD CStateThread::GetThreadId(void) const | 484–491；140–143 | E:31 uint ThreadId访问器，123–124写ID后发初始化事件，47等待后发布；非ManagedThreadId | CandidateMapped | Reviewed / NoneRecorded；[B040](../../reviews/m01-av/M01-B040.md) |
| F060-M017 | void CStateThread::CancelAllItemsWithOwner(__in IUnknown *pIOwner) | 505–557；145–148 | E:164退出处置、P:87–94/115–146入口失效及延迟释放，非owner解链/独立Cancel；原临时链不清queued | NeedsEvidence | Reviewed / Issue I003；[B041](../../reviews/m01-av/M01-B041.md) |
| F060-M018 | CStateThread::CStateThread(__in CCriticalSection *pLock, __in CStateThread **ppGlobalReference) | 562–577；160–164 | E:17–31字段/Thread构造、44–60启动及失败边界；外部锁/槽与私有锁/单槽映射待证 | CandidateMapped | Reviewed / Issue I003；[B042](../../reviews/m01-av/M01-B042.md) |
| F060-M019 | CStateThread::~CStateThread(void) | 579–613；166–168 | E:88–107 Release及161–168 ThreadMain finally拆分；等待/自释放/资源处置闭包待证 | NeedsEvidence | Reviewed / Issue I003；[B043](../../reviews/m01-av/M01-B043.md) |
| F060-M020 | HRESULT CStateThread::Init(void) | 626–687；170–173 | E:21–29事件/线程构造、33–72启动等待/失败；成功时点及部分创建回收待证 | CandidateMapped | Reviewed / Issue I003；[B044](../../reviews/m01-av/M01-B044.md) |
| F060-M021 | static DWORD __stdcall CStateThread::ThreadThunk(__in void *pThat) | 689–699；175–179 | E:29 Thread(ThreadMain)、116–170无DWORD返回；原util.cpp:64–83转换/消费者与ABI待证 | NeedsEvidence | Reviewed / Issue I003；[B045](../../reviews/m01-av/M01-B045.md) |
| F060-M022 | HRESULT CStateThread::Thread(void) | 713–758；181–184 | E:116–170 ThreadMain；STA/初始化通知、循环退出状态及异常清理闭包待证 | CandidateMapped | Reviewed / Issue I003；[B046](../../reviews/m01-av/M01-B046.md) |
| F060-M023 | void CStateThread::ThreadLoop(void) | 771–912；186–189 | E:126–159消息/队列循环；重排队所有权、等待失败与退出状态合同待证 | CandidateMapped | Reviewed / Issue I003；[B047](../../reviews/m01-av/M01-B047.md) |
| F060-M024 | HRESULT CStateThread::WaitForInitialization(void) | 925–937；203–206 | E:47–52等待/失败、121–125及161–168通知；状态发布/退出竞争待证 | CandidateMapped | Reviewed / Issue I003；[B048](../../reviews/m01-av/M01-B048.md) |

## 宏生成inline定义

完整来源S的上层`shared/util/UtilLib/MemUtils.h:229–235`；__allocator及__bcount注解沿宏保留，__cdecl/inline如下。I=CStateThreadItem（h:34）、T=CStateThread（h:116），调用点分别传ProcessHeap/Mt(I或T)。宏项逐行记录状态；未审项Unmapped / NotReviewed / NoneRecorded，候选E:1–171未见这些原生运算符；托管分配不自动等价。

| methodId（M01-前缀） | 完整限定签名 | 宏定义行/合同 |
|---|---|---|
| F061-M001（M025） | __allocator inline __bcount(cb) void * __cdecl CStateThreadItem::operator new(size_t cb) | h:34；230 WPFAllocClear(ProcessHeap, Mt(CStateThreadItem), cb)；candidate E:9–14/P:110未建立分配映射；Unmapped / Reviewed / I003 NeedsEvidence；[B049](../../reviews/m01-av/M01-B049.md) / [公共证据](../../reviews/m01-av/d03-macro-evidence.md) |
| F061-M002（M026） | __allocator inline __bcount(cb) void * __cdecl CStateThreadItem::operator new[](size_t cb) | h:34；231 WPFAllocClear(ProcessHeap, Mt(CStateThreadItem), cb)；candidate E:9–14/P:110未建立数组分配映射；Unmapped / Reviewed / I003 NeedsEvidence；[B050](../../reviews/m01-av/M01-B050.md) / [公共证据](../../reviews/m01-av/d03-macro-evidence.md) |
| F061-M003（M027） | inline void __cdecl CStateThreadItem::operator delete(void *pv) | h:34；232 WPFFree(ProcessHeap, pv)；candidate E:9–12/156–157/164、P:135–146处置非类存储释放映射；Unmapped / Reviewed / I003 NeedsEvidence；[B051](../../reviews/m01-av/M01-B051.md) / [公共证据](../../reviews/m01-av/d03-macro-evidence.md) |
| F061-M004（M028） | inline void __cdecl CStateThreadItem::operator delete[](void *pv) | h:34；233 WPFFree(ProcessHeap, pv)；candidate E:9–14/156–157/164、P:110/135–146未建立数组存储释放映射；Unmapped / Reviewed / I003 NeedsEvidence；[B052](../../reviews/m01-av/M01-B052.md) |
| F061-M005（M029） | inline __bcount(cb) void * __cdecl CStateThreadItem::operator new(size_t cb, __bcount(cb) void *pv) | h:34；234 return memset(pv,0,cb)，不分配；candidate E:9–14/P:110未建立外来存储清零映射；Unmapped / Reviewed / I003 NeedsEvidence；[B053](../../reviews/m01-av/M01-B053.md) |
| F061-M006（M030） | inline void __cdecl CStateThreadItem::operator delete(void *pv, void*) | h:34；235 WPFFree(ProcessHeap, pv)，第二形参未使用，非no-op；candidate E:9–14/156–157/164、P:110/135–146未建立失败存储回收映射；Unmapped / Reviewed / I003 NeedsEvidence；[B054](../../reviews/m01-av/M01-B054.md) |
| F061-M007（M031） | __allocator inline __bcount(cb) void * __cdecl CStateThread::operator new(size_t cb) | h:116；230 WPFAllocClear(ProcessHeap, Mt(CStateThread), cb)；candidate E:21–72托管new/OOM未建立原生分配域映射；Unmapped / Reviewed / I003 NeedsEvidence；[B055](../../reviews/m01-av/M01-B055.md) / [公共证据](../../reviews/m01-av/d03-macro-evidence.md) |
| F061-M008（M032） | __allocator inline __bcount(cb) void * __cdecl CStateThread::operator new[](size_t cb) | h:116；231 WPFAllocClear(ProcessHeap, Mt(CStateThread), cb)；candidate E:15–72共享标量实例未建立数组分配映射；Unmapped / Reviewed / I003 NeedsEvidence；[B056](../../reviews/m01-av/M01-B056.md) / [公共证据](../../reviews/m01-av/d03-macro-evidence.md) |
| F061-M009（M033） | inline void __cdecl CStateThread::operator delete(void *pv) | h:116；232 WPFFree(ProcessHeap, pv)；原cpp:345–384标量delete消费；candidate E:15–114/116–171资源清理未建立对象存储释放映射；Unmapped / Reviewed / I003 NeedsEvidence；[B057](../../reviews/m01-av/M01-B057.md) / [公共证据](../../reviews/m01-av/d03-macro-evidence.md) |
| F061-M010（M034） | inline void __cdecl CStateThread::operator delete[](void *pv) | h:116；233 WPFFree(ProcessHeap, pv)，非元素析构；candidate E:1–114/116–171未建立数组存储回收映射；Unmapped / Reviewed / I003 NeedsEvidence；[B058](../../reviews/m01-av/M01-B058.md) |
| F061-M011（M035） | inline __bcount(cb) void * __cdecl CStateThread::operator new(size_t cb, __bcount(cb) void *pv) | h:116；234 return memset(pv,0,cb)，不分配但写外来存储，非no-op；candidate E:1–114/116–171托管new未建立缓冲清零/失败配对映射；Unmapped / Reviewed / I003 NeedsEvidence；[B059](../../reviews/m01-av/M01-B059.md) |
| F061-M012（M036） | inline void __cdecl CStateThread::operator delete(void *pv, void*) | h:116；235 WPFFree(ProcessHeap, pv)，第二形参未使用，非no-op；candidate E:1–114/116–171资源清理未建立外来存储构造失败回收映射；Unmapped / Reviewed / I003 NeedsEvidence；[B060](../../reviews/m01-av/M01-B060.md) / [公共证据](../../reviews/m01-av/d03-macro-evidence.md) |

## 仅声明/支持处置（不计36定义）

| declarationId | 完整原签名/h位置 | 归属/处置 |
|---|---|---|
| M01-F061-D001 | virtual void CStateThreadItem::Run(void) = 0；65–69 | DeclarationDispositionComplete；纯虚非模板，无本地体；cpp:873消费者、五处派生定义另owner；候选E:11接口不证明全映射；[处置证据](../../reviews/m01-av/d03-declaration-support.md) |
| M01-F061-D002 | CStateThreadItem::CStateThreadItem(__in const CStateThreadItem &)；76–78 | DeclarationDispositionComplete；private用户声明禁复制，非隐式生成/模板；所查源码未定位跨文件体；[证据/搜索边界](../../reviews/m01-av/d03-declaration-support.md) |
| M01-F061-D003 | CStateThreadItem & CStateThreadItem::operator=(__in const CStateThreadItem &)；80–83 | DeclarationDispositionComplete；private用户声明禁赋值，非隐式生成/模板；不造运行体；[证据](../../reviews/m01-av/d03-declaration-support.md) |
| M01-F061-D004 | CStateThread::CStateThread(__in const CStateThread &)；194–196 | DeclarationDispositionComplete；private用户声明禁复制，非双指针构造/隐式生成/模板；[证据](../../reviews/m01-av/d03-declaration-support.md) |
| M01-F061-D005 | CStateThread & CStateThread::operator=(__in const CStateThread &)；198–201 | DeclarationDispositionComplete；private用户声明禁赋值，非隐式生成/模板；真实使用边未穷尽，不判缺实现；[证据](../../reviews/m01-av/d03-declaration-support.md) |

以上5仅声明的静态支持处置已独立勾，不计36定义或方法Reviewed。IUnknown继承实现owner、共享模板、Mt数据初始化、PCH/WPP生成和候选新增配置闭包仍列[支持复选框D03-S001–S005](../../checklists/m01-av/methods-d03.md)未勾；具体缺证与下一动作见处置页，模块验收不关闭。显式自由函数0、手写inline0、lambda0有全文边界；配置宏未知不填0。

## 有限批边界

每方法报告先写后勾并回读。累计及下一唯一实体只见[review索引](../../reviews/m01-av/index.md)，不复制进度或预造未来review。复杂方法单独审查，上下文读取不计Reviewed。
