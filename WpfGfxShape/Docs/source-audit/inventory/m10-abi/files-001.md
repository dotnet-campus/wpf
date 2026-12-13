# M10 完整物理清单001：api / dll

[索引](../../plans/m10-abi/index.md) · [队列](../../plans/m10-abi/queue-001.md) · [清单002](files-002.md)
R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；A=`core/api/`，D=`core/dll/`。路径=R+前缀+表内路径，保留实际大小写。
每行owner=M10、Enumerated；纳入理由=保留物理分母及组合同。以下为创建基线，A01 的有限进度以链接的权威账为准。
NE=NeedsEvidence（来源/执行角色待核），B=Build，D=Data（资源），E=导出声明支持。
E只是支持角色，来源分类仍NeedsEvidence；不据扩展名认定纯声明/零方法。
类型/方法Unknown / MethodInventoryIncomplete / InventoryIncomplete；mapping=NeedsEvidence。
全部NotReviewed、finding=NoneRecorded（非无缺陷）、GateClosed；x86=NotRun、x64=NotRun。

| fileId | 前缀 | 物理路径 | 分类 | 唯一组 |
|---|---|---|---|---|
| A01a | A | api_base.cpp | NE | [A01](../../checklists/m10-abi/index.md#a01-local) |
| A01b | A | api_base.h | NE | [A01](../../checklists/m10-abi/index.md#a01-local) |
| A02a | A | api_basebrushes.cpp | NE | A02 |
| A02b | A | api_basebrushes.h | NE | A02 |
| A03a | A | api_brush.cpp | NE | A03 |
| A03b | A | api_brush.h | NE | A03 |
| A04a | A | api_codecfactory.cpp | NE | A04 |
| A04b | A | api_codecfactory.h | NE | A04 |
| A05a | A | api_factory.cpp | NE | A05 |
| A05b | A | api_factory.h | NE | A05 |
| A06a | A | api_lightdata.cpp | NE | A06 |
| A06b | A | api_lightdata.h | NE | A06 |
| A07a | A | api_lights.cpp | NE | A07 |
| A07b | A | api_lights.h | NE | A07 |
| A08a | A | api_mesh3d.cpp | NE | A08 |
| A08b | A | api_mesh3d.h | NE | A08 |
| A09a | A | api_renderstate.cpp | NE | A09 |
| A09b | A | api_renderstate.h | NE | A09 |
| A10a | A | api_shader.cpp | NE | A10 |
| A10b | A | api_shader.h | NE | A10 |
| A11a | A | api_utils.cpp | NE | A11 |
| A11b | A | api_utils.h | NE | A11 |
| A12a | A | precomp.cpp | NE | A12 |
| A12b | A | precomp.hpp | NE | A12 |
| A13 | A | api.vcxproj | B | A13 |
| A14 | A | api_include.h | NE | A14 |
| A15 | A | api_rendercontext.h | NE | A15 |
| A16 | A | exports.cpp | NE | A16 |
| D01 | D | dllentry.cpp | NE | D01 |
| D02 | D | dllsources.inc | B | D02 |
| D03 | D | milcore.rc | D | D03 |
| D04a | D | precomp.cpp | NE | D04 |
| D04b | D | precomp.hpp | NE | D04 |
| D05 | D | wpfgfx.def | E | D05 |
| D06 | D | WpfGfx.sln | B | D06 |
| D07 | D | wpfgfx.vcxproj | B | D07 |

## 分母核对

api递归枚举28文件/0子目录=12双文件组+4单文件组=16组，NE27/B1。
dll递归枚举8文件/0子目录=1双文件组+6单文件组=7组，NE3/B3/D1/E1。
本页36文件/23组，NE30/B4/D1/E1；完整模块与002合计70文件/51组。
同名precomp按完整目录键区分；声明/定义、宏、模板、内联与架构条件变体正式小批前定位去重。
B/D/E不从物理分母剔除；未确认Generated/ThirdParty/Handwritten，不将文件数当方法分母。
