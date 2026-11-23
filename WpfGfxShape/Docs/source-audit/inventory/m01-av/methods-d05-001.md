# D05 方法source与映射 1/3

[类型/分类](types-d05-001.md) · [下一页](methods-d05-002.md) · [独立框](../../checklists/m01-av/methods-d05.md)

F076=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/WmpEventHandler.cpp；F077=同目录WmpEventHandler.h。
所有签名均完整限定CWmpEventHandler；STDMETHOD归一化HRESULT STDMETHODCALLTYPE，事件调用约定取h，cpp参数名差异不另计重载。source=SourceLocated；初始review=NotReviewed。候选映射均NeedsEvidence，非NotImplemented。
A=Core/Av/MediaEventProxy.cs:24–44、73–108；B=Core/Av/IndependentMediaIdentity.cs:9–85，均相对WpfGfxShape/Code/WpfGfxShape/，仅RelatedCandidate，不证明逐方法实现。

| methodId | 完整签名 | cpp定义 / h匹配声明 | 映射与review |
|---|---|---|---|
| M01-F076-M001 | CWmpEventHandler::CWmpEventHandler(__in MediaInstance *pMediaInstance, __in CWmpStateEngine *pStateEngine) | 21–36 / 141–144 | A/B RelatedCandidate；I005 NeedsEvidence；[Reviewed R001](../../reviews/m01-av/M01-D05-R001.md) |
| M01-F076-M002 | virtual CWmpEventHandler::~CWmpEventHandler(void) | 45–52 / 146–149 | A/B RelatedCandidate；I005 NeedsEvidence；[Reviewed R002](../../reviews/m01-av/M01-D05-R002.md) |
| M01-F076-M003 | static HRESULT CWmpEventHandler::Create(__in MediaInstance *pMediaInstance, __in CWmpStateEngine *pStateEngine, __deref_out CWmpEventHandler **ppEventHandler) | 61–77 / 40–46 | A:28–39/B:57–75 RelatedCandidate；I005 NeedsEvidence；[Reviewed R003](../../reviews/m01-av/M01-D05-R003.md) |
| M01-F076-M004 | HRESULT STDMETHODCALLTYPE CWmpEventHandler::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject) | 87–121 / 138 | B身份相关；UnmappedNeedsEvidence；I005；[Reviewed R004](../../reviews/m01-av/M01-D05-R004.md) |
| M01-F076-M005 | HRESULT STDMETHODCALLTYPE CWmpEventHandler::Invoke(__in DISPID dispIdMember, __in REFIID riid, __in LCID lcid, __in WORD wFlags, __in_ecount(1) DISPPARAMS FAR *pDispParams, __in VARIANT FAR *pVarResult, __in EXCEPINFO FAR *pExcepInfo, __out_ecount(1) unsigned int FAR *puArgErr) | 130–339 / 70–78 | A/B事件入口相关；UnmappedNeedsEvidence；I005；[Reviewed R005](../../reviews/m01-av/M01-D05-R005.md) |
| M01-F076-M006 | void STDMETHODCALLTYPE CWmpEventHandler::OpenStateChange(long newState) | 349–378 / 81 | B状态相关；I005 NeedsEvidence；[Reviewed R006](../../reviews/m01-av/M01-D05-R006.md) |
| M01-F076-M007 | void STDMETHODCALLTYPE CWmpEventHandler::PlayStateChange(long newState) | 387–414 / 82 | B状态相关；I005 NeedsEvidence；[Reviewed R007](../../reviews/m01-av/M01-D05-R007.md) |
| M01-F076-M008 | void STDMETHODCALLTYPE CWmpEventHandler::AudioLanguageChange(long LangID) | 423–428 / 83 | A/B仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R008](../../reviews/m01-av/M01-D05-R008-010.md) |
| M01-F076-M009 | void STDMETHODCALLTYPE CWmpEventHandler::StatusChange(void) | 437–442 / 84 | A/B仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R009](../../reviews/m01-av/M01-D05-R008-010.md) |
| M01-F076-M010 | void STDMETHODCALLTYPE CWmpEventHandler::ScriptCommand(BSTR scType, BSTR Param) | 451–468 / 85 | A:43–73、110–173字符串事件相关；I005 NeedsEvidence；[Reviewed R010](../../reviews/m01-av/M01-D05-R008-010.md) |
| M01-F076-M011 | void STDMETHODCALLTYPE CWmpEventHandler::NewStream(void) | 477–482 / 86 | A/B仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R011](../../reviews/m01-av/M01-D05-R011-015.md) |
| M01-F076-M012 | void STDMETHODCALLTYPE CWmpEventHandler::Disconnect(long Result) | 491–496 / 87 | A/B仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R012](../../reviews/m01-av/M01-D05-R011-015.md) |
| M01-F076-M013 | void STDMETHODCALLTYPE CWmpEventHandler::Buffering(VARIANT_BOOL Start) | 505–510 / 88 | B状态相关；UnmappedNeedsEvidence；I005；[Reviewed R013](../../reviews/m01-av/M01-D05-R011-015.md) |
| M01-F076-M014 | void STDMETHODCALLTYPE CWmpEventHandler::Error(void) | 519–530 / 89 | B:624–637/77–89、A:42–71失败通道相关；UnmappedNeedsEvidence；I005；[Reviewed R014](../../reviews/m01-av/M01-D05-R011-015.md) |
| M01-F076-M015 | void STDMETHODCALLTYPE CWmpEventHandler::Warning(long WarningType, long Param, BSTR Description) | 539–544 / 90 | B:57–89、A:42–71仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R015](../../reviews/m01-av/M01-D05-R011-015.md) |
| M01-F076-M016 | void STDMETHODCALLTYPE CWmpEventHandler::EndOfStream(long Result) | 553–567 / 91 | B:205–208、422–430（owner）、613–623/A:42–71 RelatedCandidate；I005 NeedsEvidence；[Reviewed R016](../../reviews/m01-av/M01-D05-R016.md) |
| M01-F076-M017 | void STDMETHODCALLTYPE CWmpEventHandler::PositionChange(double oldPosition, double newPosition) | 576–594 / 92 | B:662–818 seek完成相关；RelatedCandidate；I005 NeedsEvidence；[Reviewed R017](../../reviews/m01-av/M01-D05-R017.md) |
| M01-F076-M018 | void STDMETHODCALLTYPE CWmpEventHandler::MarkerHit(long MarkerNum) | 603–608 / 93 | A:42–71/B:57–89仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R018](../../reviews/m01-av/M01-D05-R018-021.md#r018--m01-f076-m018markerhit) |
| M01-F076-M019 | void STDMETHODCALLTYPE CWmpEventHandler::DurationUnitChange(long NewDurationUnit) | 618–623 / 94 | A:42–71/B:57–89仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R019](../../reviews/m01-av/M01-D05-R018-021.md#r019--m01-f076-m019durationunitchange) |
| M01-F076-M020 | void STDMETHODCALLTYPE CWmpEventHandler::CdromMediaChange(long CdromNum) | 632–637 / 95 | A:42–71/B:57–89仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R020](../../reviews/m01-av/M01-D05-R018-021.md#r020--m01-f076-m020cdrommediachange) |
| M01-F076-M021 | void STDMETHODCALLTYPE CWmpEventHandler::PlaylistChange(__in_ecount(1) IDispatch *Playlist, WMPPlaylistChangeEventType change) | 646–651 / 96 | A:42–71/B:57–89仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R021](../../reviews/m01-av/M01-D05-R018-021.md#r021--m01-f076-m021playlistchange) |
| M01-F076-M022 | void STDMETHODCALLTYPE CWmpEventHandler::CurrentPlaylistChange(WMPPlaylistChangeEventType change) | 660–665 / 97 | A:42–71/B:57–89仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R022](../../reviews/m01-av/M01-D05-R022-026.md#r022--m01-f076-m022currentplaylistchange) |
| M01-F076-M023 | void STDMETHODCALLTYPE CWmpEventHandler::CurrentPlaylistItemAvailable(BSTR bstrItemName) | 674–679 / 98 | A:42–71/B:57–89仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R023](../../reviews/m01-av/M01-D05-R022-026.md#r023--m01-f076-m023currentplaylistitemavailable) |
| M01-F076-M024 | void STDMETHODCALLTYPE CWmpEventHandler::MediaChange(__in_ecount(1) IDispatch *Item) | 688–693 / 99 | A:42–71/B:57–89仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R024](../../reviews/m01-av/M01-D05-R022-026.md#r024--m01-f076-m024mediachange) |
| M01-F076-M025 | void STDMETHODCALLTYPE CWmpEventHandler::CurrentMediaItemAvailable(BSTR bstrItemName) | 702–707 / 100 | A:42–71/B:57–89仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R025](../../reviews/m01-av/M01-D05-R022-026.md#r025--m01-f076-m025currentmediaitemavailable) |
| M01-F076-M026 | void STDMETHODCALLTYPE CWmpEventHandler::CurrentItemChange(__in_ecount(1) IDispatch *pdispMedia) | 716–721 / 101 | A:42–71/B:57–89仅事件相关；UnmappedNeedsEvidence；I005；[Reviewed R026](../../reviews/m01-av/M01-D05-R022-026.md#r026--m01-f076-m026currentitemchange) |

此页26个显式定义；匹配h声明去重，不以表格展开代替行为review。事件行为、候选闭包、配置及父门仍待证。
