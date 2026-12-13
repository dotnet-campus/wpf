# M06 C-ShuffleRegs：普通记录及消费边界

<a id="c-shuffle-regs-record"></a>

[原组](checklist-004.md#c-shuffle-regs-task) · [C-Mapper 记录创建与附加](c-mapper-group-reconciliation.md#c-mapper-reconciliation)。构造仅写记录。未显式赋值的槽字段以 F112:153 `CRegID` 默认构造的未定义表示为准，不视为零。

- [x] F115:34–41 `CShuffleRecord::CShuffleRecord(UINT32 uVarID, CRegID regSrc, VariableType vt)`：置后继为空，保存源槽、变量 ID 和类型；目的槽保持默认未定义。非零 ID 只有断言。
- [x] F115:44–51 `CShuffleRecord::CShuffleRecord(CRegID regDst, UINT32 uVarID, VariableType vt)`：置后继为空，保存目的槽、变量 ID 和类型；源槽保持默认未定义。非零 ID 只有断言。
- [x] F115:54–61 `CShuffleRecord::CShuffleRecord(CRegID regDst, CRegID regSrc, VariableType vt)`：置后继为空，保存两槽与类型，变量 ID 显式为零；不验证槽是否已定义。
- [x] F115:65 `CRegID CShuffleRecord::GetRegSrc() const`：按值返回源槽，包括默认未定义状态。
- [x] F115:66 `CRegID CShuffleRecord::GetRegDst() const`：按值返回目的槽，不推断有效性。
- [x] F115:67 `UINT32 CShuffleRecord::GetVarID() const`：按值返回 ID，不查表。

F115:1–79 显式定义 6/6；此前三个访问器只在支持账核过且未计 Reviewed，本次六键一次登记。F114:25 起定义 `void CShuffleRecord::Assemble(CAssembleContext &actx, CMapper const &mapper)` 与 F115:63 声明配对，仅定位消费边界，正文留作 1 个已定位未审定义；不核发射，不把全组说成闭合。直接支持复用项目和 PCH，F114/F115 不并入 F113。实际配置、布局、所有权、消费者和 C4 待证。
