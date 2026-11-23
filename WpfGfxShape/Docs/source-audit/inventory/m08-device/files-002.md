# M08 物理清单002：硬件根后半

[计划](../../plans/m08-device/index.md) · [001](files-001.md) · [003](files-003.md)
R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；P=`core/hw/`；每条实际路径为R+P+表内路径。
继承001统一字段：owner=M08、Enumerated、方法页未建、类型/方法Unknown / MethodInventoryIncomplete。
全部NeedsEvidence / NotReviewed / GateClosed；x86=NotRun、x64=NotRun；finding=NoneRecorded非无缺陷。
本页72文件、38唯一组H43–H80；NE=来源/执行待核、B=Build、D=Data。
每文件保留物理分母；分组只定合同入口，不是方法审查授权。生成关系及声明定义去重待第二阶段。

| fileId | P下物理路径 | 分类 | 唯一组 |
|---|---|---|---|
| H43a | hwffshaders.cpp | NE | H43 |
| H43b | hwffshaders.h | NE | H43 |
| H44 | HwGraphicsCards.h | NE | H44 |
| H45a | HwHLSLShaderFragments.cpp | NE | H45 |
| H45b | HwHLSLShaderFragments.h | NE | H45 |
| H46a | hwhwndrt.cpp | NE | H46 |
| H46b | hwhwndrt.h | NE | H46 |
| H47a | hwinit.cpp | NE | H47 |
| H47b | hwinit.h | NE | H47 |
| H48a | HwLightingColorSource.cpp | NE | H48 |
| H48b | HwLightingColorSource.h | NE | H48 |
| H49a | HwLinearGradientBrush.cpp | NE | H49 |
| H49b | HwLinearGradientBrush.h | NE | H49 |
| H50a | hwlineargradientcolorsource.cpp | NE | H50 |
| H50b | HwLinearGradientColorSource.h | NE | H50 |
| H51a | hwpipeline.cpp | NE | H51 |
| H51b | hwpipeline.h | NE | H51 |
| H52a | hwpipelinebuilder.cpp | NE | H52 |
| H52b | HwPipelineBuilder.h | NE | H52 |
| H53 | HwPrimaryColorSource.h | NE | H53 |
| H54a | HwRadialGradientBrush.cpp | NE | H54 |
| H54b | HwRadialGradientBrush.h | NE | H54 |
| H55a | HwRadialGradientColorSource.cpp | NE | H55 |
| H55b | HwRadialGradientColorSource.h | NE | H55 |
| H56a | hwrasterizer.cpp | NE | H56 |
| H56b | hwrasterizer.h | NE | H56 |
| H57a | HwRenderStateManager.cpp | NE | H57 |
| H57b | HwRenderStateManager.h | NE | H57 |
| H58a | hwshader.cpp | NE | H58 |
| H58b | hwshader.h | NE | H58 |
| H59a | HwShaderBuilder.cpp | NE | H59 |
| H59b | HwShaderBuilder.h | NE | H59 |
| H60a | HwShaderCache.cpp | NE | H60 |
| H60b | HwShaderCache.h | NE | H60 |
| H61a | HwShaderEffect.cpp | NE | H61 |
| H61b | HwShaderEffect.h | NE | H61 |
| H62a | hwshaderfragmenttohlslconverter.cpp | NE | H62 |
| H62b | HwShaderFragmentToHLSLConverter.h | NE | H62 |
| H63a | HwShaderPipeline.cpp | NE | H63 |
| H63b | HwShaderPipeline.h | NE | H63 |
| H64a | HwSolidBrush.cpp | NE | H64 |
| H64b | HwSolidBrush.h | NE | H64 |
| H65a | hwsolidcolortexturesource.cpp | NE | H65 |
| H65b | hwsolidcolortexturesource.h | NE | H65 |
| H66a | hwsolidcolortexturesourcepool.cpp | NE | H66 |
| H66b | hwsolidcolortexturesourcepool.h | NE | H66 |
| H67a | HwStateTable.cpp | NE | H67 |
| H67b | HwStateTable.h | NE | H67 |
| H68a | hwsurfrt.cpp | NE | H68 |
| H68b | hwsurfrt.h | NE | H68 |
| H69a | hwsurfrtdata.cpp | NE | H69 |
| H69b | hwsurfrtdata.h | NE | H69 |
| H70a | hwsw3dfallback.cpp | NE | H70 |
| H70b | hwsw3dfallback.h | NE | H70 |
| H71a | hwtexturedcolorsource.cpp | NE | H71 |
| H71b | HwTexturedColorSource.h | NE | H71 |
| H72a | HwTexturedColorSourceBrush.cpp | NE | H72 |
| H72b | HwTexturedColorSourceBrush.h | NE | H72 |
| H73a | hwtexturert.cpp | NE | H73 |
| H73b | hwtexturert.h | NE | H73 |
| H74a | HwUtils.cpp | NE | H74 |
| H74b | HwUtils.h | NE | H74 |
| H75a | hwvertexbuffer.cpp | NE | H75 |
| H75b | HwVertexBuffer.h | NE | H75 |
| H76a | HwVidMemTextureManager.cpp | NE | H76 |
| H76b | HwVidMemTextureManager.h | NE | H76 |
| H77a | InteropDeviceBitmap.cpp | NE | H77 |
| H77b | InteropDeviceBitmap.h | NE | H77 |
| H78a | precomp.cpp | NE | H78 |
| H78b | precomp.hpp | NE | H78 |
| H79 | ShaderAssemblies.targets | B | H79 |
| H80 | Shaders.h | NE | H80 |

对账：34双组+4单组=72；单组H44/H53/H79/H80，NE71/B1。
本页不是硬件根的全部剩余：Shaders.rc、swfallback、waffler及说明在003，保证每物理路径唯一。
