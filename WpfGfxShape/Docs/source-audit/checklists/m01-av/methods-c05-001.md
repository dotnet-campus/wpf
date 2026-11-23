# C05 真实签名框 001

[库存/位置/候选](../../inventory/m01-av/methods-c05-001.md)；ID=M01-F056-Mnnn。仅独立报告实际写入且全文回读后可勾有限静态Reviewed，不等于Equivalent。

- [x] M001 `SampleScheduler::SampleScheduler(__in MediaInstance *pMediaInstance, __in CWmpStateEngine *pCWmpStateEngine)` — [独立报告及N01](../../reviews/m01-av/M01-C05-M001.md)，既有全文回读登记。
- [x] M002 `SampleScheduler::~SampleScheduler(void)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M002.md)，既有全文回读登记。
- [x] M003 `HRESULT SampleScheduler::Init(void)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M003.md)，既有全文回读登记。
- [x] M004 `HRESULT SampleScheduler::GetCompositionSample(__in LONGLONG currentTime, __inout LONGLONG *pLastCompositionSampleTime, __deref_out CMFMediaBuffer **ppCMFMediaBuffer, __out BOOL *pIsNewFrame)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M004.md)，既有全文回读登记。
- [x] M005 `HRESULT SampleScheduler::ReturnCompositionSample(__out bool *pShouldSignalMixer)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M005.md)，既有全文回读登记。
- [x] M006 `HRESULT SampleScheduler::ClockPaused(__in LONGLONG currentTime)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M006.md)，既有全文回读登记。
- [x] M007 `HRESULT SampleScheduler::ClockStarted(void)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M007.md)，本批实际写入后立即全文回读1–11再登记。
- [x] M008 `HRESULT SampleScheduler::GetMixSample(__in LONGLONG currentTime, __out IMFSample **ppIMFSample)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M008.md)，本批实际写入后立即全文回读1–11再登记。

本页known8、Reviewed8、NotReviewed0；C05 Reviewed16/known23、NotReviewed7，声明支持2未勾；M01 Reviewed889/known896（当前M012–M016登记见真实框002；本页无新增勾选）。本批M007–M011五份报告各1–11写后逐份全文回读，仅新增有限静态Reviewed5、known0；五N01 NeedsEvidence、Confirmed0，Reviewed不代表映射或问题验收。
- [ ] 支持/实际配置：Unknown。
- [ ] 候选映射/问题验收：NeedsEvidence。
- [ ] C05/M01/全部13模块第二阶段父验收：Unknown。
NotRun；Confirmed0；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。
