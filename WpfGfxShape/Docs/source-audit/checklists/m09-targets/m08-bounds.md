# M09／M08：CAdjustBounds 整类（有限静态）

[组内签名](checklist-001.md#m08-bounds-reviewed) · [权威账](index.md#m08-local) · [原队列 G／C5](../../plans/m09-targets/queue-001.md#L26) · [物理键](../../inventory/m09-targets/files-001.md#L36)

<a id="m08-bounds-evidence"></a>
## 整类边界与逐定义证据

原 owner=M09／M08。核 `core/meta/MetaAdjustBounds.h:1–170`：一个类、四个本地显式定义，无本地条件定义、自由函数、嵌套类型、显式模板实例或额外可执行宏定义。未见既有独立 methodId，按 `M08`＋定义起行去重；36–48 的 `MIL_FORCEINLINE` 配对声明、隐式成员和包含者不另计。第 88 行的 `Assert` 不当作独立定义或发布路径错误返回。

- `M08:73` `CAdjustBounds::CAdjustBounds(__deref_opt_inout_ecount(1) CMilRectF const **ppBoundsToAdjust)`（73–96）：外层槽地址为 NULL 则跳过；给出槽时依赖槽内指针指向有效矩形，没有独立的槽内 NULL 分支。输入为空矩形时保留原槽，内部原值用 `sc_rcEmpty`；非空时按值保存原矩形，断言坐标有效，再令槽指向本对象的设备矩形。构造不填充该设备矩形，消费前须先做设备调整。不写入原矩形，不持有其所有权。
- `M08:107` `CAdjustBounds::~CAdjustBounds()`（107–109）：空函数体；类不保存槽地址，不回写原指针。设备矩形地址仅在对象寿命内有效，依赖调用方在作用域内即时消费而不保留该地址；不能等同于原位状态恢复。
- `M08:120` `bool CAdjustBounds::BeginPrimitiveAdjust() const`（120–124）：只返回构造时固定的调整标志，不重读槽、不写出参、也不执行裁剪。
- `M08:135` `void CAdjustBounds::BeginDeviceAdjust(__in_ecount(idx+1) MetaData const *prgMetaData, UINT idx)`（135–166）：以 `idx` 取当前目标的 `rcLocalDeviceRenderBounds`，四边转为 `FLOAT`，先在 meta RT 空间与原矩形相交；每个设备都从 `m_boundsOrig` 重算，不累积前次偏移。交集非空才对两条横坐标减 offset.x、两条纵坐标减 offset.y，进入内部 RT 空间；相离或仅触边得到规范空矩形且不平移。本方法没有数组范围检查、失败返回或平移后的二次裁剪，依赖调用方提供有效索引和元数据。

## 直接支持边与不合批依据（保留原归属）

- `common/shared/MILRect.h:255–295,486–489,675–707`：`HasValidValues` 以坐标自比较排除 NaN，不是有限性检查；`IsEmpty` 使用 `right <= left || bottom <= top`，不是通用非有限输入归一化。`Intersect` 原位收紧四边并把空交集置为四边全零，因此不将触边或不相交结果再减偏移。
- `core/meta/metaiterator.cpp:46–59,148,188–207,220–265`（M09／M12a）：构造成员时透传 bounds 槽，不以 `fUseRTOffset` 禁用 bounds；迭代准备读取布尔值，设备准备按该值分派。调用方提供已启用目标索引；变换在 bounds 前，clip／bitmap 在其后，有关步骤成功后才交付子目标。bounds 本身没有 HRESULT 或反向回滚。
- `core/meta/metart.cpp:469–505,983–1021,1170–1205`（M09／M13a）：`Begin3D`、`DrawGlyphs`、`BeginLayer` 借出本地指针槽，成功完成设备准备后在迭代器作用域内按值／引用消费矩形。`DrawGlyphs` 另将当前 bounds 写入 `pars.rcBounds.Device()`，在共享清理路径恢复 `PageInPixels()` 原值；此恢复属于调用方，不是 bounds 析构职责。此链不证明下游可长期保留地址。
- 邻近候选实核：`core/meta/metaadjustobject.h:34–64,91–94,107–128,141–154`（M09／M09）是 CRTP 恢复协议，成功且需调整时置结束标志，与本类的本地矩形替换不同。`core/meta/metaadjusttransforms.h:37–57,71–103`（M09／M10）中的 `PVariantInMultiOutSpaceMatrix` 只是矩阵指针适配，`CAdjustTransform` 则走该 CRTP 恢复协议。都不是同一合同的轻量 bounds 辅助类；本轮不合批、不计其定义。

<a id="m08-ne01"></a>
## C5 生产映射及兼容验收待证（owner=M09／M08）

在 `WpfGfxShape/Code/WpfGfxShape` 有界搜索 `rcLocalDeviceRenderBounds`、`CAdjustBounds`、`ProductionBegin3D`、`ProductionBeginLayer` 未命中；核读 `Core/Direct3D9SurfaceRenderTarget.cs:3234–3251` 的 `ProductionDrawGlyphs`，证明单目标 glyph run 验证与 bounds 相交早退，不能证明 meta 多目标的逐设备裁剪、偏移及清理等价。`mapping=NeedsEvidence`；同名未命中不判缺实现。

后续先确认实际生产入口、分派及有效配置，再核空输入保留、无重叠和触边的规范空值、非空交集的裁剪后偏移、多个启用目标各从原值重算、索引与元数据来源以及正常或提前退出后的矩形寿命和 glyph 参数复原；另核边界与非有限坐标的输入合同及双架构行为。上述是验收判据，不是运行结果。组及三个子门、G／M09／全局正式门保持未勾；`Confirmed`／`NotImplemented` 不增，四格 `NotRun`，`Stage3=GlobalLocked`。
