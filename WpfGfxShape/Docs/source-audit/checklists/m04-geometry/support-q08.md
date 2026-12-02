# M04/Q08 支持账：BezierReconstruction.docx

[组任务](checklist-001.md#L34) · [原队列](../../plans/m04-geometry/queue-001.md#L18) · [清册](../../inventory/m04-geometry/files-001.md#L25) · [权威汇总](class-progress.md)

## 来源 → 适用性 → 实现关联

- **来源**：目录名称检索实际定位 F014 `core/geometry/BezierReconstruction.docx`（S 域，清册分类 Data）。对原 `WpfGfx` 树的确切文件名文本查找命中 `Boolean.h`:39；:23–37 将其指为布尔扫描后的曲线重建说明。它是代码注释指向的文档，不证明作者、生成来源、版本或实际构建消费。
- **适用性**：所读注释陈述多边形扫描前展平、保留父曲线及 [0,1] 参数标记、扫描后尝试重建。本轮未解析 DOCX 包或正文，不能把源码公式当作文档公式，也不证明包内无可执行内容或零方法；F014 方法分母未定，不新增已审定义或类。
- **实现交叉引用**：`scanner.cpp`:2341–2379 用当前曲线与前后参数构造片段并交 AddVertex；`Boolean.cpp`:749–834 合并相邻片，冲刷时恢复段并按方向排列控制点；[Q06](methods-q06.md#q06-closeout) 的 `BezierD.cpp`:177–208/224–278 提供修剪、拼接及重建，定义只计 Q06。候选 `SoftwareBooleanContours.cs`:120–132 为点边路由，不是文档公式或片段参数保真证据。

<a id="q08-closeout"></a>

**Q08-NE01**：后续用只读包解析核正文、关系与嵌入内容，核来源/版本、公式适用前提及与上述实现和 Q09 曲线输出的偏差；本次仅交付路径与源码引用边，内容和支持正式处置保持 NeedsEvidence。无新定义计数不等于零方法已证。

正式组父框及三子框不勾，Confirmed / NotImplemented 不增；四格 NotRun，Stage3GlobalLocked。
