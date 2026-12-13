# M06 P-d3dhal：F118 字段提取与常量寄存器整组

<a id="p-d3dhal-group"></a>

[原接口及项目归属](checklist-004.md#p-d3dhal-task) · [原队列](../../plans/m06-effects/queue-002.md#L33) · [C0](../../plans/m06-effects/mapping.md#L10)。实读 F118:1–65；13 个函数式宏和两个内联定义，均无本地预处理分支，无其他定义或包含指令。宏依赖 F117 类型和字段常量，按物理头归属回链。

| F118 | 本地支持合同 |
|---|---|
| 7–9 | `GETREGNUM` 筛出编号字段；`GETREGTYPE` 组合两段类型字段并转换为枚举，文本两次使用令牌实参。 |
| 10–13 | `GETUSAGE`、`GETUSAGEINDEX`、`GETINSTLENGTH` 分别掩取后移位；`GETCOMPARISON` 同样归位并转换为比较枚举。均不验证字段有效。 |
| 14–20 | 寄存器属性、纹理类型、目的修饰、整组重排、源修饰和寻址方式均只保留各自掩码位；`GETSWIZZLECOMP` 则按组件选择取一组两位值。不把字段提取当边界或完整格式验证。 |

- **F118:M001** `inline D3DSHADER_PARAM_REGISTER_TYPE D3DSI_GETREGTYPE_RESOLVING_CONSTANTS(DWORD token)`（22–34）：把三个扩展常量类别归并为普通常量类别，其余保持原类型。
- **F118:M002** `inline UINT D3DSI_GETREGNUM_RESOLVING_CONSTANTS(DWORD token)`（48–63）：对扩展常量银行分别按每银行 2048 槽平移编号，其余返回原字段。只完成编号归一化，不保证后续存储能容纳所得编号。

**消费与映射。** F125:345、556–560 和 1233 段把类型归并用于统计/常量记录，并按需要读取归一化编号，实读证据回 [P-trans](p-trans-review.md#p-trans-review)。候选 `Core/SoftwarePixelShaderProgram.cs:45–50、117–123` 将长度提取和剩余跨度检查结合，另按寄存器类别给容量；不提供同一个 SDK 头/ABI，不能用局部位域相似替代 C0 或扩展银行消费合同。

**差集。** 2/2 本地定义 Reviewed，13/13 宏文本核对；本地定义与支持未展开差集为零。有效头解析、SDK 来源/版本、宏消费者绑定、平台 ABI 和 C0 正式映射仍待证；不勾正式门。
