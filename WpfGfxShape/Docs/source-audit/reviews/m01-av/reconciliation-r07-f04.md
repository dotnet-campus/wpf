# R07/F04 有限既有文档对账：F008–F009 avtrace

[队列](../../plans/m01-av/queue-f.md#L12)、[物理库存](../../inventory/m01-av/files-001.md#L19)、[唯一方法库存](../../inventory/m01-av/methods-f04.md)、[真实框](../../checklists/m01-av/methods-f04.md)、[支持报告](M01-F04-support.md)、[组父框](../../checklists/m01-av/checklist-003.md#L18)。F008 cpp 1–73、F009 h 1–140；本地显式定义唯一归 F008；cpp 24–72 / h 114–139 为 `#ifdef DBG`，不是项目配置名。

| 唯一 Reviewed 键及完整签名 | 物理定义、独立报告与 [x] 框 |
|---|---|
| M01-F008-M001 `AutoTrace::AutoTrace(__in UINT uiID, __in_opt void *pThisPointer, __in const char *functionName, __in_ecount_opt(1) HRESULT *phr)` | cpp26–42（初始化33），h127–132 仅声明；[M001](M01-F04-M001.md) 核借用字段与进入日志；真实同 ID [x] |
| M01-F008-M002 `AutoTrace::~AutoTrace(void)` | cpp44–70，h134–136 仅声明；[M002](M01-F04-M002.md) 核空指针/失败分支及退出日志；真实同 ID [x] |

上述两键在唯一库存、两份专属报告、两个真实 Reviewed 框之间正反差集为空；F009 两配对声明不重计。S01/S02 [x] 对应全文分类、DBG/非 DBG（h63–75）、h27–28 空宏、h35–61 provider/级别/组件、h80–111 宏和 WPP 注释、h115–116 TRACEF/TRACEFID；cpp21 的 F08 PCH 和 cpp22 的 tmh、F01–F03 及 M11/M12 只转引 owner。S03/S04 和组父门仍未勾；组页旧 PendingExpansion 不覆盖方法页的真实 Reviewed 键。

两报告候选都只读到 IndependentMediaIdentity.cs 85–160（局部 98–130，121–126 日志），同一提示不造两份映射。原→候选无作用域进出、借用 HRESULT、provider/级别/配置对应；候选→原无诊断语义反查闭包。实际 DBG/RUN_WPP/SDK、生成实体及消费者 Unknown；下一最小正式证据为宏/生成来源与两方法、候选诊断的逐项合同。组 +1、物理 fileId +2、对账既有定义键 +2；不增 known/Reviewed/Confirmed/NotImplemented。正式父门不动；四格 NotRun，Stage3GlobalLocked。有限下一 F05/F029–F030。
