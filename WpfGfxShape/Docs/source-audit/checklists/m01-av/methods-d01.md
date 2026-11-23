# M01-S2-D01：CompositionNotifier 独立方法复选框

[组页](checklist-002.md) · [模块](index.md) · [规则](../rules.md) · [方法唯一真源](../../inventory/m01-av/methods-001.md)
F012/F013 的 8 个已知手写显式定义均有报告；InventoryComplete 仅限该集合，不代表全定义闭包。Checked=静态 Reviewed 交付，不是 Equivalent/Passed/问题闭环。default 方法内无显式条件分支；x86/x64/托管 NotRun。

## 已知可执行定义（声明/定义去重，每批单方法）

- [x] M01-F012-M001 / B001 · `CompositionNotifier::CompositionNotifier(void)`；cpp:12–19/h:28–30；[review](../../reviews/m01-av/M01-B001.md)：SourceLocated / CandidateMapped / Reviewed / NoneRecorded。
- [x] M01-F012-M002 / B002 · `CompositionNotifier::~CompositionNotifier(void)`；cpp:21–30/h:32–34；[review](../../reviews/m01-av/M01-B002.md)：SourceLocated / Unmapped / Reviewed / Issue I001 NeedsEvidence，非 NotImplemented。
- [x] M01-F012-M003 / B003 · `HRESULT CompositionNotifier::Init(__in MediaInstance* pMediaInstance)`；cpp:41–60/h:36–39；[review](../../reviews/m01-av/M01-B003.md)：SourceLocated / CandidateMapped / Reviewed / Issue I001 NeedsEvidence。
- [x] M01-F012-M004 / B004 · `HRESULT CompositionNotifier::RegisterResource(__in CMilSlaveVideo* pCMilSlaveVideo)`；cpp:62–85/h:41–44；[review](../../reviews/m01-av/M01-B004.md)：SourceLocated / CandidateMapped / Reviewed / Issue I001 NeedsEvidence。
- [x] M01-F012-M005 / B005 · `void CompositionNotifier::UnregisterResource(__in CMilSlaveVideo* pCMilSlaveVideo)`；cpp:87–104/h:46–49；[review](../../reviews/m01-av/M01-B005.md)：SourceLocated / CandidateMapped / Reviewed / Issue I001 NeedsEvidence。
- [x] M01-F012-M006 / B006 · `void CompositionNotifier::NotifyComposition(void)`；cpp:116–160/h:51–54；[review](../../reviews/m01-av/M01-B006.md)：SourceLocated / CandidateMapped / Reviewed / Issue I001 NeedsEvidence。
- [x] M01-F012-M007 / B007 · `void CompositionNotifier::InvalidateLastCompositionSampleTime(void)`；cpp:170–195/h:56–59；[review](../../reviews/m01-av/M01-B007.md)：SourceLocated / CandidateMapped / Reviewed / Issue I001 NeedsEvidence。
- [x] M01-F012-M008 / B008 · `void CompositionNotifier::NeedUIFrameUpdate(void)`；cpp:206–215/h:61–64；[review](../../reviews/m01-av/M01-B008.md)：SourceLocated / CandidateMapped / Reviewed / Issue I001 NeedsEvidence。

## 本地交付与完整定义闭包（不可混同）

- [x] 8 个已知可执行定义静态排查报告齐备，M008 本批新增；本批 inventory/review index/I001/父条件同步并回读。
- [x] F012:1–217/F013:1–91 核读；h:20 pragma、h:22 前置声明、h:89 模板使用无本地执行体，不复制依赖定义；复制/赋值声明分类已记录，见 B008。
- [ ] F013-D001 `CompositionNotifier(const CompositionNotifier&)` h:70–72：private 仅声明，当前不纳入可执行分母；本组无定义，core 文本搜索未见跨文件定义，完整定义位置 Unknown。须补全树/配置定义查证或有证据的不纳入处置；若发现定义回填同键。
- [ ] F013-D002 `CompositionNotifier& operator=(const CompositionNotifier&)` h:74–77：同为 private 仅声明、当前不纳入可执行分母，跨文件定义位置 Unknown；须独立补证，非 NotImplemented。
- [ ] cpp:6 precomp.hpp 包含/宏配置边界；核定义 owner、条件与架构适用性，不能把包含者方法复制到 D01。
- [ ] cpp:7 CompositionNotifier.tmh、TRACEF/LogAVDataM：关联 F004 av.targets、F009 avtrace.h、F028 frewpp.ini；producer/consumer、生成实体数、配置及 ABI/架构适用性 Unknown，须逐项支持取证，不填零。
- [ ] CandidateOnly 完整新增方法/隐式实体与原定义去重清单；已知候选接口不增加原分母，完整闭包仍待核。
- [ ] D01 全部定义/支持边界展开完成；当前仅已知 8 定义，不能因报告齐备勾此门。
- [ ] D01 含支持/映射缺口的全部静态排查完成；析构 Unmapped 保持 I001 待证，不能推 NotImplemented。
- [ ] D01 最终文档交付门：全部子项证据齐备、父条件与双向对账完成并回读；本批同步完成不替代最终闭包。

## I001 模块验收待证（与方法勾选正交）

[I001](../../issues/m01-av/M01-AV-I001.md)：owner=M01，NeedsEvidence 1、Confirmed 0；B008 新增 Need→Notify 时序及 slot21 可达性证据。
- [ ] 原 owner 最终 Release 线程/宏、合法注销顺序、关闭与在途通知排空完整合同；必要调用切片不代替关闭链。
- [ ] 候选真实业务创建/发布/持有/Dispose/注销/通知链及 slot21 到托管 Notifier 的可达性；文本未命中非缺实现证明。
- [ ] 初始化失败清理、清理异常跨 ABI 暴露、安全发布及可观察保留合同；GC 环不自动是泄漏。
- [ ] 合法重入/并发 Need、消费时点与后续 Notify 调度保证；影响待证，不把潜在延后等同丢帧。
- [ ] 逐项完成补证或明确静态已穷尽的审查交付处置决定；当前尚无该决定，模块验收待证不勾。

所有缺口均由 M01 后续有限静态任务负责，细节/影响/下一动作见 B008/I001。不要求本阶段修复或运行。D01/子域/M01 父仍未完成；Stage3=GlobalLocked。唯一下一 eventproxy 小批以方法清单末尾为准，本批只定位不审查。
