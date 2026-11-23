# M12 生成边界、风险与证据门

[索引](index.md) · [队列](queue-001.md) · [映射](mapping.md)。以下是风险与复核计划，不是缺陷结论。

| 键 | 已见边界/证据 | 待复核及依赖 |
|---|---|---|
| B 构建与配置 | mcg.proj:3–12静态链为MSBuild csp.csproj→GenerateFiles.cmd/GenerateElements.cmd；csp.csproj:5–9 net48/x86 exe | RepoRoot/CspExePath/WindowsSdkPath、工作目录、rsp嵌套、条件源、SDK/runtime/编码/区域性版本未冻结；脚本内容及Graphics.props后续只读核查，不执行 |
| I 输入与实例化 | Resources.rsp:1–61、SimpleGenerator.rsp:1–14、Elements.rsp:1–5列生成器/模型；Generated/Elements.cs:1–22标xsd 4.8.9037.0/runtime 4.0.30319.42000 | XML/XSD默认值、非法输入、字段/资源顺序、模板调用/反射/条件分支，xsd输入实际命令未核；版本标记不是本树可复现性证明 |
| L ABI/布局 | 11个Generated文件均有生成标记；CommandStructure/ResourceType输出路径有文本证据 | M10声明/导出、M02路由、M03资源、M01 AV、M08 WIC/类型消费；pack、BOOL/enum/指针宽度、符号、大小端、长度/溢出、可变数据、错误路径与x86/x64分别取证 |
| V 版本/协议 | ProtocolFingerprint.Go存在但已读Resources.rsp未列；候选版本常量有真实位置 | 输入Version.xml/xsd与算法、历史/当前启用状态、SDK版本合同、command/resource哨兵待核；不把名字/常量相同当兼容 |
| T 工具安全/输出寿命 | CSP为解释/编译运行工具（README:1–7）；FileCodeSink与TempDirectory由显式输入列入 | 参数/路径转义、路径穿越/覆盖、临时文件清理、异常/退出、部分输出、编码与可重复性；仅静态候选风险，未判漏洞、未运行工具 |
| P processed来源 | README:1–3称应由Build Task产出、从NetFxDev1中间输出复制 | 需追Graphics.props与M10 gencode.pl、wgx_core_types.w/wgx_av_types.w producer；不能把说明当当前已构建、也不能把cs/h声明机械计为方法 |
| X 跨owner输出 | mcg README:13–39列core/resources、core/uce、exts/cmdstruct.h及WindowsBase/PresentationCore/PresentationFramework等 | 按物理owner保留：M02/M03/M13；根外输出ExternalReference，不加入M12分母。说明中wgx_sdk_version.*、wgx_render_types.h等未在本范围实存，不伪建文件或认定缺陷 |
| G Gamma/辅助元数据 | extras/readme为一次性生成脚本说明；tools/milcodegen/MilCodeGen.asmmeta存在 | Gamma LUT具体输入/输出、M05/M11消费者以及asmmeta格式/消费关系NeedsEvidence；后续逐文件确认，不因工具路径擅自排除 |

## 去重与阶段门

- M10已列排除的11+5逐文件完整接入F107–F122，其中processed README是Data；只在M12计一次。M10的gencode.pl与.w仍归M10，不挪入本模块。
- 生成16均保留清单及合同队列，ExcludedGenerated只排除手写实现比较，并不排除ABI/协议/序列化访问器适用性检查。工具49是确认角色，不代表49个可执行方法；38个NeedsEvidence来源待核，不强判第三方或手写。
- 每文件一个G；方法需按文件+限定类型+完整签名+条件分支建键，纯声明与定义互链、不重复，可执行内联/模板/宏实例化有证据才计。类型/方法分母Unknown，静态已审分子未建立，不报告方法覆盖率。
- M11提供底层类型/内存/锁合同；M13下一唯一串行阶段一负责全根物理总分母、漏项/重项及构建支持边界。全模块阶段一及M13对账前第二阶段GateClosed；正式批次一类或1–5方法，复杂方法单独。
- revision/hash/dirty、官方二进制revision、SDK/runtime/设备身份Unknown；OverallOpen，MethodInventoryIncomplete；全部NotReviewed，x86/x64=NotRun，ARM64范围NA非Passed。

本轮仅串行读取与文档写入/回读；无子委派、终端、脚本执行、构建、测试、发布、运行、生产/测试源码修改、artifacts整理。不把静态位置或历史绿当语义审查/等价验收。
