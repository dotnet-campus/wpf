# M11 文件清单 002：regkeys / DynamicCall / common/shared

- R=`src/Microsoft.DotNet.Wpf/src/WpfGfx`；路径均R下；owner全为M11。唯一组 M11-Gnnn 与 M11-Fnnn 一一对应。
- 三范围分别递归列目录上限100，全部未截断、无子目录；9+4+53=66文件/66组，F104–169。
- [前页001](files-001.md) / [后页003](files-003.md)。模块最终分母见计划索引。
- NE=NeedsEvidence（来源待核，全部纳入）；B=Build（项目合同纳入）；D=Data（注册表配置纳入）；T=Tool（cmd只登记不执行）。无排除。
- 全行方法 MethodInventoryIncomplete / Unknown；NotReviewed / GateClosed；x86=NotRun，x64=NotRun；方法页未建。
- 每组文件级映射NeedsEvidence，缺口/风险/动作见计划mapping与queue，不能由未映射推缺实现。

| fileId | 原始物理路径（R下） | 分类 |
|---|---|---|
| M11-F104 | core/regkeys/DisableDriverCheck.reg | D |
| M11-F105 | core/regkeys/disablehw.reg | D |
| M11-F106 | core/regkeys/DisableMMXForSWRast.reg | D |
| M11-F107 | core/regkeys/disableRuntimePerfDebugging.reg | D |
| M11-F108 | core/regkeys/EnableDriverCheck.reg | D |
| M11-F109 | core/regkeys/enablehw.reg | D |
| M11-F110 | core/regkeys/EnableMMXForSWRast.reg | D |
| M11-F111 | core/regkeys/enableRuntimePerfDebugging.reg | D |
| M11-F112 | core/regkeys/Set3DAASamples.cmd | T |
| M11-F113 | common/DynamicCall/DelayCall.cpp | NE |
| M11-F114 | common/DynamicCall/DelayCall.h | NE |
| M11-F115 | common/DynamicCall/DynamicCall.vcxproj | B |
| M11-F116 | common/DynamicCall/ModuleHandle.h | NE |
| M11-F117 | common/shared/Arithmetic.h | NE |
| M11-F118 | common/shared/AssertEntry.cpp | NE |
| M11-F119 | common/shared/AssertEntry.h | NE |
| M11-F120 | common/shared/basetypes.h | NE |
| M11-F121 | common/shared/DelegatingIUnknown.h | NE |
| M11-F122 | common/shared/DpiScale.h | NE |
| M11-F123 | common/shared/DpiUtil.h | NE |
| M11-F124 | common/shared/dynarray.h | NE |
| M11-F125 | common/shared/dynarrayimpl.cpp | NE |
| M11-F126 | common/shared/dynarrayimpl.h | NE |
| M11-F127 | common/shared/engine.cpp | NE |
| M11-F128 | common/shared/engine.h | NE |
| M11-F129 | common/shared/etwtrace.cpp | NE |
| M11-F130 | common/shared/etwtrace.h | NE |
| M11-F131 | common/shared/GammaLUTs.cpp | NE |
| M11-F132 | common/shared/GammaLUTs.inc | NE |
| M11-F133 | common/shared/GenericTableMap.h | NE |
| M11-F134 | common/shared/heap.h | NE |
| M11-F135 | common/shared/List.h | NE |
| M11-F136 | common/shared/mem.cpp | NE |
| M11-F137 | common/shared/mem.h | NE |
| M11-F138 | common/shared/milcom.cpp | NE |
| M11-F139 | common/shared/milcom.h | NE |
| M11-F140 | common/shared/MILInterlocked.h | NE |
| M11-F141 | common/shared/MILRect.cpp | NE |
| M11-F142 | common/shared/MILRect.h | NE |
| M11-F143 | common/shared/MILRectF_WH.cpp | NE |
| M11-F144 | common/shared/MILRectF_WH.h | NE |
| M11-F145 | common/shared/pixelformatutils.cpp | NE |
| M11-F146 | common/shared/pixelformatutils.h | NE |
| M11-F147 | common/shared/precomp.cpp | NE |
| M11-F148 | common/shared/precomp.hpp | NE |
| M11-F149 | common/shared/processorfeatures.cpp | NE |
| M11-F150 | common/shared/processorfeatures.h | NE |
| M11-F151 | common/shared/real.cpp | NE |
| M11-F152 | common/shared/real.h | NE |
| M11-F153 | common/shared/RefCountBase.cpp | NE |
| M11-F154 | common/shared/RefCountBase.h | NE |
| M11-F155 | common/shared/ResourceCache.cpp | NE |
| M11-F156 | common/shared/ResourceCache.h | NE |
| M11-F157 | common/shared/rgnutils.cpp | NE |
| M11-F158 | common/shared/rgnutils.h | NE |
| M11-F159 | common/shared/scopeguard.h | NE |
| M11-F160 | common/shared/SehException.h | NE |
| M11-F161 | common/shared/shared.h | NE |
| M11-F162 | common/shared/shared.vcxproj | B |
| M11-F163 | common/shared/utc.cpp | NE |
| M11-F164 | common/shared/utc.h | NE |
| M11-F165 | common/shared/utils.cpp | NE |
| M11-F166 | common/shared/utils.h | NE |
| M11-F167 | common/shared/win32error.h | NE |
| M11-F168 | common/shared/xmm.cpp | NE |
| M11-F169 | common/shared/Xmm.h | NE |

## 待补

注册表值/视图与脚本操作未读，不能声称已冻结配置；GammaLUTs.inc生成性质未核，不以扩展名排除。
头/实现、内联/模板/宏/条件分支待正式小批前定位定义并去重。当前不建立方法分母、不运行配置或脚本。
