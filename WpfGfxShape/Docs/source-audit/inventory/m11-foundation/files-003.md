# M11 文件清单 003：shared

- R=`src/Microsoft.DotNet.Wpf/src/WpfGfx`；表中为R下路径；owner全M11。每个 M11-Fnnn 唯一归组 M11-Gnnn。
- shared递归上限200未截断；8个子目录，60文件/60组（F170–229）。[前页002](files-002.md)，无后页。
- 全模块 FileInventoryComplete：103+66+60=229文件/229组，0排除；NE211 / Build9 / Data8 / Tool1。
- NE=NeedsEvidence：来源/生成/第三方性质未核、全部保留；B=Build：构建合同保留。
- 每行方法 MethodInventoryIncomplete，分母Unknown；NotReviewed / GateClosed，x86=NotRun，x64=NotRun，方法页未建。
- 每组候选映射默认NeedsEvidence，计划mapping/queue写明缺口与动作，不将调试文件自动排除。

| fileId | 原始物理路径（R下） | 分类 |
|---|---|---|
| M11-F170 | shared/inc/Always.h | NE |
| M11-F171 | shared/util/UtilLib/Assert.cxx | NE |
| M11-F172 | shared/util/UtilLib/Assert.inl | NE |
| M11-F173 | shared/inc/AvalonDebugP.h | NE |
| M11-F174 | shared/inc/AvalonMemUtilP.h | NE |
| M11-F175 | shared/inc/AvalonTimingP.h | NE |
| M11-F176 | shared/inc/AvalonUtilP.h | NE |
| M11-F177 | shared/util/ConUtil/conmain.cxx | NE |
| M11-F178 | shared/util/ConUtil/conmain1.cxx | NE |
| M11-F179 | shared/util/ConUtil/conmain2.cxx | NE |
| M11-F180 | shared/util/ConUtil/ConUtil.nativeproj | B |
| M11-F181 | shared/util/ConUtil/Data.cxx | NE |
| M11-F182 | shared/util/DllUtil/Data.cxx | NE |
| M11-F183 | shared/util/ExeUtil/Data.cxx | NE |
| M11-F184 | shared/util/UtilLib/DebugBreak.cpp | NE |
| M11-F185 | shared/util/UtilLib/DebugBreak.h | NE |
| M11-F186 | shared/debug/DebugLib/DebugLib.cxx | NE |
| M11-F187 | shared/debug/DebugLib/DebugLib.vcxproj | B |
| M11-F188 | shared/util/DllUtil/dllmain.cxx | NE |
| M11-F189 | shared/util/DllUtil/dllmainimpl.cxx | NE |
| M11-F190 | shared/util/DllUtil/DllUtil.vcxproj | B |
| M11-F191 | shared/util/UtilLib/DynCast.h | NE |
| M11-F192 | shared/util/ExeUtil/exemain.cxx | NE |
| M11-F193 | shared/util/ExeUtil/exemain1.cxx | NE |
| M11-F194 | shared/util/ExeUtil/exemain2.cxx | NE |
| M11-F195 | shared/util/ExeUtil/ExeUtil.nativeproj | B |
| M11-F196 | shared/util/UtilLib/HiResTimer.cxx | NE |
| M11-F197 | shared/util/UtilLib/HiResTimer.h | NE |
| M11-F198 | shared/util/UtilLib/HtPvPv.inl | NE |
| M11-F199 | shared/util/UtilLib/Instrumentation.cxx | NE |
| M11-F200 | shared/util/UtilLib/Instrumentation.h | NE |
| M11-F201 | shared/util/UtilLib/instrumentationapi.h | NE |
| M11-F202 | shared/util/UtilLib/InstrumentationConfig.h | NE |
| M11-F203 | shared/inc/Invariant.h | NE |
| M11-F204 | shared/util/UtilLib/Invariant.h | NE |
| M11-F205 | shared/util/UtilLib/list.cxx | NE |
| M11-F206 | shared/util/UtilLib/List.h | NE |
| M11-F207 | shared/util/UtilLib/List.inl | NE |
| M11-F208 | shared/util/UtilLib/Locks.h | NE |
| M11-F209 | shared/util/UtilLib/MemUtils.cxx | NE |
| M11-F210 | shared/util/UtilLib/MemUtils.h | NE |
| M11-F211 | shared/util/UtilLib/MemUtils.inl | NE |
| M11-F212 | shared/util/UtilLib/MemUtilsInternal.h | NE |
| M11-F213 | shared/util/UtilLib/Misc.cxx | NE |
| M11-F214 | shared/util/UtilLib/pch.cxx | NE |
| M11-F215 | shared/util/UtilLib/Pch.h | NE |
| M11-F216 | shared/util/ConUtil/precomp.cxx | NE |
| M11-F217 | shared/util/DllUtil/precomp.cxx | NE |
| M11-F218 | shared/util/ExeUtil/precomp.cxx | NE |
| M11-F219 | shared/util/ConUtil/Precomp.h | NE |
| M11-F220 | shared/util/DllUtil/Precomp.h | NE |
| M11-F221 | shared/util/ExeUtil/Precomp.h | NE |
| M11-F222 | shared/util/UtilLib/Public.h | NE |
| M11-F223 | shared/util/UtilLib/Registry.cxx | NE |
| M11-F224 | shared/util/UtilLib/Registry.h | NE |
| M11-F225 | shared/util/UtilLib/StrUtil.cxx | NE |
| M11-F226 | shared/util/UtilLib/StrUtil.h | NE |
| M11-F227 | shared/util/UtilLib/UtilLib.vcxproj | B |
| M11-F228 | shared/util/UtilLib/UtilMisc.h | NE |
| M11-F229 | shared/inc/W4Warn.h | NE |

## 分母核对与去重

shared/inc=7；shared/debug/DebugLib=2；ConUtil=7；DllUtil=6；ExeUtil=7；UtilLib=31，总60。
全模块5原始范围各103/9/4/53/60；嵌套子目录共9（core/common/exts 1 + shared 8）。目录本身不算文件。
core/common/exts属于M11；WpfGfx/exts属于M13，两个物理路径不同。M13 common直属只指WpfGfx/common直属，不含core/common及其任何后代。
方法定义、内联/模板/宏展开与架构分支尚未定位；不得以229文件规划覆盖冒充方法覆盖率。
