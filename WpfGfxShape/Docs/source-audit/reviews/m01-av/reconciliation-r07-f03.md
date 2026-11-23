# R07/F03 有限既有文档对账：F028 frewpp.ini

[队列](../../plans/m01-av/queue-f.md#L11) ↔ [物理库存 F028](../../inventory/m01-av/files-001.md#L39) ↔ [报告](M01-F03-support.md) ↔ [真实框](../../checklists/m01-av/support-f03.md) ↔ [组父框](../../checklists/m01-av/checklist-003.md#L14)。唯一 Build owner M01-F028。物理行“内容待读”是陈旧登记：报告给出全文 1–5，四个支持框已勾；保留原行不修订。

| 分类 | 报告证据 ↔ 真实 [x] 项 |
|---|---|
| S01 | 1–2：TRACEF(PHR)、suffix 的 m_uiID/this |
| S02 | 4–5：TRACEFID(ID, PHR)、suffix 的 ID |
| S03 | F01 的 6、24、27：Release 赋 ini、非空才附加参数、TraceWpp；F02 项目、F04 扫描头另归 owner，不断言 Debug 的最终求值 |
| S04 | Core/Av 仅目录候选；M11/M12 共享支持只转引 |

两条 FUNC 及 suffix 是配置，不是本地函数体。定义键库存、报告、Reviewed 框均为空；四个已勾支持分类反查均有报告依据。差集为空限于已分类本地键，不覆盖生成。组 +1、物理 fileId +1、既有定义键 +0，known/Reviewed/Confirmed/NotImplemented 不变。实际求值、工具/SDK/版本、生成实体/签名与消费者 Unknown；原→候选 trace/生成语义和候选→原闭包分别 NeedsEvidence。下一最小正式证据是各配置 ini 选择与两 FUNC 实际生成/消费者的可追踪记录。正式父门不动；四格 NotRun，Stage3GlobalLocked。有限下一 F04/F008–F009。
