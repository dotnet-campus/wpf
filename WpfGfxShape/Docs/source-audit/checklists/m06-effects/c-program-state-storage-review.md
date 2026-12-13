# M06 C-Program F111：状态读取与普通暂存去重

<a id="c-program-state-storage"></a>

[原组](checklist-003.md#c-program-contract) · [普通收集](c-program-collection-review.md#c-program-collection) · [输出诊断](c-program-diagnostics-review.md#c-program-diagnostics)。以下闭合普通数据与直读职责；不审输出布局、复制或机器码。模板方法按物理定义计一次，不按三种元素类型重数；同一方法的架构条件不拆键。

| F111 | 完整签名或同类签名 | 本地合同 |
|---|---|---|
| 76–91 | `void StaticStorage<El>::Count()`、`bool StaticStorage<El>::Idle() const`、`UINT32 StaticStorage<El>::EstimatedSize() const`、`void StaticStorage<El>::SetStorage(UINT8* pStorage)` | 分别递增申请计数、检查申请计数是否为零、以申请数估算字节数、绑定传入暂存；不分配，不把估算当去重后大小，不保证溢出或对齐已验证。 |
| 92–110 | `void StaticStorage<El>::Store(UINT_PTR& ptr)` | 从引用保存的源地址取数据，顺序用元素等值匹配已存项；未找到则复制到下一槽并递增唯一项计数，命中不增计数。两路都改写调用者的地址槽指向结果暂存。容量断言、指针有效性和暂存寿命是前置，不据此保证运行绑定。 |
| 138–145 | `UINT32 StaticStorage<El>::GetFinalCount() const`、`UINT32* StaticStorage<El>::GetFinalLocation() const` | 返回唯一元素数和最终位置的可写视图，不分配或复制；位置是否有效取决于原流程。 |
| 238–259 | `UINT32 CProgram::GetCodeSize() const`、`SOperator* CProgram::GetOperator(__in UINT32 uIndex)`、`COperator** CProgram::GetOperators()`、`UINT32 CProgram::GetOperatorsCount() const`、`CInstruction** CProgram::GetInstructions()` | 大小和计数读成员；单项有索引断言，数组直接借用。本体不刷新、不移交所有权、不验证组织状态。大小读取不是生成或执行。 |
| 261–289、303–308 | `VariableType CProgram::GetVarType(UINT32 uVarIndex) const`、`RegisterType CProgram::GetRegType(UINT32 uVarIndex) const`、`VarDesc const* CProgram::GetVarDesc() const`、`UINT32 CProgram::GetVarsCount() const` | 按索引取类型，再由架构局部表映射寄存器类别；x86 表的第三项与另一分支不同，两支共一个定义。其余直接返回只读描述视图与计数。无额外充分校验、无所有权转移。 |
| 329–341 | `UINT32 CProgram::GetSpanCount() const`、`OpSpan* CProgram::GetSpanGraph()`、`bool CProgram::IsEBP_Allowed() const`、`UINT32 CProgram::GetFramePointerID() const`、`UINT32 CProgram::GetArgument1ID() const` | 前四项原样读对应状态，第五项仅在 `WPFGFX_FXJIT_X86` 假支定义。图指针为借用；读标志、标识不证明阶段产物或平台实际采用。334 的距离方法只是声明。 |

**计数与余差。** 新结转 F111 **21 个**本地定义（7 个模板方法、14 个上下文读接口），累计 **60 个**（F110 14、F111 46）。本次不重计模板构造、三种表示等值和已审句柄/初始化。F111:113–131 的 `AllocateSpace`、`CopyData`、`GetAddressDelta` 留输出边界；其它阶段和图声明按实际定义组归属，不由头声明增加本组分母。F110:413 起的非诊断阶段、化简/分析和压缩等仍需按源定义盘点，模块分母仍未闭。ABI、有效配置、寿命及 C4 正式待证另列。
