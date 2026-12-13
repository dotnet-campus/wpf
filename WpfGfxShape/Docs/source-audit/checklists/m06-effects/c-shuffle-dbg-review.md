# M06 C-Shuffle F113：调度 span 的条件诊断

<a id="c-shuffle-dbg"></a>

[原组和项目证据](checklist-004.md#c-shuffle-support) · [图诊断](c-dependency-graph-dbg-review.md#c-dependency-graph-dbg)。仅补诊断局部，`__checkReturn HRESULT CProgram::ShuffleSpan(OpSpan* pSpan)` 原方法尚未整审，F111:413 为声明。

- F113:252–254 仅 `DBG` 真支声明 `uSpanIdx`，从传入 span 与图基址的差转换为索引；不是边界或来源检验。
- F113:309 在消费者遍历中用 `WarpAssert` 比对消费者记录的 span 索引；在 F113 中未定位该诊断局部的其他读取。该断言位置本身未写 `#if DBG`，不可从索引的条件声明推断 `WarpAssert` 的实际展开或非诊断配置构建结果。
- F113:111 是现有 `ShuffleSpan` 调用的位置边界，不扩审调度、输出或错误链。图索引的来源及 C-Dump 的报告职责不重复计数。

本地条件诊断及直接引用定位已闭，**新增定义/Reviewed 0**。`ShuffleSpan` 主体仍未审；实际配置、宏、图有效性和 C4 另列待证，不勾正式门，四格 NotRun，Stage3GlobalLocked。
