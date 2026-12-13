# M06 C-DependencyGraph：提供者与变量使用记录

<a id="c-dependency-graph-variable-flow"></a>

仅核来源链、位集和记录标识。有效有序来源表、变量索引、集合及端点是前置。共享 `CSpanList` 和 DBG 诊断只回链；不审生成或执行。

- [x] F094:348–399 `__checkReturn HRESULT CProgram::GatherProviders(COperator *pOperator, UINT32 varID)`：在降序来源表跳过不早于消费项的记录。无较早来源时诊断并返回 `E_FAIL`；同 span 的首个命中直接挂边。跨 span 情况在首 span 返回 `E_FAIL`，否则把当前入邻接放入工作表并委托外部收集。
- [x] F094:413–468 `__checkReturn HRESULT CProgram::GatherExternalProviders(CSpanList &list, COperator *pOperator, UINT32 varID)`：逐项从来源表取该 span 的首个匹配，到更早 span 时停止搜索；命中挂边，未命中则在首 span 失败，否则递交入邻接。工作成员标记不重复入队；`IFC` 退出不撤销已挂边。
- [x] F094:642–725 `__checkReturn HRESULT CProgram::ConvertToSSA()`：倒序处理既有非零变量，略过无来源项；同 span 内后遇的来源得到同类型新标识，移出原链、挂入新槽，改结果与该来源消费者对应的三个操作数字段。跨 span 时更换当前来源，不在此处拆分；失败退出不回滚之前版本。705–711 的 DBG 检查复用旧诊断，不新增独立定义。
- [x] F094:738–819 `__checkReturn HRESULT CProgram::BuildVarUsageTables()`：按变量数计算字数，为每个 span 分别申请并清空四个位集；随后设置结果的 Changed 和非零去重操作数的 Used，并触发提供者检查。空分配返回内存错误，已写指针不回滚；真实容量和有效位数是前置。
- [x] F094:832–870 `void CProgram::InspectProviders(COperator *pOperator, UINT32 varID)`：现有提供者链中有同变量、同 span 且更早的记录即返回；否则置当前 Before、直属入邻接 After 并提交工作表，再调用外部检查。不新增图边。
- [x] F094:883–928 `void CProgram::InspectExternalProviders(CSpanList &list, COperator *pOperator, UINT32 varID)`：逐工作 span 从原操作的提供者链查匹配变量及 span；命中停止该支扩展，未命中则置该 span Before、其入邻接 After，并递交入邻接。无前驱仅断言，不能推知任意输入有初始化来源。

本批 +6，F094 累计 32 个物理定义；余普通记录重接／移除及最终物理对账。实际配置、图完备性、消费者与 C4 留证。
