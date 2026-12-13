# M08 H62 阶段声明、组织与命名：静态收口

<a id="h62-static-closure"></a>

[原文件 H62a/b](../../inventory/m08-device/files-002.md#L48-L49) · [入口原证与 19 项欠审登记](methods-h62-converter-contract.md#h62-text-input-remaining)。下列签名按物理文件、限定名和参数区分；除自由入口外均属 `CHwShaderFragmentToHLSLConverter`，返回 `void`。只核仓内源码，无生成或运行证据。

## 入口与既有键无重计

**a235 `HRESULT ConvertHwShaderFragmentsToHLSL(const HwPipelineItem * const, UINT, PCSTR &, UINT &)` 不在 19 项内。** 配 b22–34，之前仅 known。复核 a234–286 全体：片段数超过上限在进入转换器前失败；未见本地空数组指针或零数量拒绝。先问长度，再分配并交内部处理；仅成功才转交文本指针并清理局部持有槽，失败只释放未交付存储。如果计长成功而后续失败，长度可能已写入，文本指针不被本层置空。内部缓冲与错误合同回链既审定义。此键本次由 known 升为 Reviewed，**不再新增 known**。

## 阶段统筹、资源与声明（5）

| 定义名行 | 静态合同 |
| --- | --- |
| 565 `AccumulateHLSL()` | 固定顺序组织采样器、常量类型、阶段接口、片段定义与阶段主入口，最后加入 technique/pass 描述；本体只调文本累计接口，不调用 SDK 编译器，不在每个子调用后返回 HRESULT。 |
| 616 `DeclareSamplers()` | 按条目和 PS 形参遍历，遇采样器类别才写资源声明。记录是否已写的局部位并未阻止再次命中；一片段一个采样器是转交的元数据合同，不是本方法强制去重。 |
| 709 `WriteVertexShaderDataStructures()` | 按 VS 常量形参生成类型描述，字段顺序来自元数据；宽矩阵的表示与常量寄存器宽度由各自类型合同说明，不推 ABI。对可循环片段按连续同身份项归并；汇总数据中只有多次连续调用的成员使用数组形态，VS 汇总声明无“全空则省略”分支。 |
| 908 `WritePixelShaderDataStructures()` | 按 PS 常量形参生成类型，类型集合与 VS 不同；DBG 跟踪同项重复，非运行错误返回。仅发现常量参数类别后才写 PS 汇总声明，汇总遍历按已有非空常量计数发成员，不沿用 VS 连续归并。 |
| 1078 `WriteVertexShaderOutputStruct()` | 固定位置/漫反射接口，遍历 VS 参数中跨级插值器，按一、二、四分量类别声明并推进两个计数；不把所有顶点输入算成插值器。默认分支由 `NO_DEFAULT` 接管，不推断实际配置。 |

## 阶段定义与调用组织（4）

| 定义名行 | 静态合同 |
| --- | --- |
| 1207 `WriteVertexShaderFunctions()` | 空阶段正文跳过；非空阶段借用既有描述和名称，按原序处理可循环连续项。只选择已有描述，不生成 SDK 对象。 |
| 1254 `WriteVertexShader()` | 组织顶点主入口及零初始化输出，按形参类别关联输入、输出、常量和工作变量；纹理坐标索引走映射助手与诊断检查。多次连续可循环项才组织循环及对应的常量数组访问，插值器编号按所见类别推进。返回前漫反射 RGB 仅作上限约束，非逐分量双边钳位；不推断优化或绘制。 |
| 1570 `WritePixelShaderFunctions()` | 逐项跳过空正文，非空时借描述、写相应名称，并以变长字符串累计；不借用 VS 的循环去重。 |
| 1606 `WritePixelShader()` | 从 VS 插值器描述取得相应 PS 入口形参，当前色值以漫反射作为起点；按 PS 类别选采样器、当前颜色、插值器及常量引用，空片段不执行调用组织。源内 `#if 1` 选择当前色值返回，另一源码分支保留为不生效的替代文本，不算另一方法。 |

## 插值器与名称职责（10）

| 定义名行 | 静态合同 |
| --- | --- |
| 1858 `AppendInterpolatorName(VertexFunctionParameter::Enum, UINT)`；1892 `AppendInterpolatorDesc(VertexFunctionParameter::Enum, UINT)` | 分别维护变量名与语义名；两体都先检查索引是否超过上限，超出只记累计错误；支持一、二、四维类别，其他走 `NO_DEFAULT`。两名所用编号来自各自调用者，不把它们当一个定义。 |
| 1926 `WriteSamplerName(PCSTR, UINT)`；1950 `WriteFragmentName(PCSTR, UINT)` | 基础片段名称由借用文本和条目编号组成；采样器名称复用基础名称再区分角色，不检查绑定槽或调用设备。 |
| 1967 `WriteVertexFragmentConstDataType(PCSTR, UINT)`；2002 `WritePixelFragmentConstDataType(PCSTR, UINT)` | 类型名仅基于片段和阶段，编号形参不参与其本地内容，和实例名的区分必须保留。 |
| 1984 `WriteVertexFragmentConstDataName(PCSTR, UINT)`；2020 `WritePixelFragmentConstDataName(PCSTR, UINT)` | 各复用本阶段编号化片段名并加常量表角色标识，不读取参数值或写设备寄存器。 |
| 2038 `WriteVertexShaderFragmentName(PCSTR, UINT)`；2059 `WritePixelShaderFragmentName(PCSTR, UINT)` | 都输出借用的片段名、相应阶段区分及编号；不转移输入所有权，组合后的累计错误沿共同状态处理。 |

## H62 双向结算

H62a **29 个源定义**：入口 1、[此前 Reviewed 9](methods-h62-converter-contract.md#h62-buffer-lifetime-review)、此次待审表 19（5＋4＋10）；首次索引与本次方法名行对应，末至 2081，无额外手写定义。H62b 至 37 仅上限、前置声明及配对入口，零体。`AppendString` 宏、体内 DBG/字面条件、PCH 及 `HLSLSource` 计量不另计。结转 **known 10→29，静态 Reviewed 9→29**；未审手写定义为零。有效条件、候选及运行验收留原账，不改正式方法分母。

## M08 独立静态对账

按 [C14 原组/fileId 双向表](../coverage-008-m08.md)复核全集 126 原组、197 原文件：原账 125/195 的唯一补集是 H62、两个原 fileId；本组结转后静态补集为空（126/126、197/197）。此差集只核仓内整组静态证据，并非模块规范方法键统计、实际展开、生产绑定或验收；正式状态、四格 `NotRun`、`Stage3=GlobalLocked` 不变。
