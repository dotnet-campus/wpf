# M09 完整物理清单001

[计划](../../plans/m09-targets/index.md) · [唯一组队列](../../plans/m09-targets/queue-001.md)
R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；T=`core/targets/`，M=`core/meta/`；实际路径为R+展开的T/M+表内路径。
两根分别递归枚举maxResults=500，均无截断提示；targets 12、meta 21，共33物理文件，0子目录，无排除。
每行owner=M09、枚举状态Enumerated、方法页未建；纳入理由为保留物理分母及对应组合同，非自动纳入语义方法分母。
NE=NeedsEvidence（来源/执行角色待核），B=Build（项目配置）；NE31/B2。未确认Handwritten/Generated/ThirdParty，不凭扩展名排除。
统一：类型/方法Unknown / MethodInventoryIncomplete / InventoryIncomplete；mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）。
第二阶段GateClosed；x86=NotRun、x64=NotRun；ARM64范围NA非Passed。
头/实现、h/inl只作逻辑配对；实际定义文件、内联/宏/模板/条件变体的去重留正式小批前。

| fileId | 前缀 | 物理路径（保留实际大小写） | 分类 | 唯一逻辑组 |
|---|---|---|---|---|
| T01a | T | BaseRT.cpp | NE | T01 |
| T01b | T | BaseRT.h | NE | T01 |
| T02a | T | BaseSurfRT.cpp | NE | T02 |
| T02b | T | BaseSurfRT.h | NE | T02 |
| T03a | T | precomp.cpp | NE | T03 |
| T03b | T | precomp.hpp | NE | T03 |
| T04a | T | RTLayer.h | NE | T04 |
| T04b | T | RTLayer.inl | NE | T04 |
| T05a | T | ShapeClipperForFEB.cpp | NE | T05 |
| T05b | T | ShapeClipperForFEB.h | NE | T05 |
| T06 | T | Targets.h | NE | T06 |
| T07 | T | targets.vcxproj | B | T07 |
| M01a | M | desktophwndrt.cpp | NE | M01 |
| M01b | M | desktophwndrt.h | NE | M01 |
| M02a | M | desktoprt.cpp | NE | M02 |
| M02b | M | desktoprt.h | NE | M02 |
| M03a | M | dummyrt.cpp | NE | M03 |
| M03b | M | dummyrt.h | NE | M03 |
| M04 | M | meta.h | NE | M04 |
| M05 | M | meta.vcxproj | B | M05 |
| M06 | M | metaadjustaliasedclip.h | NE | M06 |
| M07 | M | metaadjustbitmapsource.h | NE | M07 |
| M08 | M | MetaAdjustBounds.h | NE | M08 |
| M09 | M | metaadjustobject.h | NE | M09 |
| M10 | M | metaadjusttransforms.h | NE | M10 |
| M11a | M | metabitmaprt.cpp | NE | M11 |
| M11b | M | metabitmaprt.h | NE | M11 |
| M12a | M | metaiterator.cpp | NE | M12 |
| M12b | M | metaiterator.h | NE | M12 |
| M13a | M | metart.cpp | NE | M13 |
| M13b | M | metart.h | NE | M13 |
| M14a | M | precomp.cpp | NE | M14 |
| M14b | M | precomp.hpp | NE | M14 |

## 分母与唯一归属对账

- targets：5双文件组+2单文件组=12文件/7组；NE11/B1。
- meta：7双文件组+7单文件组=21文件/14组；NE20/B1。
- 合计12双组+9单组=33文件/21组；T01–T07及M01–M14各一组，队列每组恰一行。
- T/M编号仅是本模块组键；例如M09组不是另一个owner，所有行owner仍为模块M09。
- 两个precomp.cpp/precomp.hpp按完整目录键区分，不因同名合并；RTLayer.inl保留独立物理行，不能按扩展名当纯声明。
- 全部文件保留；来源、条件编译、第三方/生成确认数Unknown。项目B也有配置/producer-consumer合同，不计为已审零方法。
- 本页只有文件规划覆盖，不从33或21推导类型/方法数；候选新增或共享文件不加入原物理分母。
