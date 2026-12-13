# M06 C-Mapper：上下文记录位置与回写

<a id="c-mapper-context-location"></a>

[历史记录七键](c-mapper-history-review.md#c-mapper-history)；仅核记录指针选择和快照字段，不执行任何操作记录。

- [x] F102:235–259 `COperator *CMapContext::GetEvictionLocation(COperator *pCurrentOp, UINT32 uVarID, CRegID regID)`：无保存位置或本槽已记时返回当前记录指针，不写快照；有保存位置且本槽未记时，要求对应快照有效、当前内存标记未置，先将标记置真，再从本层保存位置开始查询父链。返回本层保存位置时，如果调用过父层，则对父槽补记“使用”（仅父槽未记时才改变）；否则保留父层返回位置。变量 ID 仅向父层传递，不在本定义中查表。要求槽索引有效及父链有效、最终结束；断言不是发布态保护。该方法未搬移对象、未改槽位 ID、未发射任何内容。

**本地差集：** `CMapContext` 八个显式定义已全覆盖（7 + 1）；C-Mapper 累计 18（F102 12、F103 6），整个 F102 仍有未审定义。消费者、生命周期、配置、ABI 和 C4 待证，正式门未勾。
