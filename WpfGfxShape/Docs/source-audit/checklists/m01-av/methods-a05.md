# M01-S2-A05 完整签名框

[组父项](checklist-001.md) · [queue F042/F043](../../plans/m01-av/queue-a.md) · [类型/去重](../../inventory/m01-av/types-a05.md) · [正交状态](../../inventory/m01-av/methods-a05.md)。枚举全部4定义/5配置键后才领取首方法；Checked仅代表静态交付。

- [x] M01-F042-M001 `HRESULT AvDllInitialize(void)` — milav.cpp:33–48，default；[报告](../../reviews/m01-av/M01-A05-M001.md)及 I009 已完整回读，仅静态交付。
- [x] M01-F042-M002 `void AvDllShutdown(void)` — milav.cpp:59–67，default；[报告](../../reviews/m01-av/M01-A05-M002.md)已完整回读，NeedsEvidence/I009。
- [x] M01-F042-M003 `static HRESULT CMILAV::CreateMedia(__in CEventProxy *pEventProxy, __in bool canOpenAnyMedia, __deref_out IMILMedia **ppMedia)` — cpp:74–98 / h:33–37，default；[报告](../../reviews/m01-av/M01-A05-M003.md)已完整回读，NeedsEvidence/I009。
- [x] M01-F042-M004-R `static HRESULT CMILAV::ChoosePlayer(__in MediaInstance *pMediaInstance, __in bool canOpenAnyMedia, __deref_out IMILMedia **ppMedia)` — cpp:105–270 / h:40–44，!(DBG&&PRERELEASE)。[独立报告](../../reviews/m01-av/M01-A05-M004-R.md)已完整写后回读；NeedsEvidence/I009。
- [x] M01-F042-M004-D `static HRESULT CMILAV::ChoosePlayer(__in MediaInstance *pMediaInstance, __in bool canOpenAnyMedia, __deref_out IMILMedia **ppMedia)` — cpp:105–270 / h:40–44，DBG&&PRERELEASE。[独立报告](../../reviews/m01-av/M01-A05-M004-D.md)已完整写后回读；NeedsEvidence/I009。与R键互斥，不同时生效。

本次续接：M002/M003既有交付先核对；M004-R、M004-D各自新增短证据段后，分别完整回读报告，再确认上方真实方法框维持已勾。本次不新增或重复计审，不改旧ID；A05仍5配置键/4显式定义，R/D互斥非同时实现，累计206/known206。

## 支持及验收（Unknown 不勾）

- [ ] S01 A06/F044 14定义与F043声明双向清单/包含者闭包验收；已定位但A06尚未展开审查，不重复计 A05。
- [ ] S02 两个 private 禁拷贝仅声明全树定义/使用闭包；局部分类不替代全域证据。
- [ ] S03 precomp.hpp、milav.tmh 生成 producer/consumer、WPP/IFC/RRETURN/引用宏定义闭包和配置证据。
- [ ] S04 COM调用约定、导出表、模板实例与 x86/x64 分支适用性。
- [ ] S05 每原方法候选调用链、缺口逐项处置及 CandidateOnly 完整清单。
- [ ] S06 NeedsEvidence 验收决定与 inventory↔queue↔checklist↔review/issues 双向对账完整闭环。

父组未完成；已枚举不是全部已审。本轮 x86/x64/托管 NotRun；Stage3 GlobalLocked。下一精确方法以 review 索引为准。
