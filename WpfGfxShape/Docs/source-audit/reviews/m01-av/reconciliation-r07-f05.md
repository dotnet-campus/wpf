# R07/F05 有限既有文档对账：F029–F030 globals

[队列](../../plans/m01-av/queue-f.md#L13)、[物理库存](../../inventory/m01-av/files-001.md#L40)、[支持库存](../../inventory/m01-av/support-f05.md)、[支持报告](M01-F05-support.md)、[真实框](../../checklists/m01-av/support-f05.md)、[组父框](../../checklists/m01-av/checklist-003.md#L22)。M01-F029 cpp1–30、M01-F030 h1–48；两文件无本地显式函数定义或声明，方法库存/报告/框差集为空仅限本地。队列的初始化/关闭风险并非方法证据，组页旧 PendingExpansion 不覆盖真实分类账。

| 唯一支持 ID（F030） | 库存和报告逐项对应 |
|---|---|
| M01-F030-S001 | h36 `gc_ticksPerSecond`：10000 * 1000 |
| M01-F030-S002 | h37 `gc_dwordAllFlags`：DWORD_MAX |
| M01-F030-S003 | h38 `gc_invalidTimerTime`：MAXLONGLONG |
| M01-F030-S004 | h39 `gc_milcoreName[]`：L"milcore.dll" |
| M01-F030-S005 | h40 `gc_defaultAvalonVolume`：50 |

五库存条目均有报告文本，由 F05-S02 一个真实 [x] 分类框共同覆盖（非五方法框）。反查其余 [x]：S01 对整文件分类；S03 对 cpp24/26–27 双包含与 `DECLARE_GLOBALS`、h21–34 `EXTERN/EQ` 和门宏不同拼写、h42–43 清理及 F08 PCH；S04 对候选粗入口。F029 只登记定义模式，不重计 F030 数据；AvDll 消费者仍未追，不造新 owner。候选只认报告中的 IndependentMediaIdentity.cs25–45（38 行默认音量 0.5）粗线索，50 与 0.5 的单位/生效链未证。原→候选五项都未闭包，候选→原反查也未证。

S05/S06 未勾；实际包含/PCH/SDK/极值宏/编译链接及生成 Unknown，五数据消费者 NeedsEvidence。下一最小正式证据是两次包含的实际宏条件、链接符号和 AvDll 等消费对应。组 +1、物理 fileId +2、既有定义键 +0，known/Reviewed/Confirmed/NotImplemented 不变。正式父门不动；四格 NotRun，Stage3GlobalLocked。有限下一 F06/F033。
