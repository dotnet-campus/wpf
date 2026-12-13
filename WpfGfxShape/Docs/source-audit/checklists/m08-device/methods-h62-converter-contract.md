# M08 H62：转换入口的普通资源与错误合同

<a id="h62-converter-contract-review"></a>
归属：[H62／S／C6](../../plans/m08-device/queue-001.md#L62)，[真实文件 H62a/H62b](../../inventory/m08-device/files-002.md#L48)。本包只核对入口状态、结果资源和错误边界；不审查发射、机器码或漏洞利用。

- H62b 22–34：头文件声明的 `ConvertHwShaderFragmentsToHLSL` 是自由函数，不是类；将管线项数组声明为只读输入，并以 `__range` 注解输入数量。返回值是应检查的 `HRESULT`，结果由只读缓冲区指针和字节数两个输出引用交付；声明本身不证明运行时检查、分配器、所有权或失败时输出状态。
- H62a 234–250：与头文件是同一签名（数组参数名不同，不重计）。入口显式拒绝超出上限的数量并走 `WGXERR_TOOMANYSHADERELEMNTS` 错误路径；未在入口显式检查零数量或空指针，不把注解写成运行时校验。
- H62a 256–276：本地转换器接收输入数组；按大小查询给出的字节数用 `WPFAllocType` 从 `ProcessHeap` 取得临时输出。大小查询与转换的失败均走统一清理，分配失败经 `IFCOOM` 处理。内部处理只作为黑盒调用边界。
- H62a 278–286：只有成功到达交付点才写 `pHLSLOut`，随后清空本地指针，避免清理回收已交付结果；失败时清理由 `WPFFree(ProcessHeap, …)` 回收仍由本地持有的缓冲区。`cbHLSL` 已传给大小查询，故不保证失败时两个输出一起复位或保持原值。调用方对成功结果的实际释放路径不在本包内。

本包仅确认这一条普通接口的源码合同，不视为完整方法审查；其余实现及候选映射留未审。

<a id="h62-static-gap"></a>

## 本轮源码真差与保留项

复核 [H62b 1–37](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderFragmentToHLSLConverter.h#L1-L37)，三上限宏、前置声明及入口声明没有本地方法体。a 内部转换器的构析、计长/缓冲接口、片段累计、参数/插值器及阶段输出是本组自身职责；a37–117 的内部声明是定位而非审查，不用 H45 描述或 H59 调度替代这些正文。入口原证没有逐签覆盖内部实现，因此本轮不增加 Reviewed、不移出 H62，不宣告内部完整定义分母。未执行或生成任何产物。

<a id="h62-buffer-lifetime-review"></a>

## 计长、缓冲和转换器寿命（可独立交付）

源码为 [H62a](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwshaderfragmenttohlslconverter.cpp)，限定类 `CHwShaderFragmentToHLSLConverter`。保持入口旧证，以下五个原正文首次逐签 Reviewed；具体文本生成调用只作为黑盒。

| 定义名行 | 静态合同 |
| --- | --- |
| a298 构造 `(const HwPipelineItem * const, UINT)`；a321 析构 `()` | 构造仅借用数组、保存数量，不初始化两次处理所用的缓冲/累计状态；析构为空，既不销毁输入也不归还外部缓冲。两生命周期定义是独立键。 |
| a336 `HRESULT GetHLSLSize(UINT &)` | 重置累积结果为 `S_OK`、缓冲置空，初始尺寸为一个终止字符。内部调用后仅在累计成功时写长度；失败保留来者长度并返回累计错误。 |
| a386 `HRESULT Convert(PSTR, UINT)` | 借外部缓冲并保存容量，重置累积结果；检查内部累计状态后仅在成功路径向当前指针写终止符。失败不撤销此前写入，缓冲不由此体回收。终止空间契约依赖前置计长/调用者，本入口无额外容量拒绝。 |
| a438 `void AppendHLSLSegment(const VOID *, UINT)` | 空槽模式只累计长度并在无符号加法回绕时置不足缓冲错误；非空模式按剩余量比较，足够才复制并推进指针、扣减剩余，不足只记错误。此体不直接返回 HRESULT，也不承诺在错误已置后禁止后续调用。 |

入口旧 known 1 保留、不重计；本次新增 known／静态 Reviewed 各 5。`AppendConstantString`、`AppendVariableString`、`AppendNumber`、`AccumulateHLSL` 及阶段、插值器等文本构造仍未逐签结转，不从上述通用缓冲语义推出整组闭合。正式门不动。

<a id="h62-text-input-remaining"></a>

## 通用输入片段与连续项检查；剩余定义清单

以下四个通用辅助按原物理签名取证，不追生成规则或执行产物：

| H62a 定义名行 | 新核合同 |
| --- | --- |
| 488 `void CHwShaderFragmentToHLSLConverter::AppendConstantString(ConstantString &)` | 把已有借用指针和字节数交共同缓冲体，不另扫描或接管存储。 |
| 497 `void CHwShaderFragmentToHLSLConverter::AppendVariableString(PCSTR)` | 以 `strlen` 取非终止字符长度并换成字节数，转 `UINT` 后传缓冲体；无本地 null 或转换截断检查。 |
| 534 `void CHwShaderFragmentToHLSLConverter::AppendNumber(UINT)` | 输入界限只断言；对 0–99 写十进制一或两位，不包括终止字符；不分配字符串或自行传播 HRESULT。 |
| 675 `static void SkipSameFragments(UINT, UINT, const HwPipelineItem * const, UINT *, UINT *)` | 从当前项按片段指针身份扫描连续相同的前缀，必需输出写最后一个相同项的索引，可选输出写连续项数；不重排、不比较内容、不复制资源。有效起点是断言前提。 |

本次净增四个普通键。下列 **19 个已定位定义仍未审**，只记源码身份，不从入口、缓冲或上述通用辅助回填：

| 尚未审职责 | H62a 定义名行（`void`，同一转换器限定域） |
| --- | --- |
| 阶段统筹与资源声明 | 565 `AccumulateHLSL()`、616 `DeclareSamplers()` |
| 阶段数据、输出结构、函数与逐项输出 | 709 `WriteVertexShaderDataStructures()`、908 `WritePixelShaderDataStructures()`、1078 `WriteVertexShaderOutputStruct()`、1207 `WriteVertexShaderFunctions()`、1254 `WriteVertexShader()`、1570 `WritePixelShaderFunctions()`、1606 `WritePixelShader()` |
| 插值器标识 | 1858 `AppendInterpolatorName(VertexFunctionParameter::Enum, UINT)`、1892 `AppendInterpolatorDesc(VertexFunctionParameter::Enum, UINT)` |
| 名称与常量描述边缘 | 1926 `WriteSamplerName(PCSTR, UINT)`、1950 `WriteFragmentName(PCSTR, UINT)`、1967 `WriteVertexFragmentConstDataType(PCSTR, UINT)`、1984 `WriteVertexFragmentConstDataName(PCSTR, UINT)`、2002 `WritePixelFragmentConstDataType(PCSTR, UINT)`、2020 `WritePixelFragmentConstDataName(PCSTR, UINT)`、2038 `WriteVertexShaderFragmentName(PCSTR, UINT)`、2059 `WritePixelShaderFragmentName(PCSTR, UINT)` |

H62a 另有 a235 入口已定位并留原 known 合同，本轮不提升为完整 Reviewed；H62b 无方法体。该清单只指源码内未交付职责，正式构建、候选、有效条件及运行均不动。
