# M01 E08 六inline方法短页

[文件/类型/配置/去重](types-e08.md) · [完整签名框](../../checklists/m01-av/methods-e08.md) · [唯一review index](../../reviews/m01-av/index.md)
Owner M01-F055=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/SampleQueue.inl`；F054声明不重计，F053 E07不重复。static inline为声明修饰，SAL和嵌套类型完整保留。

| ID（前缀M01-F055-） | 完整限定签名 | F055定义 / F054声明 | 状态 / candidate入口（均NeedsEvidence） |
|---|---|---|---|
| M001 | `static inline SampleQueue::StateViewLogicalSample SampleQueue::TranslateViewState(__in LONG viewState)` | 25–43 / 190–194 | Reviewed；[独立方法段M001](../../reviews/m01-av/M01-E08-M001-M003.md#m01-f055-m001)；位域/逻辑视图映射NeedsEvidence |
| M002 | `static inline LONG SampleQueue::TranslateViewState(__in SampleQueue::StateViewLogicalSample logicalSample)` | 45–65 / 196–200 | Reviewed；[独立方法段M002](../../reviews/m01-av/M01-E08-M001-M003.md#m01-f055-m002)；打包/continuity映射NeedsEvidence |
| M003 | `static inline BYTE SampleQueue::NextView(__in BYTE view)` | 67–77 / 202–206 | Reviewed；[独立方法段M003](../../reviews/m01-av/M01-E08-M001-M003.md#m01-f055-m003)；循环视图/逻辑slot映射NeedsEvidence |
| M004 | `static inline bool SampleQueue::IsPositiveSampleTime(__in LONGLONG sampleTime)` | 81–89 / 242–246 | Reviewed；[独立方法段M004](../../reviews/m01-av/M01-E08-M004-M006.md#m01-f055-m004)；零/负值及相对过滤映射NeedsEvidence |
| M005 | `static inline bool SampleQueue::IsValidSampleIndex(__in BYTE sampleIndex)` | 91–105 / 254–258 | Reviewed；[独立方法段M005](../../reviews/m01-av/M01-E08-M004-M006.md#m01-f055-m005)；三槽及invalid/noPause、原子读取边界映射NeedsEvidence |
| M006 | `static inline bool SampleQueue::IsExpectedSampleTime(__in LONGLONG sampleTime)` | 107–115 / 248–252 | Reviewed；[独立方法段M006](../../reviews/m01-av/M01-E08-M004-M006.md#m01-f055-m006)；内部时间域及两个负哨兵映射NeedsEvidence |

六个唯一可执行定义；重载按参数去重，不新增头声明owner；无本地#if，Assert及外部配置支持Unknown。以上入口相对 `WpfGfxShape/Code/WpfGfxShape/Core/Av/`，不是已证对应实现。CandidateOnly/NeedsEvidence、Confirmed0；状态按独立报告全文写后读及真实框登记，不因源码全文读取自动Reviewed；M001–M003及M004–M006报告各独立段已全文回读，六个真实签名框已勾并回读；均仅有限静态Reviewed，不要求单方法证明全系统；动态进度只见唯一review index。

- [ ] 六项映射/支持/配置、问题及E08/M01/全部13模块第二阶段父验收：Unknown/NeedsEvidence。
完整M01分母Unknown / MethodInventoryIncomplete，known不是覆盖率；x86/x64/托管NotRun。不判Equivalent/NotImplemented/确认偏差，不修复；Stage3GlobalLocked至全部13模块第二阶段全部完成且另获授权。唯一串行，无子委派、终端脚本、源码修改、运行或artifacts整理。
