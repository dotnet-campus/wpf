# 源基准：本地结构事实，不是等价验收

## 实际定位

工作区根：`d:/lindexi/Code/dotnetcampus/WpfLab/WpfGfxShape`。
以下均相对此根，不把工作区名与其内层同名目录混淆。

| 项 | 实际路径 / 状态 |
|---|---|
| 原始 wpfgfx 根 | `src/Microsoft.DotNet.Wpf/src/WpfGfx`，已实际列目录 |
| 原仓库方案 | `Microsoft.Dotnet.Wpf.sln`，结构工具已枚举 |
| 候选生产根 | `WpfGfxShape/Code/WpfGfxShape` |
| 候选项目 | `WpfGfxShape/Code/WpfGfxShape/WpfGfxShape.csproj`，已全文读取并枚举项目文件 |
| 候选方案 | `WpfGfxShape/WpfGfxShape.slnx`，目录确认，未解析内容 |
| 主测试根 | `WpfGfxShape/Tests`，本轮不运行、不枚举方法 |
| 文档专门子树 | `WpfGfxShape/Docs/source-audit`，用户指定；章程允许Docs内专题子树 |
| 原始源码 revision | Unknown；无可据以确认的本地提交身份，不伪造hash，不用网上版本替代 |
| 候选 revision / dirty状态 | Unknown；本轮只读结构，未执行版本控制命令 |
| 本轮基准内容hash | Unknown；未计算，不能称可复现冻结已完成 |
| 官方对照二进制 | 本轮未定位/重核；版本、hash、源码revision对应关系均NeedsEvidence |

候选项目事实：net10.0 / Nullable=enable / PublishAot=true / NativeLib=Shared / SelfContained=true / unsafe。
包引用：Silk.NET.Direct3D11、Direct3D9、DXGI 2.23.0；CsWin32 0.3.298。
根 `global.json` 指定SDK 10.0.107、latestFeature；这是配置，不是本机实测SDK或runtime。
原始模块存在多个vcxproj和nativeproj，不由主方案的C#项目列表推断缺失原生源码。
候选项目还嵌入原根 `core/hw/Shaders.rc`、`core/hw/ShaderAssemblies/Source/ShaderEffectsVS.fx`；物理文件仍归M08，候选记共享引用，不再计一份。

## 初步结构与数量边界

原根直属目录完整列表共8项：codegen、common、core、DbgXHelper、exts、include、shared、tools。
core直属目录完整列表共15项：api、av、common、control、dll、fxjit、geometry、glyph、hw、meta、regkeys、resources、sw、targets、uce。
`core/Directory.Build.Props`为文件，不计目录。
common直属目录共5项：DirectXLayer、DynamicCall、effects、scanop、shared。
shared直属目录共3项：debug、inc、util。

本轮未递归完整列举全部文件；resources/uce/av/hw抽样列表明确被截断，不作文件精确总数。
全源物理文件数、纳入文件数、类型数、方法数均Unknown / InventoryIncomplete，由各模块清单分片求和。
已确认存在C/C++头与实现、内联、汇编/着色器、生成协议、C#生成器、项目/资源文件等混合内容；不能仅数cpp或候选cs作覆盖分母。
模块索引的规模只给边界复杂度，不冒充LOC或数量统计。

## 生成、第三方与非生产分类

所有物理文件先归属、再分类，禁止静默丢文件。
`include/Generated`、`include/processed`、`core/uce/generated_*`、`core/resources/data_generated.h`为生成候选；必须核文件标记/生成关系后确认。
生成输出不直接编辑；可从“手写算法方法审查”分母单列ExcludedGenerated，但ABI/命令ID/布局/producer-consumer合同不得排除，关联M12生成源和所属消费者。
仅文件名Generated不足以排除候选实现，须核实真实生成关系。
第三方/SDK/vendor须有文件头、许可证或项目引用证据；未确认一律NeedsEvidence，不能凭目录名DirectXLayer排除。
确认外部第三方实现单列ExcludedThirdParty并写来源、版本、边界合同及风险；本地适配/生命周期仍审。
构建、资源、shader、数据、工具、调试辅助分别分类；不等于生产方法，却仍有文件归属及适用性说明。
仓库外直接依赖/调用方按ExternalReference引用；不得复制入本根文件分母。

## 架构与环境边界

目标新验证必须x86/x64分别留格，当前均NotRun；ARM64按DEC-0005范围NA，不是Passed。
原版C++/COM/WMP/设备状态与候选C#/NativeAOT/公开系统组件可不同；后续映射比较可观察输出、状态、错误/事件、线程和所有权，不机械逐行认证。
ABI中的位宽、调用约定、pack、指针、回调与架构条件分支逐项记录；托管通过不代Native。
Windows版本、官方完整runtime/private runtime、桌面会话、GPU/驱动、字体/区域、媒体端点/codec、DPI与输入均需在具体运行前冻结。
历史设备Blocked及DSP未实现不被本轮解除；无设备preflight不证明真实DSP或消费行为。
本轮不读artifacts，不搬运历史绿，不构建/测试/发布/沙箱运行；全部新动态结论NotRun。

## 待补基准

模块任务须补完整文件分母、生成/第三方证据、类/方法页和实际候选映射。
后续获分派时再补可信revision或内容身份、官方DLL/runtime身份及源码对应证据；缺失期间所有静态结论仅绑定明确路径/签名/读取范围。
事实来源为本轮目录枚举、项目文件枚举、上述csproj与global.json读取；未全面读取方法体，未得出等价结论。
