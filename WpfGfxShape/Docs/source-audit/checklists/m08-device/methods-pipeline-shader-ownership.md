# M08 H69a／H63a 管线着色器包装引用交接

<a id="pipeline-shader-ownership-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-pipeline-shader-ownership-next)接手，复用[已交付的 profile／资源交还边](methods-device-shader-profile-resource.md#h02-b47)。只核输出槽、引用增持／归还、局部清理和失败 HRESULT；不展开生成／发射、参数表实现、绑定、缓存或验收。

| 原定义键（物理组＋签名） | 所有权与失败合同 |
|---|---|
| [H69a](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L192-L247) · `HRESULT CHwSurfaceRenderTargetSharedData::DerivePipelineShader(const HwPipelineItem *, UINT, CHwPipelineShader ** const)` | VS／PS 局部槽均从空开始，按已结转的资源边先 VS 后 PS，前置调用全部成功才把两个接口和调用方输出槽传给 `Create`。成功和失败都从共同出口释放非空局部着色器引用，并 `WPFFree(ProcessHeap, ...)` 清理仍由本层持有的缓冲槽，再 `RRETURN(hr)`；本体不另写包装输出槽。 |
| [H63a](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L35-L72) · `HRESULT CHwPipelineShader::Create(const HwPipelineItem *, UINT, CD3DDeviceLevel1 *, IDirect3DVertexShader9 *, IDirect3DPixelShader9 *, CHwPipelineShader ** [DBG: , PCSTR &])` | 分配返回空时以 `E_OUTOFMEMORY` 走清理；分配成功后工厂先持有一个包装引用，再调 `Init`。仅 `Init` 成功才写 `*ppHwShader`，同时清空工厂局部指针以移交已有引用（不再增持）。`Init` 失败保留其 HRESULT 并释放工厂持有的引用，未发布包装。 |
| [H63a](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L444-L481) · `HRESULT CHwPipelineShader::Init(const HwPipelineItem *, UINT, IDirect3DVertexShader9 *, IDirect3DPixelShader9 * [DBG: , PCSTR &])` | 保存两接口并分别对非空接口 `AddRef`，得到独立于 H69a 局部引用的持有；并未接管调用方的 COM 引用。`DBG` 下另将缓冲指针收入字段并清空调用方槽，这是实移交，不是复制；发生在参数表调用之前。参数表调用失败时，`Init` 返回该 HRESULT，不在本地撤销已取得的资源，由工厂释放包装触发析构。 |
| [H63a](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L422-L433) · `CHwPipelineShader::~CHwPipelineShader()` | 释放包装持有的两个非空接口；`DBG` 下用 `WPFFree(ProcessHeap, ...)` 归还接管的缓冲。设备字段为借用，本构造／析构不对它增减引用；外部设备寿命不由这里证明。 |

**输出与清理分界：** 前置调用失败时不进入工厂；分配失败时未进入 `Init`，工厂未接管缓冲。进入 `Init` 后即使参数表失败，`DBG` 缓冲已换主：工厂释放包装时清理，H69a 只清理已置空的局部槽。非 `DBG` 不传缓冲槽，始终由 H69a 清理。包装输出在失败路上保持调用方原值，不保证为 `NULL`；这与 H69a 自己初始化的两个局部接口槽不同，也不为原生设备接口的失败写槽新增保证。

**配对与支持（不计定义）：** [H63b 的工厂、私有构造／析构及 `Init` 声明和持有字段](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.h#L44-L137)与实现配对；[H69b](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.h#L120-L124)只配 `DerivePipelineShader` 声明。[构造局部](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderPipeline.cpp#L399-L410)只佐证设备借用和资源槽初始为空；[共享引用计数](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/RefCountBase.cpp#L21-L52)只佐证从零起持及末次 `Release` 触发销毁。`IFC`、`IFCOOM`、`RRETURN` 与 `ReleaseInterfaceNoNULL` 仅作失败分支和清理边支持。

**停止点：** 只登记上述四个原定义，按 [H69（R）和 H63（S）物理归属](../../inventory/m08-device/files-002.md#L50-L63)分别记账；既有局部归还边不是额外定义。权威增量见[局部结转](index.md#pipeline-shader-ownership-local)，不据静态证据推进正式门。
