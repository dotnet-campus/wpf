# M08 X07／X33、X09／X35 向量后端整组覆盖

<a id="vector24-backend-static-closure"></a>

原组各自反查，不合并同名签名。沿[二维全头原证](methods-x19-x07-x33.md#vector2-value-transfer-review)、[四维全头原证](methods-vector4-value-class-end.md#vector4-value-class-end-review)和[索引/快照原证](methods-vector34-index-array.md#interface-pairings)对账。

| 原组 | 全文件与实际差异 |
| --- | --- |
| X07 | 86 行，7 体：转发构造、复制赋值和五个索引/快照；const 整数有本地成员，继承 SDK 基类不另计。 |
| X33 | 82 行，6 体：同类构造/赋值，只有四个索引/快照。本地没有 const 整数成员；继承 const 指针转换可能使整型表达式走内建下标，但没有对 `y` 的可移植保证，不补造定义。 |
| X09 | 104 行，7 体：转发构造与赋值、四种索引及数组快照。const 轴索引在本地分流而非四元数的自身重入；非法轴终止，不提供替代分量。 |
| X35 | 118 行，14 体：六构造、赋值、四索引、快照、相对比较和 `XMFLOAT4` 按值转换。const 整数先转轴再走 const 轴读取；比较和表示转换不是 X27 同名能力的重复键。 |

四头本地定义差集空，包含、继承、隐式成员及有效后端绑定不计，34 个旧键不重计。源码范围静态关组，不推断运行或 ABI，正式门不动。
