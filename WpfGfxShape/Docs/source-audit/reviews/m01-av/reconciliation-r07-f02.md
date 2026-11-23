# R07/F02 有限既有文档对账：F005 av.vcxproj

[队列 F02](../../plans/m01-av/queue-f.md#L10) ↔ [物理库存 F005](../../inventory/m01-av/files-001.md#L16) ↔ [支持报告](M01-F02-support.md) ↔ [真实框](../../checklists/m01-av/support-f02.md) ↔ [组父框](../../checklists/m01-av/checklist-003.md#L10)。唯一 owner M01-F005，Build，既有全文证据 1–92。项目项、属性、导入不形成该 owner 的本地定义键；ClCompile 指向的定义不复制。

| 支持键 | 报告证据与实际 [x] 项 |
|---|---|
| S01 | 2–28：Debug/Release × arm64/Win32/x64 六组合；全文分类、无本地函数 |
| S02 | 29–41、91：静态库、非 CLR、三 props 和 Cpp.targets；91 的导入亦见报告 S05，不增支持键 |
| S03 | 42–54：PCH Use/Create、包含路径；F08 和共享支持保留 owner |
| S04 | 50–88：34 个 ClCompile，保留项目拼写；不是 85 个物理文件清单 |
| S05 | 90–91 和包含路径：F01 的生成合同及搜索路径；不重复 F01 producer |
| S06 | Core/Av 目录级候选，无配置替代逐项映射 |

报告六项和六个真实 [x] 正反对应；本地定义库存/报告/框集合均为空，差集仅限既有文档。组 +1、物理 fileId +1、既有定义键 +0，不增 known/Reviewed/Confirmed/NotImplemented。实际 SDK/导入顺序与六配置求值、PCH/生成消费者均 Pending / Unknown；原→候选的配置映射与候选→原的反查分别待证。下一最小正式证据是各配置的实际导入、PCH 和生成头解析记录，不在本轮取得。正式父门不动；四格 NotRun，Stage3GlobalLocked。有限下一 F03/F028。
