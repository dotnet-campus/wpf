# M06 C-DependencyGraph：集合记录

<a id="c-dependency-graph-worklists"></a>

[原组](checklist-003.md#c-dependency-graph-next)。F094 本地类内定义，无条件变体，不计隐式成员。共享 `OpSpan` 的 `m_pNextWork` 链及两枚成员标记要求一致；操作以有效节点、两条链可终止、链成员不交叉为前置。断言不作发布态保护。

- [x] 281–285 `CSpanList::CSpanList()`：两个表头置空，不访问任何节点。
- [x] 287–301 `CSpanList::~CSpanList()`：分别走待办、已办链并清各自标记；推进表头到空，不清节点自身后继、不释放节点。节点须活到清理完成。
- [x] 303–311 `void CSpanList::AddTodo(OpSpan *pSpan)`：两枚标记都假才把节点插入待办头并置待办标记；已有待办或已办标记时无写入。
- [x] 313–316 `bool CSpanList::IsEmpty() const`：仅查看待办头，不据此推定已办链为空。
- [x] 318–330 `OpSpan *CSpanList::GetWork()`：非空待办头前置；摘头、清待办标记，再头插已办链、置已办标记，返回同一节点。空态只有断言，不承诺返回空。
- [x] 1429–1475 `void CSpanListD::AddTodo(OpSpan *pSpan, UINT32 uDistance)`：已办且旧距离不大于新值则不动；严格变小时查找该节点并摘出，迁回待办头、改两枚标记、写新距离。已在待办时只缩小距离，不重排；无标记者头插并保存给定距离。已办分支依赖标记与实链一致，不独立验证全图终止。

本批 +6，集合类本地显式定义 6/6，F094 累计 16 个已审物理定义。图消费者尚不计；诊断、原链接六键及 F111 共享字段不重计。实际配置、寿命及 C4 待证。
