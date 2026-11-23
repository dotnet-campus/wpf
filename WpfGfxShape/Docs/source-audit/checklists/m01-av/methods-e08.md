# M01 E08 完整签名框：六inline

[真实queue-e](../../plans/m01-av/queue-e.md) · [类型/配置/去重](../../inventory/m01-av/types-e08.md) · [方法短页](../../inventory/m01-av/methods-e08.md) · [唯一进度](../../reviews/m01-av/index.md)
Owner F055 SampleQueue.inl，全文1–116已核；F054仅声明去重，F053 E07调用/必要局部不算本组独立审查。各方法状态见下框，框只表示独立有限静态Reviewed，不表示等价/支持验收。

- [x] M01-F055-M001 `static inline SampleQueue::StateViewLogicalSample SampleQueue::TranslateViewState(__in LONG viewState)` — F055:25–43；F054:190–194；candidate Playback gate/状态、Frame快照入口NeedsEvidence。
- [x] M01-F055-M002 `static inline LONG SampleQueue::TranslateViewState(__in SampleQueue::StateViewLogicalSample logicalSample)` — F055:45–65；F054:196–200；candidate同上，打包/continuity映射NeedsEvidence。
- [x] M01-F055-M003 `static inline BYTE SampleQueue::NextView(__in BYTE view)` — F055:67–77；F054:202–206；candidate Playback推进/Frame替换入口NeedsEvidence。
- [x] M01-F055-M004 `static inline bool SampleQueue::IsPositiveSampleTime(__in LONGLONG sampleTime)` — F055:81–89；F054:242–246；candidate Playback时间戳/pending过滤入口NeedsEvidence。
- [x] M01-F055-M005 `static inline bool SampleQueue::IsValidSampleIndex(__in BYTE sampleIndex)` — F055:91–105；F054:254–258；candidate Frame空帧/Playback pending入口NeedsEvidence。
- [x] M01-F055-M006 `static inline bool SampleQueue::IsExpectedSampleTime(__in LONGLONG sampleTime)` — F055:107–115；F054:248–252；candidate Playback时间戳/复位入口NeedsEvidence。

[M001–M003](../../reviews/m01-av/M01-E08-M001-M003.md)及[M004–M006](../../reviews/m01-av/M01-E08-M004-M006.md)各独立方法段已写后全文读，才勾对应真实框；随后写后读并登记inventory及唯一index。声明重载去重，无本地#if；宏及跨配置支持Unknown/NeedsEvidence。CandidateOnly/NeedsEvidence、Confirmed0。
- [x] E08六原体全部独立有限静态Reviewed（非父验收）。
- [ ] 映射/支持/配置与问题验收：Unknown/NeedsEvidence。
- [ ] E08/M01/全部13模块第二阶段父验收：Unknown/NeedsEvidence。
完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率。x86/x64/托管NotRun；不判Equivalent/NotImplemented/确认偏差，不修复；Stage3GlobalLocked至全部13模块第二阶段全部完成且另获授权。唯一串行，无子委派、终端脚本、源码修改、运行或artifacts整理。
