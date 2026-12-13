# M06 C-FlowControl：普通流记录合并与组对账

<a id="c-flow-control-merge"></a>

[定义清单及状态](c-flow-control-state-review.md#c-flow-control-state) · [暂存职责](c-flow-control-staging-review.md#c-flow-control-staging)。仅核操作记录指针序列，不核生成、执行或消费者。

- [x] **F096:M005 `MergeFlow`（152–181）：** 保存当前槽并恢复主流，先将拆分标记置假、当前槽归零，再以主流及各槽计数求总数。总数大于活动容量才请求扩容；按 C-Program 已审 [`GrowOperators`](c-program-collection-review.md#c-program-collection) 及 `Types.h:84` 的 `IFC` 文本，失败经 `Cleanup` 退出，未进入追加、未在本方法恢复拆分状态或返回失败码。成功或无需扩容时，保留主流前缀，按槽号升序追加；不把记录排序解释成实际调度。
- [x] **F096:M007 `AppendFlow`（214–235）：** 正向按保存顺序读取；已标记的非空槽从尾部反向读取，并消费该标记。各项以追加前的活动计数重写 `m_uOrder`，写入指针并递增活动计数。结束只清源计数，不清源指针或容量，不复制或释放对象。空槽循环不读元素，但反向分支在循环前形成尾位置，无空槽特判；不把零次循环视为所有边界的保证。容量及指针有效范围是前置，不从此函数证明。

**F096 本地对账：** 本批 +2 本地 Reviewed，累计 7/7；未审显式定义差集为空，直接支持仅 F096:15 PCH 引用及 F093:61 项目项，复用原支持账。F111 声明、F110 扩容及共享宏不重计。实际配置、ABI、生命周期、边界有效性、消费者及 C4 仍待证；0 正式闭包，不增 Confirmed／NotImplemented。四格 NotRun，Stage3GlobalLocked。
