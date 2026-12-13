# M06 C-Assemble：上下文状态、偏移查询与条件支持

<a id="c-assemble-record-review"></a>

[原组和清册](checklist-004.md#c-coder86-build-boundary)。F093:42–54、57 为 `Assemble.cpp` 的项目/PCH 文本；F087:14 引入 PCH，F109:24–30 的顺序先有寄存器与操作声明，再有 `Coder86.h` 和 `Assemble.h`；F088 不单列为编译项。与 C-Coder86 的基类、记录类型和位置信息只回链，不重复计数。

- [x] F088:45 ↔ F087:19–24 `CAssembleContext::CAssembleContext(CMapper const &mapper, bool fUseNegativeStackOffsets)`：保留 mapper 引用，属性字段归零，按布尔条件选用两种初始偏移状态。未给出当期操作指针的显式初值，不推断引用所有权。
- [x] F088:57–60 `UINT32 CAssembleContext::GetOperatorFlags() const`：只读取保存的标志，不重查操作表。
- [x] F088:62–65 `memptr CAssembleContext::FramePtr(UINT32 nDisplacement) const`：把经上下文偏移调整的量交给记录构造，返回描述值，不解引用或发射。
- [x] F088:69 ↔ F087:203–207 `UINT32 CAssembleContext::GetOffset(UINT32 uVarID) const`：委托 `m_mapper.GetVarOffset`，不本地核索引或复制映射表；F103:909、F102:67 是相邻定义/声明，计数归其原组。
- [x] F088:71 `UINT32 CAssembleContext::GetEspOffset() const`：直接返回上下文偏移字段。
- [x] F088:109 `CAssemblePass1::CAssemblePass1(CMapper const &mapper, bool fUseNegativeStackOffsets)`：仅转交基类构造，不写外部存储。
- [x] F088:143–150 ↔ F087:209–223 `CAssemblePass2::CAssemblePass2(CMapper const &mapper, bool fUseNegativeStackOffsets, UINT8 *pData, INT_PTR uStatic4Offset, INT_PTR uStatic8Offset, INT_PTR uStatic16Offset)`：同样转交基类构造，保存传入指针与三个偏移值；这里只核初始化，非分配或发布。

七个定义均为共用文本（F087 三、F088 四）；F088:51–55 的 `AssembleProgram` 条件声明只按 `DBG_DUMP` 区分签名；75–81 的架构条件只归声明支持，不推断活动目标或分析调用约定。F088:67 纯虚 `Place` 不记本地定义，派生后端正文也未审。F087:169–172 仅回链已有记录交接证据。

**已知和 Reviewed 各净增 7**；其余后端、发射和缓冲区职责不展开，F087/F088 未取得完整分母，**原组差集保留**。实际条件、绑定、布局、所有权及 C4 待证，不勾正式门。
