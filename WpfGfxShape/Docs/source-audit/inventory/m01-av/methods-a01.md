# M01 A01 方法清单

[类型/完整读取及分类](types-a01.md) · [签名框](../../checklists/m01-av/methods-a01.md) · [当前进度唯一真源](../../reviews/m01-av/index.md)。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；F001=activate.cpp，F002=activate.h；owner=M01。
known19=cpp13+宏6；本地显式/宏枚举完成，完整继承/生成/配置闭包Unknown，非全模块分母。所有source=SourceLocated；x86/x64均NotRun；无运行通过或等价结论。
D=本体无显式条件分支；H=F002:78实例化，真实定义WpfGfx/shared/util/UtilLib/MemUtils.h:229–235；共享PERFMETER/DBG/SDK配置待证。宏签名__allocator/__bcount等注解见类型页所引原定义，不改变方法键；不重复共享定义计数。
本表初始review=NotReviewed；只有报告交付回读后更新对应行。不把建清单算作审查。

| methodId | 限定类型+完整签名 | 定义；声明；分支 | mapping | review | finding | 批次 |
|---|---|---|---|---|---|---|
| M01-F001-M001 | MFLockWrapper::MFLockWrapper(void) | cpp:28–39；h:30–32；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [A01首批报告已回读](../../reviews/m01-av/M01-A01-M001-002.md) |
| M01-F001-M002 | MFLockWrapper::~MFLockWrapper(void) | cpp:41–46；h:34–36；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [A01首批报告已回读](../../reviews/m01-av/M01-A01-M001-002.md) |
| M01-F001-M003 | HRESULT MFLockWrapper::Init(void) const | cpp:48–55；h:38–41；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [报告已回读](../../reviews/m01-av/M01-A01-M003.md) |
| M01-F001-M004 | void MFLockWrapper::Lock(void) | cpp:57–72；h:43–46；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [报告已回读](../../reviews/m01-av/M01-A01-M004.md) |
| M01-F001-M005 | void MFLockWrapper::Unlock(void) | cpp:74–84；h:48–51；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [报告已回读](../../reviews/m01-av/M01-A01-M005.md) |
| M01-F001-M006 | static HRESULT MFActivate::Create(__in UINT uiID, __in CWmpStateEngine *pWmpStateEngine, __deref_out MFActivateObj **ppMFActivateObj) | cpp:99–130；h:80–86；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独占报告已回读](../../reviews/m01-av/M01-A01-M006.md) |
| M01-F001-M007 | HRESULT STDMETHODCALLTYPE MFActivate::DetachObject(void) | cpp:142–161；h:88–89；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独立报告已完整回读](../../reviews/m01-av/M01-A01-M007.md) |
| M01-F001-M008 | HRESULT STDMETHODCALLTYPE MFActivate::ShutdownObject(void) | cpp:172–196；h:91–92；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独立报告已回读](../../reviews/m01-av/M01-A01-M008.md) |
| M01-F001-M009 | HRESULT STDMETHODCALLTYPE MFActivate::ActivateObject(__in REFIID riid, __deref_out void **ppv) | cpp:207–248；h:94–97；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [复杂独占页已回读](../../reviews/m01-av/M01-A01-M009.md) |
| M01-F001-M010 | void * MFActivate::GetInterface(__in REFIID riid) | cpp:263–283；h:101–104；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独立报告已完整回读](../../reviews/m01-av/M01-A01-M010.md) |
| M01-F001-M011 | MFActivate::MFActivate(__in UINT uiID, __in CWmpStateEngine *pWmpStateEngine) | cpp:286–297；h:106–109；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独立报告已完整回读](../../reviews/m01-av/M01-A01-M011.md) |
| M01-F001-M012 | MFActivate::~MFActivate(void) | cpp:299–308；h:111–113；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独立报告已完整回读](../../reviews/m01-av/M01-A01-M012.md) |
| M01-F001-M013 | HRESULT MFActivate::Init(void) | cpp:324–342；h:129–132；D | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独立报告已完整回读](../../reviews/m01-av/M01-A01-M013.md) |
| M01-F002-M001 | __allocator inline __bcount(cb) void * __cdecl MFActivate::operator new(size_t cb) | H:230 | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独立段已完整回读](../../reviews/m01-av/M01-A01-F002-M001-003.md) |
| M01-F002-M002 | __allocator inline __bcount(cb) void * __cdecl MFActivate::operator new[](size_t cb) | H:231 | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独立段已完整回读](../../reviews/m01-av/M01-A01-F002-M001-003.md) |
| M01-F002-M003 | inline void __cdecl MFActivate::operator delete(void * pv) | H:232 | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独立段已完整回读](../../reviews/m01-av/M01-A01-F002-M001-003.md) |
| M01-F002-M004 | inline void __cdecl MFActivate::operator delete[](void * pv) | H:233 | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独立段已完整回读](../../reviews/m01-av/M01-A01-F002-M004-006.md) |
| M01-F002-M005 | inline __bcount(cb) void * __cdecl MFActivate::operator new(size_t cb, __bcount(cb) void * pv) | H:234 | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独立段已完整回读](../../reviews/m01-av/M01-A01-F002-M004-006.md) |
| M01-F002-M006 | inline void __cdecl MFActivate::operator delete(void * pv, void *) | H:235 | UnmappedNeedsEvidence | Reviewed | M01-AV-I006 NeedsEvidence | [独立段已完整回读](../../reviews/m01-av/M01-A01-F002-M004-006.md) |

mapping NeedsEvidence表示本轮未建立逐方法映射；非CandidateMapped/NotImplemented。未审行finding NoneRecorded仅表示未记录，不是无缺陷。
四仅声明D001–D004另列类型页，不纳入19；[逐项支持处置报告已交付回读](../../reviews/m01-av/a01-declaration-support.md)，对应独立支持框已勾，均私有非纯虚禁拷贝声明，不增加定义Reviewed，也不推缺实现。前向声明/别名不新增方法；没有本地自由函数。CandidateOnly全量清单、模板实例及宏生成/配置支持闭包仍待证，父门未勾，不假造零项。下一组已按真实queue-a建立A02完整27项清单，全部NotReviewed；累计Reviewed166 / known193，完整分母Unknown。
