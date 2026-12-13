# M09／M10：CAdjustTransform 整类与输入指针适配（有限静态）

[组内签名](checklist-001.md#m10-adjust-transforms-reviewed) · [权威账](index.md#m10-local) · [原队列 G／C5](../../plans/m09-targets/queue-001.md#L28) · [物理键](../../inventory/m09-targets/files-001.md#L38)

<a id="m10-adjust-transforms-evidence"></a>
## 整类范围与逐定义证据

原 owner=M09／M10，核 `core/meta/metaadjusttransforms.h:1–238`：两个具名类，主类七个显式定义（其中两个仅 `#if DBG`），轻量适配类两个类内显式定义（其中一个成员模板）。未见既有独立 methodId，按 `M10`＋定义起行去重。74–87、97–98 的配对声明、模板实例化使用、隐式成员和包含者不另计；文件无本地自由函数、嵌套类型、显式实例化或本地可执行宏定义。

- `M10:115` `CAdjustTransform::CAdjustTransform(__in_ecount_opt(1) PVariantInMultiOutSpaceMatrix pTransform)`（115–120）：只把适配结果存入常量指针成员；允许 NULL，借用可写矩阵，不复制矩阵、不转移所有权、不获取引用。开始调整时才保存平移量。
- `M10:131` `CAdjustTransform::~CAdjustTransform()`（131–134）：调用基类 `EndPrimitiveAdjust()`；只有已置待恢复标志才走恢复钩子，随后基类析构检查该标志已清。与作用域退出绑定，不释放借入矩阵。
- `M10:145` `HRESULT CAdjustTransform::BeginPrimitiveAdjustInternal(__out_ecount(1) bool * const pfRequiresAdjustment)`（145–164）：非 NULL 时先保存 `Dx/Dy`，再将诊断输出空间从 `PageInPixels` 切到 `Device`，并置出参为真；NULL 时置假，不读矩阵、不切空间。两路均返回 `S_OK`，依赖有效出参及正确的进入空间；此时尚未应用设备偏移。
- `M10:176` `HRESULT CAdjustTransform::BeginDeviceAdjustInternal(__in_ecount(idx+1) MetaData const *prgMetaData, UINT idx)`（176–185）：将 `_41/_42` 分别写为保存的 `Dx/Dy` 减当前设备 `ptInternalRTOffset.x/y`。只调整既有变换的输出平移分量，不做通用矩阵乘法、不在输入空间预平移、不改其它元素；每个设备从原平移重算，不叠加前一目标偏移，零偏移仍走同一公式。仅返回 `S_OK`；本层不检查空指针、索引、有限性或范围，也无钳位。依赖成功开始、启用目标、有效元数据及借入对象仍存活，不据此断言下游对 NaN、无穷或舍入的行为。
- `M10:196` `void CAdjustTransform::EndPrimitiveAdjustInternal()`（196–201）：直接写回保存的 `Dx/Dy`，不是加回最后一个偏移；再把诊断输出空间从 `Device` 切回 `PageInPixels`。未保存或恢复矩阵其它分量，不是全矩阵回滚；是否执行由基类协议控制。
- `M10:213` `void CAdjustTransform::DbgSaveState()`（213–217，`#if DBG`）：仅保存此时的 `Dx/Dy` 供诊断，不替换用于恢复的原值；基类在成功且需调整的 primitive 准备后、每次成功的设备调整后调度。
- `M10:228` `void CAdjustTransform::DbgCheckState()`（228–233，`#if DBG`）：在后续设备调整及结束前由基类调度，逐分量按位断言当前值等于诊断快照；`common/shared/real.h:1520–1523` 比较浮点位模式，不是有限性判断或数值容差检查。仅检查平移，不提供发布态校验、并发保护或 HRESULT。

<a id="m10-matrix-pointer-adapter-evidence"></a>
## 同批轻量适配：同一矩阵借用入口，独立签名

`PVariantInMultiOutSpaceMatrix` 是主类构造函数的参数类型，转换结果就是主类借用并原位调整的矩阵指针。此前只有支持边引用，未结转；限这两个定义同批、保留原 M09／M10。适配器不承担平移、空间切换或恢复协议。

- `M10:41` `template<typename AnyCoordSpace> PVariantInMultiOutSpaceMatrix::PVariantInMultiOutSpaceMatrix(CMultiOutSpaceMatrix<AnyCoordSpace> *pGenericMultiOutSpaceMatrix)`（40–48）：编译期检查两种特化的 `sizeof` 相等，以 `reinterpret_cast` 保存同一地址（NULL 保持为空）；不读写矩阵，不复制，不取得所有权。尺寸相等不单独证明跨配置的完整布局或 ABI 等价。
- `M10:50` `PVariantInMultiOutSpaceMatrix::operator CMultiOutSpaceMatrix<CoordinateSpace::Variant> * () const`（50–53）：原样返回保存的可写指针；没有校验或寿命延长。

## 直接支持边（只回链，不重计）

- `core/common/BaseMatrix.h:159–173` 的访问器只触及 `_41/_42`；`core/common/MultiOutSpaceMatrix.h:97–115,221–225` 的 Variant 引用适配不复制矩阵，`DbgChangeToSpace` 断言旧输出标签并在 `WHEN_DBG_ANALYSIS` 下写新标签，不做数值变换。`shared/inc/AvalonDebugP.h:19–41` 表明该标签条件是 `ANALYSIS || DBG`，不等同于本类快照的 `#if DBG`。`core/meta/metart.h:35–41` 提供每设备 `POINT` 偏移。
- [M09／M09 基类](m09-adjust-object.md#m09-adjust-object-evidence)管理待恢复标志和诊断顺序。`core/meta/metaiterator.cpp:34–98,111–119,132–175,188–207,220–265`（M09／M12a）：启用偏移时优先显式矩阵，否则取 3D 的 `ViewportProjectionModifier3D` 或 2D 的 `WorldToDevice`；无矩阵则不调整。偏移禁用时不写数值，`DBG_ANALYSIS` 另经迭代器构析标记／恢复输出空间。变换先于 bounds、clip、bitmap；设备准备成功后才交付子目标。已有恢复义务时，后续准备或绘制的 HRESULT 提前退出依靠成员析构恢复，不是失败点即时回滚。
- `core/meta/metart.cpp:975–1021,1135–1205`（M09／M13a）：`DrawGlyphs` 借用上下文矩阵；`BeginLayer` 在有几何 mask 且启用偏移时，把给定矩阵复制至局部变量，未给矩阵则用局部单位矩阵，准备后传给子目标。两条路径均在栈上迭代器作用域内消费；退出后恢复借入平移，不把该合同扩展到下游保留指针或任意异常。M06／M07／M08 已审定义和 M12／M13 消费者均不合批。

<a id="m10-ne01"></a>
## C5 生产映射及兼容验收待证（owner=M09／M10）

在 `WpfGfxShape/Code/WpfGfxShape` 有界搜索 `CAdjustTransform|PVariantInMultiOutSpaceMatrix|ptInternalRTOffset` 未命中。`Core/Direct3D9SurfaceRenderTarget.cs:3234–3251` 的 `ProductionDrawGlyphs` 仅给出单目标验证和 bounds 早退证据，不能证明生产路径会选择并借用同一矩阵、按每个启用目标重算平移且退出时恢复。`mapping=NeedsEvidence`，不据未命中判缺实现。

后续确认生产入口、实际分派与有效配置，再核空矩阵、禁用／零偏移、显式矩阵及 2D／3D 选择、非单位矩阵的输出平移顺序、多个启用目标重算、非有限输入和舍入的调用端约束，以及成功／提前退出时的矩阵寿命与恢复。区分 `DBG` 快照与 `DBG_ANALYSIS` 标签并核双架构行为。以上是待证判据，不是运行结果；组及三个子门、G／M09／全局正式门不动，`Confirmed`／`NotImplemented` 不增，四格 `NotRun`，`Stage3=GlobalLocked`。
