# M06 C-Program：后端编排与发布合同

<a id="c-program-assemble-contract-review"></a>

[原定位](c-program-output-boundary.md#c-program-output-boundary) · [暂存记录](c-program-output-record-review.md#c-program-output-record-review)。只核源码，不生成输出或运行。F110:453 的 `Compile` 用 `IFC` 接收结果；仅回链该调用，不重计。

- [x] F111:418 ↔ F110:1432–1506 `__checkReturn HRESULT CProgram::Assemble(__deref_out UINT8 **ppBinaryCode)`：一个共用定义，调用中的诊断选支不另计。完整正文分段如下。

| F110 | 顺序、分支与状态 |
|---|---|
| 1432–1449 | 状态以 `S_OK` 起步，先构造 mapper 并用 `IFC` 检查映射；只有成功且总冒泡配置为真才排程搬移。冒泡步骤无本地 HRESULT 检查。 |
| 1450–1465 | 第一趟用 mapper 的帧大小和对齐及同一偏移配置，先建立入口再遍历程序；`DBG_DUMP` 签名中显式关闭该趟输出。第一趟计数保存为 `m_uCodeSize`；`DBG` 才累加诊断总量。该字段可先于分配成功更新。 |
| 1466–1483 | 三类暂存依 4、8、16 的顺序接续计算总量，用 `IFC` 检查分配。在分配成功后按同序复制并记录目标位置；只有编入诊断且开关开启才转储。暂存布局是已有容器职责，不在本页重计或生成布局。 |
| 1484–1506 | 第二趟复用 mapper、帧参数与偏移模式，接收分配指针和三类位置差。诊断签名读取开关，否则走无开关重载。第二趟返回后才写 `*ppBinaryCode`；两个 `IFC` 失败都直接走 Cleanup 返回原状态，未写输出，也不承诺预先清空。代码没有本地的第二趟计数等值检查或显式回滚，不据此断言下游缺陷。 |

F110/F111 已知本地键现 **81/81（F110 32、F111 49）**，新增 Reviewed 1，已知净增 0。配对外组定义及支持不跨归属重计；原组本地未审项清零。实际分配器绑定、两趟一致性、布局、所有权及 C4 保留正式待证；不勾正式门。
