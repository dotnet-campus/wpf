# R07/F01 有限既有文档对账：F004 av.targets

[队列 F01](../../plans/m01-av/queue-f.md#L9) ↔ [物理库存 F004](../../inventory/m01-av/files-001.md#L15) ↔ [既有支持报告](M01-F01-support.md) ↔ [真实支持框](../../checklists/m01-av/support-f01.md) ↔ [组父框](../../checklists/m01-av/checklist-003.md#L6)。唯一 owner M01-F004，分类 Build，报告证据范围全文 1–29。报告、库存及框均无本地定义键；本地函数集合为空不代表外部 Exec 无执行内容。生成实体不是 0，而是 Unknown。

| 支持键 | 报告证据 | 真实框 |
|---|---|---|
| S01 | 1、18：MSBuild 入口、目标调度文本 | S01 [x] 全文分类；实际调度未证 |
| S02 | 4–6、18：ClCompile、扫描头、Release ini 和 tmh 约定 | S02 [x] 文本输入/输出 |
| S03 | 9–16：RUN_WPP、ProgramDatabase | S03 [x] 编译支持 |
| S04 | 18–27：tmh、目录/检查/flags/Exec | S04 [x] producer 合同；拼写差异待证，不判缺陷 |
| S05 | 报告限定检索及 av.vcxproj 90 导入 | S05 [x] 直接导入和 owner 边界；F02/F03/F04 与 M11/M12 不重计 |
| S06 | F01 队列仅 Core/Av 目录 | S06 [x] 登记候选待证，不等于映射 |

反查六个已勾支持项均对应报告分类，无孤立方法框或库存定义；差集为空仅限既有文档。本组 +1、物理 fileId +1、既有定义键 +0；known/Reviewed/Confirmed/NotImplemented 不变。实际工具/SDK/导入求值、增量、生成及消费者闭包 Pending / Unknown；原→候选无逐项 build/WPP 合同，候选→原无反查闭包，均 NeedsEvidence。下一最小正式证据为实际配置的工具/导入来源与 tmh 生产消费对应记录，不在本轮取得。正式父门不动；四格 NotRun，Stage3GlobalLocked。有限下一 F02/F005。
