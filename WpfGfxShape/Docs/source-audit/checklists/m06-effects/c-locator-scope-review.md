# M06 C-Locator：作用域、标记重设和组对账

<a id="c-locator-scope"></a>

[位置记录与初始化](c-locator-record-review.md#c-locator-record) · [元数据转换](c-locator-transition-review.md#c-locator-transition) · [原组与既有七键](checklist-003.md#c-locator-next)。仅审记录状态；使用有效且一致的变量／槽位索引及有效位集为前置，断言不作发布态保护。

- [x] F099:365–381 ↔ F100:75 `void CLocator::ConsiderVarOutOfScope(UINT32 uVarID)`：非零有效 ID；若有已定义位置，要求槽位反查一致，再同时清槽位 ID 与变量的位置记录。无论有无槽均清当前在内存标记，保留历史标记；不销毁变量记录。
- [x] F099:393–407 ↔ F100:76 `void CLocator::ConsiderScope(CBitArray const *pVarsInUse)`：扫描槽位，只对非零 ID 查询位集，仅为未被标记使用的已占槽变量执行上述失效。不枚举只有内存记录的变量；不重计跨组位集接口。
- [x] F099:418–431 ↔ F100:78 `void CLocator::Setup(CBitArray const *pVarsInUse)`：自 ID 1 遍历变量记录，跳过占位 ID 0；置位时设当前和历史标记，未置位时只清当前标记。不清槽位表、不改位置，也不清以前的历史标记。

**本地对账：** +3，累计 28/28（F099 27、F100 1；既有 7 键 + 12 + 6 + 3）。F099:1–548、F100:1–100 的显式定义及直接支持差集为零；F093:63 项目项及 PCH 链复用原组证据。实际选支、ABI、缓冲区有效范围、寿命、消费者及 C4 映射仍待证；正式组门未勾，四格 NotRun，Stage3GlobalLocked。
