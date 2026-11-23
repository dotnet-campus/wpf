# M01 B07 方法复选框第一页（非全组Ready）

与[inventory首方法页](../../inventory/m01-av/methods-b07-001.md)同12个唯一methodId，声明不重复计数。F080=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/wmpstateengine.cpp`；F081同目录WmpStateEngine.h；F082归B08。
所有项source=SourceLocated；M001–M012的source-review/candidate-review=Reviewed/Reviewed，仅限对应已写报告静态证据；本轮仅登记，未新读源码。mapping/finding=NeedsEvidence；x86/x64/托管NotRun。Reviewed与验收gate独立，签名登记不勾。

- [x] M01-F080-M001 `static HRESULT CWmpStateEngine::Create(__in MediaInstance *pMediaInstance, __in bool canOpenAnyMedia, __in SharedState *pSharedState, __deref_out CWmpStateEngine **ppPlayerState)` — cpp:46–80；h:54–61；source/candidate=Reviewed/Reviewed，限定[报告](../../reviews/m01-av/M01-B07-M001.md)所列跨层静态核读，非Equivalent、非Passed。
  - [ ] 验收gate：mapping/finding=NeedsEvidence；[I017](../../issues/m01-av/M01-AV-I017.md)及支持/宏/配置/CandidateOnly闭包未满足，不勾。
- [x] M01-F080-M002 `void CWmpStateEngine::SetHasAudio(__in bool hasAudio)` — cpp:82–97；h:76–79；source/candidate=Reviewed/Reviewed，仅限[五方法报告M002](../../reviews/m01-av/M01-B07-M002-M006.md#m002--sethasaudio)，完整报告已写后全文回读。
  - [ ] 验收gate：NeedsEvidence；元数据发布时机/unknown及查询错误对应、支持闭包待证，见I017。
- [x] M01-F080-M003 `void CWmpStateEngine::SetHasVideo(__in bool hasVideo)` — cpp:99–114；h:81–84；source/candidate=Reviewed/Reviewed，仅限[五方法报告M003](../../reviews/m01-av/M01-B07-M002-M006.md#m003--sethasvideo)。
  - [ ] 验收gate：NeedsEvidence；graph bool与尺寸/状态化查询提交及保留规则待证，见I017。
- [x] M01-F080-M004 `HRESULT CWmpStateEngine::UpdatePosition(void)` — cpp:126–199；h:172–175；source/candidate=Reviewed/Reviewed，仅限[五方法报告M004](../../reviews/m01-av/M01-B07-M002-M006.md#m004--updateposition)。
  - [ ] 验收gate：NeedsEvidence；两级seek、ended音频分支、快照及错误对应待证，见I017。
- [x] M01-F080-M005 `HRESULT CWmpStateEngine::UpdateDownloadProgress(void)` — cpp:210–254；h:187–190；source/candidate=Reviewed/Reviewed，仅限[五方法报告M005](../../reviews/m01-av/M01-B07-M002-M006.md#m005--updatedownloadprogress)。
  - [ ] 验收gate：NeedsEvidence；URL有效性、百分比与本地0/1及失败保留对应待证，见I017。
- [x] M01-F080-M006 `HRESULT CWmpStateEngine::UpdateBufferingProgress(void)` — cpp:265–309；h:192–195；source/candidate=Reviewed/Reviewed，仅限[五方法报告M006](../../reviews/m01-av/M01-B07-M002-M006.md#m006--updatebufferingprogress)。
  - [ ] 验收gate：NeedsEvidence；double进度与共享Progress对应待证，不混同bool Buffering，见I017。
- [x] M01-F080-M007 `HRESULT CWmpStateEngine::UpdateMediaLength(void)` — cpp:321–355；h:538–541；source/candidate=Reviewed/Reviewed，仅限[报告M007](../../reviews/m01-av/M01-B07-M007-M011.md#m007--updatemedialength)，五段报告已先全文回读。
  - [ ] 验收gate：NeedsEvidence；duration刷新/状态化查询、错误与快照对应待证，见I017。
- [x] M01-F080-M008 `void CWmpStateEngine::SetMediaLength(__in double length)` — cpp:367–390；h:543–546声明参数名mediaLength；source/candidate=Reviewed/Reviewed，见[报告M008](../../reviews/m01-av/M01-B07-M007-M011.md#m008--setmedialength)。
  - [ ] 验收gate：NeedsEvidence；double秒到tick舍入与候选整数元数据、提交时机对应待证，见I017。
- [x] M01-F080-M009 `HRESULT CWmpStateEngine::UpdateNaturalHeight(void)` — cpp:404–426；h:177–180；source/candidate=Reviewed/Reviewed，见[报告M009](../../reviews/m01-av/M01-B07-M007-M011.md#m009--updatenaturalheight)。
  - [ ] 验收gate：NeedsEvidence；presenter高度刷新与owner状态化查询、动态尺寸对应待证，见I017。
- [x] M01-F080-M010 `HRESULT CWmpStateEngine::UpdateNaturalWidth(void)` — cpp:440–462；h:182–185；source/candidate=Reviewed/Reviewed，见[报告M010](../../reviews/m01-av/M01-B07-M007-M011.md#m010--updatenaturalwidth)。
  - [ ] 验收gate：NeedsEvidence；宽度快照、状态门及锁的可观察对应待证，见I017。
- [x] M01-F080-M011 `void CWmpStateEngine::SetIsBuffering(__in bool isBuffering)` — cpp:473–489；h:508–511；source/candidate=Reviewed/Reviewed，见[报告M011](../../reviews/m01-av/M01-B07-M007-M011.md#m011--setisbuffering)。
  - [ ] 验收gate：NeedsEvidence；共享bool与候选零输出/LocalStatus错误对应待证，不混同double Progress，见I017。
- [x] M01-F080-M012 `void CWmpStateEngine::SetCanPause(__in bool canPause)` — cpp:500–518；h:503–506；source/candidate=Reviewed/Reviewed，见已完整读取的[报告M012](../../reviews/m01-av/M01-B07-M012-M016.md#m012--setcanpause)。
  - [ ] 验收gate：NeedsEvidence；显式bool双缓存与状态/能力位推导、关闭保留及能力更新对应待证，见I017。

## 支持与父门（均不勾、不计本页12方法）

- [ ] 支持闭包：001–010已登记known113；头声明/宏底层、基类/模板/COM/分配ABI、配置/生成/实例及隐式成员闭包仍Unknown/NeedsEvidence，不将已登记定义误列为未展开。
- [ ] 自由函数/局部类/闭包排除及支持全集仍Unknown，不能填0。
- [ ] 候选精确映射与CandidateOnly双向闭包：M001–M016局部对应见两页目录及报告，其他方法未审；全组闭包NeedsEvidence，不由未映射推断缺实现。
- [ ] B07全组方法目录完成（known113，MethodInventoryIncomplete / SupportClosureUnknown；完整分母Unknown）。
- [ ] B07第二阶段完成（Reviewed16/known113，未审97；非Ready，父框不勾）。

本页known12 / Reviewed12 / NotReviewed0；M01 known515 / Reviewed418 / 已知未审97。先补既有M007–M011至413，再登记M012–M016至418，known不增。F082 inline归B08不重复计数。下一仅M01-F080-M017 `HRESULT CWmpStateEngine::SetTargetUrl(__in LPCWSTR url)`，cpp:619–639、h:132–135；取自002页真实清单，未审、不勾。历史展开顺序见[短页队列](../../plans/m01-av/b07-expansion-queue.md)。本批仅五方法有限静态审查，非等价验收。
Stage3GlobalLocked：全部13模块第二阶段全局完成且另获授权前不修。无委派/终端/脚本/运行/构建测试/源码及expected修改/artifacts整理。
