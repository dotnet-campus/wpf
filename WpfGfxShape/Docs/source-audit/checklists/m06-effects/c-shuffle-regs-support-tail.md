# M06 C-ShuffleRegs：记录链的交接和直接支持

<a id="c-shuffle-regs-support-tail"></a>

[原组](checklist-004.md#c-shuffle-regs-task) · [已审的六个记录定义](c-shuffle-regs-record-review.md#c-shuffle-regs-record)。F115:63 与 F114:25–27 同一 `void CShuffleRecord::Assemble(CAssembleContext &actx, CMapper const &mapper)`，不是第七个头内定义。F105:320 持有链头；F103:1695 定位附加端遍历位置，F087:169–172 则按 F115:76 的后继字段遍历，逐条交接同一上下文及 mapper，空链不调用。只核记录传递，不核交接后的发射正文或其平台条件。

F114:14 引入 PCH；F093:42–54、70 声明默认 PCH 与 F114 编译项，F109:23–30 带入基类、寄存器、操作、上下文和 F115；F115 不以独立编译项重复计数。不从链表及裸指针认定所有权、实际配置或布局。

F115 仍 6/6，F114 一个仅定位未审，**原组差集保留**；已知及 Reviewed 净增 0。绑定、消费者、C4 与正式门均不变。
