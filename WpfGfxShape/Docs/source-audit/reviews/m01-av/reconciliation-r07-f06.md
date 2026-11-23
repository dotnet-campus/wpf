# R07/F06 有限既有文档对账：F033 internal.h

[队列](../../plans/m01-av/queue-f.md#L14)、[物理库存](../../inventory/m01-av/files-001.md#L44)、[声明签名库存](../../inventory/m01-av/methods-f06.md)、[类型库存](../../inventory/m01-av/types-f06.md)、[报告](M01-F06-support.md)、[真实框](../../checklists/m01-av/methods-f06.md)、[组父框](../../checklists/m01-av/checklist-003.md#L26)。唯一 owner M01-F033，全文证据 1–111。物理行“声明去重待做/待建”是陈旧登记；不修改原库存。0 本地显式/inline 体、0 本地宏定义，不推生成/继承为 0。

| 库存 ID | 报告分类、来源行与真实 [x] |
|---|---|
| D01 | 29–32 SetIDirect3DDevice9，PURE，引用 F11/F069 M006 |
| D02–D05 | 37–44 BeginComposition；46–50 BeginRender；52–54 EndRender；56–59 EndComposition，逐项 PURE |
| D06–D07 | 61–64 GetContentRectF；66–69 GetContentRect，逐项显式 `= 0` |
| D08–D10 | 74–77 GetSurfaceRenderer；79–82 RegisterResource；84–87 UnregisterResource，逐项 PURE |
| D11–D12 | 90–93 AvDllInitialize、95–98 AvDllShutdown，仅声明；A05/F042 M001、M002 定义不重计 |
| D13–D14 | 100–103 AvDllCanUnloadNow、105–110 AvDllGetClassObject，仅声明；有限检索未定位定义，保持 Unknown |

14 个 ID 反查均有库存完整签名、报告分类和一条真实分类框；第 15 个 [x] 是类型和 SDK 边界汇总（3 接口、2 前向声明、10 纯虚、4 自由声明）。无孤立方法库存/报告/Reviewed 框；差集为空限本地定义和上述分类。A09/A10/C03/C06/F11 实现只转引，不算 F033、不核全部派生；IUnknown 及 SDK 宏不造实例。组 +1、物理 fileId +1、既有定义键 +0，known/Reviewed/Confirmed/NotImplemented 不变。

实际 SDK/PCH/ABI、生成和链接/全消费者 Unknown；原→候选只有 VideoComposition.cs、IndependentMediaIdentity.cs 粗入口，候选→原反查未做。下一最小正式证据为接口实际宏/调用约定、D13/D14 定义与外部链接来源，以及逐项双向对应。正式父门不动；四格 NotRun，Stage3GlobalLocked。有限下一 F07/F003。
