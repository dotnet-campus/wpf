# M04 完整物理文件清单 001

[计划](../../plans/m04-geometry/index.md) · [唯一队列](../../plans/m04-geometry/queue-001.md)。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/geometry/`；实际路径=S+表内路径，保留实际大小写。
每行owner=M04、枚举=FileLocated、mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）。
全部第二阶段GateClosed，x86=NotRun、x64=NotRun；方法页未建、方法分母Unknown / MethodInventoryIncomplete。
NE=NeedsEvidence，纳入且内容/来源待核；B=Build，保留构建合同；D=Data，保留算法说明文档，未解析二进制正文。
不凭名称确认Handwritten/Generated/ThirdParty；未读支持头不假定零方法。组号为M04-Qnn，文件号为M04-Fnnn。

| fileId | S+实际物理路径 | 分类/纳入理由 | 唯一组 |
|---|---|---|---|
| M04-F001 | AnimationPath.cpp | NE/路径实现 | Q01 |
| M04-F002 | AnimationPath.h | NE/声明及可能内联 | Q01 |
| M04-F003 | area.cpp | NE/面积实现 | Q02 |
| M04-F004 | area.h | NE/声明及可能内联 | Q02 |
| M04-F005 | AxisAlignedStripClipper.cpp | NE/裁剪实现 | Q03 |
| M04-F006 | AxisAlignedStripClipper.h | NE/声明及可能内联 | Q03 |
| M04-F007 | BaseTypes.h | NE/基础类型及可能内联 | Q04 |
| M04-F008 | bezier.cpp | NE/曲线实现 | Q05 |
| M04-F009 | bezier.h | NE/声明及可能内联 | Q05 |
| M04-F010 | BezierD.cpp | NE/曲线实现 | Q06 |
| M04-F011 | BezierD.h | NE/声明及可能内联 | Q06 |
| M04-F012 | bezierflattener.cpp | NE/展平实现 | Q07 |
| M04-F013 | BezierFlattener.h | NE/声明及可能内联 | Q07 |
| M04-F014 | BezierReconstruction.docx | D/算法说明支持 | Q08 |
| M04-F015 | Boolean.cpp | NE/布尔实现 | Q09 |
| M04-F016 | Boolean.h | NE/声明及可能内联 | Q09 |
| M04-F017 | compactshapes.cpp | NE/紧凑形状实现 | Q10 |
| M04-F018 | CompactShapes.h | NE/声明及可能内联 | Q10 |
| M04-F019 | cpen.cpp | NE/笔实现 | Q11 |
| M04-F020 | cpen.h | NE/声明及可能内联 | Q11 |
| M04-F021 | ExactArithmetic.cpp | NE/精确算术实现 | Q12 |
| M04-F022 | ExactArithmetic.h | NE/声明及可能内联 | Q12 |
| M04-F023 | figure.cpp | NE/figure实现 | Q13 |
| M04-F024 | figure.h | NE/声明及可能内联 | Q13 |
| M04-F025 | FigureBase.cpp | NE/figure基类实现 | Q14 |
| M04-F026 | FigureBase.h | NE/声明及可能内联 | Q14 |
| M04-F027 | FigureTask.cpp | NE/figure任务实现 | Q15 |
| M04-F028 | FigureTask.h | NE/声明及可能内联 | Q15 |
| M04-F029 | FillTessellator.cpp | NE/填充分解实现 | Q16 |
| M04-F030 | FillTessellator.h | NE/声明及可能内联 | Q16 |
| M04-F031 | geometry.h | NE/聚合声明与包含合同 | Q17 |
| M04-F032 | Geometry.vcxproj | B/项目配置与编译项 | Q18 |
| M04-F033 | GeometrySink.h | NE/sink声明及可能内联 | Q19 |
| M04-F034 | IntervalArithmetic.h | NE/区间算术及可能内联 | Q20 |
| M04-F035 | LineSegmentIntersection.cpp | NE/相交实现 | Q21 |
| M04-F036 | LineSegmentIntersection.h | NE/声明及可能内联 | Q21 |
| M04-F037 | lineshape.h | NE/线形状及可能内联 | Q22 |
| M04-F038 | PopulationSink.h | NE/sink声明及可能内联 | Q23 |
| M04-F039 | PopulationSinkAdapter.h | NE/适配及可能内联 | Q24 |
| M04-F040 | precomp.cpp | NE/PCH编译支持 | Q25 |
| M04-F041 | precomp.hpp | NE/包含与配置支持 | Q25 |
| M04-F042 | scanner.cpp | NE/扫描实现 | Q26 |
| M04-F043 | Scanner.doc | D/扫描算法说明支持 | Q27 |
| M04-F044 | scanner.h | NE/声明及可能内联 | Q26 |
| M04-F045 | shape.cpp | NE/形状实现 | Q28 |
| M04-F046 | shape.h | NE/声明及可能内联 | Q28 |
| M04-F047 | shapebase.cpp | NE/形状基类实现 | Q29 |
| M04-F048 | ShapeBase.h | NE/声明及可能内联 | Q29 |
| M04-F049 | ShapeBuilder.h | NE/builder声明及可能内联 | Q30 |
| M04-F050 | ShapeData.h | NE/形状数据及可能内联 | Q31 |
| M04-F051 | ShapeFlattener.h | NE/展平适配及可能内联 | Q32 |
| M04-F052 | sources.inc | B/源项与配置 | Q33 |
| M04-F053 | StripClipper.cpp | NE/条带裁剪实现 | Q34 |
| M04-F054 | StripClipper.h | NE/声明及可能内联 | Q34 |
| M04-F055 | strokefigure.cpp | NE/描边实现 | Q35 |
| M04-F056 | strokefigure.h | NE/声明及可能内联 | Q35 |
| M04-F057 | tessellate.cpp | NE/分解实现 | Q36 |
| M04-F058 | Tessellate.h | NE/声明及可能内联 | Q36 |
| M04-F059 | utils.cpp | NE/几何支持实现 | Q37 |
| M04-F060 | utils.h | NE/声明及可能内联 | Q37 |

目录递归枚举上限500，实际60文件、0子目录、无截断；F001–F060连续且路径不重复。
分类合计NE56/B2/D2=60；已确认Generated/ThirdParty/Handwritten/Tool/Debug行数均0，不证明NE中不存在这些来源。
全部保留，无排除/隔离漏项；23对+14单=37组、60物理文件。文件规划覆盖60/60，不是方法覆盖率。
头/cpp、可执行内联、模板、宏及条件分支的定义去重在第二阶段详细枚举时完成，不按项目Include再计文件。
