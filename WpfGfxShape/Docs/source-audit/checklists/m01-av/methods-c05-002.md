# C05 真实签名框 002

[库存/位置/候选](../../inventory/m01-av/methods-c05-002.md)；ID=M01-F056-Mnnn；仅实际报告写后全文回读才登记有限静态Reviewed。

- [x] M009 `HRESULT SampleScheduler::ReturnMixSample(__in LONGLONG currentTime)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M009.md)，实际写入后立即全文回读1–11再登记。
- [x] M010 `void SampleScheduler::Flush(__in LONGLONG currentTime)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M010.md)，实际写入后立即全文回读1–11再登记。
- [x] M011 `LONGLONG SampleScheduler::CalculateNextCallbackTime(__in LONGLONG currentTime)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M011.md)，实际写入后立即全文回读1–11再登记。
- [x] M012 `void SampleScheduler::NotifyCompositionIfNecessary(__in LONGLONG currentTime)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M012.md)，全文回读1–13后登记有限静态Reviewed。
- [x] M013 `HRESULT SampleScheduler::InvalidateDevice(__in CD3DDeviceLevel1 *pRenderDevice, __in CD3DDeviceLevel1 *pMixerDevice, __in D3DDEVTYPE deviceType)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M013.md)，全文回读1–12后登记有限静态Reviewed。
- [x] M014 `HRESULT SampleScheduler::ChangeMediaType(__in_opt IMFVideoMediaType *pIMediaType)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M014.md)，全文回读1–12后登记有限静态Reviewed。
- [x] M015 `void SampleScheduler::BeginScrub(void)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M015.md)，全文回读1–12后登记有限静态Reviewed。
- [x] M016 `void SampleScheduler::EndScrub(void)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M016.md)，实际写入后全文回读1–12再登记有限静态Reviewed。

本页known8、Reviewed8、NotReviewed0；C05 Reviewed16/known23、NotReviewed7；M01 Reviewed889/known896。先登记M012–M015四份既有独立报告至888/known896、C05 15/23，再写读M016报告后登记至889/known896、C05 16/23；本批新增Reviewed5、known0，各方法仅计一次。下一M017仅清单未审未勾不计。仅有限静态Reviewed，不代表Equivalent或验收；N01 NeedsEvidence、Confirmed0。
- [ ] 支持/配置：Unknown。
- [ ] 候选映射/问题验收：NeedsEvidence。
- [ ] C05/M01/全部13模块第二阶段父验收：Unknown。
NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。
