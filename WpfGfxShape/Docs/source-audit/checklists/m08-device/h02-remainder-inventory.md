# H02 剩余盘点 · 有限物理窗口

[物理归属](../../inventory/m08-device/files-001.md#L16) · [原组账 B01–B44](checklist-001.md#h02-b01) · [权威计数](index.md#h02-local) · [唯一续接](../../reviews/m01-av/index.md#h02-complete-remainder-next)

本页仅是定义索引和排程辅助，不是第二份方法账。`a`／`b` 分别指 H02a `core/hw/d3ddevice.cpp`、H02b `core/hw/d3ddevice.h`。按物理定义与完整签名对照 B01–B44 的已勾键；以下仅回链命中的原 methodId，不重审其合同、不重新编号。未命中定义先保留签名和位置，不分配 methodId、不预勾。有体按物理文件归属，声明仅回连定义（可在 a 或 b），参数注解不另成签名；同名重载保留，互斥配置的同签名并列保留物理位置，不冒充两个无条件方法。

## 物理窗口

| 文件 | 已登记的物理索引窗口（端点含，仅盘点） | 未覆盖的物理窗口 |
|---|---|---|
| H02a | 1–180（文件前置、自由函数）；[181–820](#h02-remainder-next-window)；[821–2739](#h02a-next-821)；[2740–4500](#h02a-next-2740)；[4501–6519](#h02a-window-4501)；6520–6694（媒体交接、条件自由函数、效果管线至 EOF） | 无未列物理窗口。2740–6519 仅闭合定义间隙与归属，不是全体方法体精读或正式覆盖；待证范围见下。 |
| H02b | 既有 1–332、513–650、1120–1170；本包 [333–512、651–1119](#h02b-remainder-package)。 | 按当前物理窗口无未列区间；不等于头文件正式覆盖、宏展开闭合或方法分母已定。 |

## 已勾键对照（只索引窗口内的定义及其配对声明）

| 物理落点 | 原组账键与处置 |
|---|---|
| b:105–113 | `Create` → [B01/M001](checklist-001.md#h02-b01)；析构 → [B14/M007](checklist-001.md#h02-b14)；均为声明。 |
| b:130–164 | `Enter`、`Leave`、`IsProtected`、`IsEntered` → [B35/M001–M004](checklist-001.md#h02-b35)，均为声明；b:163–164 `IsEnsuringCorrectMultithreadedRendering` 是 M005 的内联定义。 |
| b:237–261、a:6520–6526 | `InitializeIMediaDeviceConsumer` → [B41/M002](checklist-001.md#h02-b41)，a 定义、b 声明；b:241–248 `CheckRenderTargetFormat`／`AssertRenderFormatIsTestedSuccessfully` → [B04/M004–M005](checklist-001.md#h02-b04)；b:250、257、259 分别声明 `Set3DTransforms` [B11/M001](checklist-001.md#h02-b11)、`SetRenderTarget` [B08/M001](checklist-001.md#h02-b08)、`ReleaseUseOfRenderTarget` [B40/M010](checklist-001.md#h02-b40)。 |
| b:263–331 | 声明按顺序：`GetSwapChain` [B28/M001](checklist-001.md#h02-b28)、`MarkUnusable` [B34/M001](checklist-001.md#h02-b34)、`CreateAdditionalSwapChain` [B27/M001](checklist-001.md#h02-b27)、`CreateRenderTarget`／`CreateRenderTargetUntracked` [B25/M001–M002](checklist-001.md#h02-b25)、`GetRenderTargetData` [B26/M001](checklist-001.md#h02-b26)、`CreateVertexBuffer`／`CreateIndexBuffer` [B36/M001–M002](checklist-001.md#h02-b36)、`CreateStateBlock` [B37/M001](checklist-001.md#h02-b37)、`ComposeRects` [B42/M001](checklist-001.md#h02-b42)。 |
| b:513–534 | 声明按顺序：`GetSupportedTextureFormat` [B02/M002](checklist-001.md#h02-b02)、`GetSupportedMultisampleType` [B03/M003](checklist-001.md#h02-b03)、`SetClipRect`／`GetClipRect` [B10/M001–M002](checklist-001.md#h02-b10)。 |
| b:540–571 | b:540、546、548、549 四条身份读口 [B44/M001–M004](checklist-001.md#h02-b44)；b:547 `IsLDDMDevice` [B32/M005](checklist-001.md#h02-b32)；b:556–558 A8/P8/L8 [B02/M003–M005](checklist-001.md#h02-b02)；b:564–569、571 多采样标志 [B03/M004–M005](checklist-001.md#h02-b03)。以上均为定义。 |
| b:592–650 | b:592–596、612–615、647–650 `Get3DVertexBuffer`／`Get3DIndexBuffer`／`GetGlyphBank`／`GetVB_XYZDUV2` → [B40/M005–M008](checklist-001.md#h02-b40)；b:608 `IsExtendedDevice` → [B42/M002](checklist-001.md#h02-b42)；b:617–624 DUV2 `StartPrimitive`、b:642–645 `EndPrimitiveFan` → [B39/M002–M003](checklist-001.md#h02-b39)。以上均为定义；不吸收另两个 `StartPrimitive` 重载。 |
| b:1122–1125、a:6575–6685 | `PrepareShaderEffectPipeline`（a:6575–6642）、`SetPassThroughPixelShader`（a:6655–6669）→ [B14/M002、M001](checklist-001.md#h02-b14)；`Is128BitFPTextureSupported`（a:6681–6685）→ [B15/M001](checklist-001.md#h02-b15)；`SetRenderTargetForEffectPipeline` → [B08/M002](checklist-001.md#h02-b08)，本窗只含该项声明。 |
| b:1143–1151 | `UpdateMetrics(UINT, UINT)` 定义 → [B17/M004](checklist-001.md#h02-b17)；运行时 `g_pMediaControl` 条件不拆方法。 |

## 未勾定义索引：按职责分团（非领审）

表中未写条件即在本物理窗口内未见预处理包裹，不代表已确认生产可达性。b 的成员均为 `CD3DDeviceLevel1`，除特别标注外，有体且无独立配对声明。

| 职责 | 物理定义与签名 |
|---|---|
| 诊断：故障注入 | `void DbgInjectDIE(HRESULT *)`：a:75 为声明，a:79–83 为 `#if !DBG` 内联空体，a:6528–6557 为 `#if DBG` 实现；同一签名、两段互斥物理实现，均未勾。 |
| 诊断：像素放大 | `bool DbgIsPixelZoomMode()`：a:138–170 有体（a:127–171 `#if DBG`）；b:1163–1166 同条件声明，比例全局量不是方法。该职责与故障注入分包。 |
| 能力：mipmap、StretchRect | b:550 `BOOL CanAutoGenMipMap() const`；b:552 `bool CanStretchRectGenMipMap() const`；b:553 `bool CanStretchRectFromTextures() const`。 |
| 能力：混合／通道与裁剪／呈现 | b:554 `bool CanMaskColorChannels() const`；b:555 `bool CanHandleBlendFactor() const`；b:598 `BOOL SupportsScissorRect() const`；b:600 `BOOL SupportsLinearTosRGBPresentation() const`。`SupportsScissorRect` 在 B05 仅直接边，不能当作已勾定义；后续按各自消费合同拆开。 |
| 能力：纹理寻址／尺寸约束 | b:559 `bool SupportsBorderColor() const`；b:561 `bool SupportsNonPow2Conditionally() const`；b:562 `bool SupportsNonPow2Unconditionally() const`；b:573–577 `bool SupportsTextureCap(DWORD) const`。 |
| 能力：各向异性与缓存选型 | b:560 `bool SupportsAnisotropicFiltering() const`；b:585–590 `DWORD GetMaxDesiredAnisotropicFilterLevel() const`；b:602 `const FilterMode *GetSupportedAnistotropicFilterMode() const`（保留原拼写）。 |
| 能力：数量上限与着色器版本 | b:578–582 `DWORD GetMaxStreams() const`、`DWORD GetMaxTextureBlendStages() const`、`DWORD GetMaxSimultaneousTextures() const`、`DWORD GetMaxTextureWidth() const`、`DWORD GetMaxTextureHeight() const`；b:583–584 `DWORD GetVertexShaderVersion() const`、`DWORD GetPixelShaderVersion() const`，版本可独立成包。 |
| 诊断：纯设备行为位 | b:604–606 `bool IsPureDevice() const`，`#if DBG==1`；不并入普通能力读口。创建失败跟踪的 b:54–59 宏路由和 b:759 条件声明配 [a:4761–4770](#h02a-window-4501)。 |
| 资源：管理池选型 | b:610 `D3DPOOL GetManagedPool() const`。独立于既审 Ex 接口读口和资源借用。 |
| 图元：非 DUV2 起始缓冲 | b:626–632 `HRESULT StartPrimitive(CD3DVertexBufferDUV6 **)`；b:634–640 `HRESULT StartPrimitive(CD3DVertexBufferXYZNDSUV4 **)`。B39/M002 仅 DUV2，不能以名称合并重载。 |

## 支持、生成与映射缺口

- a:34–35 引入 PCH 和硬件卡头，a:44–73 是计量和诊断 tag，a:110–115 是分配重试宏；b:27–45 为计量声明、包含及常量，b:54–59 条件跟踪宏，b:103 分配宏入口，b:178–224 的作用域与断言宏均只作支持线索。转发、声明、数据、宏体不先立语义方法键，也不凭外形判生成豁免。
- E2 仍缺宏展开、实际预处理配置、生成／导入产物来源及两架构绑定；`DBG` 与 `DBG==1` 按原拼写保留，不互相替代。正文以物理定义为准，不因 E2 待证推定哪个实现进入生产。
- E1 仍缺候选与生产调用的逐签名映射、能力缓存的消费合同、诊断启用的真实路由和返回／状态观察。本页不判等价、缺实现或零方法。已勾键原 E1/E2 不迁账。

<a id="h02b-remainder-package"></a>
## H02b 剩余物理窗口盘点（同包，不领审）

### 333–512：公共资源与提交入口

按行读完本窗，以名称搜索定位原组账键及 a 侧待查点，再以 `{…}`、`;` 和参数类型决定归属。名称命中（包括体内调用）不单独立项。

| b 物理行 | 分类及回链／待查点 |
|---|---|
| 333–348 | 仅声明：`CreateTexture` [B23/M001](checklist-001.md#h02-b23)；`CreatePixelShaderFromResource`、`CreateVertexShaderFromResource` [B14/M003–M004](checklist-001.md#h02-b14)。 |
| 350–360 | 仅声明，归着色器编译待查：`HRESULT CompilePipelineVertexShader(PCSTR, UINT, IDirect3DVertexShader9 ** const)`、`HRESULT CompilePipelinePixelShader(PCSTR, UINT, IDirect3DPixelShader9 ** const)`；a:4196–4230、4241–4275 为[已登记定义](#h02a-next-2740)，不计 b 定义。 |
| 362–405 | 仅声明：`CreateVertexShader`、`CreatePixelShader` [B14/M006、M005](checklist-001.md#h02-b14)；`CreateLockableTexture`、`CreateSysMemUpdateSurface` [B22/M004、M003](checklist-001.md#h02-b22)；`CreateSysMemReferenceTexture` [B24/M001](checklist-001.md#h02-b24)；`UpdateSurface`、`UpdateTexture` [B22/M001–M002](checklist-001.md#h02-b22)。 |
| 407–430 | `HRESULT StretchRect(CD3DSurface *, const RECT *, CD3DSurface *, const RECT *, D3DTEXTUREFILTERTYPE)` 407–422 有体 → [B21/M002](checklist-001.md#h02-b21)；424–430 目的面为 `IDirect3DSurface9 *` 的重载仅声明 → 同批 M001。 |
| 432–464 | 仅声明：`CreateDepthBuffer` [B38/M001](checklist-001.md#h02-b38)、`CleanupFreedResources` [B40/M011](checklist-001.md#h02-b40)、`Present` [B29/M001](checklist-001.md#h02-b29)、`SetTexture`／`SetD3DTexture`／`DisableTextureTransform` [B13/M001–M003](checklist-001.md#h02-b13)、`SetLinearPalette` [B43/M001](checklist-001.md#h02-b43)。 |
| 465–486 | 仅声明：`SetDepthStencilSurface`、`ReleaseUseOfDepthStencilSurface` [B09/M001–M002](checklist-001.md#h02-b09)；`Clear`、`ColorFill` [B12/M001–M002](checklist-001.md#h02-b12)。 |
| 488–502 | `CD3DResourceManager *GetResourceManager()` 488–491 是内联定义 → [B37/M002](checklist-001.md#h02-b37)；`RenderTexture` [B39/M001](checklist-001.md#h02-b39)、`CopyD3DTexture` [B20/M001](checklist-001.md#h02-b20) 仅声明。 |
| 504–511 | 未勾定义，归纹理需求／能力：`HRESULT GetMinimalTextureDesc(D3DSURFACE_DESC *, bool, DWORD) const`。有体，`::GetMinimalTextureDesc` 是外部调用边，不是此成员的配对定义。 |

本窗未见预处理分支或宏定义；SAL、默认实参及空白不计为独立条目。

### 651–1119：绘制、呈现、私有助手与数据段

| b 物理行 | 分类及回链／待查点 |
|---|---|
| 652–661 | `CHwTVertexBuffer<CD3DVertexXYZDUV8> *GetVB_XYZRHWDUV8()` 652–655 有体 → [B40/M009](checklist-001.md#h02-b40)；657–661 `HRESULT DrawBox(const MilPointAndSize3F *, D3DFILLMODE, DWORD)` 仅声明，a:5081–5270 为[已登记定义](#h02a-window-4501)，归普通绘制待查。 |
| 663–712 | 仅声明：`DrawIndexedTriangleList`／`DrawTriangleList`／`DrawTriangleStrip` [B17/M001–M003](checklist-001.md#h02-b17)；`DrawIndexedTriangleListUP`／`DrawPrimitiveUP` [B18/M001–M002](checklist-001.md#h02-b18)；`DrawVideoToSurface` [B41/M001](checklist-001.md#h02-b41)；`CheckDeviceState` [B34/M002](checklist-001.md#h02-b34)。 |
| 714–736 | 714 `BOOL SupportsGetScanLine() const`、716–723 `HRESULT GetRasterStatus(UINT, D3DRASTER_STATUS *)` 有体 → [B30/M001–M002](checklist-001.md#h02-b30)；`WaitForVBlank` 仅声明 → 同批 M003；`GetNumQueuedPresents` [B32/M001](checklist-001.md#h02-b32)、`AdvanceFrame` [B33/M001](checklist-001.md#h02-b33) 均仅声明。 |
| 738–756 | 738–741 `void Use(const CD3DResource &)`、743–746 `UINT EnterUseContext()`、748–751 `void ExitUseContext(UINT)`、753–756 `bool IsInAUseContext() const` 均有体 → [B40/M001–M004](checklist-001.md#h02-b40)；管理器同名调用不另立键。 |
| 758–761 | `#if DBG==1`：759 `static void DbgTraceDeviceCreationFailure(UINT, PCSTR, HRESULT)` 仅声明，配 [a:4761–4770](#h02a-window-4501)，b:54–59 是既记的条件宏路由；760 `const IDirect3DDevice9 *DbgGetID3DDevice9() const` 是未勾内联定义。二者均归诊断待查，声明与读口不合并。 |
| 764–787 | 仅声明：构造、`Init` [B01/M002–M003](checklist-001.md#h02-b01)；`GatherSupportedTextureFormats` [B02/M001](checklist-001.md#h02-b02)；`GetMaxMultisampleTypeWithDepthSupport`／`GatherSupportedMultisampleTypes` [B03/M001–M002](checklist-001.md#h02-b03)。 |
| 789–816 | 仅声明：`GetRenderTargetFormatTestEntry`／`TestRenderTargetFormat`／`TestGetDC` [B04/M003、M001、M002](checklist-001.md#h02-b04)；`TestLevel1Device` [B05/M001](checklist-001.md#h02-b05)；`CheckBadDeviceDrivers` [B06/M001](checklist-001.md#h02-b06)；`BeginScene`／`EndScene` [B07/M001–M002](checklist-001.md#h02-b07)；`SetSurfaceToClippingMatrix` [B10/M003](checklist-001.md#h02-b10)。 |
| 818–861 | 仅声明：`FlushBufferFan` [B39/M004](checklist-001.md#h02-b39)；`DrawLargePrimitiveUP` [B19/M001](checklist-001.md#h02-b19)；`UpdateMetrics(UINT, UINT)` 838–840 配同文件 1143–1151 [B17/M004](checklist-001.md#h02-b17)，不计 a；`ResetMarkers`／`InsertGPUMarker` [B31/M002、M001](checklist-001.md#h02-b31)；`IsConsumedGPUMarker`／`FreeMarkerAndItsPredecessors` [B32/M003–M004](checklist-001.md#h02-b32)。 |
| 863–903 | 863–875 `HRESULT HandleDIE(HRESULT)` 有体，`MIL_FORCEINLINE` 不另立键 → [B17/M005](checklist-001.md#h02-b17)；`PresentWithGDI`／`PresentWithD3D`／`HandlePresentFailure` [B29/M004、M002、M003](checklist-001.md#h02-b29)、`ConsumePresentMarkers` [B32/M002](checklist-001.md#h02-b32) 均仅声明。 |
| 905–939 | 均为内联定义：905–908 `void SetGPUMarkersAsEnabled()`、910–914 `void DisableGPUMarkers()`、916–919 `bool AreGPUMarkersEnabled() const`、921–924 `void SetGPUMarkersAsTested()`、926–929 `bool AreGPUMarkersTested() const` → [B31/M003–M007](checklist-001.md#h02-b31)；931–934 `void SetGPUMarkersAsConsumed()`、936–939 `bool HaveGPUMarkersBeenConsumed() const` → [B32/M006–M007](checklist-001.md#h02-b32)。标志宏引用不另计。 |
| 941–1069 | 私有数据段（对象与缓冲、能力缓存、场景／失效、资源／锁、计量及呈现标记等）；模板类型成员、注释内旧字段和访问标记均非方法。 |
| 1071–1103 | `#if DBG_STEP_RENDERING`：未勾内联诊断定义 1073–1076 `void DbgBeginStepRenderingPresent()`、1077–1080 `void DbgEndStepRenderingPresent()`、1081–1083 `bool DbgInStepRenderingPresent() const`、1095–1097 `BOOL DbgCanShrinkRectLinear() const`；1085–1093 `HRESULT DbgSaveSurface(CD3DSurface *, const MilPointAndSizeL &)`、`HRESULT DbgRestoreSurface(CD3DSurface *, const MilPointAndSizeL &)` 仅声明，分别配 [a:4979–5030、5033–5066](#h02a-window-4501)。1100–1101 为字段。 |
| 1105–1119 | `#if DBG` 仅日志、线程检查与统计字段，1117 条件闭合；1118–1119 空行。1120 起回到已登记效果窗，边界只读到声明确认，无新增覆盖。 |

搜索命中以物理体、分号和条件包裹复核；本窗没有新增 `#define`。只有 b 内联定义归 b；表中 a 点位未展开实际定义体，不代表已覆盖或已确认生产绑定。预处理配置、宏展开、生成及 x86/x64 绑定仍待 E2；调用／行为映射仍待 E1。

<a id="h02-remainder-next-window"></a>
## H02a:181–820 cpp 起始窗口（盘点完成，不重审）

`d3ddevice.cpp` 实读 181–820（含端点）；末条定义在 820 闭合，未跨窗读取。下列定义均为 `CD3DDeviceLevel1` 成员，按完整签名匹配原 B 键；b 侧位置沿用原账配对声明，未重读头文件。

| a 物理定义 | 签名 | 原键与配对声明 |
|---|---|---|
| 182–222 | `HRESULT Create(IDirect3DDevice9 *, const CDisplay *, IMILPoolManager *, DWORD, CD3DDeviceLevel1 ** const)` | [B01/M001](checklist-001.md#h02-b01)，b:105–111 |
| 233–299 | `CD3DDeviceLevel1(IMILPoolManager *, DWORD)` | [B01/M002](checklist-001.md#h02-b01)，b:764–767 |
| 313–586 | `HRESULT Init(IDirect3DDevice9 *, const CDisplay *)` | [B01/M003](checklist-001.md#h02-b01)，b:769–772 |
| 598–694 | `void GatherSupportedTextureFormats(IDirect3D9 *)` | [B02/M001](checklist-001.md#h02-b02)，b:774–776 |
| 711–757 | `D3DMULTISAMPLE_TYPE GetMaxMultisampleTypeWithDepthSupport(IDirect3D9 *, D3DFORMAT, D3DFORMAT, D3DMULTISAMPLE_TYPE) const` | [B03/M001](checklist-001.md#h02-b03)，b:778–783 |
| 770–820 | `void GatherSupportedMultisampleTypes(IDirect3D9 *)` | [B03/M002](checklist-001.md#h02-b03)，b:785–787 |

- **本窗差集：** 六处定义均命中既有勾键，无未勾定义；a:821–6519 的后续盘点见下方各独立窗口，不归本窗。调用点不代表被调定义已读。
- **条件实读范围：** a:295–298 `#if DBG_STEP_RENDERING`（构造体内），a:446–451 `#if DBG`（`Init` 体内）；均不包裹完整定义。a:419–423 为 `#pragma warning` push／disable／pop 及夹在其中的 `ENTER_DEVICE_FOR_SCOPE` 调用，不是条件定义。a:343、362、475 的 `TRACE_DEVICECREATE_FAILURE` 仅为宏调用，条件路由沿用 b:54–59 的既有记录；没有展开或确认生产配置。a:278–282 的 `g_pMediaControl` 是运行时条件，不另立项。
- **非定义实读范围：** a:181、223–232、300–312、587–597、695–710、758–769 仅分隔、注释或空行；定义区间内的局部声明、SAL 注解及宏调用不另计。本窗无独立声明或 `#define`。E1／E2 不迁账、不闭合。

<a id="h02a-next-821"></a>
## H02a:821–2739（已盘窗口，补录，不重读整窗）

下表按物理顺序回链原勾键；同一行多项的区间及键均按列内顺序对应。窗口内的定义间隙不立新键；例如 a:1376–1387 是说明块，后面的 `HwCaps` 定义仍归物理文件 H02a；a:1552–1556 是定义体内的 pragma/入口宏调用，不单计。定义定位不等于宏展开、配置绑定或合同复核。

| H02a 物理定义区间 | 定义 | 复用原键 |
|---|---|---|
| 832–867 | `~CD3DDeviceLevel1` | [B14/M007](checklist-001.md#h02-b14) |
| 886–906；908–934；945–969；981–1004 | `Enter`；`Leave`；`IsProtected`；`IsEntered` | [B35/M001–M004](checklist-001.md#h02-b35) |
| 1016–1235；1351–1375；1500–1534；1547–1587；1600–1625 | `TestRenderTargetFormat`；`TestGetDC`；`GetRenderTargetFormatTestEntry`；`CheckRenderTargetFormat`；`AssertRenderFormatIsTestedSuccessfully` | [B04/M001–M005](checklist-001.md#h02-b04) |
| 1247–1338；1388–1488 | `TestLevel1Device`；`HwCaps::CheckDeviceLevel1` | [B05/M001–M002](checklist-001.md#h02-b05) |
| 1637–1694；1706–1780 | `CheckBadDeviceDrivers`；`MarkUnusable` | [B06/M001](checklist-001.md#h02-b06)；[B34/M001](checklist-001.md#h02-b34) |
| 1792–1826；1838–1868；1882–1931；1943–1963；1974–2079 | `GetSwapChain`；`CreateRenderTarget`；`CreateRenderTargetUntracked`；`GetRenderTargetData`；`CreateAdditionalSwapChain` | [B28/M001](checklist-001.md#h02-b28)；[B25/M001–M002](checklist-001.md#h02-b25)；[B26/M001](checklist-001.md#h02-b26)；[B27/M001](checklist-001.md#h02-b27) |
| 2090–2125；2127–2162；2173–2203 | `CreateVertexBuffer`；`CreateIndexBuffer`；`ComposeRects` | [B36/M001–M002](checklist-001.md#h02-b36)；[B42/M001](checklist-001.md#h02-b42) |
| 2218–2271；2282–2308 | `CreateTexture`；`CreateStateBlock` | [B23/M001](checklist-001.md#h02-b23)；[B37/M001](checklist-001.md#h02-b37) |
| 2319–2379；2397–2492；2510–2557；2573–2594；2608–2622；2636–2670 | `CreateLockableTexture`；`CreateSysMemUpdateSurface`；`CreateSysMemReferenceTexture`；`UpdateSurface`；`UpdateTexture`；`StretchRect`（cpp 原定义） | [B22/M004、M003](checklist-001.md#h02-b22)；[B24/M001](checklist-001.md#h02-b24)；[B22/M001–M002](checklist-001.md#h02-b22)；[B21/M001](checklist-001.md#h02-b21) |
| 2684–2739（前段） | `SetRenderTargetForEffectPipeline(CD3DSurface *)` | [B08/M002](checklist-001.md#h02-b08)；b:1124 仅声明。2739 是物理窗口断点，不是定义尾；定点确认 2740 `Cleanup` 至 2753 `}` 是同一键的后段。 |

<a id="h02a-next-2740"></a>
## H02a:2740–4500（串行物理盘点）

先按工作区文本索引与原账建立归属，定义首尾与间隙分开核对。已勾仅回链；未勾不分配 methodId。

| H02a 区间 | 定义（除标注外均为 `CD3DDeviceLevel1` 成员） | 归属 |
|---|---|---|
| 2740–2753；2769–2876 | `SetRenderTargetForEffectPipeline`（前窗收尾）；`SetRenderTarget` | [B08/M002、M001](checklist-001.md#h02-b08) |
| 2890–2926；2938–3030；3042–3058；3069–3074 | `ReleaseUseOfRenderTarget`；`Clear`；`ColorFill`；`CleanupFreedResources` | [B40/M010](checklist-001.md#h02-b40)；[B12/M001–M002](checklist-001.md#h02-b12)；[B40/M011](checklist-001.md#h02-b40) |
| 3092–3103 | 文件局部自由函数 `static void FillCurrentCumulativeMax(DWORD *, DWORD *, DWORD *, DWORD)` | [B45/M001](checklist-001.md#h02-b45)；`Present` 中调用不是定义，不重计 B29。 |
| 3117–3283；3294–3395；3411–3490；3502–3669 | `Present`；`PresentWithD3D`；`HandlePresentFailure`；`PresentWithGDI` | [B29/M001–M004](checklist-001.md#h02-b29) |
| 3680–3717；3728–3742；3753–3764 | `SetTexture`；`SetD3DTexture`；`DisableTextureTransform` | [B13/M001–M003](checklist-001.md#h02-b13) |
| 3775–3794；3805–3817；3830–3868 | `BeginScene`；`EndScene`；`FlushBufferFan` | [B07/M001–M002](checklist-001.md#h02-b07)；[B39/M004](checklist-001.md#h02-b39) |
| 3880–3919；3931–4083 | `Set3DTransforms`；`SetSurfaceToClippingMatrix` | [B11/M001](checklist-001.md#h02-b11)；[B10/M003](checklist-001.md#h02-b10) |
| 4096–4139；4152–4185 | `CreatePixelShaderFromResource`；`CreateVertexShaderFromResource` | [B14/M003–M004](checklist-001.md#h02-b14) |
| 4196–4230；4241–4275 | `HRESULT CompilePipelineVertexShader(PCSTR, UINT, IDirect3DVertexShader9 ** const)`；`HRESULT CompilePipelinePixelShader(PCSTR, UINT, IDirect3DPixelShader9 ** const)` | [B47/M001–M002](methods-device-shader-profile-resource.md#h02-b47)；b:350–360 是配对声明，创建助手仅回链 B14。 |
| 4287–4307；4318–4338；4351–4459 | `CreateVertexShader`；`CreatePixelShader`；`RenderTexture` | [B14/M006、M005](checklist-001.md#h02-b14)；[B39/M001](checklist-001.md#h02-b39) |
| 4476–4500（前段） | `GetSupportedTextureFormat` | [B02/M002](checklist-001.md#h02-b02)；原账全定义 4476–4584，4500 断在体内。 |

回读此表后，分批查成员限定名（含返回类型同一行）、非限定函数名、预处理指令和原账键，再逐一定点读表中相邻定义之间的间隙。a:3075–3116 除已列文件局部函数外只有空行／注释；其余间隙均为空行／注释。2991–3026、3147–3159、3225–3231、3529–3531 的条件均在既有定义体内，不拆新定义。2740 是跨窗收尾，4500 仍在 B02/M002 体内。本窗定义差集仍为所列三项。Shader 两项只核签名、声明、条件与起止边界，不读体内实现、不追底层。

<a id="h02a-window-4501"></a>
## H02a:4501–6519（串行物理盘点）

先对照索引和原勾键，再定点核相邻定义间隙、条件指令及两端边界。下表均为 `CD3DDeviceLevel1` 成员；源起点含返回类型，不一致时仅在此记物理边界，不改原账键。

| H02a 区间 | 定义 | 归属 |
|---|---|---|
| 4501–4584（后段）；4596–4619 | `GetSupportedTextureFormat`；`GetSupportedMultisampleType` | [B02/M002](checklist-001.md#h02-b02)（与 4476–4500 同体）；[B03/M003](checklist-001.md#h02-b03) |
| 4632–4717；4728–4749 | `SetClipRect`；`GetClipRect` | [B10/M001–M002](checklist-001.md#h02-b10) |
| 4761–4770 | `static void DbgTraceDeviceCreationFailure(UINT, PCSTR, HRESULT)`（`static` 在 b 声明） | [B46/M001](checklist-001.md#h02-b46)；a:4760–4771 `#if DBG==1`；b:759 仅声明，b:54–59 是宏路由，不另计。 |
| 4782–4835；4847–4897；4910–4940；4955–4975 | `CreateDepthBuffer`；`SetDepthStencilSurface`；`ReleaseUseOfDepthStencilSurface`；`SetLinearPalette` | [B38/M001](checklist-001.md#h02-b38)；[B09/M001–M002](checklist-001.md#h02-b09)；[B43/M001](checklist-001.md#h02-b43) |
| 4979–5030；5033–5066 | `HRESULT DbgSaveSurface(CD3DSurface *, const MilPointAndSizeL &)`；`HRESULT DbgRestoreSurface(CD3DSurface *, const MilPointAndSizeL &)` | [B46/M002–M003](checklist-001.md#h02-b46)；a:4978–5067 `#if DBG_STEP_RENDERING`；b:1085–1093 为同条件配对声明。 |
| 5081–5270 | `HRESULT DrawBox(const MilPointAndSize3F *, const D3DFILLMODE, const DWORD)` | [B45/M002](checklist-001.md#h02-b45)；b:657–661 仅声明，值参顶层 `const` 不产生重载。定义在 `DBG_STEP_RENDERING` 闭合后，不并入诊断包。 |
| 5285–5457；5468–5493；5504–5523；5534–5553 | `DrawIndexedTriangleListUP`；`DrawIndexedTriangleList`；`DrawTriangleList`；`DrawTriangleStrip` | [B18/M001](checklist-001.md#h02-b18)；[B17/M001–M003](checklist-001.md#h02-b17) |
| 5566–5698；5710–5737；5752–5965 | `DrawLargePrimitiveUP`；`CopyD3DTexture`；`DrawPrimitiveUP` | [B19/M001](checklist-001.md#h02-b19)；[B20/M001](checklist-001.md#h02-b20)；[B18/M002](checklist-001.md#h02-b18) |
| 5981–6004；6015–6063；6075–6128 | `DrawVideoToSurface`；`CheckDeviceState`；`WaitForVBlank` | [B41/M001](checklist-001.md#h02-b41)；[B34/M002](checklist-001.md#h02-b34)；[B30/M003](checklist-001.md#h02-b30) |
| 6139–6157；6169–6214；6226–6237；6249–6294 | `ResetMarkers`；`ConsumePresentMarkers`；`AdvanceFrame`；`GetNumQueuedPresents` | [B31/M002](checklist-001.md#h02-b31)；[B32/M002](checklist-001.md#h02-b32)；[B33/M001](checklist-001.md#h02-b33)；[B32/M001](checklist-001.md#h02-b32) |
| 6307–6414；6430–6477；6488–6518 | `InsertGPUMarker`；`IsConsumedGPUMarker`；`FreeMarkerAndItsPredecessors` | [B31/M001](checklist-001.md#h02-b31)；[B32/M003–M004](checklist-001.md#h02-b32)。M003 实际闭括号在 6477。 |

边界：6519 是空行，6520 起是既列 B41/M002，不并入本窗。定义间隙除上列两组预处理包裹外均为空行／注释；初查快照中，本窗 28 个定义起点有 24 个已有勾键、4 个未勾，4501–4584 是既有键的跨窗后段，不另计。2740–6519 的物理定义差集合计 7 项（前窗 3、后窗 4），不是全 H02 的未勾总数。

未闭合范围：a:2740–6519 中表列定义的体内未逐行核对（Shader 两项分别止于签名和括号边界）；索引、间隙和物理条件不证明宏展开、生成或导入体、有效配置／生产可达性及 x86/x64 绑定，也不证明 E1 行为映射。本轮不据此封完整方法分母。

<a id="h02-next-present-metrics-helper"></a>
## 已交付：绘制计量到呈现发布（B45）

[已写证据](checklist-001.md#h02-b45)包含 a:3092–3103 的计量发布助手与 a:5081–5270 的 `DrawBox`；`Present` 三个消费点只作边证，不重计 B29。原盘点七项为 B45 前快照，本批结转两项，留下三个条件诊断及两个未审 Shader 编译入口；不将物理窗差集当作全组余额。

**B45 结转：** 静态 Reviewed 净增 2，至 [126（H02a 90、H02b 36）](index.md#h02-local)。H02 仍 PendingExpansion，完整分母 Unknown / MethodInventoryIncomplete；正式父子门不动，四格 NotRun，Stage3=GlobalLocked。

## 已交付：三个条件诊断（B46）

[a:4761–4770、4979–5030、5033–5066](checklist-001.md#h02-b46) 三个原定义已逐签名结转；现状见[权威账](index.md#h02-local)。B46 后剩下的两个 Shader 入口已由 [B47](methods-device-shader-profile-resource.md#h02-b47) 按普通 API、所有权和 HRESULT 结转。2740–6519 两窗原七项差集至此归零，不是全组余额。头文件余项、宏实际绑定和完整分母仍待证。
