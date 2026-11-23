# C06 002 完整签名清单（M012–M022已勾，11/11）

F023=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/evrpresenter.cpp；F024=同目录EvrPresenter.h。M012–M019历史不重计。本批M020–M024按真实顺序完成有限静态审查，五份独立报告均写后全文回读；本页登记M020–M022，其余两项见003。勾选非等价或验收通过。范围均闭区间；声明与实现同键去重。详见[库存002](../../inventory/m01-av/methods-c06-002.md)。

- [x] M01-F023-M012 `STDMETHODIMP EvrPresenter::OnClockRestart(MFTIME SystemTime)`；签名620–624；定义620–634；体625–634；h124–126；Reviewed；[独立报告/N12](../../reviews/m01-av/M01-C06-M012.md) NeedsEvidence。
- [x] M01-F023-M013 `STDMETHODIMP EvrPresenter::OnClockSetRate(MFTIME systemTime, float flRate)`；签名646–651；定义646–671；体652–671；h128–131；Reviewed；[独立报告/N13](../../reviews/m01-av/M01-C06-M013.md) NeedsEvidence。
- [x] M01-F023-M014 `STDMETHODIMP EvrPresenter::GetSlowestRate(MFRATE_DIRECTION direction, BOOL fAllowThinning, __out float *pflRate)`；签名682–688；定义682–715；体689–715；h136–140；Reviewed；[独立报告/N14](../../reviews/m01-av/M01-C06-M014.md) NeedsEvidence。
- [x] M01-F023-M015 `STDMETHODIMP EvrPresenter::GetFastestRate(MFRATE_DIRECTION direction, BOOL fAllowThinning, __out float *pflRate)`；签名727–733；定义727–780；体734–780；h142–146；Reviewed；[独立报告/N15](../../reviews/m01-av/M01-C06-M015.md) NeedsEvidence。
- [x] M01-F023-M016 `HRESULT EvrPresenter::IsRateSupported(BOOL fAllowThinning, float flRate, __out_opt float *pflNearestRate)`；签名792–798；定义792–835；体799–835；h148–152；Reviewed；[独立报告/N16](../../reviews/m01-av/M01-C06-M016.md) NeedsEvidence。
- [x] M01-F023-M017 `STDMETHODIMP EvrPresenter::GetService(__in REFGUID guidService, __in REFIID riid, __deref_out LPVOID *ppvObject)`；签名847–853；定义847–921；体854–921；h157–161；Reviewed；[独立报告/N17](../../reviews/m01-av/M01-C06-M017.md) NeedsEvidence。
- [x] M01-F023-M018 `STDMETHODIMP EvrPresenter::GetNativeVideoSize(__inout_opt SIZE *pszVideo, __inout_opt SIZE *pszARVideo)`；签名933–940；定义933–997；体941–997；h166–169；Reviewed；[独立报告/N18](../../reviews/m01-av/M01-C06-M018.md) NeedsEvidence。
- [x] M01-F023-M019 `STDMETHODIMP EvrPresenter::SetAspectRatioMode(__in DWORD dwAspectRatioMode)`；签名1009–1013；定义1009–1041；体1014–1041；h186–188；Reviewed；[独立报告/N19](../../reviews/m01-av/M01-C06-M019.md) NeedsEvidence。
- [x] M01-F023-M020 `STDMETHODIMP EvrPresenter::GetAspectRatioMode(__out DWORD *pdwAspectRatioMode)`；签名1052–1056；定义1052–1077；体1057–1077；h190–192；Reviewed；[独立报告/N20](../../reviews/m01-av/M01-C06-M020.md) NeedsEvidence。
- [x] M01-F023-M021 `STDMETHODIMP EvrPresenter::SetFullscreen(__in BOOL fFullscreen)`；签名1088–1092；定义1088–1104；体1093–1104；h228–230；Reviewed；[独立报告/N21](../../reviews/m01-av/M01-C06-M021.md) NeedsEvidence。
- [x] M01-F023-M022 `STDMETHODIMP EvrPresenter::GetFullscreen(__out BOOL *pfFullscreen)`；签名1115–1119；定义1115–1134；体1120–1134；h232–234；Reviewed；[独立报告/N22](../../reviews/m01-av/M01-C06-M022.md) NeedsEvidence。

本页known11 / Reviewed11 / NotReviewed0；C06 known94 / Reviewed24 / NotReviewed70；M01 known990 / Reviewed920 / NotReviewed70。本批五方法Reviewed增加5，known不增加；本页增加3、003页增加2，历史不重计。OnClockSetRate参数大小写、IsRateSupported声明STDMETHOD/实现HRESULT不产生额外方法。至cpp1134接口实现段自然边界。

本批止于M024。下一真实未勾签名：M01-F023-M025 `DWORD EvrPresenter::DisplayHeight(void)`；签名1211–1215；定义1211–1232；体1216–1232；h249–252。仅清单，不启动审查。

仅声明4、宏支持、F025归C07的8个inline声明、配置Unknown单列[types-c06](../../inventory/m01-av/types-c06.md)，不计本片known。本批候选必要局部及逐项待证见五份独立报告，CandidateOnly / NeedsEvidence，不证明全renderer。

- [ ] C06完整方法目录/支持配置闭包：Unknown / MethodInventoryIncomplete。
- [ ] 候选映射及问题验收：NeedsEvidence。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] 第三阶段：Stage3GlobalLocked，全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本页M020–M022三框实际勾选并附独立报告，003页M023–M024同步登记；此前8框保持已勾。支持Unknown、映射NeedsEvidence、Confirmed0，非等价、非缺实现、非验收。x86/x64/托管NotRun；无委派、终端脚本、运行、构建测试发布、源码修改、修复或artifacts整理；queue不改。写后立即全文回读。
