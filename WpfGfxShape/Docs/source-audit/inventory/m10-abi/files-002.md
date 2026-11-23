# M10 完整物理清单002：control / include

[索引](../../plans/m10-abi/index.md) · [队列](../../plans/m10-abi/queue-001.md) · [清单001](files-001.md)
R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`core/control/`，I=`include/`；路径=R+前缀+表内路径。
每行owner=M10、Enumerated、方法页未建，理由=保留物理分母及组合同。
NE=NeedsEvidence（来源/执行角色待核），B=Build，D=Data资源，T=Tool生成器，S=Data/schema，E=导出声明支持。
E来源仍NeedsEvidence；T/S由项目明确引用，生成/第三方/手写身份未全面核实，不推零方法。
全部mapping=NeedsEvidence / NotReviewed / GateClosed；finding=NoneRecorded非无缺陷。
类型/方法Unknown / MethodInventoryIncomplete / InventoryIncomplete；x86=NotRun、x64=NotRun；ARM64范围NA非Passed。

| fileId | 前缀 | 物理路径（实际大小写） | 分类 | 唯一组 |
|---|---|---|---|---|
| C01 | C | dll/dllentry.cpp | NE | C01 |
| C02 | C | dll/exports.cpp | NE | C02 |
| C03 | C | dll/exports.cs | NE | C03 |
| C04 | C | dll/milctrl.def | E | C04 |
| C05 | C | dll/milctrl.rc | D | C05 |
| C06 | C | dll/milctrl.vcxproj | B | C06 |
| C07 | C | dll/precomp.hpp | NE | C07 |
| C08 | C | util/common.h | NE | C08 |
| C09a | C | util/control.cpp | NE | C09 |
| C09b | C | util/control.h | NE | C09 |
| C10a | C | util/precomp.cpp | NE | C10 |
| C10b | C | util/precomp.hpp | NE | C10 |
| C11 | C | util/util.vcxproj | B | C11 |
| I01 | I | exports.cs | NE | I01 |
| I02 | I | gencode.pl | T | I02 |
| I03 | I | GraphicsInclude.nativeproj | B | I03 |
| I04 | I | InternalGUIDs.h | NE | I04 |
| I05 | I | spec_string.h | NE | I05 |
| I06 | I | std.h | NE | I06 |
| I07 | I | wgx_av_types.w | S | I07 |
| I08a | I | wgx_core_dllname.cs | NE | I08 |
| I08b | I | wgx_core_dllname.h | NE | I08 |
| I09 | I | wgx_core_types.w | S | I09 |
| I10 | I | wgx_core_types_compat.cs | NE | I10 |
| I11 | I | wgx_effect_types.h | NE | I11 |
| I12a | I | wgx_error.cs | NE | I12 |
| I12b | I | wgx_error.h | NE | I12 |
| I13 | I | wgx_exports.cs | NE | I13 |
| I14a | I | wgx_render.cs | NE | I14 |
| I14b | I | wgx_render.h | NE | I14 |
| I15 | I | wgx_render_types.h | NE | I15 |
| I16a | I | wgx_sdk_version.cs | NE | I16 |
| I16b | I | wgx_sdk_version.h | NE | I16 |
| I17 | I | wincodec_private.h | NE | I17 |

## M12排除登记（不计M10文件或组，不能遗漏生成引用）

下表前缀均为I，每行物理owner=M12、Enumerated、NotReviewed、方法Unknown；只是边界登记，不建立M10组。

| M12物理路径 | 理由 |
|---|---|
| Generated/wgx_commands.cs | Generated子树 |
| Generated/wgx_commands.h | Generated子树 |
| Generated/wgx_command_types.cs | Generated子树 |
| Generated/wgx_command_types.h | Generated子树 |
| Generated/wgx_misc.cs | Generated子树 |
| Generated/wgx_misc.h | Generated子树 |
| Generated/wgx_renderdata_commands.h | Generated子树 |
| Generated/wgx_render_types_generated.h | Generated子树 |
| Generated/wgx_resource_types.cs | Generated子树 |
| Generated/wgx_resource_types.h | Generated子树 |
| Generated/wincodec_private_generated.h | Generated子树 |
| processed/README.txt | processed子树，说明也保留 |
| processed/wgx_av_types.cs | processed子树 |
| processed/wgx_av_types.h | processed子树 |
| processed/wgx_core_types.cs | processed子树 |
| processed/wgx_core_types.h | processed子树 |

## 分母与支持角色核对

control 13文件/11组/2子目录：NE9/B2/D1/E1。
include全树37文件/2子目录：直属21文件/17组归M10；Generated11+processed5=16文件归M12，无其他子树。
include M10分类NE17/B1/T1/S2；生成器gencode.pl及两份.w按物理路径归M10，不能误移M12或执行。
本页34文件/28组；NE26/B3/D1/E1/T1/S2。
两页合计70文件/51组：NE56/B7/D2/E2/T1/S2；其中D2+S2是四份数据/资源/schema文件。
四根所见全部86文件=70 M10+16 M12；目录共4（control2/include2），无静默排除或重复计数。
跨语言cs/h组只作合同配对，不证明定义一致；宏/内联/模板和条件变体去重另待方法清单。
