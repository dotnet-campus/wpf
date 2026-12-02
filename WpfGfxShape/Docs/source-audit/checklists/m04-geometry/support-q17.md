# M04/Q17 支持账：geometry.h 聚合头

[任务](checklist-001.md#L70) · [队列](../../plans/m04-geometry/queue-001.md#L27) · [清册](../../inventory/m04-geometry/files-001.md#L42)

<a id="q17-closeout"></a>

F031 `geometry.h`:1–71 全文只见 guard（:6–7/69）、26 条 class 前向声明（:10–35）和 31 条 include（:37–67）；无本地类体、方法体、可执行宏实例或替代条件分支，因此本地定义计数为零，不把传递包含中的定义计到 F031。

- :37–45 依序引入 utils (Q37)、BaseTypes (Q04)、ExactArithmetic (Q12)、LineSegmentIntersection (Q21)、IntervalArithmetic (Q20)、population (Q23)、GeometrySink (Q19)、BezierD (Q06)、BezierFlattener (Q07)。
- :46–57 引入 ShapeBuilder (Q30)、scanner (Q26)、Boolean (Q09)、FigureTask (Q15)、ShapeFlattener (Q32)、AnimationPath (Q01)、ShapeData (Q31)、ShapeBase (Q29)、FigureBase (Q14)、figure (Q13)、shape (Q28)、CompactShapes (Q10)。
- :58–67 引入 FillTessellator (Q16)、Tessellate (Q36)、cpen (Q11)、strokefigure (Q35)、lineshape (Q22/F037)、bezier (Q05)、area (Q02)、StripClipper (Q34)、AxisAlignedStripClipper (Q03)、PopulationSinkAdapter (Q24)。前向声明仅作导航，定义以物理所在组归属；不推断每项都有本域定义。

直接消费证据：`precomp.hpp`:32–39 先引 std/common，再引该聚合头；实际 PCH 配置去 Q18/Q25 核对。**Q17-NE01**：包含拼写与物理大小写需依实际构建解析（如 `Scanner.h`/`scanner.h`、`Area.h`/`area.h`），外部基础依赖、宏展开与产物尚待证。没有候选聚合头等价结论。

只交付文本支持范围，类/Reviewed 增量均为 0；正式门不勾，四格 NotRun，Stage3GlobalLocked。
