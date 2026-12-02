# M03/S/Q17 当前值工具证据账

[签名、支持与待证](../../checklists/m03-resources/methods-q17.md) · [原队列](../../plans/m03-resources/queue-001.md#L27) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。Owner M03/S/Q17。

<a id="q17-b01"></a>
## B01 — 类型检查及借用转换（独占）

F033:M001（26–55）先将有效输出槽清空；空资源 S_OK/NULL，非空先虚调 IsOfType，拒绝返回 E_INVALIDARG 并保留空槽；接受后经 DYNCAST 借出，不 AddRef、不分配、不加锁或接触设备。调用方须保证模板类型与请求标签契合；注解允许输出值为空，不等于可传空输出槽。F033:98–102 是直接消费者。候选 `GeneratedTransformResources.cs:129–144` 区分零句柄并按谓词核实际标签，但没有此原生模板/ABI。验收核空、实际基类型请求、错类型及借用寿命；真实契合与映射待证。静态 Reviewed。

<a id="q17-b02"></a>
## B02 — 基础值及动画覆盖（独占）

F033:M002（76–114）先将基础值写到调用者输出，再经 B01 取类型化借址；错类型返回 E_INVALIDARG，但输出已是基础值；无动画保留基础值，有动画立即复制 `GetValue()` 的内容。无自动引用持有、锁或设备，不把模板类型假设当动态校验。五内联 wrapper 是直接消费者；候选 `GeneratedVisualTargetResources.cs:113–124` 的属性回退及依赖校验分开，未证相同失败时输出槽。验收核错类型保留基值、空/有效动画及取值期限。静态 Reviewed，ABI/消费待证。

<a id="q17-b03"></a>
## B03 — 五个具体值包装（5 方法）

F033:M003–M007 各直接返回 B02，分别绑定 double/CMilSlaveDouble/TYPE_DOUBLERESOURCE，点/CMilSlavePoint/TYPE_POINTRESOURCE，矩形/CMilSlaveRect/TYPE_RECTRESOURCE，色/CMilSlaveColor/TYPE_COLORRESOURCE，尺寸/CMilSlaveSize/TYPE_SIZERESOURCE。颜色的输入是具体动画类，输出标记 opt 仍由 B02 无条件解引用，不是可空槽。五体不额外持有、分配、锁或直接设备操作；错动态类型仍保留基值并传播错误。points/radii/rect 消费在 F032:152–162,219–239,290–308；候选五类资源标签只作相邻入口，非模板实例证明。核五标签及空/有效/错误取值，保持实际绑定与 ABI 待证。静态 Reviewed。

<a id="q17-b04"></a>
## B04 — 矩阵与形状借用（2 方法）

F032:M001/M002（25–51、61–84）先清有效输出槽；NULL 输入 S_OK/NULL，非空经 IFC 转调查询。`transform.cpp:34–57` 成功借内嵌矩阵、失败仍空；`geometry.cpp:85–107` 借缓存形状，成功仍可为空（[Q16 B04](q16-combined-geometry.md#q16-b04) 的循环语义）。都不 AddRef、无本地锁或设备操作；组合几何 F030:72–100 消费两种输出。候选 `GeneratedGeometryBounds.cs:103–129` 解析变换再算范围，不证明原缓存指针 ABI。核空、失败、成功空形状及借用期限；静态 Reviewed，消费和 ABI 待证。

<a id="q17-b05"></a>
## B05 — 位图来源与引用（独占）

F032:M003（96–117）预清有效槽，空源 S_OK/NULL，其余虚调 GetBitmapSource 并传播 HRESULT，不在本体检查标签或另加引用。具体位图的拥有引用见 [Q06 B06](q06-bitmap-resource.md#q06-b06)，不能把所有虚实现当同一失败输出。候选 `GeneratedVisualRenderer.cs:924–926` 按类型获取位图，具体槽 AddRef 见 Q06；没有原 out ABI 证明。核空源、各具体源、下游失败及释放期限。本体无锁或直接设备动作；静态 Reviewed。

<a id="q17-b06"></a>
## B06 — 线段当前值（独占）

F032:M004（129–175）依序解析两个端点及各自可空动画，任一 IFC 失败不会调用 Set；成功才将四分量降为 FLOAT 写入原线，不校验有限或去退化。借用全部参数，不持有新引用、锁或直接设备动作。`linegeometry.cpp:69` 为原消费。候选 C2 线段资源是数据/冻结入口，不证相同的原线对象改写；核无/单/双动画、坏第二端点不发布以及精度，实际映射待证。静态 Reviewed。

<a id="q17-b07"></a>
## B07 — 矩形及圆角当前值（独占）

F032:M005（186–247）先解析矩形，成功随即降精度写矩形输出；再解析两个半径，只有两路都成功才写两半径。故半径失败保留矩形新值及原半径槽，不是原子更新。没有钳半径、HRESULT 由 IFC 传播，不持有引用、无本地锁或设备动作。原 `rectanglegeometry.cpp:75` 消费；候选 C2 矩形状态不证同一多输出。核坏矩形、第一/第二半径失效、负值/浮点和实际消费。静态 Reviewed。

<a id="q17-b08"></a>
## B08 — 椭圆当前值（独占）

F032:M006（259–323）断言有效且空形状；依序解析中心、两半径，任何取值失败都未调用 AddEllipse，全部成功才降至 REAL 以 CR_Parameters 追加，传播底层 HRESULT，不保证底层失败后回滚。无引用拥有、本地锁或设备行为。原 `ellipsegeometry.cpp:71` 消费；候选 C2 具体几何状态不证相同追加与失败边。核空形状前提、动画错类型、半径/精度及追加失败。静态 Reviewed。

<a id="q17-s01"></a>
## S01 — F032 PCH 与分隔

F032:1–24,52–60,85–95,118–128,176–185,248–258,324–326 为 PCH、注释和空白；`resources.vcxproj:70` 登记编译。其余六体归 B04–B08，无局部计量/函数宏注册或条件定义。输入输出约定见各批；注释中 bitmap 类型限定不能替代虚调用实证。实际构建包含仍待证。

<a id="q17-s02"></a>
## S02 — F033 声明与模板支持

F033:1–25,56–75,115–175,192,209,226,245,262–263 为注释、分隔及配对声明；`resources.h:61` 包含。六外置声明回 F032；GetValue 模板约束及避免宏包裹模板逗号只解释源码设计，不计定义。B01/B02 为两模板定义，五包装独立，实例与 typedef 仅引用；候选值资源为不同类型合同。实际包含、实例发射及 ABI 待证。

<a id="q17-reconciliation"></a>
## 组末局部双向对账

[物理 F032/F033](../../inventory/m03-resources/files-001.md#L43) ↔ [原队列](../../plans/m03-resources/queue-001.md#L27) ↔ [任务](../../checklists/m03-resources/checklist-001.md#q17-expansion) ↔ [签名/支持及待证](../../checklists/m03-resources/methods-q17.md)。F032 六定义和 S01 分隔覆盖全段，F033 两模板、五包装及 S02 配对声明覆盖全段。13 键均有独立勾证，两支持交付，无重复或未分派本地路径。实例和候选不重计；正式映射、ABI 与输出行为仍待证，转 Q18。
