# M06 C-DependencyGraph F094：DBG 一致性诊断

<a id="c-dependency-graph-dbg"></a>

[原组结构证据](checklist-003.md#c-dependency-graph-contract) · [C-Dump 输出](c-dump-review.md#c-dump-review)。只审以下条件诊断，不重开整个图算法或变更原组分工。

| 签名 | 互斥定义（F094） | 本地行为 |
|---|---|---|
| `void CProgram::AssertValidLink(Link* pLink)` | `DBG` 471–494，`#else` 496；F111:362 仅声明 | 真支先断言边非空；沿提供者的消费者链、再沿消费者的提供者链，分别查找同一个边对象并断言找到，不按值比较，不改链。假支为空体，不读入参。 |
| `void CProgram::AssertValidSpanLink(SpanLink* pLink)` | `DBG` 605–628，`#else` 630；F111:368 仅声明 | 同一双向查找模式用在 span 邻接链上；假支为空体。 |

F094:540、549、598 是直接调用点；705–711 另有局部 `DBG` 检查，走消费者的提供者链，断言除当前提供者外不出现相同结果标识。该块没有独立定义，不计方法键。真支查找依赖端点有效、链可终止和断言具体绑定，不保证全图无环，不把空体当运行检查。

本地诊断 **2 个签名、4 个互斥物理定义** 完成；不计头声明或内嵌检查块，不关闭 F094 其他建图和数据流职责。实际宏、图状态及诊断效果仍待证，C4=NeedsEvidence，四格 NotRun，Stage3GlobalLocked。
