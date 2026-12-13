# M06 C-DependencyGraph：链接记录的分配、双向挂接与回收

<a id="c-dependency-graph-link"></a>

[原组](checklist-003.md#c-dependency-graph-next) · [既有 DBG 一致性诊断](c-dependency-graph-dbg-review.md#c-dependency-graph-dbg)。以下仅核链接、回收头和返回；F111 配对声明不重计。要求有效端点、可终止链，并由调用者维护成员关系；断言不作为发布态保护。

- [x] F094:499–514 ↔ F111:361 `Link *CProgram::AllocLink()`：有回收头时摘头，以其下一提供者链接推进回收头；否则按记录大小申请存储。可返回空，不重置记录字段。
- [x] F094:516–521 ↔ F111:363 `void CProgram::RecycleLink(Link *pLink)`：借下一提供者链接头插回收链；不清其余字段或释放存储，要求节点已脱离使用链且未重复回收。
- [x] F094:523–544 ↔ F111:360 `__checkReturn HRESULT CProgram::AddLink(COperator *pConsumer, COperator *pProvider)`：空分配返回内存错误且不写邻接链；成功设置端点、分别头插消费者提供者链和提供者消费者链，再调用一致性诊断。不查重。
- [x] F094:546–572 ↔ F111:364 `void CProgram::RemoveLink(Link *pLink)`：先诊断，再分别按身份查找两条链中的链接并改接后继，最后回收记录。循环停在匹配项或空链接处，正文不另行处理未找到；要求两边均已挂接。
- [x] F094:574–579 ↔ F111:366 `SpanLink *CProgram::AllocSpanLink()`：用大小静态断言复用 `AllocLink` 存储，转换返回类型；不证明布局、对齐或别名等价，不重计平台实现。
- [x] F094:581–602 ↔ F111:367 `__checkReturn HRESULT CProgram::AddSpanLink(OpSpan *pConsumer, OpSpan *pProvider)`：空分配同样不更新链并返回内存错误；成功设置两个端点、头插双向邻接链后调用 span 诊断，不查重。

本职责 +6，F094 累计 10 个已审物理定义（4 个既有互斥诊断 + 6 个普通定义）；不声明整组分母或闭合。`AllocInstructionHook` 属指令记录职责，不计本批。实际配置、存储有效性、消费者及 C4 待证。
