# M06 C-Locator：位置元数据转换

<a id="c-locator-transition"></a>

[记录位及初始化](c-locator-record-review.md#c-locator-record)。仅跟踪变量记录与槽位表，不审实际搬运、发射或分配策略。下列均以有效变量索引、已定义槽号、对应记录一致为前置；断言不作为发布态保护。

| F099 定义 ↔ F100 声明 | 元数据变化 |
|---|---|
| [x] 151–192 ↔ 69 `void CLocator::ConsiderSetValue(UINT32 uVarID, CRegID regID)` | 目标有另一变量时，要求其当前在内存，撤去其位置；清本变量旧槽和当前内存标记，再双向绑定新槽。历史标记保留。 |
| [x] 204–223 ↔ 70 `void CLocator::ConsiderLoadReg(UINT32 uVarID, CRegID regID)` | 要求变量当前在内存、尚无槽且目标空；双向绑定槽，不清内存标记。 |
| [x] 235–243 ↔ 73 `void CLocator::ConsiderOutOfMemory(UINT32 uVarID)` | 要求已占槽，仅清当前内存标记；以正文为准，不据注释当作保存操作。 |
| [x] 256–273 ↔ 72 `void CLocator::ConsiderSaveReg(CRegID regID)` | 对非空一致槽及尚未在内存的变量，置当前与历史标记；槽不变。 |
| [x] 285–303 ↔ 74 `void CLocator::ConsiderFreeReg(CRegID regID)` | 要求非空槽内容已有内存记录；撤去变量位置并清槽，保持内存标记。 |
| [x] 316–354 ↔ 71 `void CLocator::ConsiderMoveRegToReg(CRegID regTo, CRegID regFrom)` | 若目标非空，要求有内存记录后撤去目标旧位置；随后从源取非零 ID，绑定到目标并清源。文本先处理目标，没有同槽特判，不据此承诺同槽调用。 |

本批结转 +6，累计 25/28；余 F099:365–431 的 `ConsiderVarOutOfScope`、`ConsiderScope`、`Setup`。实际配置、消费者、生命周期及 C4 仍待证；未生成或执行。
