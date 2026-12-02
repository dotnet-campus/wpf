# M02-S2-Q17：F030 几何桥证据账

[方法清单](../../checklists/m02-composition/methods-q17.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/D/Q17，不迁 M04/M10。

<a id="q17-b01"></a>
## B01 · 笔与虚线输入辅助

[签名](../../checklists/m02-composition/methods-q17.md#q17-b01)。原生 `core/uce/geometry_api.cpp:49–113,127–149`；直接调用样本 Widen:171–180、PolygonBounds:510–517。共享候选出口 `Abi/GeometryExports.cs:39–57` → `Abi/GeometryUtility.cs:141–154`，未见同名辅助，按职责对照，不扩大笔描边实现。

- **M001 SetPenDoubleDashArray**：正计数且指针非空才分配；奇数以 `UIntMult` 检查翻倍，再窄化为 float 并复制一轮，交 `SetDashArray`；零计数不调用设置，临时缓冲统一释放，乘法、分配和设置失败传播。候选入口复制 double 数组并检查转 float 后有限性，奇数在本入口未展开，留待下游证据。判据：空、奇数、偶数分别比较最终序列和旧笔状态；区分长度/非有限值拒绝与分配失败，不推断队列 ABI。
- **M002 InitializePen**：先写厚度、端帽、连接、斜接阈和偏移，再按字节数除以 sizeof(double)，指针/计数搭配仅断言，返回 M001 的 HRESULT，不回滚已设字段。候选实现先核字节整除、长度、空指针和枚举，后构造候选样式，斜接阈至少 1。判据：有效输入比参数和描边；非整字节、非法枚举及下游失败时分别比 HRESULT、已写状态和回调是否发生；原版调用方约束与双架构待证。

支持/导出绑定和布局待证，四格 NotRun，Stage3GlobalLocked。

<a id="q17-b02"></a>
## B02 · PathGeometryWiden（独占）

[签名](../../checklists/m02-composition/methods-q17.md#q17-b02)。原生 `geometry_api.cpp:151–217` 核笔、路径、回调和填充规则输出指针；最低路径长度为断言。复用 B01 初始化笔，把非单位矩阵交路径数据，`WidenToShape` 不另传矩阵；笔/描边失败经 IFC 终止，成功逐图形借出 points/types 给同步回调。要求有效输出指针但不写 `pOutFillRule`。

候选 `Abi/GeometryExports.cs:39–65` 先查笔及回调/输出，读路径、生成图形、描边并作 Winding 归并；Widen 同样不写填充输出。`Abi/GeometryUtility.cs:159–174` 逐图形临时固定数组，显式 Stdcall，构造闭合点及线类型；不将候选段表示当作原版原始段。判据：预置填充输出、使用非单位矩阵及虚线笔，比较 HRESULT、输出保持、回调次数/标志/段表示和描边几何；失败前无回调及双架构布局待证，不展开算法。

<a id="q17-b03"></a>
## B03 · PathGeometryOutline（独占）

[签名](../../checklists/m02-composition/methods-q17.md#q17-b03)。原生 `geometry_api.cpp:219–276`：最小长度为断言，路径、回调、输出指针走 IFCNULL；构造带可选非单位矩阵的路径，Outline 传入容差和相对标志，不再传第二矩阵。失败直接返回，成功先写路径的 FillMode，再逐图形借用原始点/段类型回调；零图形也已写 FillMode。

候选 `Abi/GeometryExports.cs:35–65` 走无笔 Shape，读取路径、生成并按输入规则归并，成功先写输入规则再 Emit；Emit 的临时缓冲与线段表示复用 B02。判据：分别用空图形、不同填充规则与非单位矩阵，比较 HRESULT、填充输出（包括首回调可见状态）、轮廓和回调形态；输入拒绝或下游失败时核预置输出与回调次数。规则传播、布局和实际算法等价待证。

<a id="q17-b04"></a>
## B04 · GetPointAtLengthFraction（独占）

[签名](../../checklists/m02-composition/methods-q17.md#q17-b04)。原生 `geometry_api.cpp:278–329` 断言最小长度，核路径和两个输出指针；可选非单位变换交路径，`CAnimationPath::SetUp` 成功后以 float 比例求点和切向量，按点后切向量顺序写回 double，初始化失败不写。候选 `Abi/GeometryExports.cs:247–263` 核输出、解析路径，将 double 比例直接交 `SoftwareAnimationPath.TryGetPoint`，失败转 Invalid，成功才写双输出；不据桥推定内部精度。

判据：分别比较端点、中间点、邻近比例与非单位变换下的点/切向量和 HRESULT；空路径或不能求值时，以预置值检查两个输出保持。算法、跨架构布局及分数边界仍待证。

<a id="q17-b05"></a>
## B05 · PathGeometryCombine（独占）

[签名](../../checklists/m02-composition/methods-q17.md#q17-b05)。原生 `geometry_api.cpp:332–419`：两个最小头长是断言；三个矩阵指针虽标可空，均走 IFCNULL。两个输入各自构造路径；非单位结果矩阵同传 Combine 的两个矩阵参数，请求取回曲线。成功先写结果形状填充规则，再借出原始点/段；Combine 失败不写或回调。

候选 `Abi/GeometryExports.cs:69–100` 同样拒绝空矩阵，额外核 mode 上界；分别按输入矩阵生成轮廓，布尔组合后再应用结果矩阵并窄化，成功写固定 Winding 后 Emit。判据：分别核非单位结果矩阵配合相对容差、非交换 Exclude 的两输入次序、空输出及曲线段保留；比较 HRESULT、填充输出与首回调时序、几何和段表示。三矩阵空值时错误码、生产 ABI 和算法效果待证。

<a id="q17-b06"></a>
## B06 · PathGeometryFlatten（独占）

[签名](../../checklists/m02-composition/methods-q17.md#q17-b06)。原生 `geometry_api.cpp:421–475` 沿 B03 的指针检查及最小长度断言，将非单位矩阵交路径数据，调用 `FlattenToShape`（不再传矩阵）；失败在写输出前退出，成功先写路径填充规则，再逐图形借出点和类型。候选 `Abi/GeometryExports.cs:31–33,43–66` 走无笔、无 Outline 的 Shape，生成图形后不归并，先写输入规则再 Emit。回调的缓冲寿命与线段编码沿 B02。

判据：分别比较曲线在不同容差及相对标志下的点/段计数和闭合性；非单位变换下检查坐标，空结果核填充值仍写入，输入拒绝核旧输出与无回调。实际导出、布局和容差等价待证。

<a id="q17-b07"></a>
## B07 · PolygonBounds（独占）

[签名](../../checklists/m02-composition/methods-q17.md#q17-b07)。原生 `geometry_api.cpp:476–533` 查点、段类型及输出，笔非空才初始化；几何矩阵用于建图，世界矩阵用于紧边界求值，传容差、相对标志及 skipHollows。成功将 float 边界转为点加尺寸，失败在写回前返回。候选 `Abi/GeometryExports.cs:130–176` 解析多边形（Alternate），将两变换组合用于填充边界；可选描边先用几何变换再用世界变换，合并边界后以点加尺寸输出，另有空边界分支。

判据：分别核纯填充、带虚线笔、空结果和非交换矩阵，比较 HRESULT、点/尺寸、舍入与空值；拒绝输入时核预置输出。原版布局及实际边界算法待证。

<a id="q17-b08"></a>
## B08 · PathGeometryBounds（独占）

[签名](../../checklists/m02-composition/methods-q17.md#q17-b08)。原生 `geometry_api.cpp:535–600` 核路径和输出，最小头长为断言。笔非空才初始化；路径构造接收 fillRule 和非单位几何矩阵，GetTightBounds 接收世界矩阵、容差、相对标志及 skipHollows；成功将 float 矩形逐边写入 MilRectD。候选 `Abi/GeometryExports.cs:125–176` 沿 B07 共用计算入口，但以序列化路径和传入填充规则读取，输出四边而非点/尺寸；空路径候选四分量为正无穷，不由静态入口推定原版空值。

判据：分别核空路径、非填充图形、虚线笔及非单位几何/世界矩阵；比较空值、四边布局、舍入与失败时的旧输出。实际 ABI、原版空值及求值待证。

<a id="q17-b09"></a>
## B09 · PolygonHitTest（独占）

[签名](../../checklists/m02-composition/methods-q17.md#q17-b09)。原生 `geometry_api.cpp:612–673` 核点、类型及输入/输出地址，原始数组建图时用矩阵，命中点转 float；有笔先初始化再 HitTestStroke，否则 HitTestFill，两者把 BOOL 输出直接交下游，near 标志仅局部。候选 `Abi/GeometryExports.cs:186–220` 多边形取 Alternate，核窄化后有限性，相对阈值按图形范围缩放，有笔改用加宽轮廓与 Winding；成功后写 0/1。

判据：填充与描边分别核阈值附近、非单位矩阵和有效/失败 HRESULT；以预置 BOOL 核错误前后写入，勿把原生下游失败一概当作不写。实际容差与 ABI 待证。

<a id="q17-b10"></a>
## B10 · PathGeometryHitTest（独占）

[签名](../../checklists/m02-composition/methods-q17.md#q17-b10)。原生 `geometry_api.cpp:684–751` 与 B09 共享点窄化、填充/描边分支及直接 BOOL 输出；不同处是最小头长仅断言，路径和填充规则连同非单位矩阵交 PathGeometryData，不从原始多边形数组建图。候选 `Abi/GeometryExports.cs:181–184,191–220` 按调用规则读序列化路径，描边切 Winding；成功才写 BOOL。

判据：用同一带孔路径区分 Alternate/Winding，分别核无笔和带笔、变换后临界命中；路径解析失败与下游失败各核 HRESULT 和旧输出。实际布局、下游失败写入及精度待证。

<a id="q17-b11"></a>
## B11 · PathGeometryHitTestPathGeometry（独占）

[签名](../../checklists/m02-composition/methods-q17.md#q17-b11)。原生 `geometry_api.cpp:754–796` 断言两个最小头长，核路径与输出，分别构造含填充规则和可选非单位矩阵的路径，将输出引用直接交 `GetRelation`，IFC 传播。候选 `Abi/GeometryExports.cs:222–245` 先解析两条路径并生成轮廓，再求交和双向差集；成功按无交集、第一为空差、第二为空差、其余的顺序写 1/2/3/4。判据：分别核分离、双向包含、完全重合、仅接触、部分重叠以及参数错误的 HRESULT、枚举与输出保持；实际枚举 ABI 和原版求值优先级待证。

<a id="q17-b12"></a>
## B12 · GeometryGetArea

[签名](../../checklists/m02-composition/methods-q17.md#q17-b12)。原生 `geometry_api.cpp:809–850` 核路径、输出；最小头长是断言，构造路径时不附矩阵，按是否为空向 `GetArea` 传矩阵，并传容差、相对标志和直接输出引用。候选 `Abi/GeometryExports.cs:102–123` 解析并变换图形；无点或范围小于阈值时成功但不写；其余先按填充规则归并再写面积。判据：带孔图形、非单位矩阵、退化图形及失败分别比较 HRESULT 和预置面积是否改写；原版退化处理不凭候选注释确认，导出和真实面积待证。

<a id="q17-b13"></a>
## B13 · ArcToBezier（独占）

[签名](../../checklists/m02-composition/methods-q17.md#q17-b13)。原生 `geometry_api.cpp:861–919` 返回 void，先将起终点、半径及旋转窄化，再交 ArcToBezier；输出段数断言 −1..4。负数不写点，零写一点，正数写三倍点数，矩阵仅用于输出点。候选 `Abi/GeometryExports.cs:10–29` 显式 Stdcall，检查两个输出指针后初始化段数为 −1，以 double 输入交转换器，直线时用终点，转换结果在矩阵应用前及应用后窄化；内存不足设 −1。判据：分别核退化点、直线、多段圆弧和变换下段数、点数、精度及未写缓冲；原生导出桥与 GpPointR 布局、最大写入和异常实际合同待证。

<a id="q17-reconciliation"></a>
## 局部静态对账

[队列 Q17](../../plans/m02-composition/queue-001.md#L28)、[物理登记 F030](../../inventory/m02-composition/files-001.md#L42)和[方法清单](../../checklists/m02-composition/methods-q17.md)相符。M001–M014 独立签名均勾，B01 对应两个笔辅助，B02–B13 各对应一个定义和同组锚点。PCH、计量宏、回调 typedef 和宏清理不另计；M04/M10 保留引用，物理归属不变。

`core/uce/uce.vcxproj:70` 列入源文件；`core/dll/wpfgfx.def:101–112` 列出 12 个几何桥名，不含两个笔辅助。这是静态项目/导出声明，不是实际产物证明；Win32/x64 生效导出、回调和结构/BOOL 布局、诊断和行为验收继续待证。仅局部对账，正式门未勾，四格 NotRun，Stage3GlobalLocked。
