# H75 分格映射与打包

<a id="h75-waffle-mapping-packing-review"></a>

[组任务](checklist-004.md#h75-task) · [物理键](../../inventory/m08-device/files-002.md#L74-L75) · [权威账](index.md#h75-waffle-mapping-packing-local) · [串行索引](../../reviews/m01-av/index.md#m08-h75-waffle-mapping-packing-next)。只核普通图形的分格状态、管线接线及 UV 打包；外部扫描区收尾、扫描线／梯形生成、预计算索引不纳入。

## 逐定义证据

- [x] `CHwTVertexMappings<TVertex>::CHwTVertexMappings()` — [H75a 532–545][init]：初始化映射掩码为空、全槽模式为 `None`、全局分格位为假、位置变换为恒等；不建立 UV 矩阵或打包子矩形映射。
- [x] `HRESULT CHwTVertexMappings<TVertex>::SetWaffling(DWORD, const CMilPointAndSizeF *, WaffleModeFlags)` — [H75a 650–684][mapping]：按值写槽的子矩形和模式，不保存入参指针，不设置 UV 矩阵或映射掩码。新模式有 `Enabled` 就置全局位，否则重扫各槽的 `Enabled`；覆盖最后一个启用槽会清位。合同要求有效槽与可读子矩形；该实现不做 HRESULT 参数验证，返回 `S_OK`。
- [x] `HRESULT CHwTVertexBuffer<TVertex>::Builder::SetWaffling(DWORD, const CMilPointAndSizeF *, WaffleModeFlags)` — [H75a 1120–1137][entry]：原样转发，用 `IFC`／`RRETURN` 交接结果，不另写顶点或持有指针。
- [x] `bool CHwTVertexMappings<TVertex>::AreWaffling() const` — [H75b 885–888][map-flag]：返回缓存位，不重扫各槽。
- [x] `bool CHwTVertexBuffer<TVertex>::Builder::AreWaffling() const` — [H75b 1245–1248][builder-flag]：返回映射的判定，不检查本次是否实际建出分格器。两个查询均无状态写入或 HRESULT。
- [x] `TWaffler::ISink *CHwTVertexBuffer<TVertex>::Builder::BuildWafflePipeline<TWaffler>(TWaffler *, bool &) const` — [H75a 1868–1942][pipeline]：按物理 UV 槽升序遍历非零模式，矩阵先第一列后第二列。每列仅当 `a*a+b*b < 16` 才接入（[最小宽度 0.25 像素][width]，等于阈值不接）；不查生成掩码，模式谓词也不是 `Enabled`。每槽最多两级，依次连入调用方数组；有级时尾端指向当前 `m_pVB`、置用量标志为真并借出首级；无级则置假并直接借出 `m_pVB`。不调用接收端，不转移所有权，无 HRESULT；数组上的入口只在调用方存储有效期间可用。
- [x] `TWaffler::ISink *CHwTVertexBuffer<TVertex>::Builder::BuildWafflePipeline<TWaffler>(TWaffler *) const` — [H75b 1271–1279][pipeline-wrapper]：同一路径，丢弃用量标志；不改变借用及失败合同。
- [x] `void CHwTVertexBuffer<TVertex>::Builder::ViewportToPackedCoordinates(UINT, TVertex *, UINT)` — [H75a 1290–1313][pack-dispatch]：按槽升序仅打包 `m_mvfGenerated & (MILVFAttrUV1 << i)` 且模式含 `Enabled` 的槽。不以管线实际级数为条件。
- [x] `void CHwTVertexBuffer<TVertex>::Builder::ViewportToPackedCoordinates(UINT, TVertex *, UINT, UINT)` — [H75a 1207–1276][pack-slot]：在同一槽内按组对 UV 求平均，用 `GpFloorSat` 求格偏移并转回 `float`；逐点减去本组偏移，轴启用镜像且格偏移为奇数时用 `1 - uv`（余数判非零，负奇数亦翻转）。全部组完成折回后，逐顶点用 `offset + uv * size` 映射到子矩形，不钳位、不改别的槽。两个重载都是原地 `void`；正组数、完整有效缓冲、组长 2／3／6 和有效槽是合同，源码用注解／断言而非 HRESULT 拒绝。

## 调用顺序与失败合同

1. [位图色源][producer]先走普通纹理映射；失败不进入分格设置。适用布局才登记带边框的归一化子矩形及 `Enabled`，镜像标志按轴独立。后续设置失败直接返回，不在此撤销普通映射。
2. 已审的[普通三角写入](methods-h75-vertex-buffer-flush.md#h75-ordinary-vertex-write-review)按原索引顺序把三个点交给借用入口。级间切片及首错停止只复用 [H83 三角](methods-h83-waffler.md#h83-triangle-waffler-package)和 [H83 线段](methods-h83-waffler.md#h83-line-waffler-review)；最终缓冲接收失败沿回调链返回，先前成功写入的片段无回滚承诺。H75 拼接本身不提交设备。
3. 既有[扩展分流](methods-h75-format-expansion.md#h75-format-expansion-review)在分格时不扩展索引三角；非索引三角／六点线替代条带／线列表依次各自先扩展再按 3／6／2 点打包。零级管线仍可能打包，因为全局分格位与实际级数不是同一个判据。既有 `EndBuilding` 的前置收尾若失败，不开始扩展、不发布缓冲输出；打包本身无独立失败返回。

## C5 候选：`NeedsEvidence`

- [候选位图色源][candidate-producer]也先设普通 UV，成功且有模式才登记分格；[候选设置][candidate-mapping]另存矩阵，越界或 `None` 返回 `InvalidArgument`，没有原生的 `None` 清槽合同。普通 UV 矩阵与独立存储的矩阵是否在实际调用中始终一致，仍须对证。
- [候选拼接][candidate-pipeline]按传入列表顺序、每槽两列连委托；空链返回传入的终端，非空链最后一级指向终端。有限值的阈值方向一致，但候选用 `>=` 排除，与原生 `<` 纳入对无序浮点比较的结果不同；不能据此推定生产可达。[候选三角直边][candidate-triangle]按槽顺序收集配置，但接收显式列表顶点，而非批内索引；若链返回负值，抛 `InvalidOperationException`，不保留原 HRESULT 合同。
- [候选 UV 打包][candidate-pack]按已登记槽处理，不显式检查生成位或 `Enabled`；求格后逐点折回、镜像并立即映射子矩形。组长不整除返回 `InvalidArgument`。 [候选收尾][candidate-end]先扩展所有列表，再依次做 UV 打包和可选打包回调；首错阻断后续操作，不撤销先前成功列表，也不置 `_ended`，不能假定失败后重试等价于第一次。原生则逐列表交错扩展和打包。

待证限于合法普通图形：实际生产色源与终端绑定、槽的生成／启用／清除状态、宽度阈值两侧与零级回退、负奇数格镜像与子矩形输出、3／6／2 点组及首错时已写入状态。这里只登记静态差异和验收判据，不记运行通过或缺实现。

**去重。** H75a 六键、H75b 三键；H83 已交付方法及其配置支持边均只引用。普通设置、共享转换、扩展分流、顶点写入、声明、模板实例、浮点助手与外部色源不另计；正式分母及各门不动。

[init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L532-L545
[mapping]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L650-L684
[entry]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1120-L1137
[map-flag]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L885-L888
[builder-flag]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1245-L1248
[pipeline]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1868-L1942
[width]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L100
[pipeline-wrapper]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVertexBuffer.h#L1271-L1279
[pack-dispatch]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1290-L1313
[pack-slot]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1207-L1276
[producer]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwbitmapcolorsource.cpp#L4172-L4235
[candidate-producer]: ../../../Code/WpfGfxShape/Core/Direct3D9BitmapColorSourceDeviceState.cs#L348-L376
[candidate-mapping]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L64-L77
[candidate-pipeline]: ../../../Code/WpfGfxShape/Core/Direct3D9WafflePipelineBuilder.cs#L35-L151
[candidate-triangle]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L197-L235
[candidate-pack]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L471-L532
[candidate-end]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L328-L369
