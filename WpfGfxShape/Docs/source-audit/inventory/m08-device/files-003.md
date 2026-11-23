# M08 物理清单003：shader子树与DirectXLayer

[计划](../../plans/m08-device/index.md) · [001](files-001.md) · [002](files-002.md)
R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；H=`core/hw/`，X=`common/DirectXLayer/`；表中路径用此前缀展开。
统一：owner=M08、Enumerated、方法页未建、类型/方法Unknown / MethodInventoryIncomplete。
全部mapping=NeedsEvidence、NotReviewed、NoneRecorded（非无缺陷）、GateClosed；x86=NotRun、x64=NotRun。
本页70物理文件/57唯一组：H81–H84六文件；S01–S17二十八文件；X01–X36三十六文件。
NE来源/执行待核；B构建；D数据；T工具；TPL模板候选（生成/来源待核，不自动纳入语义实现分母）。
路径/扩展名只作初分类；第三方、模板、生成的最终分类证据及分母规则见计划。无物理排除。

| fileId | 实际路径（相对R，展开H/X） | 分类 | 唯一组 |
|---|---|---|---|
| H81 | H/Shaders.rc | D | H81 |
| H82a | H/swfallback.cpp | NE | H82 |
| H82b | H/swfallback.h | NE | H82 |
| H83a | H/waffler.cpp | NE | H83 |
| H83b | H/Waffler.h | NE | H83 |
| H84 | H/waffling-and-packing.txt | D | H84 |
| S01 | H/ShaderAssemblies/compile.cmd | B | S01 |
| S02 | H/ShaderAssemblies/readme.txt | D | S02 |
| S03 | H/ShaderAssemblies/ResourceFileTemplate/EmbeddedShaders.RC | TPL | S03 |
| S04 | H/ShaderAssemblies/Shaders.h | NE | S04 |
| S05 | H/ShaderAssemblies/Source/DropShadow.fx | NE | S05 |
| S06 | H/ShaderAssemblies/Source/HorizontalBlur.fx | NE | S06 |
| S07 | H/ShaderAssemblies/Source/HorizontalBlurMulti.fx | NE | S07 |
| S08 | H/ShaderAssemblies/Source/PassThroughShaderEffectPS.fx | NE | S08 |
| S09 | H/ShaderAssemblies/Source/readme.txt | D | S09 |
| S10 | H/ShaderAssemblies/Source/ShaderEffectsVS.fx | NE | S10 |
| S11 | H/ShaderAssemblies/Source/VerticalBlur.fx | NE | S11 |
| S12 | H/ShaderAssemblies/Source/VerticalBlurMulti.fx | NE | S12 |
| S13a | H/shaders/hlslTextShaders11A.fx | NE | S13 |
| S13b | H/shaders/hlslTextShaders11L.fx | NE | S13 |
| S13c | H/shaders/hlslTextShaders20A.fx | NE | S13 |
| S13d | H/shaders/hlslTextShaders20L.fx | NE | S13 |
| S14a | H/shaders/ShaderGen/CodeGen.cpp | T | S14 |
| S14b | H/shaders/ShaderGen/CodeGen.h | T | S14 |
| S15a | H/shaders/ShaderGen/Device.cpp | T | S15 |
| S15b | H/shaders/ShaderGen/Device.h | T | S15 |
| S16a | H/shaders/ShaderGen/ResourceGen.cpp | T | S16 |
| S16b | H/shaders/ShaderGen/ResourceGen.h | T | S16 |
| S17a | H/shaders/ShaderGen/main.cpp | T | S17 |
| S17b | H/shaders/ShaderGen/precomp.cpp | T | S17 |
| S17c | H/shaders/ShaderGen/precomp.h | T | S17 |
| S17d | H/shaders/ShaderGen/shadergen.nativeproj | B | S17 |
| S17e | H/shaders/ShaderGen/shadergen.rc | D | S17 |
| S17f | H/shaders/ShaderGen/tools.h | T | S17 |
| X01 | X/D3DX9/color_dx9.hpp | NE | X01 |
| X02 | X/D3DX9/dx9layercommon.hpp | NE | X02 |
| X03 | X/D3DX9/extensions_dx9.hpp | NE | X03 |
| X04 | X/D3DX9/matrix_dx9.hpp | NE | X04 |
| X05 | X/D3DX9/quaternion_dx9.hpp | NE | X05 |
| X06 | X/D3DX9/shader_compiler_dx9.hpp | NE | X06 |
| X07 | X/D3DX9/vector2_dx9.hpp | NE | X07 |
| X08 | X/D3DX9/vector3_dx9.hpp | NE | X08 |
| X09 | X/D3DX9/vector4_dx9.hpp | NE | X09 |
| X10 | X/Factories/factory.hpp | NE | X10 |
| X11 | X/Factories/factory9.hpp | NE | X11 |
| X12 | X/Factories/xmfactory.hpp | NE | X12 |
| X13 | X/interfaces/color_t.hpp | NE | X13 |
| X14 | X/interfaces/dxlcommon.hpp | NE | X14 |
| X15 | X/interfaces/extensions.hpp | NE | X15 |
| X16 | X/interfaces/matrix_t.hpp | NE | X16 |
| X17 | X/interfaces/quaternion_t.hpp | NE | X17 |
| X18 | X/interfaces/shader_compiler_t.hpp | NE | X18 |
| X19 | X/interfaces/vector2_t.hpp | NE | X19 |
| X20 | X/interfaces/vector3_t.hpp | NE | X20 |
| X21 | X/interfaces/vector4_t.hpp | NE | X21 |
| X22 | X/XMath/base/color_base_t.hpp | NE | X22 |
| X23 | X/XMath/base/matrix_base_t.hpp | NE | X23 |
| X24 | X/XMath/base/quaternion_base_t.hpp | NE | X24 |
| X25 | X/XMath/base/vector2_base_t.hpp | NE | X25 |
| X26 | X/XMath/base/vector3_base_t.hpp | NE | X26 |
| X27 | X/XMath/base/vector4_base_t.hpp | NE | X27 |
| X28 | X/XMath/color_xm.hpp | NE | X28 |
| X29 | X/XMath/extensions_xm.hpp | NE | X29 |
| X30 | X/XMath/matrix_xm.hpp | NE | X30 |
| X31 | X/XMath/quaternion_xm.hpp | NE | X31 |
| X32 | X/XMath/shader_compiler_xm.hpp | NE | X32 |
| X33 | X/XMath/vector2_xm.hpp | NE | X33 |
| X34 | X/XMath/vector3_xm.hpp | NE | X34 |
| X35 | X/XMath/vector4_xm.hpp | NE | X35 |
| X36 | X/XMath/xmcommon.hpp | NE | X36 |

## 递归分母对账

- core/hw直属133文件（001的55+002的72+本页H的6）；5子目录：ShaderAssemblies、其ResourceFileTemplate及Source、shaders、其ShaderGen。
- ShaderAssemblies直属3+ResourceFileTemplate 1+Source 8=12；shaders直属4+ShaderGen 12=16；core/hw共161文件。
- DirectXLayer直属0；D3DX9 9、Factories 3、interfaces 9、XMath直属9、XMath/base 6，共36文件/5子目录。
- 总197文件/126组：H73组133文件+S17组28文件+X36组36文件；001 55/31、002 72/38、本页70/57。
- 本页NE52/B2/D5/T10/TPL1；三页合计NE176/B4/D6/T10/TPL1=197。TPL只是待核标签，不等于已确认生成输出。
- 大小写以物理枚举为准；Shaders.h与ShaderAssemblies/Shaders.h是不同文件。候选嵌入shader不增原物理分母。
- DirectXLayer第三方确认数Unknown；不能由DirectX或SDK名推断整目录ThirdParty。模板/生成来源待核项全保留，不默认计入手写算法/语义实现分母。
- 头/模板/宏/条件架构执行定义、声明定义去重、shader入口及生成输出关系留第二阶段；不从197推导类型/方法数。
