# C01 完整签名框001

[组](checklist-002.md) · [inventory001](../../inventory/m01-av/methods-c01-001.md) · [类型/去重](../../inventory/m01-av/types-c01.md) · [下一页](methods-c01-002.md)。ID前缀M01-F010-；default；本页10个定义。勾选只代表有限静态Reviewed，不是等价/Passed。

- [x] M001 `void TimerWrapper::SetUnderlyingClock(__in IMFClock *pIMFClock)` cpp:18–41；有限静态Reviewed，[独立报告](../../reviews/m01-av/M01-C01-M001.md)已写后全文回读；[I001](../../issues/m01-av/M01-C01-I001.md) NeedsEvidence，Confirmed0。C01 Reviewed6/known28；不代表映射/支持/父验收。
- [x] M002 `IMFClock * TimerWrapper::GetUnderlyingClockNoAddRef(void)` cpp:43–50；有限静态Reviewed；[独立报告](../../reviews/m01-av/M01-C01-M002.md)已全文回读；[M002-N01](../../issues/m01-av/M01-C01-I001.md#m002-n01借用指针与观察责任) NeedsEvidence。
- [x] M003 `void TimerWrapper::ClockPaused(void)` cpp:61–74；有限静态Reviewed；[独立报告](../../reviews/m01-av/M01-C01-M003.md)已全文回读；[M003-N01](../../issues/m01-av/M01-C01-I001.md#m003-n01暂停状态与冻结时间) NeedsEvidence。
- [x] M004 `void TimerWrapper::ClockStopped(void)` cpp:85–98；有限静态Reviewed；[独立报告](../../reviews/m01-av/M01-C01-M004.md)已全文回读；[M004-N01](../../issues/m01-av/M01-C01-I001.md#m004-n01停止通知与重置责任) NeedsEvidence。
- [x] M005 `HRESULT TimerWrapper::GetTime(__in LONGLONG defaultTime, __out LONGLONG *pCurrentTime, __out_opt DWORD *pContinuityKey)` cpp:109–202；复杂独占，有限静态Reviewed；[独立报告](../../reviews/m01-av/M01-C01-M005.md)已全文回读；[M005-N01](../../issues/m01-av/M01-C01-I001.md#m005-n01取时状态错误连续性与单位) NeedsEvidence。
- [x] M006 `HRESULT TimerWrapper::GetRenderTime(__out LONGLONG *pCurrentTime, __out_opt DWORD *pContinuityKey)` cpp:216–224；有限静态Reviewed；[独立报告](../../reviews/m01-av/M01-C01-M006.md)已全文回读；[M006-N01](../../issues/m01-av/M01-C01-I001.md#m006-n01render默认值与候选调度入口) NeedsEvidence。
- [x] M007 `HRESULT TimerWrapper::GetMixTime(__out LONGLONG *pCurrentTime, __out_opt DWORD *pContinuityKey)` cpp:248–256；有限静态Reviewed；[独立段报告](../../reviews/m01-av/M01-C01-M007-M011.md#m007getmixtime)已全文回读；I001 M007-N01 NeedsEvidence。
- [x] M008 `TimerWrapper::TimerWrapper(void)` cpp:261–271；有限静态Reviewed；[独立段报告](../../reviews/m01-av/M01-C01-M007-M011.md#m008timerwrapper构造)已全文回读；I001 M008-N01 NeedsEvidence。
- [x] M009 `TimerWrapper::~TimerWrapper(void)` cpp:273–282；有限静态Reviewed；[独立段报告](../../reviews/m01-av/M01-C01-M007-M011.md#m009timerwrapper析构)已全文回读；I001 M009-N01 NeedsEvidence。
- [x] M010 `HRESULT TimerWrapper::Init(__in UINT uiID, __in EvrPresenter *pEvrPresenter, __in InvokeMethod method)` cpp:293–313；有限静态Reviewed；[独立段报告](../../reviews/m01-av/M01-C01-M007-M011.md#m010init)已全文回读；I001 M010-N01 NeedsEvidence。

最新：本页Reviewed10/known10；合并次页M011后C01 Reviewed11/known28，M01 Reviewed755/known772。上方6/28为前批历史；本批仅M007–M011新增5，mapping/finding=NeedsEvidence，Confirmed0，x86/x64/托管NotRun。

## 组支持与验收（Unknown，不勾）

- [ ] 全28个纳入定义Reviewed；后页002/003尚未审。
- [ ] RenderClock纯虚声明、InvokeMethod typedef、D001–D004仅声明的跨文件闭包处置；本地分类已证，不代表全树无定义。
- [ ] precomp.hpp/ClockWrapper.tmh/WPP及接口/诊断/错误处理宏的producer/consumer、配置与架构证据验收。
- [ ] 每方法候选映射缺口及CandidateOnly边界逐项排查并验收；定位入口不代替审查。
- [ ] NeedsEvidence逐项验收及静态交付处置决定；无决定不勾父门。
- [ ] inventory↔queue↔checklist↔review/issues全组双向对账，无遗漏/重复/未分派。

本轮禁止运行/修复；x86/x64/托管NotRun；M01分母Unknown，Stage3GlobalLocked直至13模块二阶段全审与验收完成并另获授权。
