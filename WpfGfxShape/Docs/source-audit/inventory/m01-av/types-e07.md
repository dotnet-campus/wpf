# M01 E07 完整文件/类型与声明去重

来源：[真实queue-e](../../plans/m01-av/queue-e.md) E07；F053=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/samplequeue.cpp`（1–1783）；F054=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/SampleQueue.h`（1–285）。不是F055/E08。
[方法001](methods-e07-001.md) · [002](methods-e07-002.md) · [003](methods-e07-003.md) · [独立签名框](../../checklists/m01-av/methods-e07.md)

## 完整类型及文件处置

- F054:24–32 `SampleThreads::Enum`：MixerThread、CompositionThread、NumberOfThreads；无可执行体。
- F054:34–282 `SampleQueue`：唯一具名类；嵌套 `SampleQueue::StateViewLogicalSample`（145–150，currentView/inUseView/continuityNumber）、`SampleQueue::StateView`（152–157，sampleTimes/compositionSample/mixerSample），无自定义构析/方法；不将隐式编译器成员造为独立原方法。
- F054:124–132 类内匿名枚举：kSamples=3、kViewFields=NumberOfThreads+2、kInvalidSample=BYTE(-1)、kNoPauseSample=BYTE(-2)、kInvalidView=-1、kInvalidTime=-1、kReservedForCompositionTime=-2；276–281两个静态整型常量计算。不另计方法。
- F053：25个类外定义，按物理顺序M001–M025；无其他自由函数、模板、lambda、匿名可执行体或类定义。F054自身0可执行方法体；25个对应声明全部只归F053定义，不重计。
- F054无DECLARE/COM/allocator等生成方法宏；F053的TRACEF、IFC/IFCN、RRETURN、EXPECT_SUCCESS、IGNORE_HR、DBG_CODE、Assert、RIP、LogAVDataM为体内控制/诊断调用，不虚增方法。宏展开及外部构建配置仍Unknown，不声称全预处理配置等价。
- F053本地条件仅825–848 `#if DBG`，属M011体内时间戳诊断，不复制方法；DBG_CODE跨多个方法的调试语句不另计体。F054 `#pragma once`及285包含SampleQueue.inl不产生第二owner。

## 仅声明：完整签名，无缺实现结论

| 位置 | 完整限定声明 | 去重/处置 |
|---|---|---|
| F054:136–138 | `SampleQueue::SampleQueue(__in const SampleQueue &)` | private禁复制声明；未见定义，无原体可审，不计可执行known，不推NotImplemented |
| F054:140–143 | `SampleQueue & SampleQueue::operator=(__in const SampleQueue &)` | private禁赋值声明；同上 |
| F054:192–196 | `static inline SampleQueue::StateViewLogicalSample SampleQueue::TranslateViewState(__in LONG viewState)` | F055:25–43定义，E08 owner；E07不重计不勾 |
| F054:198–202 | `static inline LONG SampleQueue::TranslateViewState(__in SampleQueue::StateViewLogicalSample logicalSample)` | F055:45–65定义，E08 owner |
| F054:204–208 | `static inline BYTE SampleQueue::NextView(__in BYTE view)` | F055:67–77定义，E08 owner |
| F054:243–247 | `static inline bool SampleQueue::IsPositiveSampleTime(__in LONGLONG sampleTime)` | F055:81–89定义，E08 owner |
| F054:249–253 | `static inline bool SampleQueue::IsExpectedSampleTime(__in LONGLONG sampleTime)` | F055:107–116定义，E08 owner |
| F054:255–259 | `static inline bool SampleQueue::IsValidSampleIndex(__in BYTE sampleIndex)` | F055:91–105定义，E08 owner |

25个cpp签名以三页为唯一清单，SAL按定义保留；GetNextSampleTime头声明pPrevTime、定义pLastTime仅形参名称不同，合并M008，不虚增重载。嵌套参数类型在清单完整限定。static仅为声明修饰，无额外体。

## 候选与父门

每个方法的候选入口或NeedsEvidence见三页。候选是查找入口，不是映射成立；未知帧队列、视图/CAS、锁、COM引用、flush/设备连续性、时间哨兵的对应关系必须逐项取证。
- [x] E07两文件清单展开及声明/inline/宏/配置边界登记（非审查完成）。
- [x] 25原体全部Reviewed；三页inventory、真实签名框及既有报告已核对，末登记见唯一review index；不表示映射/支持/配置或父验收通过。
- [ ] 文件支持/配置及候选映射验收（Unknown/NeedsEvidence）。
- [ ] E07组、M01及全部13模块第二阶段父验收。

当前进度、登记证据及续接仅见[唯一review index](../../reviews/m01-av/index.md)，本页不复制可变计数、方法状态或调度。方法证据见三页inventory及各独立报告，待证归[I001](../../issues/m01-av/M01-E07-I001.md)。完整分母Unknown / MethodInventoryIncomplete，known不是覆盖率；CandidateOnly/NeedsEvidence、Confirmed0。支持/配置/映射及全部父验收Unknown未勾；x86/x64/托管NotRun，不等价、不推缺实现、不修复。Stage3GlobalLocked至全部13模块二阶段结束且另获授权。
