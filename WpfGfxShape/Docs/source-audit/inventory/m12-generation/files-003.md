# M12 文件清单 003：CSP、协议输出及处理结果

[前页](files-002.md) · [计划](../../plans/m12-generation/index.md)。本页32行F091–F122/唯一单文件组G091–G122。根同001；owner均M12；全部物理文件122=codegen90+tools16+include/Generated11+include/processed5。四范围递归枚举无截断、无子目录遗漏：codegen11个子目录、tools5个、两个include子树0个。
C=tools/csp/csp.csproj:1–26；T=tools/csp/README.md:1–13；H=Generated各文件生成标记（cs:6、h:8文本命中）；I=processed/README.txt:1–3（NetFxDev1中间输出复制）。全部方法Incomplete/未建；mapping=NeedsEvidence、review=NotReviewed、finding=NeedsEvidence、x86/x64=NotRun。每文件组规则同001。

| fileId | 原始物理路径 | owner | 分类/角色 | 纳入/排除及理由证据 | 方法枚举/页 |
|---|---|---|---|---|---|
| F091 | tools/csp/csp.csproj | M12 | Build | 支持项目；C，net48/x86/显式Compile | Incomplete/未建 |
| F092 | tools/csp/CsPrimeParser.cs | M12 | Tool | 工具源；C:17 | Incomplete/未建 |
| F093 | tools/csp/CsPrimeRuntime.cs | M12 | Tool | 工具源；C:18 | Incomplete/未建 |
| F094 | tools/csp/GlobalUsings.cs | M12 | Tool | 工具源；C:13 | Incomplete/未建 |
| F095 | tools/csp/MainClass.cs | M12 | Tool | 工具入口；C:9/14 | Incomplete/未建 |
| F096 | tools/csp/Project.cs | M12 | Tool | 工具源；C:15 | Incomplete/未建 |
| F097 | tools/csp/TempDirectory.cs | M12 | Tool | 工具源；C:16 | Incomplete/未建 |
| F098 | tools/csp/README.md | M12 | Data | 支持文档；T全文 | Incomplete/未建 |
| F099 | tools/csp/RunUnitTests.cmd | M12 | Tool | 工具测试脚本；T/扩展名，未运行 | Incomplete/未建 |
| F100 | tools/csp/RunUnitTests.proj | M12 | Build | 工具测试项目；T:12 | Incomplete/未建 |
| F101 | tools/csp/test/CspProject/CspProject.rsp | M12 | Build | 测试输入；rsp格式 | Incomplete/未建 |
| F102 | tools/csp/test/CspProject/CspProjectTest.cs | M12 | NeedsEvidence/Source | 工具测试源；来源/生成属性未核 | Incomplete/未建 |
| F103 | tools/csp/test/CspProject/RunTest.cmd | M12 | Tool | 工具测试脚本；扩展名 | Incomplete/未建 |
| F104 | tools/csp/test/CsProject/CsProjectTest.cs | M12 | NeedsEvidence/Source | 工具测试源；T:7，来源/生成属性未核 | Incomplete/未建 |
| F105 | tools/csp/test/CsProject/RunTest.cmd | M12 | Tool | 工具测试脚本；扩展名 | Incomplete/未建 |
| F106 | tools/milcodegen/MilCodeGen.asmmeta | M12 | NeedsEvidence | 纳入；格式/来源/消费关系待核 | Incomplete/未建 |
| F107 | include/Generated/wgx_commands.cs | M12 | Generated | ExcludedGenerated手写比较；H；保留协议合同 | Incomplete/未建 |
| F108 | include/Generated/wgx_commands.h | M12 | Generated | 同上；H | Incomplete/未建 |
| F109 | include/Generated/wgx_command_types.cs | M12 | Generated | 同上；H | Incomplete/未建 |
| F110 | include/Generated/wgx_command_types.h | M12 | Generated | 同上；H | Incomplete/未建 |
| F111 | include/Generated/wgx_misc.cs | M12 | Generated | 同上；H | Incomplete/未建 |
| F112 | include/Generated/wgx_misc.h | M12 | Generated | 同上；H | Incomplete/未建 |
| F113 | include/Generated/wgx_renderdata_commands.h | M12 | Generated | 同上；H | Incomplete/未建 |
| F114 | include/Generated/wgx_render_types_generated.h | M12 | Generated | 同上；H | Incomplete/未建 |
| F115 | include/Generated/wgx_resource_types.cs | M12 | Generated | 同上；H | Incomplete/未建 |
| F116 | include/Generated/wgx_resource_types.h | M12 | Generated | 同上；H | Incomplete/未建 |
| F117 | include/Generated/wincodec_private_generated.h | M12 | Generated | 同上；H | Incomplete/未建 |
| F118 | include/processed/README.txt | M12 | Data | 支持说明；I全文，不能算生成实现 | Incomplete/未建 |
| F119 | include/processed/wgx_av_types.cs | M12 | Generated | ExcludedGenerated手写比较；I中间输出复制；精确producer待核 | Incomplete/未建 |
| F120 | include/processed/wgx_av_types.h | M12 | Generated | 同上；I | Incomplete/未建 |
| F121 | include/processed/wgx_core_types.cs | M12 | Generated | 同上；I | Incomplete/未建 |
| F122 | include/processed/wgx_core_types.h | M12 | Generated | 同上；I | Incomplete/未建 |

本页Generated15、Tool9、Build3、Data2、NeedsEvidence3。模块互斥分类：Generated16、Tool49（Generator31+其他Tool18）、Build7、Data12、NeedsEvidence38，总122。Handwritten/ThirdParty确认数均0，不表示不存在；未知中35个已知源角色、2个测试源、1个asmmeta。已知工具角色是下限，不把所有codegen目录文件自动算工具。
M10排除16逐文件核齐：Generated11=F107–F117；processed5=F118–F122（其中生成4+说明1）。16全部只在M12计分母，不是16个生成文件；连同F054，M12确认生成16。未隐去排除/支持项。
