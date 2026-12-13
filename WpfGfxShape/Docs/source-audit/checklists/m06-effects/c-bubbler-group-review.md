# M06 C-Bubbler：普通记录重排及整组对账

<a id="c-bubbler-group"></a>

[既有构造](checklist-003.md#c-bubbler-contract)和[互斥诊断](c-bubbler-dbg-review.md#c-bubbler-dbg)不重计。以下为 F090 定义 ↔ F091 声明；只核记录、关系判定和早退，不证明真实数据相关性、ABI、输出或执行。

## 链与位置（3 键）

- [x] 23–48 ↔ 30 `void CBubbler::BubbleMoves()`：从操作表索引 1 开始，先摘当前整链，再逐项断开后继并附到当前链尾，然后交给 `BubbleRecord`。不分配或释放；操作表及链有效是前置。
- [x] 55–118 ↔ 33 `void CBubbler::BubbleRecord(CShuffleRecord *psr, COperator *pOp)`：有前驱时须通过记录相容检查，才重连相邻两项。否则从链头尝试跨到前一操作尾，受零顺序、操作相容检查与诊断分支限制；成功更新当前操作后继续。诊断计数、提前返回和断言复用旧页；停止不撤销先前重连。只核链和索引状态。
- [x] 120–133 ↔ 34 `CShuffleRecord **CBubbler::FindPrecedingRecord(CShuffleRecord *psr, COperator *pOp)`：目标已在头时返回空；否则返回指向前驱的可写链接。未找到时调用 `WarpError`，之后文本返回空；不能将其等同普通头部成功或推断诊断宏行为。

## 记录间判定（9 键）

- [x] 148–230 ↔ 36 `bool CBubbler::CanExchange(CShuffleRecord *pPrev, CShuffleRecord *pNext)`：按两记录的源／目的槽是否定义，三类端点两两分派；槽未定义时按支读取对应变量 ID。不是所有组合都有逐一同形重载，不把整数和 `CRegID` 实参混同为无损转换；不写记录。
- [x] 232–238 ↔ 38 `bool CBubbler::CanExchange(CRegID prevSrc, CRegID prevDst, CRegID nextSrc, CRegID nextDst)`：前目的等后源或后目的等前源时拒绝，否则真。
- [x] 240–245 ↔ 39 `bool CBubbler::CanExchange(CRegID prevDst, CRegID nextSrc)`：仅检查前目的与后源相等。
- [x] 247–253 ↔ 40 `bool CBubbler::CanExchange(CRegID prevSrc, CRegID prevDst, UINT32 nextSrc, CRegID nextDst)`：两组相向比较，前目的与后源的混合比较按源码类型，不外推独立地址空间。
- [x] 255–259 ↔ 41 `bool CBubbler::CanExchange()`：无条件真；不据有定义推定此重载被选中。
- [x] 261–267 ↔ 42 `bool CBubbler::CanExchange(CRegID prevSrc, UINT32 prevDst, UINT32 nextSrc, CRegID nextDst)`：比较前目的 ID／后源 ID，另比较后目的槽／前源槽。
- [x] 270–276 ↔ 43 `bool CBubbler::CanExchange(UINT32 prevSrc, CRegID prevDst, CRegID nextSrc, CRegID nextDst)`：比较前目的槽／后源槽，再按混合类型比较后目的槽／前源 ID。
- [x] 278–284 ↔ 44 `bool CBubbler::CanExchange(UINT32 prevSrc, CRegID prevDst, CRegID nextSrc, UINT32 nextDst)`：分别比较两槽和两个变量 ID，命中任一即拒绝。
- [x] 286–292 ↔ 45 `bool CBubbler::CanExchange(UINT32 prevSrc, CRegID prevDst, UINT32 nextSrc, CRegID nextDst)`：两组相向比较均含整型与槽；F112:158、181 的构造与相等比较仅作共享文本证据，不重计。

## 跨操作记录判定（4 键）

- [x] 295–323 ↔ 47 `bool CBubbler::CanExchangeWithInstruction(COperator *pOperator, CShuffleRecord *psr)`：`NoBubble` 立即拒绝；其余按源／目的槽是否已定义分派三类记录，未定义源时只以断言要求目的存在。
- [x] 325–334 ↔ 48 `bool CBubbler::CanExchangeWithInstruction(COperator *pOperator, CRegID nextSrc, CRegID nextDst)`：操作结果槽匹配后源，或后目的匹配结果／任一操作数槽即拒绝。
- [x] 336–344 ↔ 49 `bool CBubbler::CanExchangeWithInstruction(COperator *pOperator, CRegID nextSrc, UINT32 nextDst)`：结果槽匹配后源或后目的变量匹配任一操作数 ID 即拒绝。
- [x] 346–355 ↔ 50 `bool CBubbler::CanExchangeWithInstruction(COperator *pOperator, UINT32 nextSrc, CRegID nextDst)`：结果 ID 匹配后源或后目的槽匹配结果／任一操作数槽即拒绝。四项均只读元数据，不证明效果等价。

**本地差集：** 原批有 16 条已审普通定义（含 `CanExchange()`）；累计 19/19 物理定义（F090 18，F091 1），互斥 `AssertValid` 为同一签名的两个正文，合计 18 个唯一签名。[方法键对账](module-method-key-reconciliation.md#m06-method-key-reconciliation)校正原先小计少列一键，不新增 Reviewed。显式定义及直接支持差集为零；既有构造、两个诊断体、两个条件全局量及 PCH 不重计。实际选支、布局、链不变量、生命周期、消费者与 C4 仍待证；正式门未勾。
