# D04 完整有限方法展开（新短分页）

[类型/支持/仅声明](types-d04-001.md) · [独立checkbox](../../checklists/m01-av/methods-d04.md) · [review索引](../../reviews/m01-av/index.md)

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/`。F037=S+core/av/mediaeventproxy.cpp；F038=同目录mediaeventproxy.h；C候选下表均相对Core/Av/MediaEventProxy.cs。表内限定名是原始唯一ID，声明/定义去重；顺序先最小Shutdown，非伪造源码顺序。未审全为NotReviewed。21定义=12显式+9宏inline，另4仅声明，配置未知另列；全局分母Unknown。

| methodId | 完整签名 | source（定义；配对声明） | 初始映射候选/边界 | review |
|---|---|---|---|---|
| M01-F037-M001 | void CMediaEventProxy::Shutdown(void) | F037:126–134；F038:58–61 | CandidateMapped C:73–80 Shutdown | Reviewed / [R001](../../reviews/m01-av/M01-D04-R001.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md) |
| M01-F037-M002 | CMediaEventProxy::CMediaEventProxy(__in UINT uiID, __in_opt CEventProxy *pCEventProxy) | F037:139–149；F038:30–33 | CandidateMapped C:24、28–39构造/Create；uiID/初始化所有权与失败合同NeedsEvidence | Reviewed / [R002](../../reviews/m01-av/M01-D04-R002.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md) |
| M01-F037-M003 | virtual CMediaEventProxy::~CMediaEventProxy() | F037:151–160；F038:35–37 | CandidateMapped C:83–108 Dispose；释放/排队准入/在途及失败初始化寿命NeedsEvidence | Reviewed / [R003](../../reviews/m01-av/M01-D04-R003.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)，关联I002 |
| M01-F037-M004 | HRESULT CMediaEventProxy::Init(void) | F037:172–191；F038:39–42 | CandidateMapped C:7–39 Create/Acquire；初始化失败/锁/线程发布与引用合同NeedsEvidence | Reviewed / [R004](../../reviews/m01-av/M01-D04-R004.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md) |
| M01-F037-M005 | HRESULT CMediaEventProxy::RaiseEvent(__in AVEvent eventType, __in HRESULT failureHr = S_OK) | F037:40–68；F038:44–48（默认值仅声明） | CandidateMapped C:42、46–71 Enqueue；排队所有权/异常及关闭准入NeedsEvidence | Reviewed / [R005](../../reviews/m01-av/M01-D04-R005.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md) |
| M01-F037-M006 | HRESULT CMediaEventProxy::RaiseEvent(__in AVEvent eventType, __in_opt PCWSTR type, __in_opt PCWSTR param, __in HRESULT failureHr = S_OK) | F037:80–124；F038:50–56（默认值仅声明） | CandidateMapped C:43–71；同步复制失败/字符串输入域/关闭交付及ABI待证 | Reviewed / [R006](../../reviews/m01-av/M01-D04-R006.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md) |
| M01-F037-M007 | static HRESULT CMediaEventProxy::EventItem::Create(__in UINT id, __in CEventProxy *pCEventProxy, __in AVEvent eventType, __in_opt PCWSTR type, __in_opt PCWSTR param, __in HRESULT failureHr, __deref_out EventItem **ppEventItem) | F037:203–235；F038:74–84 | CandidateMapped C:46–71、110–147主构造/提交合并；同步复制失败/引用转交/提交返回及id合同NeedsEvidence | Reviewed / [R007](../../reviews/m01-av/M01-D04-R007.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md) |
| M01-F037-M008 | HRESULT STDMETHODCALLTYPE CMediaEventProxy::EventItem::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppv) | F037:247–271；F038:90–93 | NeedsEvidence(mapping)，C:110–147；COM身份/基类查询/输出已核，托管映射待证，不判缺实现 | Reviewed / [R008](../../reviews/m01-av/M01-D04-R008.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md) |
| M01-F037-M009 | __override void CMediaEventProxy::EventItem::Run(void) | F037:283–376；F038:98–102 | CandidateMapped C:112–134及149–172 BuildPacket；序列化已有实现，准入取消/锁外回调/异常与关闭合同NeedsEvidence，不判缺实现 | Reviewed / [R009](../../reviews/m01-av/M01-D04-R009.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md) |
| M01-F037-M010 | CMediaEventProxy::EventItem::EventItem(__in UINT uiID, __in CEventProxy *pCEventProxy, __in AVEvent eventType, __in HRESULT failureHr) | F037:378–394；F038:105–110 | CandidateMapped C:46–71/110–147；项/代理引用、uiID及初始化失败合同待证 | Reviewed / [R010](../../reviews/m01-av/M01-D04-R010.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md) |
| M01-F037-M011 | virtual CMediaEventProxy::EventItem::~EventItem() | F037:396–407；F038:112–114 | CandidateMapped C:135–146；代理/字符串释放、部分初始化与队列处置合同待证 | Reviewed / [R011](../../reviews/m01-av/M01-D04-R011.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md)，关联I003 |
| M01-F037-M012 | HRESULT CMediaEventProxy::EventItem::Init(__in_opt PCWSTR type, __in_opt PCWSTR param) | F037:409–423；F038:116–120 | NeedsEvidence(mapping)，C:43–71/110–147保存托管字符串，必要下游149–172；同步复制失败、null/空串、长度与错误传播合同待证，不直接等同CopyHeapString | Reviewed / [R012](../../reviews/m01-av/M01-D04-R012.md) / [I004 NeedsEvidence](../../issues/m01-av/M01-AV-I004.md) |

## F038 宏实体（均限定于CMediaEventProxy::EventItem）

H=F038:69；真实宏S+shared/util/UtilLib/MemUtils.h:229–235。Q=F038:72；真实宏S+common/shared/milcom.h:53–57。inline是函数体，不是仅声明；基类Internal*另owner。STDMETHOD展开的STDMETHODCALLTYPE为合同记号，实际SDK配置另待证。

| methodId | 完整限定签名 | source | 映射 | review |
|---|---|---|---|---|
| M01-F038-M001 | __allocator inline __bcount(cb) void * __cdecl CMediaEventProxy::EventItem::operator new(size_t cb) | H→230 | CandidateMapped C:58–59/110；分配域/失败合同NeedsEvidence | Reviewed / [R013](../../reviews/m01-av/M01-D04-R013-015.md#r013--m01-f038-m001) / I004 NeedsEvidence |
| M01-F038-M002 | __allocator inline __bcount(cb) void * __cdecl CMediaEventProxy::EventItem::operator new[](size_t cb) | H→231 | UnmappedNeedsEvidence：C:110–147无项数组入口，不判缺实现 | Reviewed / [R014](../../reviews/m01-av/M01-D04-R013-015.md#r014--m01-f038-m002) / I004 NeedsEvidence |
| M01-F038-M003 | inline void __cdecl CMediaEventProxy::EventItem::operator delete(void *pv) | H→232 | UnmappedNeedsEvidence：C:135–146 Dispose非存储释放证明 | Reviewed / [R015](../../reviews/m01-av/M01-D04-R013-015.md#r015--m01-f038-m003) / I004 NeedsEvidence |
| M01-F038-M004 | inline void __cdecl CMediaEventProxy::EventItem::operator delete[](void *pv) | H→233 | UnmappedNeedsEvidence：数组存储WPFFree，C:110–147无对应证明 | Reviewed / [R016](../../reviews/m01-av/M01-D04-R016-018.md#r016--m01-f038-m004) / I004 NeedsEvidence |
| M01-F038-M005 | inline __bcount(cb) void * __cdecl CMediaEventProxy::EventItem::operator new(size_t cb, __bcount(cb) void *pv) | H→234 | UnmappedNeedsEvidence：真实memset(pv,0,cb)，C:110–147无外来缓冲入口 | Reviewed / [R017](../../reviews/m01-av/M01-D04-R016-018.md#r017--m01-f038-m005) / I004 NeedsEvidence |
| M01-F038-M006 | inline void __cdecl CMediaEventProxy::EventItem::operator delete(void *pv, void *) | H→235 | UnmappedNeedsEvidence：真实WPFFree(ProcessHeap,pv)，非空操作；C:58–69/135–146非存储释放证明 | Reviewed / [R018](../../reviews/m01-av/M01-D04-R016-018.md#r018--m01-f038-m006) / I004 NeedsEvidence |
| M01-F038-M007 | ULONG STDMETHODCALLTYPE CMediaEventProxy::EventItem::AddRef(void) | Q→54 | UnmappedNeedsEvidence：InternalAddRef真实转发，C:50代理引用与项自身引用不同层 | Reviewed / [R019](../../reviews/m01-av/M01-D04-R019-021.md#r019--m01-f038-m007) / I004 NeedsEvidence |
| M01-F038-M008 | ULONG STDMETHODCALLTYPE CMediaEventProxy::EventItem::Release(void) | Q→55 | UnmappedNeedsEvidence：InternalRelease归零delete；C:135–146处置非项COM计数证明 | Reviewed / [R020](../../reviews/m01-av/M01-D04-R019-021.md#r020--m01-f038-m008) / I004 NeedsEvidence |
| M01-F038-M009 | HRESULT STDMETHODCALLTYPE CMediaEventProxy::EventItem::QueryInterface(REFIID riid, void **ppvObject) | Q→56–57 | UnmappedNeedsEvidence：真实基类公共QI/项钩子已核，C:110–147身份消去合同待证 | Reviewed / [R021](../../reviews/m01-av/M01-D04-R019-021.md#r021--m01-f038-m009) / I004 NeedsEvidence |

4仅声明完整签名/source/映射见类型页D04-D001–D004；[独立支持review](../../reviews/m01-av/d04-declaration-support.md)已逐项交付并勾支持框，不新增定义或Reviewed；D04仍21/known21，M01仍83/known83。未知配置D04-S001–S005不计零；方法框Checked只表示静态交付，不是Equivalent/Passed。x86/x64/托管NotRun。
