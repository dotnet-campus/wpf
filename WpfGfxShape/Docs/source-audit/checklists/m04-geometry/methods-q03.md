# M04/Q03 紧凑组账：CAxisAlignedStripClipper

<a id="q03-closeout"></a>

[组任务](checklist-001.md#L14) · [原队列](../../plans/m04-geometry/queue-001.md#L13) · [清册](../../inventory/m04-geometry/files-001.md#L16) · [权威类进度](class-progress.md) · [唯一入口](../../reviews/m01-av/index.md#stage2-evidence-blocker)

F005 `AxisAlignedStripClipper.cpp`:1–76、F006 `AxisAlignedStripClipper.h`:1–104 全读；T 域，清册与队列、任务双向回连。仅一个限定类，F005 一体配 F006:89–94，F006 另有两头内体；未见本地条件编译、可执行宏定义、自由函数或嵌套类。SAL/Assert 使用不另立定义。Q34/Q21 是依赖，不计入。

## B01 · 条带参数与生命周期

- [x] F006:M001 `CAxisAlignedStripClipper::CAxisAlignedStripClipper(bool fVerticalBounds, double c, double d, IPopulationSink *pSink, double rTolerance=0)` — 60–81；向基类转交边界、sink 和容差，竖界分类权重为 (1,0)、横界为 (0,1)。`shapebase.cpp`:608–628 先求绝对容差，再建两条带；数据先过 y 条带，再过 x 条带。
- [x] F006:M002 `virtual CAxisAlignedStripClipper::~CAxisAlignedStripClipper()` — 83–85；派生本体空，持有方向标志，不在本体释放 sink；基类析构不计。原调用栈上建两条带和 adapter。候选 `SoftwareImageCoverage.cs`:47–83 在图像矩形路径中直接处理变换后四角和局部列表，不存在相同的派生生命周期；此处只作候选职责对照。

## B02 · 相交（单方法）

- [x] F005:M001 `GpPointR CAxisAlignedStripClipper::GetIntersectionWithBound(const GpPointR &pt1, const GpPointR &pt2, PointRegion side)` — 41–73；断言负侧或正侧，取 c/d；裁剪轴精确赋边界，另一轴用交比公式计算，无显式零分母或非有限检查。F006:35–43 的不变量只约束裁剪轴。基类 `StripClipper.cpp`:346–375 只在内外切换或跨两界时调用（跨两界按起点侧再终点侧）。候选 `SoftwareImageCoverage.cs`:86–110 按闭半平面判断，进出转换时插值，裁剪轴同样直接赋边界，但公式、边界次序和有效输入域不同。

## 输出、支持与待证

- **Q03-NE01（相交）**：比较精确边界、近乎平行、同侧、跨双界、非有限非裁剪轴；候选四角先有限性筛查（62–63），交点经定点转换前再查范围（74–80），不能承接原注释允许的另一轴 NaN。需核实际输入可达域及精度差，不认定等价或缺实现。
- **Q03-NE02（输出）**：基类 `StripClipper.cpp`:300–318/332–379 通过首点 StartFigure、后续 AddLine 输出并传播失败；`shapebase.cpp`:620–632 对任意 IShapeData 的 Populate 用 sink 管道。候选 `SoftwareImageCoverage.cs`:64–83/86–110 是图像四角的逐边多边形与覆盖点输出，按左、右、上、下顺序；无一般曲线、空图形或 sink 失败合同证明。后续沿 C4/C6 追通用形状消费者，验收闭合、输出顺序及失败 HRESULT/部分输出。
- **Q03-NE03（支持）**：F005:25 经 PCH 聚合头，`geometry.h`:66 引入 F006，`Geometry.vcxproj`:76 与 `sources.inc`:34 列 F005。文本包含/配置声明无新增定义；实际展开、模块产物与 ABI 留待证。

3/3 独立定义已勾，一类静态完成，Confirmed 0 / NotImplemented 0；正式组三子门与父门未勾。x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun；Stage3GlobalLocked。
