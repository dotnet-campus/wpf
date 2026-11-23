# R08/F10 有限既有文档对账：F066

[队列](../../plans/m01-av/queue-f.md#L17)与[物理库存](../../inventory/m01-av/files-002.md#L30)正反对应唯一 M01-F066 `UniqueList.inl`；NE/P/待建是旧登记。按[目录](../../inventory/m01-av/methods-f10.md)、[签名库存](../../inventory/m01-av/methods-f10-001.md)和[真实框](../../checklists/m01-av/methods-f10.md)核对下列七份报告。各签名共同前缀 `template <typename Type>`，owner M01，编号前缀 M01-F066，无登记的本地显式条件分支；不推全配置闭合。

| methodId 后缀 / 报告 | 完整签名（加共同前缀） | 原定义 / F065 声明 | 候选局部边界 |
|---|---|---|---|
| [M001](M01-F10-M001.md) | `UniqueList<Type>::UniqueList(void)` | inl7–12 / h13–15 | CompositionNotifier 构造及字段、StateThread 容器入口 |
| [M002](M01-F10-M002.md) | `UniqueList<Type>::~UniqueList(void)` | inl14–30 / h17–19 | 注销、Release 及队列清理，不证整表析构 |
| [M003](M01-F10-M003.md) | `HRESULT UniqueList<Type>::AddHead(Type instance)` | inl32–73 / h21–24 | 注册与入队局部，原包装归并 S_FALSE 与底层分开 |
| [M004](M01-F10-M004.md) | `bool UniqueList<Type>::Remove(Type instance)` | inl75–109 / h26–29 | 注销与快照引用，不证注销后无在途回调 |
| [M005](M01-F10-M005.md) | `UniqueList<Type>::Node::Node(void)` | inl111–119 / h35–37 | 注册与 AddFirst 局部，未审 BCL 节点构造 |
| [M006](M01-F10-M006.md) | `bool UniqueList<Type>::IsEmpty(void)` | inl121–129 / h42–45 | First 与空快照，不证独立空表 API |
| [M007](M01-F10-M007.md) | `typename UniqueList<Type>::Node* UniqueList<Type>::GetHead(void)` | inl131–139 / h47–50 | First/Next 与快照，不证借用节点和回调合同 |

七库存行、七独立报告、七既有 Reviewed[x] 的 id、签名、owner、范围正反一致，双向差集均空（限该文档集合）。F065 七声明和 F09 h33 六宏不重计；M11 链表/分配/错误宏、其他组依赖引用和 Type 实例均不复制定义键。历史局部计数不作当前动态账。

最小待证：实际配置与实例/调用者，分配异常、Type 身份、节点/快照/外锁合同及原→候选、候选→原闭包。正式父门不动，完整分母 Unknown / MethodInventoryIncomplete，四格 NotRun，Stage3GlobalLocked；新增 known/Reviewed/Confirmed/NotImplemented 均 0。下一组 F11/F069–F070。
