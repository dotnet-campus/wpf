# M06 P-reg：寄存器读写、支持与映射对账

<a id="p-reg-group"></a>

[原组](checklist-004.md#p-reg-task) · [原队列](../../plans/m06-effects/queue-002.md#L36) · [C3](../../plans/m06-effects/mapping.md#L14)。F129:1–133 的新增核验和 F130:154–158 的条件宏，与既有头内合同合账。F129 的两个定义各对应 F130 的一条声明（源 `HRESULT`／头 `XRESULT`）；声明不重复计数，无方法体本地条件。项目、PCH 和数据所有权沿用原组。

| 定义键及行 | 签名或回链 | 本地审查 |
|---|---|---|
| F129:M001，24–42 | `HRESULT CPixelShaderRegisters::SetConstant(__in INT32 nChannel, __in ConstDef_F constant)` | 从按值传入的常量取指定通道、广播后保存。槽号不合时不写数组，走 `E_FAIL`；通道取值在槽号检查之前，通道合同由调用方提供。 |
| F129:M002，52–128 | `HRESULT CPixelShaderRegisters::GetRegister(__in P_u8* pPixelShaderState, __in const PSTRRegister* pRegister, __out C_f32x4** ppRegisterOut)` | 先拒绝相对寻址和超上限编号。常量槽未初始化时才从状态取值，按对象通道选择分量并广播；已初始化则直接借用。颜色输出和纹理另受自身容量限制，临时、暂存和后修饰源返回各自数组元素，其他类别拒绝。不保证失败时重置输出。 |
| F130:M001–M004，39–42、68–72、98–103、113–148 | `SetIndex`、`GetColorOutput`、`IsPredicateFalse`、`IsMasked` 的[完整原签名与行为](checklist-004.md#p-reg-task) | 四条既有合同沿用，此前未立键，首次结转，不重做或重复计数。 |

**支持和消费。** F130:154–158 的 `OFFSET_OF(s, m)` 是一个宏键、两支文本：`__MACINTOSH__` 用编译器内建求偏移，其他配置由成员地址表达式经指针宽度中间类型转为 `UINT32`。不证明目标 ABI、有效分支或实际偏移。F129 的常量懒读消费这个宏；[P-shader 数据整责](p-shader-data-review.md#p-shader-data)回链通道设置和常量写入，[预载与会话](p-shader-orchestration-review.md#p-shader-orchestration)回链常量首次读取路径，均不重计。

**映射。** `Core/SoftwarePixelShaderProgram.cs:117–123` 的候选验证按类别给范围、拒绝相对寻址；135–142 的 `ExecuteFloat` 为单次求值清零局部向量寄存器，先放入调用者常量再覆盖程序自带定义。这不是原生四个通道对象加惰性借用指针的同一存储合同。C3 保留逐类、值语义、初始化、失败和生命周期的直接证据，不能从部分类别和容量相近判等价。

**差集。** 显式定义 6/6 本地 Reviewed，已知 +6／Reviewed +6，声明和宏支持不再有本地未展开项。有效宏、布局、调用前置、消费者真实生命周期及 C3 仍待证，正式门未勾，四格 NotRun，Stage3GlobalLocked。
