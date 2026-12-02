# M04/Q31：图形数据接口

[任务](checklist-002.md#L46) · [原队列](../../plans/m04-geometry/queue-001.md#L41)

<a id="q31-closeout"></a>

F050 `ShapeData.h`:26 将 `IShapeData` 别名到 CShapeBase，不是独立实现；IFigureData：37–124 为抽象类。只计本地两构析体，24 个纯虚声明不计；末段/逆序声明旁的历史配置说明不是产物证据。

- [x] F050:L41 `IFigureData()` — 空体，不设图形游标或拥有点数组。
- [x] F050:L45 `virtual ~IFigureData()` — 空体；派生数据寿命由其自身定义，不把点引用当所有权转移。

**合同**：:50–70 属性和点段估数八项；:73–91 矩形/平行四边形六项；:94–122 十项遍历、点引用及 stop。`GetCurrentSegment` 返回类型和一个直线点或三个曲线点的借用缓冲，源码注释中的“末段”不能替代派生语义：Q13 `figure.cpp`:308–320 用 stop 索引判定，Q14 `FigureBase.cpp`:109–145 忽略这个返回值、用 Next 驱动，并消费 gap/smooth/closed。Q13/Q14 各定义不复计。

**Q31-NE01**：候选 `NativeGeneratedPath.cs`:151–172/209–238 公开快照枚举、段控制槽及 stop；末段返回和布尔 stop 不证明原借用寿命或 ABI/vtable 布局等价。具体消费者、实际配置与逆序行为待证。文本组末 2 定义／1 抽象类，正式门未勾，四格 NotRun，Stage3GlobalLocked。
