# M06 C-Program F110：阶段调度与状态传播

<a id="c-program-stage"></a>

[原组](checklist-003.md#c-program-contract) · [既有诊断条件](c-program-diagnostics-review.md#c-program-diagnostics)。F110:412–461 `__checkReturn HRESULT CProgram::Compile(__deref_out UINT8** ppBinaryCode)`，F111:236 声明只配对。完整审核的是此方法的本地调度合同，不是被调用阶段实现、输出编码、发射或执行。

1. 先补结束记录，再检查上下文内存溢出，溢出报 OOM；此处不是无前置副作用的失败检查，结束记录的局部状态回[收集](c-program-collection-review.md#c-program-collection)。
2. 先建 span 及依赖记录，再清理一次未用记录，随后 SSA 和化简，之后再清理一次；变量用量计算在第二次清理后，调度受本地启用状态控制。随后构建指令记录图并作[常量暂存归并](c-program-constant-pool-review.md#c-program-constant-pool)。这里只核调用顺序，不重计图、化简或调度定义。
3. 末端把调用者的输出位置转交 `Assemble`；本方法不独立写值或清空出参。所有 `IFC` 所包阶段失败时跳到同一状态返回，未见本地重试/回滚；无独立返回状态的清理调用不被记作 `IFC` 验证。末尾 `DBG_DUMP` 的诊断边回既有证据，不再计。

本地 Reviewed **+1**，累计 **74**（F110 28、F111 46）。F110 剩余 `OptimizePtrCompute`、`OptimizeIndicesUsage`、`OptimizePointersArithmetic`、`Assemble`；F111 剩三项输出辅助。有效宏、图状态、出参所有权、运行及 C4 仍另列，不勾正式门。
