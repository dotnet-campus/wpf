# H75 普通顶点映射设置与终结

<a id="h75-mapping-finalization-review"></a>

[组任务](checklist-004.md#h75-task) · [物理键](../../inventory/m08-device/files-002.md#L74-L75) · [权威账](index.md#h75-mapping-finalization-local) · [串行索引](../../reviews/m01-av/index.md#m08-h75-mapping-finalization-next)。仅核普通位置、常量颜色和 UV 设置至终结：三个 Builder 入口和各自实际落值方法同属一个职责片。分格、扫描及已审转换不纳入。

| 逐定义静态证据（均为 H75a 模板定义） | 正常数据、状态、返回及寿命 |
| --- | --- |
| [x] `void CHwTVertexBuffer<TVertex>::Builder::SetTransformMapping(const MILMatrix3x2 &)` — [1068–1075][position-entry] | 将引用转给 `m_map.SetPositionTransform`；不触碰顶点或映射位，不返回 HRESULT。 |
| [x] `void CHwTVertexMappings<TVertex>::SetPositionTransform(const MILMatrix3x2 &)` — [555–562][position] | 按值覆盖 `m_matPos2DTransform`；不保留入参地址，不标记 `m_mvfMapped`。 |
| [x] `HRESULT CHwTVertexBuffer<TVertex>::Builder::SetConstantMapping(MilVertexFormatAttribute, const CHwConstantColorSource *)` — [1077–1090][constant-entry] | 将位置和色源转给 `m_map`，以 `IFC`／`RRETURN` 交接结果；本层不转换颜色、不保存色源。 |
| [x] `HRESULT CHwTVertexMappings<TVertex>::SetConstantMapping(MilVertexFormatAttribute, const CHwConstantColorSource *)` — [571–585][constant] | 断言目标尚未映射；同步 `GetColor` 到 `m_colorStatic`，此后仅保留颜色值，合入目标位并返回 `S_OK`；此处不打包颜色。 |
| [x] `HRESULT CHwTVertexBuffer<TVertex>::Builder::SetTextureMapping(DWORD, DWORD, const MILMatrix3x2 *)` — [1092–1110][texture-entry] | 两个槽参数和矩阵指针原样转交 `m_map`，以 `IFC`／`RRETURN` 交接结果；本层不写顶点或保存指针。 |
| [x] `HRESULT CHwTVertexMappings<TVertex>::SetTextureMapping(DWORD, DWORD, const MILMatrix3x2 *)` — [611–641][texture] | 目标取 UV 属性位，断言尚未映射。只支持从位置生成（源为 `DWORD_MAX`）且提供矩阵；其他源或空矩阵返回 `E_NOTIMPL`，不写矩阵或映射位。成功则按值存入目标槽、置位并返回 `S_OK`，不保留矩阵指针。 |
| [x] `HRESULT CHwTVertexBuffer<TVertex>::Builder::FinalizeMappings()` — [1147–1193][finalize] | 仅在生成 Z 且未映射时填 `0.5f`；仅在生成 Diffuse 时填：已映射则把保存的 scRGB 色转成预乘 sRGB，未映射则填不透明白。未生成字段不写；不检查 UV 齐备、不新增映射位或终结锁存，不提交顶点，返回 `S_OK`。 |

**直接边与去重。** [原管线][native-pipeline]先发送色源映射，成功后才终结；预生成路径用空 Builder 通知色源，但终结仍用实际 Builder；失败删除 Builder 并清输出。这里只取直接顺序和寿命，不计管线。纹理属性选择仅用[自由函数][uv-bit]把 `MILVFAttrUV1` 按槽左移，作为直接支持边，不在本类职责片计数；H75b 声明、模板实例及[已审属性消费](methods-h75-vertex-attribute-transfer.md#h75-vertex-attribute-transfer-review)均不重计。

**C5 `NeedsEvidence`。** [候选生产管线][candidate-pipeline]也是先调用映射回调再终结，失败调用资源清理；[候选 Builder][candidate-builder]转发 UV／终结，常量入口接收已经预乘的颜色。[候选转换器][candidate-setup]保存值，对 UV 槽和生成状态有额外检查；[候选终结][candidate-finalize]有相同的默认 Z／白色，但缺生成 UV 会返回 `NotInitialized`，成功设置 `_finalized`，再次终结返回 `InvalidCall`。C5 的合法路径仍须对证逐槽 UV、预乘色及默认值、状态提交前的调用顺序及失败时的 Builder 处置；`Core` 内按 `SetPositionTransform(` 精确定位只见转换器定义，未证实完整生产位置绑定。无新生产／配置证据不重搜既有缺口；不记通过或缺实现。四格 `NotRun`，`Stage3=GlobalLocked`。

[position-entry]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1068-L1075
[position]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L555-L562
[constant-entry]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1077-L1090
[constant]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L571-L585
[texture-entry]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1092-L1110
[texture]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L611-L641
[finalize]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L1147-L1193
[uv-bit]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwvertexbuffer.cpp#L594-L601
[native-pipeline]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L760-L808
[candidate-pipeline]: ../../../Code/WpfGfxShape/Core/Direct3D9ProductionPipeline.cs#L126-L162
[candidate-builder]: ../../../Code/WpfGfxShape/Core/Direct3D9VertexBufferBuilder.cs#L61-L84
[candidate-setup]: ../../../Code/WpfGfxShape/Core/Direct3D9ExpandedVertexConverter.cs#L122-L173
[candidate-finalize]: ../../../Code/WpfGfxShape/Core/Direct3D9ExpandedVertexConverter.cs#L175-L203
