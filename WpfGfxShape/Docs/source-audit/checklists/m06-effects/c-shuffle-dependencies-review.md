# M06 C-Shuffle：依赖记录

<a id="c-shuffle-dependencies"></a>

[原组](checklist-004.md#c-shuffle-next) · [挂钩合同](c-shuffle-hook-lifecycle-review.md#c-shuffle-hook-lifecycle)。仅描述记录关系；要求有效操作、变量索引及有效且终止的链。`IFC` 在首次失败返回该状态码，不回滚已追加挂钩。

- [x] F113:118–143 ↔ F111:411 `__checkReturn HRESULT CProgram::CheckImplicitDependencies(COperator *pOperator, UINT32 varID)`：从该变量的来源表遍历。只处理同 span 的提供者；提供者顺序较小则记提供者到当前项的边，较大则反向，等序或跨 span 不写。空链正常返回；不查重，也不证明表与顺序一致。
- [x] F113:145–185 ↔ F111:412 `__checkReturn HRESULT CProgram::CheckFlagsDependencies(const COperator *pOperator)`：从当前顺序之前反向扫描，到首个异 span 项为止。首个标记为改写 ZF 的记录作为锚点，只以断言要求它计算 ZF；其余改写记录向该锚点追加依赖，只以断言要求它们不计算 ZF。无锚点不写，也不在本定义追加锚点到当前项的边。仅审标志元数据，不核真实标志或执行。

+2，F113 累计 13/15；只余 `Shuffle` 和 `ShuffleSpan`。实际配置、图完整性、消费者及 C4 待证。
