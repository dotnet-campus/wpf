# M08 H57 后续职责粗盘点（仅排程）

<a id="h57-remainder-clusters"></a>

[H57 组任务](checklist-003.md#h57-task) · [最新局部权威账](index.md#h57-ex-handoff-local) · [物理归属 H57a／H57b](../../inventory/m08-device/files-002.md#L38-L39) · [唯一串行登记](../../reviews/m01-av/index.md#m08-h57-ex-handoff-next)。依据 H57b 头文件的入口、强写声明、缓存字段和已有局部账／跨组边归簇；除已交付簇外，未为余项打开 H57a 方法体、候选或消费链核查。本盘点不是穷举清单、定义证明或正式批；不计新增键，不从局部累计推算余数。头内转发随同一缓存职责入包，不按薄入口另派。

| 职责簇 | 头文件线索及既有账边界 |
| --- | --- |
| <a id="texture-sampler-cluster"></a>纹理绑定、采样器与阶段禁用（[已交付](methods-texture-sampler-cluster.md#texture-sampler-cluster-review)） | [H57b 247–265、310–361](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L247-L361) 的 `SetTextureInline`／`SetSamplerStateInline`，同簇配 `ForceSetTexture`／`ForceSetSamplerState` 和 [544](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L544) 的 `DisableTextureStage`。阶段／采样索引助手、H67、默认状态及 [H02 B13](checklist-001.md#h02-b13) 仅作支持或回链；`SetDefaultTexCoordIndices` 和通用阶段写入链已在[坐标索引包](methods-texcoord-index-state.md#texcoord-index-state-review)结转，不重计。 |
| <a id="render-state-slot-cluster"></a>通用 render-state 槽的写入、读回与 DBG 分支（[已交付](methods-render-state-slot-cluster.md#render-state-slot-cluster-review)） | [H57b 167–176、219–245](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L167-L245) 的 `SetRenderState`／`SetRenderStateInline`，连同 [546–555](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L546-L555) 的 `GetRenderState` 和 [659–662](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L659-L662) 的 `ForceSetRenderState` 声明，按同一标量槽归并；DBG 线框条件随所在定义，不另拆。此前[裁剪包](methods-scissor-clip-state.md#scissor-clip-state-review)只把开关链作直边，不能当作本簇已结转。 |
| <a id="depth-stencil-cluster"></a>深度模板绑定、尺寸与释放通知（[已交付](methods-depth-stencil-cluster.md#depth-stencil-cluster-review)） | [H57b 267–308](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L267-L308) 的 `SetDepthStencilSurfaceInline`、`IsDepthStencilSurfaceSmallerThan`、`ReleaseUseOfDepthStencilBuffer`，连同 `ForceSetDepthStencilSurface`；绑定槽与尺寸字段同簇。回链 [H02 B09](checklist-001.md#h02-b09)／[B12](checklist-001.md#h02-b12)，不重审包装、清屏或表面创建。 |
| <a id="lifecycle-default-state-cluster"></a>管理器生命周期、默认状态与支持表（[生命周期](methods-lifecycle-default-state.md#lifecycle-default-state-review)／[DBG 支持表](methods-lifecycle-default-state.md#h57-dbg-support-review)已局部交付） | [H57b 130–153](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L130-L153) 的 `Create`、构造／析构、引用计数宏线索，连同 `Init`、`SetDefaultState`、`DBG SetSupportedTable` 及表初始化、设备接口成员、模板实例化归属。默认状态对已结转的绑定、变换、裁剪或流入口只回链；宏实例归属已单列；实际目标展开待证。 |
| D3D9Ex 专用状态交接（[已交付](methods-d3d9ex-handoff.md#h57-ex-handoff-review)） | [H57b 508–511](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L508-L511) 的 `SetConvolutionMonoKernel` 随 Ex 接口取得／可用条件、寿命及调用前置一起核对；接口取得与生命周期簇共享回链，不重复计数，不为这一行转发单独发包。 |

<a id="h57-ex-handoff-package"></a>

**D3D9Ex 专用状态交接已交付。** H57b 508–511 是本包唯一结转的定义；Ex 接口取得、持有和直接调用边见[证据](methods-d3d9ex-handoff.md#h57-ex-handoff-review)。

<a id="h57-residual-scope"></a>

## Ex 交付后的职责粗核

用 [H57b 公共入口与内联定义](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L133-L596)、[强写声明与缓存字段](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L598-L805)、[H57a 实现定位](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp)与[局部组账](index.md#shader-binding-state-local)交叉归簇。可见的绑定／常量、变换、纹理／采样、通用槽、深度模板、顶点输入、裁剪／视口、生命周期／默认状态、DBG 支持及 Ex 均已有局部证据；**本次未发现值得另派的 H57 主要职责包**，不是逐签名补齐或无余项证明。

[两个阶段／采样索引助手](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L98-L119)在 Ex 快照中仍只作支持线索，现已[审读](methods-h57-stage-sampler-indices.md#h57-stage-sampler-indices-review)并[独立结转](index.md#h57-stage-sampler-indices-local)。薄入口与配对声明留在原职责；宏实例的实际展开、完整边界／去重、生产绑定与候选映射留待证。不逐个 getter 排程，不推算余数，不关闭 H57：仍 `PendingExpansion`、`Unknown / MethodInventoryIncomplete`，组子门、D、M08 与全局正式门不动。

<a id="h67-state-table-contract-package"></a>

## 独立后继：H67 通用状态表的判重、读回与失效

**首包已交付。** [H67a／H67b](../../inventory/m08-device/files-002.md#L58-L59)另属 D/C2；H57 多个状态簇共享这一状态表，但已有 H67 引用都只是边证。首包限 H67b 的 `IsStateSet`、`GetState`、`GetStateNoAddRef`、`SetToUnknown`、`UpdateState`（[入口](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L80-L121)／[实现定位](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L297-L475)）。核对已知／未知与同值判定、读回结果及引用语义、成功／失败更新和显式失效。`CEntry`、DBG 支持、分配／析构及 [H67a 显式实例](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.cpp#L24-L35)先作归属或必要支持，不扩审 H57 各调用方；实际去重见[首包证据](methods-h67-state-table-contract.md#h67-state-table-contract-review)，计数以[权威账](index.md#h67-state-table-contract-local)为准，H57 不重计；生命周期续包也已交付，见[动态索引的结转记录](../../reviews/m01-av/index.md#m08-h67-state-table-lifecycle-support-next)。
