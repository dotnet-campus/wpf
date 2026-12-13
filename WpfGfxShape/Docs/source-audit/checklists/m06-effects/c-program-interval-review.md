# M06 C-Program F110：区间查询与剩余定义对账

<a id="c-program-interval"></a>

[原组](checklist-003.md#c-program-contract) · [前置查询](c-program-reduction-worklist-review.md#c-program-reduction-worklist) · [图结构](checklist-003.md#c-dependency-graph-contract)。两项 F110 定义，同为只读，无局部预处理分支，F111 声明不重计。

- **F110:1297–1323** `bool CProgram::VarUnchangedInBetween(const COperator* pFrom, const COperator* pTo, UINT32 uVar)`：端点不同 span 或起点顺序大于终点即否；同 span 且顺序有效时沿变量来源链，只要有提供者的顺序严格落在开区间即否，否则真。
- **F110:1337–1367** `bool CProgram::VarUnusedInBetween(const COperator* pFrom, const COperator* pTo, UINT32 uVar)`：相同的端点条件，逐来源再遍历消费者链；判据换成消费者顺序，不检验变量是否被重新赋值。
- **共同前置。** 两个端点都不计入；相同顺序形成空区间，对有效索引、可遍历链返回真，仍可读取来源表，不是提前返回。没有独立索引/指针校验；仅比较端点的 span，依赖来源/消费者的图秩序合同。

**静态余差。** 本地 +2，累计 68（F110 22、F111 46）。F110 其余已定位定义为 `Compile`（413）、赋值和载入化简（619、680、778）、指针/索引与按位化简（921、1052、1150、1214）、常量阶段（1372）及输出阶段（1433）；F111 输出辅助为 `AllocateSpace`／`CopyData`／`GetAddressDelta`（113–131），不据定位计 Reviewed。共享声明按物理定义文件归属，不并入本组。此差集不是全模块分母或正式验收。实际排序/图绑定、宏、ABI、运行和 C4 仍单列待证；四格 NotRun，Stage3GlobalLocked。
