# M01-S2-D03 独立方法复选框

[组父门](checklist-002.md) · [签名/定义/候选证据](../../inventory/m01-av/methods-003.md) · [类型/配置](../../inventory/m01-av/types-003.md) · [唯一进度索引](../../reviews/m01-av/index.md)

F060=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/StateThread.cpp；F061=同目录StateThread.h。
本页36个已知定义框，另5个仅声明处置框；WPP/配置及包含闭包Unknown，不作完整分母。完整签名及对应声明/定义行见方法页同ID；所有执行NotRun。勾仅代表约定静态审查交付，不代表Equivalent/Passed。

## 显式方法

- [x] M01-F060-M001 · CStateThreadItem::CStateThreadItem(void) · cpp:37–42/h:40–42 · [B025](../../reviews/m01-av/M01-B025.md) · Reviewed / UnmappedNeedsEvidence / [I003](../../issues/m01-av/M01-AV-I003.md)。
- [x] M01-F060-M002 · CStateThreadItem::~CStateThreadItem(void) · cpp:44–49/h:44–46 · [B026](../../reviews/m01-av/M01-B026.md) · Reviewed / UnmappedNeedsEvidence / [I003](../../issues/m01-av/M01-AV-I003.md)。
- [x] M01-F060-M003 · HRESULT CStateThreadItem::Init(void) · cpp:51–58/h:48–51 · [B027](../../reviews/m01-av/M01-B027.md) · Reviewed / UnmappedNeedsEvidence / [I003](../../issues/m01-av/M01-AV-I003.md)。
- [x] M01-F060-M004 · virtual void CStateThreadItem::Cancel(void) · cpp:70–76/h:53–57 · [B028](../../reviews/m01-av/M01-B028.md) · Reviewed / NeedsEvidence(mapping) / [I003](../../issues/m01-av/M01-AV-I003.md)。
- [x] M01-F060-M005 · virtual bool CStateThreadItem::IsAnOwner(__in IUnknown *pIUnknown) · cpp:88–96/h:59–63 · [B029](../../reviews/m01-av/M01-B029.md) · Reviewed / UnmappedNeedsEvidence / [I003](../../issues/m01-av/M01-AV-I003.md)。
- [x] M01-F060-M006 · static HRESULT CStateThread::Initialize(void) · cpp:101–115/h:92–96 · [B030](../../reviews/m01-av/M01-B030.md) · Reviewed / NeedsEvidence(mapping) / NoneRecorded；支持门未勾。
- [x] M01-F060-M007 · static void CStateThread::FinalShutdown(void) · cpp:128–156/h:98–102 · [B031](../../reviews/m01-av/M01-B031.md) · Reviewed / CandidateMapped / [I003](../../issues/m01-av/M01-AV-I003.md) NeedsEvidence。
- [x] M01-F060-M008 · static HRESULT CStateThread::CreateApartmentThread(__deref_out CStateThread **ppStateThread) · cpp:168–184/h:104–108 · [B032](../../reviews/m01-av/M01-B032.md) · Reviewed / NeedsEvidence(mapping) / I003 NeedsEvidence。
- [x] M01-F060-M009 · static HRESULT CStateThread::CreateEventThread(__deref_out CStateThread **ppStateThread) · cpp:196–212/h:110–114 · [B033](../../reviews/m01-av/M01-B033.md) · Reviewed / CandidateMapped / I003 NeedsEvidence。
- [x] M01-F060-M010 · static HRESULT CStateThread::CreateStateThread(__in CCriticalSection *pCritSec, __deref_inout CStateThread **ppGlobalThread, __deref_out CStateThread **ppStateThread) · cpp:222–263/h:152–158 · [B034](../../reviews/m01-av/M01-B034.md) · Reviewed / CandidateMapped / I003 NeedsEvidence。
- [x] M01-F060-M011 · HRESULT STDMETHODCALLTYPE CStateThread::QueryInterface(__in REFIID riid, __deref_out void **ppv) · cpp:278–304/h:121–124 · [B035](../../reviews/m01-av/M01-B035.md) · Reviewed / UnmappedNeedsEvidence / I003 NeedsEvidence。
- [x] M01-F060-M012 · ULONG STDMETHODCALLTYPE CStateThread::AddRef() · cpp:318–332/h:126 · [B036](../../reviews/m01-av/M01-B036.md) · Reviewed / NeedsEvidence(mapping) / I003 NeedsEvidence。
- [x] M01-F060-M013 · ULONG STDMETHODCALLTYPE CStateThread::Release() · cpp:345–384/h:128 · [B037](../../reviews/m01-av/M01-B037.md) · Reviewed / CandidateMapped / I003 NeedsEvidence。
- [x] M01-F060-M014 · HRESULT CStateThread::AddItem(__in CStateThreadItem *pStateThreadItem) · cpp:398–440/h:130–133 · [B038](../../reviews/m01-av/M01-B038.md) · Reviewed / CandidateMapped / I003 NeedsEvidence。
- [x] M01-F060-M015 · bool CStateThread::ReleaseItem(__in CStateThreadItem *pStateThreadItem) · cpp:456–482/h:135–138 · [B039](../../reviews/m01-av/M01-B039.md) · Reviewed / UnmappedNeedsEvidence / I003 NeedsEvidence。
- [x] M01-F060-M016 · DWORD CStateThread::GetThreadId(void) const · cpp:484–491/h:140–143 · [B040](../../reviews/m01-av/M01-B040.md) · Reviewed / CandidateMapped / NoneRecorded；支持门未勾。
- [x] M01-F060-M017 · void CStateThread::CancelAllItemsWithOwner(__in IUnknown *pIOwner) · cpp:505–557/h:145–148 · [B041](../../reviews/m01-av/M01-B041.md) · Reviewed / NeedsEvidence(mapping) / I003 NeedsEvidence。
- [x] M01-F060-M018 · CStateThread::CStateThread(__in CCriticalSection *pLock, __in CStateThread **ppGlobalReference) · cpp:562–577/h:160–164 · [B042](../../reviews/m01-av/M01-B042.md) · Reviewed / CandidateMapped / I003 NeedsEvidence。
- [x] M01-F060-M019 · CStateThread::~CStateThread(void) · cpp:579–613/h:166–168 · [B043](../../reviews/m01-av/M01-B043.md) · Reviewed / NeedsEvidence(mapping) / I003 NeedsEvidence。
- [x] M01-F060-M020 · HRESULT CStateThread::Init(void) · cpp:626–687/h:170–173 · [B044](../../reviews/m01-av/M01-B044.md) · Reviewed / CandidateMapped / I003 NeedsEvidence。
- [x] M01-F060-M021 · static DWORD __stdcall CStateThread::ThreadThunk(__in void *pThat) · cpp:689–699/h:175–179 · [B045](../../reviews/m01-av/M01-B045.md) · Reviewed / NeedsEvidence(mapping) / I003 NeedsEvidence。
- [x] M01-F060-M022 · HRESULT CStateThread::Thread(void) · cpp:713–758/h:181–184 · [B046](../../reviews/m01-av/M01-B046.md) · Reviewed / CandidateMapped / I003 NeedsEvidence。
- [x] M01-F060-M023 · void CStateThread::ThreadLoop(void) · cpp:771–912/h:186–189 · [B047](../../reviews/m01-av/M01-B047.md) · Reviewed / CandidateMapped / I003 NeedsEvidence。
- [x] M01-F060-M024 · HRESULT CStateThread::WaitForInitialization(void) · cpp:925–937/h:203–206 · [B048](../../reviews/m01-av/M01-B048.md) · Reviewed / CandidateMapped / I003 NeedsEvidence。

## 宏inline（h:34、116；MemUtils.h:229–235）

- [x] M01-F061-M001（M025）· __allocator inline __bcount(cb) void * __cdecl CStateThreadItem::operator new(size_t cb) · h:34/MemUtils.h:230 · [B049](../../reviews/m01-av/M01-B049.md) · Reviewed / Unmapped / I003 NeedsEvidence。
- [x] M01-F061-M002（M026）· __allocator inline __bcount(cb) void * __cdecl CStateThreadItem::operator new[](size_t cb) · h:34/MemUtils.h:231 · [B050](../../reviews/m01-av/M01-B050.md) · Reviewed / Unmapped / I003 NeedsEvidence。
- [x] M01-F061-M003（M027）· inline void __cdecl CStateThreadItem::operator delete(void *pv) · h:34/MemUtils.h:232 · [B051](../../reviews/m01-av/M01-B051.md) · Reviewed / Unmapped / I003 NeedsEvidence。
- [x] M01-F061-M004（M028）· inline void __cdecl CStateThreadItem::operator delete[](void *pv) · h:34/MemUtils.h:233 · [B052](../../reviews/m01-av/M01-B052.md) · Reviewed / Unmapped / I003 NeedsEvidence。
- [x] M01-F061-M005（M029）· inline __bcount(cb) void * __cdecl CStateThreadItem::operator new(size_t cb, __bcount(cb) void *pv) · h:34/MemUtils.h:234 · [B053](../../reviews/m01-av/M01-B053.md) · Reviewed / Unmapped / I003 NeedsEvidence。
- [x] M01-F061-M006（M030）· inline void __cdecl CStateThreadItem::operator delete(void *pv, void*) · h:34/MemUtils.h:235 · [B054](../../reviews/m01-av/M01-B054.md) · Reviewed / Unmapped / I003 NeedsEvidence。
- [x] M01-F061-M007（M031）· __allocator inline __bcount(cb) void * __cdecl CStateThread::operator new(size_t cb) · h:116/MemUtils.h:230 · [B055](../../reviews/m01-av/M01-B055.md) · Reviewed / Unmapped / I003 NeedsEvidence。
- [x] M01-F061-M008（M032）· __allocator inline __bcount(cb) void * __cdecl CStateThread::operator new[](size_t cb) · h:116/MemUtils.h:231 · [B056](../../reviews/m01-av/M01-B056.md) · Reviewed / Unmapped / I003 NeedsEvidence。
- [x] M01-F061-M009（M033）· inline void __cdecl CStateThread::operator delete(void *pv) · h:116/MemUtils.h:232 · [B057](../../reviews/m01-av/M01-B057.md) · Reviewed / Unmapped / I003 NeedsEvidence。
- [x] M01-F061-M010（M034）· inline void __cdecl CStateThread::operator delete[](void *pv) · h:116/MemUtils.h:233 · [B058](../../reviews/m01-av/M01-B058.md) · Reviewed / Unmapped / I003 NeedsEvidence。
- [x] M01-F061-M011（M035）· inline __bcount(cb) void * __cdecl CStateThread::operator new(size_t cb, __bcount(cb) void *pv) · h:116/MemUtils.h:234 · [B059](../../reviews/m01-av/M01-B059.md) · Reviewed / Unmapped / I003 NeedsEvidence。
- [x] M01-F061-M012（M036）· inline void __cdecl CStateThread::operator delete(void *pv, void*) · h:116/MemUtils.h:235 · [B060](../../reviews/m01-av/M01-B060.md) · Reviewed / Unmapped / I003 NeedsEvidence。

## 声明及支持闭包（非定义，不混入方法进度）

- [x] M01-F061-D001 · virtual void CStateThreadItem::Run(void) = 0 · h:65–69；纯虚非模板声明，cpp:873调度消费者及五处派生定义另owner，见[声明支持处置](../../reviews/m01-av/d03-declaration-support.md)；不判缺实现。
- [x] M01-F061-D002 · CStateThreadItem::CStateThreadItem(__in const CStateThreadItem &) · h:76–78；private用户声明禁复制，非隐式生成/模板，无本地体；[支持处置](../../reviews/m01-av/d03-declaration-support.md)。
- [x] M01-F061-D003 · CStateThreadItem & CStateThreadItem::operator=(__in const CStateThreadItem &) · h:80–83；private用户声明禁赋值，非隐式生成/模板，无本地体；[支持处置](../../reviews/m01-av/d03-declaration-support.md)。
- [x] M01-F061-D004 · CStateThread::CStateThread(__in const CStateThread &) · h:194–196；private禁复制声明，非双指针构造定义/隐式生成/模板；[支持处置](../../reviews/m01-av/d03-declaration-support.md)。
- [x] M01-F061-D005 · CStateThread & CStateThread::operator=(__in const CStateThread &) · h:198–201；private禁赋值声明，非指针赋值/隐式生成/模板；[支持处置](../../reviews/m01-av/d03-declaration-support.md)。
- [ ] D03-S001 · F060/F061全配置可执行闭包：PCH/StateThread.tmh、WPP、IFC/RRETURN/RIP/Assert、STDMETHOD/SDK、DBG/PERFMETER及x86/x64，数量Unknown。引用owner M11/M12及F004/F005/F028/F048/F049，不推零。
- [ ] D03-S002 · MtExtern/MtDefine、四个静态数据、List/ListNodeT、CGuard/CUnGuard共享定义/初始化与producer-consumer处置；所读证据见types-003，完整适用配置未证。
- [ ] D03-S003 · Item继承IUnknown实现/派生生命周期与CandidateOnly闭包；E接口/访问器/字段初始化不自动等价。
- [ ] D03-S004 · 映射缺口/模块验收：I003 NeedsEvidence；仅事件线程的候选能否替代可重排队原Item尚未证，下一动作见问题单。
- [ ] D03-S005 · 本组所有方法/支持完成后的inventory↔queue↔checklist↔review/issues最终双向对账及回读；目前不得勾父门。

B025起各报告分别对应独立方法，勾选仅为静态交付。当前累计及下一唯一实体只见[review索引](../../reviews/m01-av/index.md)，本页不复制易陈旧计数或续接。未来批不预造review。模块/全局父门未完成，Stage3=GlobalLocked。
