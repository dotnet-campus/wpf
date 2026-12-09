# M08 H73 普通纹理渲染目标：创建、表面交接与释放

<a id="h73-texture-target-lifetime-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-serial-after-h72)领取 [H73／R／C7](../../plans/m08-device/queue-001.md#L73)，归属 [H73a／H73b](../../inventory/m08-device/files-002.md#L70-L71)。仅核 `CHwTextureRenderTarget` 的目标表面生命周期：创建、取得第 0 级表面、有效性和借用、失败回收及销毁。以下物理键＋定义首行为局部键，不新造正式 methodId；勾选仅为 `SourceLocated / Reviewed`（原生有限静态），不是等价或验收。

## H73a · 逐签名证据（H73b 为配对声明）

- [x] H73a:26 · [`HRESULT Create(UINT, UINT, __inout_ecount(1) CD3DDeviceLevel1 *, DisplayId, BOOL, __deref_out_ecount(1) CHwTextureRenderTarget ** const DBG_STEP_RENDERING_COMMA_PARAM(__inout_ecount_opt(1) CHwDisplayRenderTarget *))`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L25-L83) · h29–37。设备入口是断言前提；先清输出，再检查 A8R8G8B8 格式。忽略 `fForBlending`，固定 PBGRA32bpp／A8R8G8B8，不选 scRGB。分配成功后加一引用再 `Init`；成功交付该引用，格式／分配／初始化失败保留首个 HRESULT 并在共同出口归还非空目标、清输出；本体不做软件回退。
- [x] H73a:94 · [`HRESULT GetSurfaceDescription(UINT, UINT, __out_ecount(1) D3DSURFACE_DESC &) const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L93-L142) · h58–62。先写所选格式、TEXTURE／RENDERTARGET／DEFAULT、无多重采样与请求尺寸；以 `TRUE` 和允许条件 NPOT／忽略格式标志提交描述。负 HRESULT 直返，`S_FALSE` 转 `WGXERR_UNSUPPORTEDTEXTURESIZE`，否则若宽高改变则拒为 `WGXERR_UNSUPPORTED_OPERATION`；不以调整后的尺寸继续分配。失败不承诺恢复此前描述。
- [x] H73a:151 · [`CHwTextureRenderTarget(__inout_ecount(1) CD3DDeviceLevel1 *, MilPixelFormat::Enum, D3DFORMAT, DisplayId)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L151-L167) · h43–48。向基类转交设备、格式和关联显示器；纹理与设备位图初始化为空，内容失效标记为 `false`；构造本身不分配纹理或绑定设备槽。
- [x] H73a:176 · [`~CHwTextureRenderTarget()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L176-L199) · h50 为虚析构。仅 `DBG_STEP_RENDERING` 下归还并清父目标。纹理非空且仍有效才进入设备作用域标记可淘汰；空纹理（含部分初始化）或已失效纹理跳过标记。随后归还本层纹理、设备位图引用；可淘汰不等于立即销毁，不撤销外部持有的引用，也不在本层显式解绑设备槽。
- [x] H73a:212 · [`bool IsValid() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L211-L215) · h155。直接读纹理有效性，不检查空指针；适用于完成初始化的目标，不等同于缓存位图内容是否过期，也不自行重建设备资源。
- [x] H73a:225 · [`CD3DVidMemOnlyTexture *GetTextureNoRef()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L224-L228) · h157。直接返回成员指针，无 `AddRef`、无有效性探测；借用不延长纹理寿命。
- [x] H73a:270 · [`HRESULT Init(UINT, UINT DBG_STEP_RENDERING_COMMA_PARAM(__inout_ecount_opt(1) CHwDisplayRenderTarget *))`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L269-L350) · h52–56。先要求设备缓存索引，再计算描述，分配单级、初始不可淘汰、无共享句柄的显存纹理；取第 0 级表面到基类成员后才写宽高并初始化基类。步进渲染分支在前述步骤成功后才保存并加引用父目标。首错跳清理并归还、清空目标表面；已取得纹理由 `Create` 的失败清理触发析构归还，不把尺寸复位当成本方法的承诺。

## 绑定、引用与复用边

- [取表面引用](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dtexture.cpp#L193-L244)成功才写出加过引用的表面；[基类构析](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L39-L106)持设备引用，正常销毁时在设备作用域归还表面等资源，再归还设备；析构仍要求调用方满足线程保护。`Init` 失败先清表面成员，基类析构不会再次归还该引用。[释放宏](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/UtilMisc.h#L67-L71)区分清指针与仅归还。
- [基类实际绑定](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L3090-L3108)按 3D 状态选表面并传播 `SetRenderTarget` 失败；这和 `Init` 仅取得并保存表面不同。设备侧沿用 [H02 B08](checklist-001.md#h02-b08) 的同目标短路、槽 0、视口／裁剪及场景状态证据；格式探测和通用分配沿用 [H02 B04](checklist-001.md#h02-b04)／[B23](checklist-001.md#h02-b23)，不重复计数。[原生中间目标消费边](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrt.cpp#L2187-L2248)成功接走目标引用，选定硬件后 `Create` 失败直接走清理，不在该分支改走软件。
- 配对声明、字段 h179–185、分配／COM 宏、条件支持、H02 已审定义、基类及包装边均非本批新增定义；接口查询、绘制／内容失效、位图缓存出口和其它转发未在本批结转。H73b 本片仅核上述声明，不据此宣称整组分母已知。

## C7 候选与待证

- [候选工厂](../../../Code/WpfGfxShape/Core/Direct3D9TextureRenderTarget.cs#L259-L309)清空输出、进入设备保护、检查格式，成功才发布候选目标；默认 `Pbgra32Bpp`，也接受 `Prgba128BppFloat` 并探测对应格式，不同于原生固定 PBGRA32bpp。工厂内的 `catch` 仅覆盖初始化段的 `COMException`／`OutOfMemoryException`，不能推定此前格式探测与守卫的异常也会转换。
- [候选描述与初始化](../../../Code/WpfGfxShape/Core/Direct3D9TextureRenderTarget.cs#L311-L421)同样拒绝尺寸调整、要求缓存索引，用[单级非共享入口](../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L4338-L4351)，取第 0 级表面再构造表面目标；描述把任意非零成功码映射为不支持尺寸，原生仅特判 `S_FALSE`。负 HRESULT 的表面初始化经[交接例程](../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L670-L686)处置失败对象；`finally` 归还尚留局部变量的纹理、表面目标，不能将此推为所有异常点均已证明引用配对。
- [候选有效性和借用](../../../Code/WpfGfxShape/Core/Direct3D9TextureRenderTarget.cs#L79-L110)多出已处置守卫；可空纹理使 `IsValid` 返回 `false`，借用仍无加引用。[候选 Dispose](../../../Code/WpfGfxShape/Core/Direct3D9TextureRenderTarget.cs#L517-L537)有幂等标记，于设备作用域内对有效纹理标记可淘汰，依次释放并清纹理、设备位图、表面目标；原生则在派生／基类之间分层归还。只记可见顺序，不推断实际驱动资源销毁或解绑时点。
- [反向消费边](../../../Code/WpfGfxShape/Core/Direct3D9SurfaceRenderTarget.cs#L2344-L2401)在可走硬件时默认绑定到 `TryCreate`，默认委托忽略传入的混合标志；也允许外部替换工厂。硬件工厂失败不在该分支重试软件，成功才发布目标。这是默认静态调用链，不证明实际调用未替换委托。
- `NeedsEvidence`：有效生产配置、注入工厂选择、实际设备绑定与释放序列、各分配／初始化失败点的引用配对，以及 x86／x64 验收均未闭合。后续取证需核默认与注入工厂的真实选路，逐边确认失败时输出未发布、引用仅归还一次，并区分资源有效性与缓存内容状态；不据静态形状判等价、缺实现或确认问题。四格 `NotRun`，`Stage3=GlobalLocked`。[局部权威账](index.md#h73-texture-target-lifetime-local)。
