# C02 方法003：M017–M025

[类型/规则](types-c02.md)；[上一页](methods-c02-002.md)；[下一页](methods-c02-004.md)。default；F021 cpp、F022 h。候选A=SystemMediaSource.cs全文1–59、B=VideoComposition.cs全文1–58，完整路径见001；C=同目录IndependentMediaIdentity.cs，仅报告列明的实际必要局部。全部CandidateOnly / NeedsEvidence，非等价映射。

| ID（M01-F021-） | 完整签名 | 定义；声明 | candidate / review |
|---|---|---|---|
| M017 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetStopPosition(__out LONGLONG *pStop) | cpp337–349；h103–105 | A/B/C槽表边界 / Reviewed（有限静态）；[独立段/N017](../../reviews/m01-av/M01-C02-M017-M021.md#m017--getstopposition) |
| M018 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::SetRate(__in double dRate) | cpp351–363；h107–109 | A/B；C Rate/BeginPlay / Reviewed（有限静态）；[独立段/N018](../../reviews/m01-av/M01-C02-M017-M021.md#m018--setrate) |
| M019 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetRate(__out double *pdRate) | cpp365–377；h111–113 | A/B；C目标倍率/Progress/槽表边界 / Reviewed（有限静态）；[独立段/N019](../../reviews/m01-av/M01-C02-M017-M021.md#m019--getrate) |
| M020 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetDuration(__out LONGLONG *pDuration) | cpp379–391；h115–117 | A/B；C Length/QueryLength / Reviewed（有限静态）；[独立段/N020](../../reviews/m01-av/M01-C02-M017-M021.md#m020--getduration) |
| M021 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetAvailable(__out_opt LONGLONG *pEarliest, __out_opt LONGLONG *pLatest) | cpp393–406；h119–122 | A/B；C Progress/Length/槽表边界 / Reviewed（有限静态）；[独立段/N021](../../reviews/m01-av/M01-C02-M017-M021.md#m021--getavailable) |
| M022 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetPreroll(__out LONGLONG *pllPreroll) | cpp408–420；h124–126 | A/B；C槽表/Query / Reviewed；[M022/N022](../../reviews/m01-av/M01-C02-M022-M026.md#m022--getpreroll) |
| M023 | CEvrFilterWrapper::CEvrFilterWrapper(__in UINT uiID) | cpp427–437；h130–132 | C构造132–137/Create139–145；A.Create / Reviewed；[M023/N023](../../reviews/m01-av/M01-C02-M022-M026.md#m023--cevrfilterwrapper) |
| M024 | virtual CEvrFilterWrapper::~CEvrFilterWrapper() | cpp439–452；h134–136 | C.Release920–933/FreeIdentityAsync935–946/FreeIdentity948 / Reviewed；[M024/N024](../../reviews/m01-av/M01-C02-M022-M026.md#m024--cevrfilterwrapper) |
| M025 | HRESULT CEvrFilterWrapper::Init(void) | cpp464–512；h138–140（空参数声明） | A.Create；C.Create/AttachEvents/Query/BuildVtable / Reviewed；[M025/N025](../../reviews/m01-av/M01-C02-M022-M026.md#m025--init) |

本页known9 / Reviewed9（有限静态）。M022–M026既有报告1–74全文实读，四个真实签名核对后勾[真实框003](../../checklists/m01-av/methods-c02-003.md)并全文回读。N022–N026在报告内独立记录，Confirmed0；当前累计仅见[唯一index](../../reviews/m01-av/index.md)。必要支持不另计Reviewed；余宏不自动计审。完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率；支持/配置/映射及C02/M01/全部13模块父验收Unknown未勾，Stage3GlobalLocked至全部13模块第二阶段结束且另获授权。不修复、不推等价或缺实现。
