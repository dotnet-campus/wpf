# M08 H22／A／C9：普通 GPU marker 包装（有限静态）

<a id="h22-gpu-marker-review"></a>

[物理归属](../../inventory/m08-device/files-001.md#L38-L39) · [队列](../../plans/m08-device/queue-001.md#L25) · [组清单](checklist-001.md#h22-task) · [权威账](index.md#h22-gpu-marker-local)。只审 `CGPUMarker` 自有正常诊断接口；不扩展到呈现、设备失效或设备级队列策略。五条外联声明与定义配对，唯一内联访问器单列。

## 进入、复用与退出（五键）

- [x] [H22a:33–39][ctor] `CGPUMarker(IDirect3DQuery9 *pQuery, ULONGLONG ullMarkerId)`（H22b:28–31）：保存传入查询指针，不 `AddRef`，随后调用 `Reset`。结合析构，这是对传入查询引用的持有交接，不是查询创建或额外引用。
- [x] [H22a:50–53][dtor] `~CGPUMarker()`（H22b:33）：对持有槽调用 `ReleaseInterface`；不以已提交或已完成为条件，不等待 GPU。
- [x] [H22a:67–72][reset] `void Reset(ULONGLONG ullMarkerId)`（H22b:35）：清 `issued` 和 `consumed`，替换 ID，保留同一查询；不发出查询，也不证明 GPU 进度。真实签名为 `void`。
- [x] [H22a:86–100][insert] `HRESULT InsertIntoCommandStream()`（H22b:37）：无查询返回 `E_FAIL`；否则 `Issue(D3DISSUE_END)`，仅非失败路径写 `issued=TRUE`。失败未清既有对象状态；`RRETURN` 保留 HRESULT，区别于设备层归一。
- [x] [H22b:44][id] `ULONGLONG GetId() const`：按值读取当前 ID，不查询、不改状态。

## 查询与完成缓存（一键）

- [x] [H22a:114–141][status] `HRESULT CheckStatus(BOOL fFlush, bool *pfConsumed)`（H22b:39–42）：先将出参置 `false`。未提交不发查询，返回 `S_OK`；已缓存完成直接输出 `true`，不再查询。仅已提交且未缓存时调用 `GetData(NULL, 0, fFlush ? D3DGETDATA_FLUSH : 0)`。恰为 `S_OK` 才缓存完成；`S_FALSE` 转 `S_OK` 但出参仍为 `false`，下次可再查；失败保持未完成并返回该 HRESULT，不做设备失效归一。其他非负值不标完成、不由本体归一；`RRETURN` 有诊断检查，返回值仍取传入 HRESULT。

## 交接与待证

- [H02 B31](checklist-001.md#h02-b31) 复用 EVENT 查询的创建、free 对象复用、交给 active 或局部销毁的既有证据。只确认 H22 接管已交入的引用；查询创建成功但包装未构造的归还责任保留 B31 的 E1 待证。[H02 B32](checklist-001.md#h02-b32) 只回链接收状态和读取 ID 的直接边；调用方将部分失败视为已消费不等于 H22 缓存完成。B31/B32 均不重计，不展开。
- [包含及计量边][header]：H22a:21–22 PCH 与 `MtDefine`，H22b:21、26 计量声明和分配宏，字段、配对声明及隐式成员不拆方法键。两文件无本地显式条件编译分支，不等于生产配置已绑定。[H23:78、82][aggregate] 仅为 marker 头先于设备头可见的直接边；H23 聚合范围与 [H24:6–11][resource] RC 资源包含均属 CA，不是 H22 的 C9 对象合同，不合批、不结转。
- [C9 托管候选][candidate] 在构造、重置、提交、完成缓存和释放上有静态对应；构造判空及已释放检查是候选显式行为，且候选 `CheckStatus` 对未标完成的其他非负结果最终返回 `0`，不能直接判 HRESULT 等价。待核实际 EVENT 查询绑定、未提交与缓存旁路、是否发出 flush、查询引用归还及候选行为；仅为静态待证，不作运行结论。

**计数与门。** H22a 五键 `{33,50,67,86,114}`，H22b 一键 `{44}`；已定位普通显式差集为零。H22 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；C9 正式映射、有效配置、生产绑定及双架构验收 `NeedsEvidence`。正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/gpumarker.cpp#L33-L39
[dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/gpumarker.cpp#L50-L53
[reset]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/gpumarker.cpp#L67-L72
[insert]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/gpumarker.cpp#L86-L100
[status]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/gpumarker.cpp#L114-L141
[id]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/gpumarker.h#L44
[header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/gpumarker.h#L21-L51
[aggregate]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.h#L78-L83
[resource]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.rc#L6-L11
[candidate]: ../../../Code/WpfGfxShape/Core/Direct3D9GpuMarker.cs#L91-L166
