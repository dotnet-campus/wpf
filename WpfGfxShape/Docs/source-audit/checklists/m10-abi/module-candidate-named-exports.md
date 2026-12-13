# M10 候选静态命名出口：生产源码与原 DEF 双向核对

[范围启动](module-candidate-static-scope.md) · [候选差集账](module-candidate-issue-difference.md) · [模块权威账](index.md#m10-candidate-named-local)。只核仓内显式命名出口及原组归属；不是方法体复审、有效项目求值或 PE 清单。候选路径相对 `WpfGfxShape/Code/WpfGfxShape`，原路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx`，除非另注。

## 1. 先核 Abi 之外

- `Common`、`Shared` 递归目录各只有 `.gitkeep`，命名标记搜索无命中；各 **0** 个仓内显式命名出口。生产根直属仅 `WpfGfxShape.csproj` 与 `NativeMethods.txt`，后者为 CsWin32 输入而非 C# 出口。
- `Core` 递归扫 `UnmanagedCallersOnly`、`EntryPoint`、属性长名与替代标记；宽搜遇 `IndependentMediaIdentity` 逐文件截断，改用 `EntryPoint` 赋值窄搜，结果未截断：唯一出口声明是 `BoundsCheckProtection.cs:13–14` 的 `WpfGfx_SetDisableBoundsCheckProtection`，`private static void SetDisabled(int disabled)`，明示 Stdcall；全文没有局部预处理条件。重复搜索命中只计一次。
- `EventProxy.cs:75,82`、`IndependentMediaIdentity.cs:611` 起及 `MediaFoundationReaderCallback.cs:60` 起的无名属性是回调/槽线索，不计命名出口；无名回调总数未核，不填零。`Direct3D9DisplayModeSnapshot.cs:188`、`Direct3D9ShaderResources.cs:158` 是系统 DLL 导入；shader 描述符及 `Direct3D9Factory`、`Direct3D9SoftwareRasterizer`、`DirectWriteFactory`、`DirectXModule` 的名字是编译参数或外部解析，非本 DLL 发布声明。
- **Core 反配：** 两份 M10 DEF 都没有该名，`src/Microsoft.DotNet.Wpf/src` 搜 `BoundsCheckProtection|DisableBoundsCheck` 无命中。候选 `Core/SoftwarePixelShaderProgram.cs:27` 消费开关，`Tests/WpfGfxShape.ComAcceptance/Pcore/{Program.cs:28,ShaderBounds.cs:15}` 是测试消费，非生产声明。[历史官方对照记录](../../../history/completed-work/two-test-projects-consolidation.md#L73)记录官方 x64 参考 DLL 所需同名出口及 PresentationCore 的 `void(Boolean)` Winapi 导入；[当前测试源码](../../../../Tests/WpfGfxShape.ComAcceptance/PublicAbi/Program.cs#L36)声明验收名集为 DEF 与参考 PE 名集之并。故这是**相对仓内 DEF 的生产侧差异、历史参考兼容线索**，不是已证的产品独有功能，也不是 K9。仓内原定义 owner 未定位，暂挂 M10 模块/D05 的参考边界，候选消费只回链；有效封送、参考版本和两架构绑定另证。

## 2. 再核 Abi：44 个文件，23 个有显式命名声明

按目录递归检索 `EntryPoint` 赋值；宽搜仅 `MediaExports.cs` 截断，复查用排除 `MILMedia` 前缀的全目录搜索，再读 `MediaExports.cs:11–63,64–93`（属性 :82、:85 两尾项补齐）。另查非字面或分行 `EntryPoint` 写法、属性长名/替代标记及局部条件；多行 `NativeAotAbiProbe` 由 :19–32 回读。表中为属性行，`D05` 链接给出**逐名**原 DEF 行与定义 owner；一个文件跨多个原职责时不按文件搬迁 owner。生产项均声明 Stdcall；Abi 的预处理条件搜索只返回两份诊断文件。

| `Abi` 文件（.cs） | 属性行 | 生产名数 | 原 DEF、定义及 owner 反链 |
|---|---|---:|---|
| BitmapRenderTargetExports | 62,78,163,202,391 | 5 | [D05-P03](d05-p03-com-factory-exports.md) → A05；[P04](d05-p04-factory-resource-target.md) → A16 |
| BitmapSourceExports | 9 | 1 | [P09](d05-p09-player-messages-commands.md) → M02 Q02 |
| ColorContextExports | 10,17,24 | 3 | [P10](d05-p10-geometry-tail.md) → A16 |
| ComIdentityExports | 8,11,14,17 | 4 | [P03](d05-p03-com-factory-exports.md) → A16；[P07](d05-p07-buffer-stream-version.md) → UCE 版本入口 |
| DoubleBufferedBitmapExports | 33,73,83,86 | 4 | [P07](d05-p07-buffer-stream-version.md) → A16 |
| EventProxyExports | 37 | 1 | [P06](d05-p06-media-state.md) → A16 P39 |
| GeometryExports | 10,31,35,39,69,102,125,130,181,186,222,247 | 12 | [P10](d05-p10-geometry-tail.md) → M02 Q17；M04 几何合同不重计 |
| GlyphOutlineExports | 34,68 | 2 | [P10](d05-p10-geometry-tail.md) → M02 Q02 |
| HwndBindingExports | 26,36,43,51 | 4 | [P10](d05-p10-geometry-tail.md) → M02 Q50／Q38 |
| InteropDeviceBitmapExports | 195,395,408,440 | 4 | [P10](d05-p10-geometry-tail.md) → M08 H77 |
| ManagedStreamExports | 64,111 | 2 | [P07](d05-p07-buffer-stream-version.md) → A16 P38 |
| MediaExports | 11；25 起每 3 行至 85 | 22 | [P04](d05-p04-factory-resource-target.md)、[P05](d05-p05-media-control.md)、[P06](d05-p06-media-state.md) → A16 |
| PartitionManagerExports | 58,84,90 | 3 | [P08](d05-p08-composition-connection.md) → M02 Q02 |
| PerformanceInstrumentation | 13 | 1 | [P10](d05-p10-geometry-tail.md) → M02 Q02 |
| PixelBufferExports | 9 | 1 | [P09](d05-p09-player-messages-commands.md) → 原 common/exports.cpp:291 |
| ProjectedBoundsExports | 9 | 1 | [P10](d05-p10-geometry-tail.md) → 原 common/exports.cpp:26 |
| RetailPlayerExports | 9,12 | 2 | [P09](d05-p09-player-messages-commands.md) → M02 Q02；PRERELEASE 与 else 同名，未选定有效分支 |
| SystemPolicyExports | 11,14,17,20,23,31,34 | 7 | [P04](d05-p04-factory-resource-target.md)、[P07](d05-p07-buffer-stream-version.md) → A16；[P08](d05-p08-composition-connection.md)、[P10](d05-p10-geometry-tail.md) → M02 Q02、原 common/renderoptions.cpp |
| TileMappingExports | 10 | 1 | [P09](d05-p09-player-messages-commands.md) → M02 Q02 |
| UceChannelExports | 40,80,121,133,149,220,257,272,290,308,321,333,344,357,392,417,433,444,463 | 19 | [P08](d05-p08-composition-connection.md)、[P09](d05-p09-player-messages-commands.md) → M02 Q02 |
| UceChannelExports.Notifications | 9,12,15,18,30,41,52 | 7 | [P08](d05-p08-composition-connection.md)、[P09](d05-p09-player-messages-commands.md) → M02 Q02 |
| NativeAotAbiProbe | 20–23 | 0 | K9 条件诊断：`WpfGfxShape_NativeAotAbiProbe_v1`，Stdcall，`int Export(uint abiVersion, uint operation, ulong input, nuint context, ulong* output)`，`WPFGFX_DIAGNOSTIC_ABI` |
| RuntimeHeapDiagnostic | 17–18 | 0 | K9 条件诊断：`WpfGfxShape_RuntimeHeapDiagnostic_v1`，Stdcall，`int Observe(uint operation, long* output, uint count)`，`WPFGFX_RUNTIME_HEAP_DIAGNOSTIC` |

其余 21 个 `.cs` 文件无显式命名属性命中：`BitmapFormatConverter`、`BitmapRenderTargetExports.{Drawing,Internal,Layers}`、`GeometryUtility`、`HardwareRenderTargetExports`、`ImmediateSolidBrushRealizer`、`MilBitmapSourceAdapter`、`MilEffectList`、`NativeBitmapBrushLayout`、`NativeBrushRealizerReader`、`NativeGeneratedPath`、`NativeImmediateSolidRealization`、`NativePlainPen`、`NativeResourceBrushRealization`、`NativeShapeReader`、`NativeStrokeReader`、`NativeWidenedShape`、`SoftwareBitmap`、`SoftwareBitmap.Mil`、`WicBitmapAdapter`。不因文件名含 `Exports` 或存在无名槽而计名；`HardwareRenderTargetExports.cs:15,254` 分别示例外部导入和 vtable 取地址。它们并非无 ABI、无方法或不进项目。K9 是既有两条候选侧诊断，不新增键。

## 3. 双向差集及门

`wpfgfx.def:1–141` 与 `milctrl.def:1–14` 均实读至 EOF。D05 的 **106** 个主 DEF 名全部精确回配到 Abi；候选主集合中无重复命名键。反向出现 Core 的 **1** 个生产 DEF 差异；加入 K9 后精确名称口径有 **3** 个候选侧差异。C04 的独立 control DLL 四名在生产根同名搜索无命中，属于原侧：`MediaControl_Attach`（C02:35）、`MediaControl_CanAttach`（:17）、`MediaControl_Release`（:55）、`MediaControl_GetDataPtr`（:60）；回 [C02](checklist-002.md#c02-task)、[C03](checklist-002.md#c03-task) 和 [C04](checklist-002.md#c04-task)，不与主 DLL 同域抵消，不判缺实现。未证明独立共享区是否有异名等价路径。

| 对象 | 仓内静态文本 | 有效配置／产物 | 运行 |
|---|---|---|---|
| 主 DLL 生产名 | 候选 **107**（Abi 106＋Core 1）；原 DEF **106**；交集 **106**，候选侧／原侧 **1／0** | 实际 Compile 项、D05 `.i`、链接器符号、别名/装饰和原/候选 PE 出口未证 | 四格 `NotRun` |
| control 独立 DLL | 原 **4** 名皆未在候选树定位；跨两原 DEF：生产侧差集 **1／4** | 独立 DLL 实际链接、候选承接方式及绑定未知 | 四格 `NotRun` |
| K9 诊断 | **2** 条明确条件名，候选含诊断总 **109**；两 DEF 对照差集 **3／4** | 项目 :15–22 默认均 false；两开关是否在实际配置启用、符号与产物目录是否生效未证 | 四格 `NotRun` |
| 文本边界外 | `exts/wpfx.def:8–32` 是独立调试器扩展，不归 M10 两个 DLL；项目外 `Tests` 为消费/验收、`Tools` 非生产根，`:26–29` 仅树外 shader 资源，`NativeMethods.txt` 是生成输入。已落在生产树中的生成风格源码照常扫。 | SDK/包/源生成、外来链接输入与参考产品 PE 的新增名集合 `Unknown`；排除于**本次文本计数**，非断言无出口 | 不使用历史绿继承 |

**处置：** 可闭合「已限定生产树显式命名枚举／两份仓内 DEF 名称差集」子项。不能关闭模块静态验收总门：本批复用 D05-P03–P10 的逐名反链，未补齐全部生产候选的完整返回/参数签名索引与职责差异（尤其 P07–P10），控制 DLL 的异名语义、Core 参考版本归属及未登记问题的完整分母仍开放。全部待证保持原状态，方法 +0／+0，`Stage3=GlobalLocked`。
