# M12 文件清单 002：模型、运行库、入口及输入

[前页](files-001.md) · [后页](files-003.md) · [计划](../../plans/m12-generation/index.md)。根与默认正交状态同001；本页50行，F041–F090，每文件唯一组G041–G090；完整文件分母122，文件枚举Complete，方法Incomplete/Unknown。所有路径相对原始WpfGfx根，owner均M12。
R/S/E指001页已读rsp；D=codegen/readme.txt:1–9、extras/readme.txt:1–3、mcg/README.md:1–52；B=mcg/mcg.proj:1–15；A=ResourceModel/Generated/Elements.cs:1–22。Data/Build按文件格式及文档/项目内容识别，不宣称输入内容已审；脚本仅据B/D及物理扩展名确认工具角色，未执行。NE源只证实被rsp列入，来源仍待核。

| fileId | 原始物理路径 | owner | 分类/角色 | 纳入/排除理由及证据 | 方法枚举/页 |
|---|---|---|---|---|---|
| F041 | codegen/mcg/ResourceModel/Array.cs | M12 | NeedsEvidence/Source | 纳入；R | Incomplete/未建 |
| F042 | codegen/mcg/ResourceModel/CG.cs | M12 | NeedsEvidence/Source | 纳入；S | Incomplete/未建 |
| F043 | codegen/mcg/ResourceModel/Command.cs | M12 | NeedsEvidence/Source | 纳入；R | Incomplete/未建 |
| F044 | codegen/mcg/ResourceModel/Elements.cs | M12 | NeedsEvidence/Source | 纳入；E | Incomplete/未建 |
| F045 | codegen/mcg/ResourceModel/Enum.cs | M12 | NeedsEvidence/Source | 纳入；R | Incomplete/未建 |
| F046 | codegen/mcg/ResourceModel/Field.cs | M12 | NeedsEvidence/Source | 纳入；R | Incomplete/未建 |
| F047 | codegen/mcg/ResourceModel/Primitive.cs | M12 | NeedsEvidence/Source | 纳入；R | Incomplete/未建 |
| F048 | codegen/mcg/ResourceModel/Realization.cs | M12 | NeedsEvidence/Source | 纳入；R | Incomplete/未建 |
| F049 | codegen/mcg/ResourceModel/RenderData.cs | M12 | NeedsEvidence/Source | 纳入；R | Incomplete/未建 |
| F050 | codegen/mcg/ResourceModel/Resource.cs | M12 | NeedsEvidence/Source | 纳入；R | Incomplete/未建 |
| F051 | codegen/mcg/ResourceModel/ResourceModel.cs | M12 | NeedsEvidence/Source | 纳入；R | Incomplete/未建 |
| F052 | codegen/mcg/ResourceModel/Struct.cs | M12 | NeedsEvidence/Source | 纳入；R | Incomplete/未建 |
| F053 | codegen/mcg/ResourceModel/Type.cs | M12 | NeedsEvidence/Source | 纳入；R | Incomplete/未建 |
| F054 | codegen/mcg/ResourceModel/Generated/Elements.cs | M12 | Generated | ExcludedGenerated手写实现比较；保留输入/输出合同；A | Incomplete/未建 |
| F055 | codegen/mcg/Runtime/CodeSink.cs | M12 | NeedsEvidence/Source | 纳入；R/S | Incomplete/未建 |
| F056 | codegen/mcg/Runtime/DelimitedList.cs | M12 | NeedsEvidence/Source | 纳入；R/S | Incomplete/未建 |
| F057 | codegen/mcg/Runtime/FileCodeSink.cs | M12 | NeedsEvidence/Source | 纳入；R/S | Incomplete/未建 |
| F058 | codegen/mcg/Runtime/GeneratorMethods.cs | M12 | NeedsEvidence/Source | 纳入；R/S | Incomplete/未建 |
| F059 | codegen/mcg/Runtime/orlist.cs | M12 | NeedsEvidence/Source | 纳入；R/S；实际小写 | Incomplete/未建 |
| F060 | codegen/mcg/Runtime/ParameterList.cs | M12 | NeedsEvidence/Source | 纳入；R/S | Incomplete/未建 |
| F061 | codegen/mcg/Runtime/StringCodeSink.cs | M12 | NeedsEvidence/Source | 纳入；R/S | Incomplete/未建 |
| F062 | codegen/mcg/Runtime/XmlLoader.cs | M12 | NeedsEvidence/Source | 纳入；R | Incomplete/未建 |
| F063 | codegen/mcg/main/ResourceGenerator.cs | M12 | NeedsEvidence/Source | 纳入；R及Main:74 | Incomplete/未建 |
| F064 | codegen/mcg/main/SimpleGenerator.cs | M12 | NeedsEvidence/Source | 纳入；S及Main:76 | Incomplete/未建 |
| F065 | codegen/mcg/main/Elements.rsp | M12 | Build | 支持输入；E全文 | Incomplete/未建 |
| F066 | codegen/mcg/main/Resources.rsp | M12 | Build | 支持输入；R全文 | Incomplete/未建 |
| F067 | codegen/mcg/main/SimpleGenerator.rsp | M12 | Build | 支持输入；S全文 | Incomplete/未建 |
| F068 | codegen/mcg/main/cmdline/CommandLineArguments.cs | M12 | NeedsEvidence/Source | 纳入；R/S | Incomplete/未建 |
| F069 | codegen/mcg/main/cmdline/IndentedWriter.cs | M12 | NeedsEvidence/Source | 纳入；R/S | Incomplete/未建 |
| F070 | codegen/mcg/main/cmdline/Utility.cs | M12 | NeedsEvidence/Source | 纳入；R/S | Incomplete/未建 |
| F071 | codegen/mcg/main/cmdline/readme.txt | M12 | Data | 支持文档；文本定位Main示例39/94，不计原实现 | Incomplete/未建 |
| F072 | codegen/mcg/tools/cleartemp.bat | M12 | Tool | 支持脚本；D/扩展名 | Incomplete/未建 |
| F073 | codegen/mcg/tools/DebugMCG.cmd | M12 | Tool | 支持脚本；D/扩展名 | Incomplete/未建 |
| F074 | codegen/mcg/tools/GenerateElements.cmd | M12 | Tool | 支持脚本；B:12 | Incomplete/未建 |
| F075 | codegen/mcg/tools/GenerateFiles.cmd | M12 | Tool | 支持脚本；B:11 | Incomplete/未建 |
| F076 | codegen/mcg/tools/InvokeCSP.cmd | M12 | Tool | 支持脚本；D/扩展名 | Incomplete/未建 |
| F077 | codegen/mcg/tools/InvokeRascal.cmd | M12 | Tool | 支持脚本；D/扩展名 | Incomplete/未建 |
| F078 | codegen/mcg/tools/ParseMcgOpt.cmd | M12 | Tool | 支持脚本；D/扩展名 | Incomplete/未建 |
| F079 | codegen/mcg/tools/SetClrPath.cmd | M12 | Tool | 支持脚本；D/扩展名 | Incomplete/未建 |
| F080 | codegen/mcg/xml/Elements.xml | M12 | Data | schema输入；XML格式 | Incomplete/未建 |
| F081 | codegen/mcg/xml/Elements.xsd | M12 | Data | schema输入；XSD格式 | Incomplete/未建 |
| F082 | codegen/mcg/xml/Resource.xml | M12 | Data | 资源输入；文本定位4212/4235输出注释 | Incomplete/未建 |
| F083 | codegen/mcg/xml/Resource.xsd | M12 | Data | schema输入；文本定位713/717输出类型 | Incomplete/未建 |
| F084 | codegen/mcg/xml/Version.xml | M12 | Data | 版本输入；XML格式 | Incomplete/未建 |
| F085 | codegen/mcg/xml/Version.xsd | M12 | Data | schema输入；XSD格式 | Incomplete/未建 |
| F086 | codegen/readme.txt | M12 | Data | D全文；目录职责 | Incomplete/未建 |
| F087 | codegen/extras/readme.txt | M12 | Data | D全文；一次性生成脚本说明 | Incomplete/未建 |
| F088 | codegen/extras/gen_GammaLUTs.bat | M12 | Tool | D/扩展名；Gamma输出链待核 | Incomplete/未建 |
| F089 | codegen/mcg/README.md | M12 | Data | D全文；输出边界与入口 | Incomplete/未建 |
| F090 | codegen/mcg/mcg.proj | M12 | Build | B全文；构建/Exec链，仅静态读取 | Incomplete/未建 |

本页Generated1、Tool9、Build4、Data10、NeedsEvidence26。脚本/文档/schema不机械作零方法；方法分母Unknown。生成标记不自动排除生成属性访问器/可执行内联的后续适用性调查。
