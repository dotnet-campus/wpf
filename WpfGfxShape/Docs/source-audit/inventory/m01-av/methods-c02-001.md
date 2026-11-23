# C02 方法001：M001–M008

[类型/计数规则](types-c02.md)；[下一页](methods-c02-002.md)。全部限定类型CEvrFilterWrapper；配置default；F021=cpp、F022=h（完整路径见types）。返回HRESULT的COM方法保留STDMETHOD调用约定；SAL如下。候选A=`WpfGfxShape/Code/WpfGfxShape/Core/Av/SystemMediaSource.cs`；B=同目录`VideoComposition.cs`；C=同目录`IndependentMediaIdentity.cs`（仅报告列出的实际局部）。均CandidateOnly / NeedsEvidence，非等价映射。

| ID | 完整签名 | 定义；声明 | candidate / review |
|---|---|---|---|
| M01-F021-M001 | static HRESULT CEvrFilterWrapper::Create(__in UINT id, __deref_out CEvrFilterWrapper **ppCEvrFilterWrapper) | cpp35–65；h30–35 | A / Reviewed（有限静态）；[报告/N01–N03 NeedsEvidence](../../reviews/m01-av/M01-C02-M001.md) |
| M01-F021-M002 | void CEvrFilterWrapper::SwitchToInnerIMediaSeeking(void) | cpp68–76；h37–40 | A/B/C状态局部 / Reviewed（有限静态）；[独立段/N002 NeedsEvidence](../../reviews/m01-av/M01-C02-M002-M006.md#m002--switchtoinnerimediaseeking) |
| M01-F021-M003 | ULONG STDMETHODCALLTYPE CEvrFilterWrapper::AddRef(void) | cpp83–90；h45 | A→C:914–918、槽1 / Reviewed（有限静态）；[独立段/N003 NeedsEvidence](../../reviews/m01-av/M01-C02-M002-M006.md#m003--addref) |
| M01-F021-M004 | ULONG STDMETHODCALLTYPE CEvrFilterWrapper::Release(void) | cpp92–111；h46 | A→C:920–951、槽2 / Reviewed（有限静态）；[独立段/N004 NeedsEvidence](../../reviews/m01-av/M01-C02-M002-M006.md#m004--release) |
| M01-F021-M005 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::QueryInterface(__in REFIID riid, __deref_out void **ppvObject) | cpp113–143；h47 | A→C:897–912、槽0 / Reviewed（有限静态）；[独立段/N005 NeedsEvidence](../../reviews/m01-av/M01-C02-M002-M006.md#m005--queryinterface) |
| M01-F021-M006 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::GetCapabilities(__out DWORD *pCapabilities) | cpp149–175；h52–54 | A/B/C槽表局部 / Reviewed（有限静态）；[独立段/N006 NeedsEvidence](../../reviews/m01-av/M01-C02-M002-M006.md#m006--getcapabilities) |
| M01-F021-M007 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::CheckCapabilities(__in DWORD *pCapabilities) | cpp177–188；h56–58 | A/B；C CanPause/槽表局部 / Reviewed（有限静态）；[独立段/N007 NeedsEvidence](../../reviews/m01-av/M01-C02-M007-M011.md#m007--checkcapabilities) |
| M01-F021-M008 | HRESULT STDMETHODCALLTYPE CEvrFilterWrapper::SetTimeFormat(__in const GUID *pFormat) | cpp190–201；h60–62 | A/B；C Position/槽表局部 / Reviewed（有限静态）；[独立段/N008 NeedsEvidence](../../reviews/m01-av/M01-C02-M007-M011.md#m008--settimeformat) |

本页known8 / Reviewed8（M001–M008）。本轮M007–M011五段报告1–69已全文回读并登记[真实框](../../checklists/m01-av/methods-c02-001.md)，支持局部不另计。N007–N011及既有待证项均在对应报告内；CandidateOnly / NeedsEvidence、Confirmed0。当前全组及模块计数仅见[唯一index](../../reviews/m01-av/index.md)，不在所有文件复制动态累计。仅本地枚举完整，完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率；支持/配置/映射及C02/M01/全部13模块父验收Unknown未勾，Stage3GlobalLocked至全13模块二阶段结束且另获授权。本轮止于M011，不自动领取新范围。
