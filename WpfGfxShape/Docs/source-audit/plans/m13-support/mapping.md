# M13 候选入口与证据缺口

[索引](index.md) · [队列](queue-001.md) · [依赖](dependencies.md)。原路径省略`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；候选路径省略`WpfGfxShape/Code/WpfGfxShape/`。
仅支持文件/角色级定位，所有方法NeedsEvidence / NotReviewed；方法分母Unknown，双架构NotRun，不推等价。

| 键/覆盖组 | 实际证据/候选入口 | 缺口与后续取证 |
|---|---|---|
| C1 G004/G026/G040–G045 | 已全文读取两vcxproj、根Directory.Build.Props、Graphics.Paths.props、core/Directory.Build.Props；Graphics.props读取1–125内容，尾部错误文案截断未全文读取。候选根目录实际有WpfGfxShape.csproj | 候选项目仅确认物理入口，尚未读取配置；后续只读比较平台、条件源、依赖、导出支持及processed消费路径。不把原工具构建配置强制映射为托管项目功能 |
| C2 G001–G003/G005–G017 | DbgXHelper.vcxproj确认StaticLibrary、Win32/x64配置及七个Compile项；候选目录直属为Abi/Common/Core/Shared，无独立DbgXHelper目录 | 对等调试引擎/输入输出/事件/flags入口Unmapped / NeedsEvidence。仅候选Debug名称搜索未命中，不证明不存在；后续按调用/API合同定位而非猜路径 |
| C3 G018–G020/G022–G025/G027–G039 | exts.vcxproj确认wpfx DynamicLibrary、dbgeng/dbghelp等依赖及DbgXHelper/M11项目引用；候选目录结构已枚举，无独立exts目录 | 调试器导出、目标内存访问、命令解析、资源/栈/窗口诊断入口尚未定位。下一动作只读dbgxmain与wpfx.def确定真实入口，再按合同搜索候选；不把生产渲染类当诊断命令等价实现 |
| C4 G021 | cmdstruct.h:7明确自动生成，15–23要求从符号文件动态读类型。M12 mapping/dependencies登记codegen输出exts/cmdstruct.h；候选Core/GeneratedProtocol.cs:1–24实际读到版本常量及MilCommand枚举入口 | GeneratedProtocol只是协议ID候选，不是命令反射/调试元数据完整映射。需补schema→生成器→cmdstruct表→扩展消费者，再核大小/布局/版本；producer与消费者正文未读，不判Equivalent |

C1覆盖8组，C2覆盖16组，C3覆盖20组，C4覆盖1组，共45组。入口未定位仍保留取证路径，不制造候选签名或方法计数。
本轮只实际枚举候选根、按名称查Debug（未命中）和Protocol（定位GeneratedProtocol.cs）；未做穷尽语义搜索或源码深读。未命中不能支持NotImplemented结论。
所有候选共享缺陷后续一单、跨owner链接；CandidateOnly文件不加到45原文件分母。M12生成器负责生产链，本模块保留输出的物理owner，不复制原方法。
