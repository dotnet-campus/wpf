# M08 H21 — 延迟计算边界

<a id="h21-delay-computed-bounds-review"></a>
[物理归属](../../inventory/m08-device/files-001.md#L37) · [队列 H21／P／C5](../../plans/m08-device/queue-001.md#L24) · [组清单](checklist-001.md#h21-task) · [权威账](index.md#h21-delay-computed-bounds-local)

## 整类签名账与类内证据

`H21` = `core/hw/DelayComputedBounds.h`，相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，全文 1–108。轻量模板整类合批，三个原生显式定义均在此头；行号为本次快照的定义起点。`DBG_ANALYSIS` 影响构造、设置以及调试字段，记录于同一源定义，不以分支或模板实例重复计入局部数；正式条件与实例账待证。隐式成员、字段、宏、模板声明和被调用方法不加键。

- [x] **H21:38** · `CDelayComputedBounds<ResultCoordSpace>::CDelayComputedBounds()`（38–43）。自有构造体只在 `DBG_ANALYSIS` 下把初始化标志置假；未设矩阵指针和计算标志，也未建立可查询的边界。不能把默认构造描述为返回空边界的状态。
- [x] **H21:46** · `template <typename GivenCoordSpace> void CDelayComputedBounds<ResultCoordSpace>::SetBoundsRectAndInverseTransform(CRectF<GivenCoordSpace> const &, CMatrix<ResultCoordSpace, GivenCoordSpace> const *)`（45–58）。编译期断言给定空间 ID 不为 `Invalid`。复制边界的 Variant 表示；保存指向 Result→Given 矩阵的 Variant 输出空间视图，不复制矩阵或取得所有权。计算标志复位为假；调试标志置真。没有求逆、没有空矩形特判，也不写旧缓存值；失效由标志表示。传入矩阵是单对象指针合同，类内没有空指针兜底。
- [x] **H21:60** · `bool CDelayComputedBounds<ResultCoordSpace>::GetBounds(CRectF<ResultCoordSpace> &) const`（60–94）。入口有调试断言。冷路径读取借用矩阵的线性四项及平移，构造 Given→Result 逆矩阵；仅求逆成功才变换矩形并置缓存标志。求逆失败返回 `false`、不覆盖调用者输出、不记忆失败，下一次读取仍可重试。成功与热缓存均复制缓存到输出并返回 `true`；命中时不重读矩阵，重新设置才显式失效。`const` 查询通过 `mutable` 字段更新缓存，无类内同步；不从签名推定跨线程或调用方寿命保证。

## 求逆、空输入和直接调用边（不加键）

- **表示和所有权。** `core/common/Rect.h:313–319`、`matrix.h:306–312` 都返回原对象的重解释引用，并静态检查空间 ID 与大小；不是几何数值变换。H21 对矩形赋值，对矩阵却取该引用的地址。`core/hw/HwBrushContext.cpp:29–81,95–146` 两个设置入口都将 `BaseSampling` 或 `Device` 边界与对应的 `RealizationSampling`→给定空间矩阵配对，传给 H21 的指针指向调用方提供的矩阵输出对象的成员。这里确认配对和借用，不证明全链寿命。
- **求逆与空矩形。** `core/common/matrix3x2.h:53–69` 选中六参数布尔重载；只在行列式为零或其倒数非有限时失败，不用 `IsDegenerated` 的 epsilon 条件。`matrix3x2.cpp:28–42,63–106` 对四角做仿射变换，再用比较取轴对齐外包框。H21 不查 `IsEmpty`，助手也不跳过空／退化矩形。普通有限且可逆时，点形输入仍给点形结果；零宽但有高度的线经混合两轴的变换后，外包框可同时有宽和高。`true` 表示结果已算出而不是结果非空；空矩形、求逆失败和未设置是三件事。
- **消费者。** `core/hw/hwbitmapcolorsource.cpp:620–639,920–924` 的最小包围范围计算以成功标志门控，失败不进入边界裁取，也不修改传入的 `rcMinBounds`；818–823、907–913 所示空跨度保留是下游决策，不是 H21 的判空。另一个 3D 源裁剪调用点（376–406）没有显式分支检查 `GetBounds` 返回值；仅记录接缝，尚未证明它在该路径上的成功前置或实际影响，不据此立问题单。

## 候选逐键映射与待证

`WpfGfxShape/Code/WpfGfxShape/Core/Direct3D9DelayedBounds.cs:1–49` 全文核读：`38` 对应隐式默认构造及零／假初态（7–11），`46` 对应设置（13–21），`60` 对应 `TryGetBounds`（23–48）。候选保存矩阵值而非借用引用；同样延迟求逆、四角外包、成功缓存、重新设置时失效，没有空矩形短路。候选未设置时写默认输出并返回 `false`；已设置且求逆失败时仍把缓存字段写给 `out`（可能是先前成功结果），原生失败则保持调用者输出不变。它使用 `Matrix3x2.Invert` 和 `MathF.Min/Max`，本批不推定与原生失败阈值或特殊浮点比较等价。

`Direct3D9BitmapMinimumRealizationBounds.cs:17–31` 的直接适配在失败时不消费 `out` 值，只证明这一源码接缝。现有 `WpfGfxShape/Tests/WpfGfxShape.Tests/Direct3D9DelayedBoundsTests.cs:9–94` 有未设置、不可逆、逆变换、四角、重置和最小实现边界接线用例定义，只读、未运行；未拿它证明原版或生产绑定。

三键均为 `source=SourceLocated`、`mapping=CandidateMapped`（仅源码位置）、`review=Reviewed`（有限静态）、`finding=NeedsEvidence`、`execution-x86/x64=NotRun`。H21 普通显式差集 `∅`。**仍归 M08/H21**：有效 `DBG_ANALYSIS`／断言配置及正式实例去重；核实矩阵生产绑定、借用期内是否有更新、失败输出是否被实际消费，以及空／退化边界和数值合同的双架构同输入验收。以上是源码差异和待证，不是已确认问题、缺实现或等价结论；原版／候选 × x86／x64 四格均 `NotRun`。
