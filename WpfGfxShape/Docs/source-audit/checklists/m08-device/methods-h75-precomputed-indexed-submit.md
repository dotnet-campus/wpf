# H75 预计算索引三角形的传输与提交

<a id="h75-precomputed-indexed-submit-review"></a>

[组任务](checklist-004.md#h75-task) · [物理键](../../inventory/m08-device/files-002.md#L74-L75) · [权威账](index.md#h75-precomputed-indexed-submit-local) · [串行索引](../../reviews/m01-av/index.md#m08-h75-precomputed-indexed-submit-next)。本包止于预计算输入登记、索引转换、已绑定提交及其返回，不展开设备、普通批、分格或外部生产者。

- [x] `HRESULT CHwTVertexBuffer<TVertex>::Builder::AddIndexedVertices(UINT, const void *, UINT, MilVertexFormat, UINT, const UINT *)` — [H75a 1423–1452][register]。构建器输入掩码与指定掩码有交集、调用格式恰为 `XYZ|Diffuse|UV2`、步长等于 `sizeof(TVertex)`，均是断言。直接覆盖两组借用指针与计数，不复制、不取得所有权、不逐项检查，返回 `S_OK`。经已审 [FlushInternal](methods-h75-vertex-buffer-flush.md#h75-vertex-buffer-flush-review) 以顶点指针非空选路；调用方须使数据存活至实际读取。
- [x] `void CHwVertexBuffer::Builder::TransferUIntIndicesAsWords(const UINT *, WORD *, UINT)` — [H75a 482–514][indices]。正计数及缓冲范围为签名合同；目标至少对齐到 `WORD` 由断言表达。地址只对齐到双字节时先写首项，之后按双项合成 `DWORD`，奇数尾项另写；正常目标布局中保持次序、仅保留各 `UINT` 的低 16 位，不重定位、不验证索引域、不返回 HRESULT。
- [x] `HRESULT CHwTVertexBuffer<TVertex>::Builder::RenderPrecomputedIndexedTriangles(UINT, const TVertex *, UINT, const UINT *)` — [H75a 966–1057][submit]。签名限定顶点数 `1..SHORT_MAX`、索引数 `1..UINT_MAX`。借设备的 VB/IB，先锁 VB（按 `TVertex` 步长），再锁 IB；两锁成功后先[异址属性转换](methods-h75-vertex-attribute-transfer.md#h75-vertex-attribute-transfer-review)（位置变换 `true`），再写全部索引。顺序为解锁 VB、解锁 IB、绑定流、绑定索引、绘制；绘制参数是 `(uStartVertex, 0, cVertices, uStartIndex, cIndices / 3)`，两个起点取自锁定输出，不在此补查三的倍数。没有本地 UP 回退，也没有回滚已设置的绑定。

**失败出口的静态差异。** `IFC` 在失败处转 `Cleanup`，锁标记仅在正常解锁成功后清除，清理结果不替换原 `hr`。[L1045–1057][cleanup] 的两个条件分支都调用 **VB** 的 `Unlock(cVertices)`，包括 `fIndexBufferLocked` 分支，并非 IB 解锁。只记录字面行为；不推定底层锁状态或生产影响。设备提交及状态合同只回链 [H02 B17](checklist-001.md#h02-b17)、[H57](methods-vertex-input-state.md#vertex-input-state-review)。

**C5 `NeedsEvidence`。** [候选登记][candidate-register]复制顶点并预转 `ushort`，拒绝空输入、混批及非法索引；[候选绘制][candidate-builder]先在托管数组中异址扩展，成功才发索引批。[生产绘制类的静态入口][candidate-draw]设 FVF，拒绝空或非整组三角索引，然后选择[无显式 VB/IB 参数的 UP 重载][candidate-up]，清流及索引绑定后提交。另一个[硬件缓冲重载][candidate-hw]有不同的锁失败回退、复制／解锁顺序与各自解锁的 `finally`；[已见调用点][candidate-hw-call]不是上述批次入口。不将两个重载拼成等价证据。保留合法批的位置结果、索引顺序与计数、偏移／绑定及首错与清理的一对一生产映射待证；没有新增配置、生产走线路径或验收证据时不重复搜索，不记通过或缺实现。

**去重。** 仅 H75a 三条定义；H75b 声明、模板实例，以及已审扩展、收尾、提交分流和设备接口不重计。四格 `NotRun`，`Stage3=GlobalLocked`。

[register]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1423-L1452
[indices]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L482-L514
[submit]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L966-L1057
[cleanup]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1045-L1057
[candidate-register]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L305-L326
[candidate-builder]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L425-L434
[candidate-draw]: ../../../Code/WpfGfxShape/Core/Direct3D9ProductionVertexDraw.cs#L18-L50
[candidate-up]: ../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L3297-L3334
[candidate-hw]: ../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L3192-L3295
[candidate-hw-call]: ../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L3160-L3172
