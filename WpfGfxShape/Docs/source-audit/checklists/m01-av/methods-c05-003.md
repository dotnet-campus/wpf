# C05 真实签名框 003

[库存/位置/候选](../../inventory/m01-av/methods-c05-003.md)；M017–M023属F056，M024/M025属F057；七个可执行定义已有限静态Reviewed，不代表父验收通过。

- [x] M017 `void SampleScheduler::BeginFakePause(void)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M017.md)，既有全文1–12核读并核对签名；仅补登记不重审。
- [x] M018 `void SampleScheduler::EndFakePause(void)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M018.md)，既有全文1–12核读并核对签名；仅补登记不重审。
- [x] M019 `void SampleScheduler::BeginStopToPauseFreeze(void)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M019.md)，既有全文1–12核读并核对签名；仅补登记不重审。
- [x] M020 `void SampleScheduler::EndStopToPauseFreeze(bool doFlush)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M020.md)，既有全文1–12核读并核对签名；仅补登记不重审。
- [x] M021 `HRESULT SampleScheduler::GetCompositionSampleFromQueue(__in LONGLONG currentTime, __deref_out IMFSample **ppIMFSample)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M021.md)，既有全文1–12核读并核对签名；仅补登记不重审。
- [x] M022 `LONGLONG SampleScheduler::CalculateNextCompositionNotificationTime(void)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M022.md)，实际新建并全文回读1–12后勾选；有限静态Reviewed。
- [x] M023 `void SampleScheduler::AvalonShutdown(void)` — [独立报告/N01](../../reviews/m01-av/M01-C05-M023.md)，实际新建并全文回读1–12后勾选；有限静态Reviewed。

## 声明支持框（不是方法Reviewed框，不计可执行known）
- [ ] M024 `SampleScheduler::SampleScheduler(__in const SampleScheduler &)`（private仅声明；支持Unknown）
- [ ] M025 `SampleScheduler & SampleScheduler::operator=(__in const SampleScheduler &)`（private仅声明；支持Unknown）

可执行known7、Reviewed7、NotReviewed0；本页声明支持2另列未勾，不计可执行known或Reviewed。先闭环既有M017–M021五报告登记至M01 Reviewed894/known896、C05 Reviewed21/known23；再仅新增M022/M023两份独立报告并全文回读后勾选，累计M01 Reviewed896/known896、C05 Reviewed23/known23、NotReviewed0。七方法各计一次，known新增0；本次新审仅2。所有N01仍NeedsEvidence、Confirmed0，不表示Equivalent、Passed、不等价或缺实现。

- [ ] 支持/配置：Unknown。
- [ ] 候选映射/问题验收：NeedsEvidence。
- [ ] C05/M01/全部13模块第二阶段父验收：Unknown。
仅声明不判缺实现；完整M01分母Unknown / MethodInventoryIncomplete；x86/x64/托管NotRun；Stage3GlobalLocked至全部13模块第二阶段全部结束且另获授权。仅文档，无委派、终端脚本、运行、源码修改或修复。
