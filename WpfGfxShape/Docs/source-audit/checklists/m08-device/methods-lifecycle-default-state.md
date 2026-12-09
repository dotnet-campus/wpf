# M08 H57 管理器生命周期与默认状态（有限静态片）

<a id="lifecycle-default-state-review"></a>

[串行记录](../../reviews/m01-av/index.md#m08-h57-lifecycle-default-state-next) · [H57 组任务](checklist-003.md#h57-task) · [物理归属 H57a／H57b](../../inventory/m08-device/files-002.md#L38-L39) · [权威账](index.md#lifecycle-default-state-local)。下列均为 `CHwRenderStateManager` 的完整原显式定义；勾选只代表本窗 `SourceLocated / Reviewed`，不是候选等价或验收通过。

- [x] `static __checkReturn HRESULT Create(IDirect3DDevice9 *, DWORD, BOOL, BOOL, DWORD, DWORD, CHwRenderStateManager **)` · [H57a 43–78][create]／[H57b 137–145][decl]。创建后先 `Init`，成功才给管理器 `AddRef` 并发布输出，随后清空局部指针；失败不写输出，公共清理对非空局部指针调用 `Release`。失败回收不能仅凭调用名称判定，见下方引用合同。
- [x] `HRESULT Init(IDirect3DDevice9 *, DWORD, BOOL, BOOL, DWORD, DWORD)` · [H57a 87–195][init]／[H57b 686–693][init-decl]。持有 Device9 引用，并尝试 `QueryInterface` 取得可选 Ex 接口（其 HRESULT 不决定 Init 成败）；记录阶段上界，依序初始化 render、变换、纹理／采样、绑定、着色器常量、深度与流缓存。常量槽容量为 VS float4 256、PS float4 224、PS int／BOOL 各 16。表初始化及默认状态首失败即返回；`#if DBG` 仅在默认状态成功后调用支持表设置，失败不进入此步。
- [x] `CHwRenderStateManager()` · [H57a 232–252][ctor]／[H57b 148][decl]。Device9／Ex 指针置空，2D 两标记、裁剪已设标记、默认纹理坐标标记清零，寄存器起点、阶段上界和深度宽高置零；逻辑裁剪无效时不初始化 `m_rcClip`，不等同于设备已应用默认值。
- [x] `~CHwRenderStateManager()` · [H57a 261–265][dtor]／[H57b 149][decl]。显式体按 Device9、Device9Ex 顺序释放接口；不逐个解绑缓存中的资源，也不把缓存内的借用指针当作独立 COM 引用回收。包装持有端以 [CD3DRenderState 析构释放点][outer-release] 为直接边。
- [x] `HRESULT SetDefaultState(BOOL, BOOL, DWORD, DWORD)` · [H57a 1483–1895][defaults]／[H57b 588–593][default-decl]。从初始化及 [CD3DRenderState::ResetState][outer] 进入；顺序和失败界见下表。

| 默认状态段（H57a） | 静态合同 |
| --- | --- |
| 1497–1707 | 混合因子、scissor 开关按能力写入；填充模式随 wireframe tag，常态为实心。显式配置深度、模板、剔除、光照、多重采样、颜色写掩码等，深度模板绑定强写为空，宽高为零。未写的状态不能据此视为已重置。 |
| 1709–1775 | COLOROP 禁用分别遍历 `[0, MIL_SAMPLER_COUNT)`、`[MIL_SAMPLER_COUNT+1, m_nMaxTextureBlendStage)`，这两段不覆盖恰好等于 `MIL_SAMPLER_COUNT` 的索引。各向异性、坐标索引和纹理变换标志使用 `[0, m_nMaxTextureBlendStage)`；坐标索引取阶段号。不是再次调用既有 `SetDefaultTexCoordIndices`。 |
| 1778–1841 | 按 world、view、projection 顺序强写单位矩阵，三次成功后才清两种 2D 变换标记；随后直接提交默认材质（白色 diffuse，其余颜色为零，Power 40）。 |
| 1852–1895 | 按序清各阶段纹理、PS、流 0、额外流 `[1, dwMaxStream)`、索引；额外流直接提交设备。最后才清 scissor 矩形存储和逻辑裁剪已设标记；本体没有清 VS，也不把末尾清理当作全缓存失效。首个失败即返回，之前完成的提交不回滚，未到达的步骤不执行。 |

**引用与候选待证。** [外层 Init／ResetState][outer] 是能力参数生产端（初始化阶段上界被本地阶段数限制），包装设备指针注明无 AddRef；H57 的 Device9 与可选 Ex 引用另算。对照[引用宏][ref-macro]、[基类][ref-base]和[清理宏][release]：基类初值为 0，`Release` 要求非零且仅减到零才删除；若 `Init` 失败，`Create` 的清理调用在其成功路径首个 `AddRef` 之前。静态记录调用与基类约定不一致，不认定清理已完成；保留生产分支、失败后的实际回收及候选所有权验收待证，不新增 `Confirmed`。候选按 [C2](../../plans/m08-device/mapping.md#L13) 在 `WpfGfxShape/Code/WpfGfxShape/Core` 限定搜索 `CHwRenderStateManager`、`SetSupportedTable` 和 `Direct3D9DefaultState/RenderState/StateBlock` 类名；未定位同名原类和支持表，核读了[默认状态候选][candidate]的完整 `Initialize`：按委托提交、负值提前返回、末尾可选地清 scissor／clip，深度清除也是可选委托。仅有职责对应；下一取证是核实际设备创建／reset 委托绑定、能力和提交顺序，以及失败是否留下相同的设备及缓存状态，不把类型名缺失判为缺实现。

<a id="lifecycle-default-state-pending"></a>

**不重计及余支持。** 与前十片按物理文件＋限定名＋参数类型及 `const` 去重，仅结转 H57a **5**、H57b **0**；不补 methodId。已有[通用槽](methods-render-state-slot-cluster.md)、[坐标索引](methods-texcoord-index-state.md)、[纹理／采样](methods-texture-sampler-cluster.md)、[变换](methods-transform-state.md)、[深度模板](methods-depth-stencil-cluster.md)、[着色器绑定](methods-shader-binding-state.md)、[裁剪](methods-scissor-clip-state.md)与[顶点输入](methods-vertex-input-state.md)仅作直接边。余支持仍属 H57：DBG `SetSupportedTable`（[H57a 1897–2081][support]，本批未完整审查）、各表标记范围与生产／断言消费边、H57b 引用转发和分配宏的展开及归属、字段／常量、H67 表助手与显式实例化的归属对照；H67 与外层调用不移组。Ex 专用状态交接不在本片。正式分母 `Unknown / MethodInventoryIncomplete`；候选逐键映射、生产绑定、有效配置、设备实际状态与运行验收保留待证。

<a id="h57-dbg-support-review"></a>

### DBG 正常诊断支持表与已知宏实例归属（独立有限片）

- [x] `void CHwRenderStateManager::SetSupportedTable()` · [H57a 1897–2081][support] 为一条 `#if DBG` 下的定义，[H57b 682–684](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L682-L684) 仅配声明。由 [Init][init] 在默认状态成功后调用；只标记诊断支持位，不查询或提交设备状态。标记范围：显式列举的 render 枚举及深度槽 0；纹理阶段 8 类与纹理绑定分别遍历 `MIL_TEXTURE_STAGE_COUNT`，采样器 6 类遍历 `MIL_SAMPLER_COUNT`；world 槽 0，view/projection/texture0–7；FVF、VS/PS、索引、顶点流缓冲与步幅各槽 0；常量范围 VS float4 `[0,256)`、PS float4 `[0,224)`、PS int4/BOOL `[0,16)`。
- [H67b 标记助手](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L405-L425) 只置条目支持位；[判重](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L80-L95)和[读回](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L306-L333)在 DBG 断言消费该位，[强写更新](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L438-L472)不查支持位。支持位不是缓存已知位，也不是设备能力表。
- **实例归属，不作逐方法验收：** [H57a 33–34](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L33-L34) 是该类计量与 `tagWireframe` 注册点；[tag 宏](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/inc/AvalonDebugP.h#L567-L607)在诊断分支产生标签对象，另一分支为空。H57b [153][decl] 是 `AddRef`／`Release` 两条转发的[实例点][ref-macro]，[701](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L701) 是[分配宏](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/MemUtils.h#L219-L227)实例点（标量、数组、placement 共六个 `new/delete` 重载）；共享宏定义不搬入 H57。[H67a 24–35](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.cpp#L24-L35) 的计量及六个指针表显式实例、H67b 的模板方法均留 H67，不按 H57 消费次数重计。
- **未证：** 沿用上方限定候选搜索，未建立逐键映射；有效 DBG／计量配置与目标展开、宏实例逐方法证据、完整分母及正式验收仍未证。仅 `SetSupportedTable()` 结转一条明确源定义；宏、标签、声明、H67 与设备能力不计。后续取证先对齐实际目标中的诊断分支及调用边，不以静态支持位代替运行验收。

[create]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L43-L78
[init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L87-L195
[ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L232-L252
[dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L261-L265
[defaults]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1483-L1895
[support]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1897-L2081
[decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L133-L153
[init-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L686-L693
[default-decl]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L588-L593
[outer]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.cpp#L695-L748
[outer-release]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.cpp#L633
[ref-macro]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/RefCountBase.h#L74-L76
[ref-base]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/RefCountBase.cpp#L21-L51
[release]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/UtilMisc.h#L71
[candidate]: ../../../../Code/WpfGfxShape/Core/Direct3D9DefaultState.cs#L8-L125
