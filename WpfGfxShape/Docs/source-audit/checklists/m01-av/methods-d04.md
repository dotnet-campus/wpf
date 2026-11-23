# D04 独立方法框

[方法source/映射表](../../inventory/m01-av/methods-d04-001.md) · [类型/支持](../../inventory/m01-av/types-d04-001.md) · [父组](checklist-002.md) · [review索引](../../reviews/m01-av/index.md)

F037=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/mediaeventproxy.cpp；F038=同目录mediaeventproxy.h。C=WpfGfxShape/Code/WpfGfxShape/Core/Av/MediaEventProxy.cs。21已知定义、4仅声明分别计；配置Unknown；全部全局门未完成。下列签名含默认参数声明合同，与实现去重。

## 显式定义12项

- [x] M01-F037-M001 `void CMediaEventProxy::Shutdown(void)` — F037:126–134/F038:58–61；CandidateMapped C:73–80；Reviewed / [R001](../../reviews/m01-av/M01-D04-R001.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)。
- [x] M01-F037-M002 `CMediaEventProxy::CMediaEventProxy(__in UINT uiID, __in_opt CEventProxy *pCEventProxy)` — F037:139–149/F038:30–33；CandidateMapped C:24/28–39，uiID/初始化所有权与失败合同NeedsEvidence；Reviewed / [R002](../../reviews/m01-av/M01-D04-R002.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)。
- [x] M01-F037-M003 `virtual CMediaEventProxy::~CMediaEventProxy()` — F037:151–160/F038:35–37；CandidateMapped C:83–108；Reviewed / [R003](../../reviews/m01-av/M01-D04-R003.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)，关联I002；释放/排队准入/在途合同待证。
- [x] M01-F037-M004 `HRESULT CMediaEventProxy::Init(void)` — F037:172–191/F038:39–42；CandidateMapped C:7–39；Reviewed / [R004](../../reviews/m01-av/M01-D04-R004.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)；初始化失败/锁/线程发布与引用合同待证。
- [x] M01-F037-M005 `HRESULT CMediaEventProxy::RaiseEvent(__in AVEvent eventType, __in HRESULT failureHr = S_OK)` — F037:40–68/F038:44–48；CandidateMapped C:42/46–71；Reviewed / [R005](../../reviews/m01-av/M01-D04-R005.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)；排队所有权/异常及关闭准入待证。
- [x] M01-F037-M006 `HRESULT CMediaEventProxy::RaiseEvent(__in AVEvent eventType, __in_opt PCWSTR type, __in_opt PCWSTR param, __in HRESULT failureHr = S_OK)` — F037:80–124/F038:50–56；CandidateMapped C:43–71；Reviewed / [R006](../../reviews/m01-av/M01-D04-R006.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)；同步复制失败/字符串输入域/关闭交付及ABI待证。
- [x] M01-F037-M007 `static HRESULT CMediaEventProxy::EventItem::Create(__in UINT id, __in CEventProxy *pCEventProxy, __in AVEvent eventType, __in_opt PCWSTR type, __in_opt PCWSTR param, __in HRESULT failureHr, __deref_out EventItem **ppEventItem)` — F037:203–235/F038:74–84；CandidateMapped C:46–71/110–147；Reviewed / [R007](../../reviews/m01-av/M01-D04-R007.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)；同步复制失败/引用转交/提交返回及id合同待证。
- [x] M01-F037-M008 `HRESULT STDMETHODCALLTYPE CMediaEventProxy::EventItem::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppv)` — F037:247–271/F038:90–93；NeedsEvidence(mapping) C:110–147；Reviewed / [R008](../../reviews/m01-av/M01-D04-R008.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)；COM身份/基类查询/输出合同已核，托管映射待证。
- [x] M01-F037-M009 `__override void CMediaEventProxy::EventItem::Run(void)` — F037:283–376/F038:98–102；CandidateMapped C:112–134/149–172；Reviewed / [R009](../../reviews/m01-av/M01-D04-R009.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)；序列化已有实现，准入取消/锁外回调/异常与关闭合同待证，不判缺实现。
- [x] M01-F037-M010 `CMediaEventProxy::EventItem::EventItem(__in UINT uiID, __in CEventProxy *pCEventProxy, __in AVEvent eventType, __in HRESULT failureHr)` — F037:378–394/F038:105–110；CandidateMapped C:46–71/110–147；Reviewed / [R010](../../reviews/m01-av/M01-D04-R010.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)；项/代理引用、uiID及初始化失败合同待证。
- [x] M01-F037-M011 `virtual CMediaEventProxy::EventItem::~EventItem()` — F037:396–407/F038:112–114；CandidateMapped C:135–146；Reviewed / [R011](../../reviews/m01-av/M01-D04-R011.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)，关联I003；代理/字符串释放、部分初始化与队列处置合同待证。
- [x] M01-F037-M012 `HRESULT CMediaEventProxy::EventItem::Init(__in_opt PCWSTR type, __in_opt PCWSTR param)` — F037:409–423/F038:116–120；NeedsEvidence(mapping) C:43–71/110–147，必要下游149–172；Reviewed / [R012](../../reviews/m01-av/M01-D04-R012.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)；同步字符串复制失败、null/空串、长度与错误传播合同待证。

## 宏inline9项

H=F038:69→shared/util/UtilLib/MemUtils.h:229–235；Q=F038:72→common/shared/milcom.h:53–57。以下均NeedsEvidence(mapping)，候选边界C:50–69/110–147，逐项具体说明见方法表；非NotImplemented。

- [x] M01-F038-M001 `__allocator inline __bcount(cb) void * __cdecl CMediaEventProxy::EventItem::operator new(size_t cb)` — H:230；Reviewed / [R013](../../reviews/m01-av/M01-D04-R013-015.md#r013--m01-f038-m001)；CandidateMapped，分配域/失败合同NeedsEvidence。
- [x] M01-F038-M002 `__allocator inline __bcount(cb) void * __cdecl CMediaEventProxy::EventItem::operator new[](size_t cb)` — H:231；Reviewed / [R014](../../reviews/m01-av/M01-D04-R013-015.md#r014--m01-f038-m002)；UnmappedNeedsEvidence。
- [x] M01-F038-M003 `inline void __cdecl CMediaEventProxy::EventItem::operator delete(void *pv)` — H:232；Reviewed / [R015](../../reviews/m01-av/M01-D04-R013-015.md#r015--m01-f038-m003)；UnmappedNeedsEvidence，Dispose非存储释放证明。
- [x] M01-F038-M004 `inline void __cdecl CMediaEventProxy::EventItem::operator delete[](void *pv)` — H:233；Reviewed / [R016](../../reviews/m01-av/M01-D04-R016-018.md#r016--m01-f038-m004)；UnmappedNeedsEvidence。
- [x] M01-F038-M005 `inline __bcount(cb) void * __cdecl CMediaEventProxy::EventItem::operator new(size_t cb, __bcount(cb) void *pv)` — H:234；Reviewed / [R017](../../reviews/m01-av/M01-D04-R016-018.md#r017--m01-f038-m005)；UnmappedNeedsEvidence，真实memset清零。
- [x] M01-F038-M006 `inline void __cdecl CMediaEventProxy::EventItem::operator delete(void *pv, void *)` — H:235；Reviewed / [R018](../../reviews/m01-av/M01-D04-R016-018.md#r018--m01-f038-m006)；UnmappedNeedsEvidence，真实WPFFree非空操作。
- [x] M01-F038-M007 `ULONG STDMETHODCALLTYPE CMediaEventProxy::EventItem::AddRef(void)` — Q:54；Reviewed / [R019](../../reviews/m01-av/M01-D04-R019-021.md#r019--m01-f038-m007)；UnmappedNeedsEvidence，项与代理引用不同层。
- [x] M01-F038-M008 `ULONG STDMETHODCALLTYPE CMediaEventProxy::EventItem::Release(void)` — Q:55；Reviewed / [R020](../../reviews/m01-av/M01-D04-R019-021.md#r020--m01-f038-m008)；UnmappedNeedsEvidence，Dispose非项COM归零证明。
- [x] M01-F038-M009 `HRESULT STDMETHODCALLTYPE CMediaEventProxy::EventItem::QueryInterface(REFIID riid, void **ppvObject)` — Q:56–57；Reviewed / [R021](../../reviews/m01-av/M01-D04-R019-021.md#r021--m01-f038-m009)；UnmappedNeedsEvidence，公共查询/身份/输出已核。

## 仅声明4项（不计定义Reviewed）

- [x] D04-D001 `CMediaEventProxy::EventItem::EventItem(__in const EventItem &)` — F038:125–127；private禁复制；[支持处置](../../reviews/m01-av/d04-declaration-support.md)，非定义Reviewed。
- [x] D04-D002 `EventItem & CMediaEventProxy::EventItem::operator=(__in const EventItem &)` — F038:129–132；private禁赋值；[支持处置](../../reviews/m01-av/d04-declaration-support.md)，非定义Reviewed。
- [x] D04-D003 `CMediaEventProxy::CMediaEventProxy(__in const CMediaEventProxy &)` — F038:150–152；private禁复制；[支持处置](../../reviews/m01-av/d04-declaration-support.md)，非定义Reviewed。
- [x] D04-D004 `CMediaEventProxy & CMediaEventProxy::operator=(__in const CMediaEventProxy &)` — F038:154–157；private禁赋值；[支持处置](../../reviews/m01-av/d04-declaration-support.md)，非定义Reviewed。

## 未知支持/父门

- [ ] D04-S001 包含/WPP/Mt生成闭包Unknown，见类型页。
- [ ] D04-S002 SDK/SAL/调用约定、PERFMETER/DBG/new/架构配置待证。
- [ ] D04-S003 包布局、锁及producer-consumer接入待证。
- [ ] D04-S004 CandidateOnly/合并候选逐项映射及调用者待证。
- [ ] D04-S005 问题验收/双向对账和完整组关闭待完成；D03支持与父门不变。

Checked仅代表约定静态交付，不是Equivalent或Passed。x86/x64/托管NotRun；GlobalLocked。
