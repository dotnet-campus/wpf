# M06 C-DependencyGraph：指令节点与连接记录

<a id="c-dependency-graph-instruction-records"></a>

F094 中的 `CInstruction`、`CConnector` 和 `InstructionHook` 是图记录；只核本文件对它们的建立、链接和返回，不审指令编码、生成、运行或外组构造。要求表、索引、链及标识有效；`IFC` 和 `IFCOOM` 在首次失败停止本定义，不回滚已建节点。

- [x] 1146–1173 `__checkReturn HRESULT CProgram::BuildInstructionGraph()`：申请节点指针表，每操作构造一记录；完成全部节点才逐 span 构内边，随后连外边。指针表初态由断言约束；失败可留下部分表或链。
- [x] 1187–1227 `__checkReturn HRESULT CProgram::BuildSpanInstructionGraph(OpSpan *pSpan)`：遍历含首末项的范围。提供者在同 span 且顺序更小则取其节点，否则在当前 span 查建按变量 ID 的输入连接。每项再挂提供者；匹配操作数与顺序断言不是发布态校验。
- [x] 1239–1256 `CConnector *CProgram::EnsureConnector(CConnector **pList, UINT32 uVar)`：按变量 ID 查找，命中返回首项；否则申请并构造、头插，空分配返回空且不改头。
- [x] 1268–1288 `__checkReturn HRESULT CProgram::AddInstructionHook(CInstruction *pIn, CInstruction *pInProvider)`：按提供者指针去重，重复直接成功且不增计数。新记录头插，并递增提供者消费者数；内存失败不写链或计数。
- [x] 1290–1295 `InstructionHook *CProgram::AllocInstructionHook()`：按大小静态断言复用 `AllocHook` 并转换类型；不推出别名、布局、对齐等价。
- [x] 1307–1338 `__checkReturn HRESULT CProgram::ConnectSpans()`：遍历 span 和入邻接，逐对调用连接接口；默认取下一个 span，若报告新输入需求，尝试把下一位置改为更早的提供者。依赖指针同表有效、连接推进前置，不证明任意图均终止。
- [x] 1353–1408 `__checkReturn HRESULT CProgram::ConnectTwoSpans(OpSpan *pProvider, OpSpan *pConsumer, bool *pfInputsUpdated)`：消费者每个输入查建提供者输出并连接；输出消费者计数大于一跳过内侧搜索，其余找首个同提供 span 的来源节点。未找到则通过提供者输入记录传递；该输入仍无提供者时把更新标记置真，不在函数内清假。失败保留此前写入。

+7，F094 累计 24 个物理定义；本地节点和连接职责已审，其他建图与变量流仍留账。复用 F111 声明和挂钩账，不重计。配置、布局、消费、生命周期及 C4 仍待证。
