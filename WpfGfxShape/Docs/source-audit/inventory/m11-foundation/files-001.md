# M11 文件清单 001：core/common

- 原始根 R=`src/Microsoft.DotNet.Wpf/src/WpfGfx`；下表路径均为 R 下精确相对路径，文件键为 R+路径。
- owner 全行为 M11；每行唯一组为 `G`+fileId数字（如 M11-F001 → M11-G001），不另行合并计数。
- 递归列目录上限400，未截断；本页103文件、103组；core/common直属101，exts内2。
- 文件完整性 FileInventoryComplete；模块总分母229。来源/revision/hash Unknown。
- 分类 NE=NeedsEvidence（来源/生成/第三方性质未核）；B=Build。全部纳入文件分母，0排除；NE须后续核文件头，B保留构建合同。
- 每行方法状态均 MethodInventoryIncomplete，方法分母Unknown，方法页尚未建立；NotReviewed，x86=NotRun，x64=NotRun，第二阶段GateClosed。
- 文件级候选及下一动作见后建计划 mapping；本页每个组均先为NeedsEvidence，不代表NotImplemented。
- 前页无；后页 [002](files-002.md)。

| fileId | 原始物理路径（R下） | 分类 |
|---|---|---|
| M11-F001 | core/common/3dutils.cpp | NE |
| M11-F002 | core/common/3dutils.h | NE |
| M11-F003 | core/common/AliasedClip.h | NE |
| M11-F004 | core/common/AssertDllInUse.cpp | NE |
| M11-F005 | core/common/AssertDllInUse.h | NE |
| M11-F006 | core/common/BaseMatrix.cpp | NE |
| M11-F007 | core/common/BaseMatrix.h | NE |
| M11-F008 | core/common/basetypes.h | NE |
| M11-F009 | core/common/BufferDispenser.cpp | NE |
| M11-F010 | core/common/BufferDispenser.h | NE |
| M11-F011 | core/common/common.h | NE |
| M11-F012 | core/common/common.vcxproj | B |
| M11-F013 | core/common/Config.h | NE |
| M11-F014 | core/common/CoordinateSpace.h | NE |
| M11-F015 | core/common/d3dloader.cpp | NE |
| M11-F016 | core/common/D3DLoader.h | NE |
| M11-F017 | core/common/d3dutils.cpp | NE |
| M11-F018 | core/common/d3dutils.h | NE |
| M11-F019 | core/common/delayloadedmodule.h | NE |
| M11-F020 | core/common/DelayLoadedProc.h | NE |
| M11-F021 | core/common/display.cpp | NE |
| M11-F022 | core/common/Display.h | NE |
| M11-F023 | core/common/Dump.cpp | NE |
| M11-F024 | core/common/Dump.h | NE |
| M11-F025 | core/common/dwminterop.cpp | NE |
| M11-F026 | core/common/dwminterop.h | NE |
| M11-F027 | core/common/dwritefactory.cpp | NE |
| M11-F028 | core/common/dwritefactory.h | NE |
| M11-F029 | core/common/engine.cpp | NE |
| M11-F030 | core/common/engine.h | NE |
| M11-F031 | core/common/EnhancedContrastTable.cpp | NE |
| M11-F032 | core/common/EnhancedContrastTable.h | NE |
| M11-F033 | core/common/exports.cpp | NE |
| M11-F034 | core/common/fix.h | NE |
| M11-F035 | core/common/Gamma.cpp | NE |
| M11-F036 | core/common/Gamma.h | NE |
| M11-F037 | core/common/gradienttexture.cpp | NE |
| M11-F038 | core/common/GradientTexture.h | NE |
| M11-F039 | core/common/guidelinecollection.cpp | NE |
| M11-F040 | core/common/guidelinecollection.h | NE |
| M11-F041 | core/common/intermediatertcreator.h | NE |
| M11-F042 | core/common/InternalRT.h | NE |
| M11-F043 | core/common/lazymem.cpp | NE |
| M11-F044 | core/common/lazymem.h | NE |
| M11-F045 | core/common/log.cpp | NE |
| M11-F046 | core/common/log.h | NE |
| M11-F047 | core/common/exts/makefile | B |
| M11-F048 | core/common/matrix.cpp | NE |
| M11-F049 | core/common/matrix.h | NE |
| M11-F050 | core/common/matrix3x2.cpp | NE |
| M11-F051 | core/common/matrix3x2.h | NE |
| M11-F052 | core/common/MatrixBuilder.h | NE |
| M11-F053 | core/common/MatrixStack.cpp | NE |
| M11-F054 | core/common/MatrixStack.h | NE |
| M11-F055 | core/common/memblock.cpp | NE |
| M11-F056 | core/common/memblock.h | NE |
| M11-F057 | core/common/memblockreader.cpp | NE |
| M11-F058 | core/common/memblockreader.h | NE |
| M11-F059 | core/common/memreader.cpp | NE |
| M11-F060 | core/common/memreader.h | NE |
| M11-F061 | core/common/memwriter.cpp | NE |
| M11-F062 | core/common/memwriter.h | NE |
| M11-F063 | core/common/milboxf.cpp | NE |
| M11-F064 | core/common/milboxf.h | NE |
| M11-F065 | core/common/milcoredllentry.cpp | NE |
| M11-F066 | core/common/milcoredllentry.h | NE |
| M11-F067 | core/common/mildc.cpp | NE |
| M11-F068 | core/common/MILDC.h | NE |
| M11-F069 | core/common/MILMatrix.cpp | NE |
| M11-F070 | core/common/MILMatrix.h | NE |
| M11-F071 | core/common/MultiOutSpaceMatrix.h | NE |
| M11-F072 | core/common/MultiSpaceRectF.inl | NE |
| M11-F073 | core/common/oscompat.cpp | NE |
| M11-F074 | core/common/OSCompat.h | NE |
| M11-F075 | core/common/precomp.cpp | NE |
| M11-F076 | core/common/precomp.hpp | NE |
| M11-F077 | core/common/exts/precomp.hpp | NE |
| M11-F078 | core/common/ptrarray.cpp | NE |
| M11-F079 | core/common/ptrarray.h | NE |
| M11-F080 | core/common/ptrset.cpp | NE |
| M11-F081 | core/common/ptrset.h | NE |
| M11-F082 | core/common/Rect.h | NE |
| M11-F083 | core/common/RectUtils.cpp | NE |
| M11-F084 | core/common/RectUtils.h | NE |
| M11-F085 | core/common/RenderingConstants.h | NE |
| M11-F086 | core/common/renderoptions.cpp | NE |
| M11-F087 | core/common/renderoptions.h | NE |
| M11-F088 | core/common/ResourcePool.cpp | NE |
| M11-F089 | core/common/ResourcePool.h | NE |
| M11-F090 | core/common/rtutils.cpp | NE |
| M11-F091 | core/common/rtutils.h | NE |
| M11-F092 | core/common/slistutil.cpp | NE |
| M11-F093 | core/common/slistutil.h | NE |
| M11-F094 | core/common/SortAlgorithms.h | NE |
| M11-F095 | core/common/stackalign.h | NE |
| M11-F096 | core/common/Tier.cpp | NE |
| M11-F097 | core/common/Tier.h | NE |
| M11-F098 | core/common/typeconvert.inl | NE |
| M11-F099 | core/common/utils.cpp | NE |
| M11-F100 | core/common/utils.h | NE |
| M11-F101 | core/common/WatermarkStack.cpp | NE |
| M11-F102 | core/common/WatermarkStack.h | NE |
| M11-F103 | core/common/WatermarkStack.inl | NE |

## 核对

实际行 M11-F001–103，共103；直属101+exts 2=103；NE101 / Build2。与后两页66+60合计229，无重叠。
声明/定义与inl、宏、模板、架构条件分支均尚未枚举；第二阶段按实际定义文件唯一计方法，不把头文件再次当实现计数。
