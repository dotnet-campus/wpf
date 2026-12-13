# HD05 设备渲染状态：独立静态证据

<a id="hd05-methods"></a>

[物理账](files-delta-001.md) · [审查入口](../../checklists/m08-device/delta-001.md#hd05)。只读盘点 `core/hw/d3drenderstate.cpp`（009，1–2047）和 `core/hw/d3drenderstate.h`（010，1–619）至 EOF。键用 `M08-HDF<文件号>-L<名行>`，合并替代体以实现名行为主键。两表均 `SourceLocated / Reviewed / Unmapped`，仅表示静态原体审查。除表中特别指定，限定域为 `CD3DRenderState`；实现表中未标其他返回类型的非构析入口均返回 HRESULT。

## 009：36 个物理体 / 36 个主键

| 名行 | 签名（省略共有类名） | 源级合同 |
|---|---|---|
| 98,99 | `D3DRENDERSTATETYPE AlphaBlendMode::Type(UINT) const`；`DWORD AlphaBlendMode::Value(UINT) const` | 同下标取类型槽与数值槽，范围三项。 |
| 157,158 | `D3DTEXTURESTAGESTATETYPE TextureStageOperation::Type(UINT) const`；`DWORD TextureStageOperation::Value(UINT) const` | 同下标取五个颜色参数／alpha 类型和值；COLOROP 单独存放。 |
| 207,208 | `D3DSAMPLERSTATETYPE FilterMode::Type(UINT) const`；`DWORD FilterMode::Value(UINT) const` | 同下标取 Mag、Min、Mip 对应类型和值。 |
| 606,626 | `CD3DRenderState()`；`~CD3DRenderState()` | 清像素对象数组和管理器指针；析构依次释放数组成员与管理器。 |
| 646,671 | `GetFillMode(D3DFILLMODE*) const`；`GetDepthTestFunction(D3DCMPFUNC*) const` | 分别读 FILLMODE/ZFUNC；成功才转换写出。 |
| 696 | `ResetState()` | 能力、裁剪、流数和各向异性上限交管理器重置。 |
| 717 | `Init(CD3DDeviceLevel1*, IDirect3DDevice9*)` | 借设备，夹取混合级数并建管理器、作废裁剪；文字需 PS≥1.1、至少四级、blend factor 且未禁用。alpha 格式初始化失败只降级；PS 资源初始化失败上传，正常文字滤波为 Linear。 |
| 796 | `SetFilterMode(DWORD, const FilterMode*)` | 按 Mag/Min/Mip 顺序提交，首错停止。 |
| 834,878 | `SetDepthStencilSurfaceInternal(CD3DSurface*)`；`ReleaseUseOfDepthStencilSurfaceInternal(CD3DSurface*)` | 前者借原生表面和尺寸，空传 NULL/0/0；后者仅在有底层表面时要求管理器解除使用。 |
| 913,1002,1137 | `VOID AssertFilterMode(DWORD)`；`VOID AssertAlphaBlendMode()`；`VOID AssertTextureStageOperation(DWORD)` | DBG 外层正文；内部设备读回被 `#if 0` 排除，有效文本为空操作；头各有一个非 DBG 替代体。 |
| 967 | `SetAlphaBlendMode(const AlphaBlendMode*)` | 依次提交 Enable、Src、Dest；首错停止。 |
| 1053 | `SetTextureStageOperation(DWORD, const TextureStageOperation*)` | 先设 COLOROP，逐项设其余五状态，不用纹理时才清本级纹理；不是禁用级接口。 |
| 1213,1274 | `SetConstantRegisters_SolidBrush_PS11(DWORD, UINT)`；`SetConstantRegisters_SolidBrush_PS20(DWORD, UINT)` | 由 RGB 和 `(R+2G+B)/4` 求系数：PS11 从 c1 写五槽（前三为分通道 alpha），PS20 从 c2 写四槽（alpha 向量、全 1、两组 gamma）。 |
| 1332 | `SetClearTypeOffsets(float, float)` | c1 一槽 `(ds,dt,0,0)`。 |
| 1361 | `SetConstantRegisters_TexturedBrush(UINT, float)` | c1 起写五槽，末槽 W 为 effect alpha。 |
| 1410 | `SetRenderState_AlphaSolidBrush()` | 预乘 SrcOver、清 PS/VS、级 0 diffuse、禁级 1。 |
| 1450 | `SetRenderState_Texture(TextureBlendMode, TextureBlendArgument, MilBitmapInterpolationMode::Enum, UINT)` | 选滤波/级操作/混合；不支持的插值失败；无效 blend argument 仅断言。清 PS/VS 后设级 0 和后续遮罩，各级关变换，最终禁 `cMasks+1`。 |
| 1578 | `InitAlphaTextures()` | A8 优先，再 L8、P8；仅 P8 设置线性调色板；无格式 E_FAIL。 |
| 1625 | `InitPixelShaders()` | PS20/11 × L8/非 L8 选择四槽资源 ID，逐槽创建，首错停止；此处不生成着色器。 |
| 1691,1824 | `SetRenderState_Text_ClearType_SolidBrush(DWORD, UINT)`；`SetRenderState_Text_GreyScale_SolidBrush(DWORD, UINT)` | 选各自 PS、清 VS，设颜色源、向量 alpha 混合及槽 0 滤波。PS20 blend factor 强置 alpha=255 防重复计入；PS11 保留颜色 alpha，ClearType 另设槽 1/2 滤波。 |
| 1782,1909 | `SetRenderState_Text_ClearType_TextureBrush(UINT, float)`；`SetRenderState_Text_GreyScale_TextureBrush(UINT, float)` | 分别绑定 CTTB/GSTB、清 VS，预乘混合、纹理常量、槽 0 Linear 与槽 1 文字滤波；GSTB 另写 c0 的灰度权重。 |
| 1954,1983,2009 | `SetColorChannelRed()`；`SetColorChannelGreen()`；`SetColorChannelBlue()` | 各自先设单通道写掩码，再写 c0 的对应单位置 1；失败短路。 |
| 2034 | `RestoreColorChannels()` | 只恢复 RGBA 写掩码，不复原 c0。 |

## 010：43 个物理体 / 40 个新增主键

| 名行 | 限定类 `CD3DRenderState` 的各签名 | 源级合同 |
|---|---|---|
| 111,124,137,148 | `HRESULT SetVertexShaderConstantF(UINT,const float*,UINT)`；`HRESULT SetPixelShaderConstantF(UINT,const float*,UINT)`；`HRESULT SetPixelShaderConstantI(UINT,const int*)`；`HRESULT SetPixelShaderConstantB(UINT,BOOL)` | 四个独立包装直接转发；不拥有缓存。 |
| 160 | `D3DFORMAT GetAlphaTextureFormat() const` | 返回存储的格式。 |
| 225,234 | `HRESULT DisableTextureStage(DWORD)`；`HRESULT SetConvolutionMonoKernel(UINT,UINT)` | 原样转发级号、核尺寸。 |
| 242,253,262,273 | `HRESULT SetTransform(D3DTRANSFORMSTATETYPE,const CMILMatrix*)`；`HRESULT SetWorldTransform(const CBaseMatrix*)`；`HRESULT SetNonWorldTransform(D3DTRANSFORMSTATETYPE,const CMILMatrix*)`；`HRESULT GetTransform(D3DTRANSFORMSTATETYPE,CMILMatrix*) const` | 原样转发矩阵和状态，读写分开。 |
| 284,295,308,313 | `HRESULT SetRenderState(D3DRENDERSTATETYPE,DWORD)`；`HRESULT SetTextureStageState(DWORD,D3DTEXTURESTAGESTATETYPE,DWORD)`；`HRESULT SetDefaultTexCoordIndices()`；`HRESULT DisableTextureTransform(DWORD)` | 前三透传；禁变换写每级 TEXTURETRANSFORMFLAGS=DISABLE。 |
| 322,345,356,365 | `HRESULT SetSamplerState(DWORD,D3DSAMPLERSTATETYPE,DWORD)`；`HRESULT SetTexture(DWORD,IDirect3DBaseTexture9*)`；`HRESULT SetVertexShader(IDirect3DVertexShader9*)`；`HRESULT SetPixelShader(IDirect3DPixelShader9*)` | 转发到管理器 Inline 入口；仅采样 U/V 值零触发对应断言；后三可空。 |
| 374,383,395,404 | `HRESULT Define2DTransforms(const CMatrix<CoordinateSpace::DeviceHPC,CoordinateSpace::D3DHomogeneousClipIPC>*)`；`HRESULT SetStreamSource(IDirect3DVertexBuffer9*,UINT)`；`HRESULT SetIndices(IDirect3DIndexBuffer9*)`；`BOOL IsFVFSet(DWORD) const` | 透传投影、流/步幅、索引与 FVF 查询。 |
| 411,416,425 | `HRESULT Set2DTransformForFixedFunction()`；`HRESULT Set2DTransformForVertexShader(UINT)`；`HRESULT Set3DTransformForVertexShader(UINT)` | 固定功能无寄存器参数，两种 VS 路径透传起始寄存器。 |
| 434,439,444,449 | `MilPointAndSizeL GetClip() const`；`BOOL IsClipSet() const`；`BOOL IsClipSet(const MilPointAndSizeL*) const`；`void SetClip(MilPointAndSizeL)` | 读裁剪、查标志、查指定裁剪、写缓存分别转发。 |
| 454,461,466,471 | `HRESULT SetViewport(const MilPointAndSizeL*)`；`MilPointAndSizeL GetViewport() const`；`HRESULT SetFVF(DWORD)`；`void SetClipSet(BOOL)` | 视口读写、FVF Inline、裁剪标志透传。 |
| 476,483,495 | `void ScissorRectChanged(const MilPointAndSizeL*)`；`HRESULT SetScissorRect(const MilPointAndSizeL*)`；`bool IsDepthStencilSurfaceSmallerThan(UINT,UINT) const` | 通知、可空矩形设置、尺寸比较分别转发。 |
| 519–521 | `VOID AssertFilterMode(DWORD)`；`VOID AssertAlphaBlendMode()`；`VOID AssertPixelShader()` | 非 DBG 空体；前两分别回 009:913/1002；第三是孤立的非 DBG 键。 |
| 522 | `VOID AssertTextureStageOperation(DWORD)` | 非 DBG 空体，回 009:1137。 |
| 537,538 | `BOOL CanDrawText() const`；`BOOL CanDrawTextUsingPS20() const` | 分别返回初始化后的两个旗标。 |

## 条件、声明与数据支持

010:513–523 与 009:898–955、988–1040、1122–1201 对照；三个 `#if 0` 块不是独立方法或有效设备读回。010:517 的 DBG `AssertPixelShader()` 仅声明，本组无配对定义；针对限定名的原生根文本检索也未定位，外部绑定未证。其余外定义声明位 010:95–104、163–202、211–218、503–509、514–517、532–535、540、592、600–615；除上述孤立声明外均回配 009 中的方法，不另计。

009:70–216 三个结构的类型表分别有 3/5/3 项（六个读口已经计键），222–344 十二个 Blend 常量、350–535 十五个纹理级常量、542–594 七个 Filter 常量皆为数据。010:545–584 静态声明配这些表；`sc_abmDestCopy` 是额外声明，本组无初始化，原生根限定名文本检索未定位定义。010:41–78 枚举及前置声明、587–598 成员、009:47 外部实例声明不计方法。

项目 71、009:45 PCH、`hw.h` 19 仅证文本纳入。009:49–50 调试标签、56–59 unknown sentinel、010:38–39 写掩码宏及 `MIL_FORCEINLINE`、SAL、C_ASSERT、断言/错误宏独立归支持，未见本组定义生成宏或显式模板实例。`CGammaHandler` 系数和文字资源 ID 仅记依赖，不生成、不加载资源。旧 [B16](../../checklists/m08-device/checklist-001.md#h02-b16) 的 111/124/137/148 四体只曾作边证、净增原键 0；本次首次由 010 增量键归属。H57 的 `CHwRenderStateManager` 是另两个物理文件的被调实现，H02 与 H57 原键不搬入或重计。

## 候选证据与差集

`Code/WpfGfxShape/Core/Direct3D9Level1DeviceTest.cs` 的私有 `SetTextureState`（808–896 已核片段）以更细参数和委托转发，匹配四种混合值、先清 PS/VS 再写槽 0 三滤波和混合；非法 blend 抛异常，不能据片段认定整条遮罩后续支路等价。`Code/WpfGfxShape/Core/Direct3D9Device.cs:1064–1098` 的 `InitializeTextPixelShadersFromResources()` 按 PS 版本与 L8 选 100/104/108/112，再经描述符与缓存逐槽取对象，失败时额外清除已保存引用；`Direct3D9Objects.cs:267,286` 有委托接线命中，未证明实际运行、资源内容或者原始 ownership 等价。其余方法未确立映射；不凭关键词未命中判未实现。

双向显式体位差集为空：009 36 + 010 43 = 79 体，扣 3 对 DBG/非 DBG 替代体得 **76 规范键**。声明独立待证，76 键仍无确立候选映射，正式支持、有效宏、生产绑定、正式验收待证；四格 `NotRun`，`Stage3=GlobalLocked`。
