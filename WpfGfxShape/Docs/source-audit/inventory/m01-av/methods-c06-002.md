# C06 方法库存 002：接口实现段续11定义

F023=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/evrpresenter.cpp`；F024=同目录`EvrPresenter.h`。M012–M019为已登记历史。本批M020–M024按真实顺序实读完整原体、头声明及candidate必要局部，五份独立报告各写后全文回读；本页登记M020–M022，另两项见003。Reviewed不等价于验收。范围均闭区间，声明/实现同键去重，ABI宏不擅展开。

| methodId | 完整定义签名 | F023签名范围 | F023完整定义 | 花括号体范围 | F024对应声明（同键去重） | 状态 |
|---|---|---|---|---|---|---|
| M01-F023-M012 | `STDMETHODIMP EvrPresenter::OnClockRestart(MFTIME SystemTime)` | 620–624 | 620–634 | 625–634 | 124–126 | Reviewed；[独立报告/N12](../../reviews/m01-av/M01-C06-M012.md) NeedsEvidence |
| M01-F023-M013 | `STDMETHODIMP EvrPresenter::OnClockSetRate(MFTIME systemTime, float flRate)` | 646–651 | 646–671 | 652–671 | 128–131，SystemTime大小写不另计 | Reviewed；[独立报告/N13](../../reviews/m01-av/M01-C06-M013.md) NeedsEvidence |
| M01-F023-M014 | `STDMETHODIMP EvrPresenter::GetSlowestRate(MFRATE_DIRECTION direction, BOOL fAllowThinning, __out float *pflRate)` | 682–688 | 682–715 | 689–715 | 136–140 | Reviewed；[独立报告/N14](../../reviews/m01-av/M01-C06-M014.md) NeedsEvidence |
| M01-F023-M015 | `STDMETHODIMP EvrPresenter::GetFastestRate(MFRATE_DIRECTION direction, BOOL fAllowThinning, __out float *pflRate)` | 727–733 | 727–780 | 734–780 | 142–146 | Reviewed；[独立报告/N15](../../reviews/m01-av/M01-C06-M015.md) NeedsEvidence |
| M01-F023-M016 | `HRESULT EvrPresenter::IsRateSupported(BOOL fAllowThinning, float flRate, __out_opt float *pflNearestRate)` | 792–798 | 792–835 | 799–835 | 148–152，STDMETHOD声明与HRESULT实现同键 | Reviewed；[独立报告/N16](../../reviews/m01-av/M01-C06-M016.md) NeedsEvidence |
| M01-F023-M017 | `STDMETHODIMP EvrPresenter::GetService(__in REFGUID guidService, __in REFIID riid, __deref_out LPVOID *ppvObject)` | 847–853 | 847–921 | 854–921 | 157–161 | Reviewed；[独立报告/N17](../../reviews/m01-av/M01-C06-M017.md) NeedsEvidence |
| M01-F023-M018 | `STDMETHODIMP EvrPresenter::GetNativeVideoSize(__inout_opt SIZE *pszVideo, __inout_opt SIZE *pszARVideo)` | 933–940 | 933–997 | 941–997 | 166–169 | Reviewed；[独立报告/N18](../../reviews/m01-av/M01-C06-M018.md) NeedsEvidence |
| M01-F023-M019 | `STDMETHODIMP EvrPresenter::SetAspectRatioMode(__in DWORD dwAspectRatioMode)` | 1009–1013 | 1009–1041 | 1014–1041 | 186–188 | Reviewed；[独立报告/N19](../../reviews/m01-av/M01-C06-M019.md) NeedsEvidence |
| M01-F023-M020 | `STDMETHODIMP EvrPresenter::GetAspectRatioMode(__out DWORD *pdwAspectRatioMode)` | 1052–1056 | 1052–1077 | 1057–1077 | 190–192 | Reviewed；[独立报告/N20](../../reviews/m01-av/M01-C06-M020.md) NeedsEvidence |
| M01-F023-M021 | `STDMETHODIMP EvrPresenter::SetFullscreen(__in BOOL fFullscreen)` | 1088–1092 | 1088–1104 | 1093–1104 | 228–230 | Reviewed；[独立报告/N21](../../reviews/m01-av/M01-C06-M021.md) NeedsEvidence |
| M01-F023-M022 | `STDMETHODIMP EvrPresenter::GetFullscreen(__out BOOL *pfFullscreen)` | 1115–1119 | 1115–1134 | 1120–1134 | 232–234 | Reviewed；[独立报告/N22](../../reviews/m01-av/M01-C06-M022.md) NeedsEvidence |

历史目录实读cpp620–1220，本页仅计至1134的11完整定义；1136–1138接口分段是自然边界。建目录known907→918为历史不重计。本批本页实读cpp1052–1134及h190–192、228–234；candidate必要局部见报告，不证明全renderer。

本页known11 / Reviewed11 / NotReviewed0；C06 known94 / Reviewed24 / NotReviewed70；M01 known990 / Reviewed920 / NotReviewed70。本批Reviewed增加5（本页3、003页2），known不增加，历史不重计。[真实签名框002](../../checklists/m01-av/methods-c06-002.md)M020–M022三框已实际勾选并全文回读；此前8框保持已勾。五份新报告均先写后全文回读再登记；types仅补报告链接，唯一索引同步当前计数。

本批止于M024。下一真实未勾签名：M01-F023-M025 `DWORD EvrPresenter::DisplayHeight(void)`；签名1211–1215；定义1211–1232；体1216–1232；h249–252。仅清单，不启动审查。

声明/宏/F025与配置处置仍见[types-c06](types-c06.md)，不混计、不扩读C07。文档known不是全局分母，完整C06/M01分母Unknown / MethodInventoryIncomplete。本批五项source=SourceLocated，mapping/finding=NeedsEvidence，Confirmed0；CandidateOnly，不证明全EVR、不推等价、不判缺实现、不修复。

- [x] 本页11/11有限静态Reviewed；仅静态交付，不代表下列验收门通过。
- [ ] C06完整方法目录/支持配置闭包：Unknown。
- [ ] 候选映射及问题验收：NeedsEvidence。
- [ ] C06/M01/全部13模块第二阶段父验收：Unknown。
- [ ] 第三阶段：Stage3GlobalLocked，全部13模块第二阶段全部结束且另获授权前不解锁、不修复。

本批止于M024。x86/x64/托管NotRun；仅文档，无委派、终端脚本、运行、构建测试发布、源码修改、修复或artifacts整理；queue不改。写后立即全文回读。
