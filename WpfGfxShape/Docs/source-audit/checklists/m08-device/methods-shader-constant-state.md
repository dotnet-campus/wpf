# M08 H57 着色器常量寄存器状态

<a id="shader-constant-state-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-shader-constant-state-next)接续。[H57 组任务](checklist-003.md#h57-task) · [H57a/H57b 物理归属](../../inventory/m08-device/files-002.md#L38-L39) · [权威账](index.md#shader-constant-state-local)。仅核合法寄存器窗口内的普通缓存判重、覆盖、设备提交及失败失效。

## 本批新增静态 Reviewed

以下签名均属 `CHwRenderStateManager`，以 H57a 物理文件＋限定名＋参数类型去重；配对声明不是定义。范围含返回类型及完整方法体。

| 签名 | H57a 原定义 | 普通合同 |
| --- | --- | --- |
| `HRESULT SetPixelShaderConstantF(UINT, const float *, UINT)` | [673–707](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L673-L707) | 每槽取四个 float；首次未命中即停止比较并提交原整段，全部命中或零槽则不提交。 |
| `HRESULT ForceSetPixelShaderConstantF(UINT, const float *, UINT)` | [709–735](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L709-L735) | 原参数提交一次，按同一 HRESULT 更新请求的全部 PS float4 槽。 |
| `HRESULT SetPixelShaderConstantI(UINT, const int *)` | [744–771](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L744-L771) | 单槽只比较首个 `int`；普通托管属性复制四分量是既有 B16 边证，并非任意四元组等价。 |
| `HRESULT ForceSetPixelShaderConstantI(UINT, const int *)` | [773–795](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L773-L795) | 原指针提交一个四分量寄存器，缓存只更新首分量。 |
| `HRESULT SetPixelShaderConstantB(UINT, BOOL)` | [804–828](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L804-L828) | 按单槽 `BOOL` 原值判重，不归一化。 |
| `HRESULT ForceSetPixelShaderConstantB(UINT, BOOL)` | [830–851](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L830-L851) | 以值地址提交一个寄存器，按结果更新单槽。 |
| `HRESULT SetVertexShaderConstantF(UINT, const float *, UINT)` | [860–901](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L860-L901) | 先检查 2D 覆盖，再以独立 VS 表执行与 PS float4 相同的整段判重。 |
| `HRESULT ForceSetVertexShaderConstantF(UINT, const float *, UINT)` | [903–929](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L903-L929) | 原参数提交一次，按结果更新整个请求段；本体不改 2D 标记。 |
| `void Check2DTransformInVertexShader(UINT, UINT)` | [205–222](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L205-L222) | 按起点和结束位置检查四槽变换窗口，满足两项严格比较即清 VS 2D 标记。 |

## 缓存、覆盖与失败

- [四张独立表](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L745-L757)依次容纳 [256、224、16、16 槽](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L150-L164)；[DBG 支持标记](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L2057-L2071)对应这些槽。容量是本地缓存尺寸，不是生产设备能力或发布态 HRESULT 边界校验。H67 命中要求[已知且 `==`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L149-L166)，[比较入口](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L80-L95)在 DBG 断言索引及支持标记。
- 任一 float4 槽未知或不同就重交原整段，包括已命中的槽；不会拆分成差异段。四个强制提交均在共同出口按[H67 `UpdateState`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L438-L472)处理：成功写值并标已知；失败只清本次请求的整段或单槽的已知位，不回滚设备、不改其他槽，之后同值请求也要重交。命中时返回 `S_OK`；提交失败沿 `IFC`／`RRETURN` 返回，本体不重试。
- 普通非空 VS 写入与 [2D 四槽窗口](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwHLSLShaderFragments.h#L416-L420)相交便在判重前清标记，仅相邻不清；命中、成功和失败都不会恢复该标记。零槽不调设备，但 VS 仍运行两项严格比较：零槽起点严格落在已记窗口内部时，标记也可被清。2D 直接使用端见 [H57a:1159–1218](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1159-L1218)；标记未置或起点变化才强制提交，成功后才登记新起点并设置标记。本批只作接口边证。

## 只回链与待证

- **只回链：** [H02 B16](checklist-001.md#h02-b16)的继承入口、托管属性和采样／效果顺序不增项；H67 通用表、H57 初始化和支持标记、配对声明、2D/3D 使用端及[已记 VS／PS 对象绑定](methods-shader-binding-state.md#shader-binding-state-review)均不重计。只结转上述 9 个 H57a 定义，H57b +0；没有跨组迁移或补造 methodId。
- **待证：** 有效后端的 `vector4` 比较和 ABI、生产设备能力／绑定、原生失败后的真实设备内容、候选映射及运行验收。变换来源、固定功能和 2D／3D 路径的覆盖顺序及完整方法分母不在本窗。H57 保持 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`；四格 `NotRun`，`Stage3=GlobalLocked`。
