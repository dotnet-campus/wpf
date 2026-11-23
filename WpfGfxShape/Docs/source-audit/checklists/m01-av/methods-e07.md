# M01 E07 完整签名框001：M001–M010

[types/去重](../../inventory/m01-av/types-e07.md) · [inventory001](../../inventory/m01-av/methods-e07-001.md) · [002](methods-e07-002.md) · [003](methods-e07-003.md)
Owner M01-F053=core/av/samplequeue.cpp；F054仅声明；F055六inline归E08。三页10+7+8=25，完整M01分母Unknown。

- [x] M01-F053-M001 `SampleQueue::SampleQueue(__in UINT uiID)` — cpp38–77；[独立报告](../../reviews/m01-av/M01-E07-M001.md)既有全文回读；Reviewed，M001-N01/I001 NeedsEvidence。
- [x] M01-F053-M002 `SampleQueue::~SampleQueue(void)` — cpp79–94；[独立报告](../../reviews/m01-av/M01-E07-M002.md)1–24既有全文回读；Reviewed，M002-N01/I001 NeedsEvidence。
- [x] M01-F053-M003 `HRESULT SampleQueue::Init(void)` — cpp105–122；[独立报告](../../reviews/m01-av/M01-E07-M003.md)1–23既有全文回读；Reviewed，M003-N01/I001 NeedsEvidence。
- [x] M01-F053-M004 `HRESULT SampleQueue::ChangeMediaType(__in_opt IMFVideoMediaType *pIVideoMediaType)` — cpp134–167；[报告M004段](../../reviews/m01-av/M01-E07-M004-M008.md)；Reviewed，M004-N01/I001 NeedsEvidence。
- [x] M01-F053-M005 `HRESULT SampleQueue::InvalidateDevice(__in CD3DDeviceLevel1 *pRenderDevice, __in CD3DDeviceLevel1 *pMixerDevice, __in D3DDEVTYPE deviceType)` — cpp180–222；同报告M005独立段；Reviewed，M005-N01/I001 NeedsEvidence。
- [x] M01-F053-M006 `HRESULT SampleQueue::GetMixSample(__in LONGLONG currentTime, __deref_out IMFSample **ppISample)` — cpp235–419；同报告M006独立段；Reviewed，M006-N01/I001 NeedsEvidence；不证明全队列。
- [x] M01-F053-M007 `HRESULT SampleQueue::ReturnMixSample(__in LONGLONG currentTime, __in IMFSample *pISample)` — cpp434–515；同报告M007独立段；Reviewed，M007-N01/I001 NeedsEvidence。
- [x] M01-F053-M008 `HRESULT SampleQueue::GetNextSampleTime(__in LONGLONG currentTime, __out LONGLONG *pLastTime, __out LONGLONG *pNextTime)` — cpp529–581；同报告M008独立段；Reviewed，M008-N01/I001 NeedsEvidence。
- [x] M01-F053-M009 `HRESULT SampleQueue::GetSmallestSampleTime(__out LONGLONG *pSmallestTime)` — cpp594–653；[报告M009段](../../reviews/m01-av/M01-E07-M009-M013.md)1–35全文写后回读；Reviewed，I001/M009-N01 NeedsEvidence。
- [x] M01-F053-M010 `void SampleQueue::SignalFlush(__in LONGLONG currentTime)` — cpp666–741；同报告M010段；Reviewed，I001/M010-N01 NeedsEvidence。

M009–M013报告1–35已全文写后回读，之后勾真实框；当前唯一计数见[review index](../../reviews/m01-av/index.md)，不复制动态数字。

## E07父条件（方法Reviewed不等于验收）
- [x] F053/F054类型、25定义、声明去重及三页完整签名清单落地。
- [ ] 25方法全部Reviewed。
- [ ] 支持/配置/候选映射及NeedsEvidence验收；Unknown。
- [ ] E07组、M01及全13模块第二阶段父验收。

M009–M013有限静态报告已回读，局部CandidateOnly/NeedsEvidence、Confirmed0；后续未审签名见002/003，未领取、不勾。x86/x64/托管NotRun，不等价、不推缺实现、不修复；无委派、终端脚本、运行、源码修改或artifacts整理。Stage3GlobalLocked至全13模块二阶段完成且另获授权。
