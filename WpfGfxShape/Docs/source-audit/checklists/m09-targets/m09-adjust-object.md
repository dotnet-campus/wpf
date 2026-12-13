# M09／M09：CAdjustObject 整类（有限静态）

[组内签名](checklist-001.md#m09-adjust-object-reviewed) · [权威账](index.md#m09-local) · [原队列 G／C5](../../plans/m09-targets/queue-001.md#L27) · [物理键](../../inventory/m09-targets/files-001.md#L37)

<a id="m09-adjust-object-evidence"></a>
## 整类边界与逐定义证据

原 owner=M09／M09。核 `core/meta/metaadjustobject.h:1–227`：一个 CRTP 类模板，八个本地显式定义（一个类内、七个类外；[历史计数对账](module-reconciliation.md#第二层历史计数差异与当前有限账)），无本地显式实例化、自由函数、嵌套类型或新增可执行宏定义。未见已分配的独立 methodId，按 `M09`＋定义起行去重；38–54、60 的 `MIL_FORCEINLINE` 配对声明、模板头、隐式成员及包含或实例化使用不另计。两个诊断包装定义始终存在，只有函数体内调用受 `#if DBG` 控制。

- `M09:56` `bool CAdjustObject<TAdjustor>::GetEndPrimitiveNeeded() const`（56–57，类内）：只读返回待恢复标志，不调用派生类，不表示已完成任何一次设备调整。`core/meta` 中该名称只命中定义，不由此断言全仓无消费者。
- `M09:76` `CAdjustObject<TAdjustor>::CAdjustObject()`（76–79）：将待恢复标志初始化为 `FALSE`；基类仅存该布尔值，不获取资源或保存待调整值。
- `M09:91` `CAdjustObject<TAdjustor>::~CAdjustObject()`（91–94）：仅 `Assert(!m_fEndPrimitiveNeeded)`，不调用恢复钩子、不释放派生资源；派生对象须在基类析构前完成结束协议。
- `M09:107` `HRESULT CAdjustObject<TAdjustor>::BeginPrimitiveAdjust(__out_ecount(1) bool *pfRequiresAdjustment)`（107–128）：向下静态转换并调用派生的 `BeginPrimitiveAdjustInternal`；失败经 `IFC` 跳到 `Cleanup`，本层不读出参、不保存快照、不改标志。成功后读取调用方提供的有效出参；为真则先保存诊断态再置 `TRUE`，为假不写标志（不是清零）。本层不初始化出参、不负责撤销派生准备副作用，也没有重入保护；不将未结束时重复 Begin 当作受支持的状态迁移。
- `M09:141` `HRESULT CAdjustObject<TAdjustor>::BeginDeviceAdjust(__in_ecount(idx+1) MetaData *prgMetaData, UINT idx)`（141–160）：待恢复状态仅作断言，不是运行时失败分支；先查诊断态，再原样将数组和索引传给派生设备钩子，成功才更新诊断快照。对已开始的 primitive，多次设备调整共享同一恢复义务；失败跳过快照更新，标志不变，不即时回滚、不保证失败钩子未改状态。数组、索引合法性由调用方及派生合同保证。
- `M09:172` `void CAdjustObject<TAdjustor>::EndPrimitiveAdjust()`（172–184）：无待恢复义务时不做事；否则先查诊断态，再调用派生恢复钩子，正常返回后清标志。正常结束后重复调用不再恢复；实际资源释放、原值复原及其先决条件由派生合同决定。
- `M09:196` `void CAdjustObject<TAdjustor>::DbgSaveState()`（196–203）：`DBG` 时向下静态分派至派生同名保存钩子，其他配置函数体为空。诊断快照不是本基类持有的可恢复资源。
- `M09:215` `void CAdjustObject<TAdjustor>::DbgCheckState()`（215–222）：`DBG` 时向下静态分派至派生同名检查钩子，其他配置函数体为空；没有 HRESULT、发布态验证或同步保证。

## 直接支持边（保留原归属，不合批）

- `shared/util/UtilLib/instrumentationapi.h:242–243,692–707` 只支持 `IFC` 的失败跳转和 `RRETURN` 的检测式返回边界；不将二者算成 M09 定义，也不把 HRESULT 跳转当作 C++ 异常或已确认有效预处理配置。
- `core/meta/metaadjustaliasedclip.h:33,96–99`（M09／M06）、`metaadjustbitmapsource.h:34,97–102`（M09／M07）、`metaadjusttransforms.h:71–103,131–134`（M09／M10）是本 `core/meta` 搜索窗口的三个派生类型；派生析构调用 `EndPrimitiveAdjust`。clip 复原借用的对象值，bitmap 则恢复槽并移交保存的引用（见 [M06](m06-aliased-clip.md#m06-aliased-clip-evidence)、[M07](m07-bitmap-source.md#m07-bitmap-source-evidence)）。这些是基类协议的直接证据，不重计既有定义，不将矩阵变换的具体空间合同并入本批。
- `core/meta/metaiterator.cpp:46–59,88–90,111–119,132–175,188–207,220–265`（M09／M12a）：调整器为迭代器成员；准备成功而不需调整即清对应分派指针，后续只对活动调整器下发设备调用，相关步骤成功后才写出子目标。设备或后续准备失败不会在基类内立即恢复；已置标志的成员在迭代器离开作用域时经派生析构恢复。具体例见 M09／M13a `metart.cpp:614–662` 的栈上 `DrawBitmap` 迭代器；不推广为任意下游路径、任意异常或并发保证。
- M09／M10 的轻量 `PVariantInMultiOutSpaceMatrix`（`metaadjusttransforms.h:37–57`）只持有并转换矩阵指针，不承担 Begin／End 或诊断合同；与其矩阵消费者留原组。M08 bounds 以对象内矩形替换而非该 CRTP 恢复协议，已交付不重审。本轮只结转 M09／M09。

<a id="m09-ne01"></a>
## C5 生产映射及兼容验收待证（owner=M09／M09）

在 `WpfGfxShape/Code/WpfGfxShape` 有界搜索 `CAdjustObject|GetEndPrimitiveNeeded|BeginPrimitiveAdjust|EndPrimitiveAdjust` 未命中。[C5](../../plans/m09-targets/mapping.md#L16) 的 C0／C1 仍仅为裁剪、变换和位图消费的搜索入口；既有单目标消费证据不等于生产路径具备跨设备的待恢复义务、快照调度和退出恢复。`mapping=NeedsEvidence`，不凭同名未命中判缺实现。

恢复取证时先确认实际生产入口、分派及有效配置，再核无需调整不写状态、成功置恢复义务、连续设备调用、正常退出只恢复一次、借用寿命及派生所有权；补核准备或设备失败后出参与此前已激活调整器的恢复、诊断快照顺序和 DBG／非 DBG 双架构行为。上述是判据，不是运行结果。组及三个子门、G／M09／全局正式门不动；`Confirmed`／`NotImplemented` 不增，四格 `NotRun`，`Stage3=GlobalLocked`。
