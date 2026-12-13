# I14-P03 · 接口、GUID、原型与生产消费

Owner `M10-S2-I14` · [物理键](../../inventory/m10-abi/files-002.md#L42) · [队列](../../plans/m10-abi/queue-001.md#L59) · [原账](checklist-003.md#i14-task) · [权威账](index.md#i14-local) · [动态](../../reviews/m01-av/index.md#m10-i14-p03-next)。原生路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx`，候选相对 `WpfGfxShape/Code/WpfGfxShape`。

<a id="i14-p03-guid"></a>
## NE01 · 全头文件、IID 与原型

`include/wgx_render.h:1–1004`：`:22–26` 在 include guard 外引入 SAL/WIC、I15 render types、I11 effect types 和 `factory.hpp`；`:29–35` guard、`#pragma once`、`MILAPI=WINAPI` 与 [P02 的矩形别名](i14-p02-data-layout.md#i14-p02-layout)；`:41–100` 只对 IID 施加 `_WIN32 && !_NO_COM`；`:122–169` C++ 前置、别名与链接保护；`:186,188` 两个函数原型；`:199–995` 是接口声明（含嵌套 `SourceState`），不是定义；`:996–1004` 关闭 C++ linkage、接 [I12](i12-hresult-static-closure.md) 并闭 guard。`std.h:359–372` 是原生聚合入口；没有从文件后缀、宏或 `extern "C"` 推断有效 C 构建、IID 发射或 DLL 导出。

21 条有效 `DEFINE_GUID`：共享尾部 `a8f2-4877-ba0a-fd2b6645fb94` 的 13 个前缀为 `00000002` CoreFactory、`00000020` RenderTarget、`00000131` Mesh、`00000132` Mesh3D、`00000141` Media、`00000143` WmpFactory、`00000201` RenderTargetBitmap、`00000202` RenderTargetHWND、`00000400` EffectList、`00000500/501/502/504` Shader/Diffuse/Specular/Emissive（后 3 个简写补齐 8 位）。已废注释不算 IID。

| 非共享 IID | 值与静态接线 |
|---|---|
| DynamicResource `:57` | `8cb53eb7-d409-4066-9487-c0d4152fe80a`；候选查询，非候选对象必然发布。 |
| EventProxy `:82` | `342efd8b-669a-4d16-b163-d75f5ffd1a10`；候选 `Abi/EventProxyExports.cs:83–89` 发布。 |
| CompositionService / RemoteCompositionConnection / MILSerializable `:87,90,92` | `0bf5397b-b415-4ea4-892f-d8cb20273b58` / `51a1ed10-269c-4a32-abab-3ef791e6c951` / `b573c267-017d-4722-847e-466f99fff86c`；本头无接口本体。 |
| WGXBitmapSource / WGXBitmapLock / WGXBitmap `:95,97,99` | `dd0bf622-0650-4a1e-b20f-4b4ab6edfca3` / `d5ec87d4-5fdc-4b77-a924-8c0ede170a2e` / `c46d6fde-0e59-4cfd-89b1-c935906dfbd9`；候选 `Abi/SoftwareBitmap.Mil.cs:9–11`、`Abi/WicBitmapAdapter.cs:12–16,80–88`，WIC 与 MIL 视图按 IID 区分。 |

`HRESULT WINAPI MILCreateFactory(IMILCoreFactory **, UINT)` 声明配对 `core/api/api_factory.cpp:29–65`（A05，空输出／版本校验、转移工厂），原 `.def:14` 与 `FactoryMaker.cs:32` → `UnsafeNativeMethodsMilCoreApi.cs:1087` 的 EntryPoint 相合；候选 `Abi/BitmapRenderTargetExports.cs:62–73` 显式 Stdcall 导出。版本归 I16，不重计。`HRESULT WINAPI MILCreateEffectList(IMILEffectList **)` 配对 `common/effects/effectlist.cpp:585–605`（分配、AddRef，调用者 `BrushRealizer.cpp:760`、`drawingcontext.cpp:1464,2816`），不在原 `.def:1–141`；候选 `Abi/MilEffectList.cs:35–50` 是内部构建，`Core/Direct3D9SoftwareImageRenderer.cs:43` 消费。注释的 `MILCreateFactory2` 无本地原型，不是托管包装类名 `MILFactory2` 所指的独立导出。

<a id="i14-p03-slots"></a>
## NE02 · 17 个接口的声明槽，按基类后顺序

编号是普通 C++ `IUnknown` 三槽后的源码推算，不是运行时 vtable 收据。默认返回 HRESULT；以下显式标出其他返回类型。非 `PURE` 的声明仍无本地体：Factory QueryCaps、BitmapTarget Queued、Mesh3D 四个 Copy、Media NeedUIFrameUpdate、WmpFactory CreateWmpOcx、EventProxy RaiseEvent。`IMILMesh`、两个 composition 前置名及 Serializable 不补槽。

| 接口／I14b | 自有槽（按零基槽号顺序） |
|---|---|
| `IMILCoreFactory : IUnknown` `:199–244` | **3–7** UpdateDisplayState(bool*,int*)；QueryCurrentGraphicsAccelerationCaps(bool,ULONG*,caps*) → void；CreateBitmapRenderTarget(UINT,UINT,format,float,float,flags,target**)；CreateSWRenderTargetForBitmap(IWICBitmap*,target**)；CreateMediaPlayer(IUnknown*,bool,media**)。 |
| `IMILRenderTarget : IUnknown` `:261–283` | **3–6** GetBounds(MilRectF*) → void；Clear(const MilColorF*,const CAliasedClip* = NULL)；Begin3D(const MilRectF&,AA,bool,float)；End3D()。 |
| `IMILRenderTargetBitmap : IMILRenderTarget` `:302–323` | **7–10** GetBitmapSource(IWGXBitmapSource**)；GetCacheableBitmapSource(IWGXBitmapSource**)；GetBitmap(IWGXBitmap**)；GetNumQueuedPresents(UINT*)。 |
| `IMILRenderTargetHWND : IMILRenderTarget` `:343–403` | **7–17** SetPosition；GetInvalidRegions(只读 MilRectF 借用视图、计数、bool*)；UpdatePresentProperties；Present；ScrollBlt(RECT×2)；Invalidate(可空 MilRectF)；GetIntersectionWithDisplay → void；WaitForVBlank；AdvanceFrame → void；GetNumQueuedPresents；CanAccelerateScroll(bool*)。和 BitmapTarget 的同名方法槽不同。 |
| `IMILMesh3D : IUnknown` `:415–482` | **3–15** GetBounds；CopyPositionsFrom、CopyNormalsFrom、CopyTextureCoordinatesFrom、CopyIndicesFrom（以 size_t 计字节）；CloneMesh；GetNumVertices → UINT const；NotifyPositionChange、NotifyIndicesChange → void（BOOL）；GetNormals、GetPositions、GetTextureCoordinates、GetIndices → void const（借用缓冲和字节数）；SetPosition。 |
| `IMILShader : IUnknown` `:495–501`；Diffuse、Specular、Emissive `:509–541` | **3** GetClass → CMILShader*；三个派生接口继承且各新增 0 槽。 |
| `IMILEffectList : IUnknown` `:559–712` | **3–16** Add；AddWithResources；Clear → void；GetCount；GetCLSID；GetParameterSize；GetParameters；GetResourceCount；GetResources；GetParamRef → void；GetResourcesNoAddRef → void；GetTotalResourceCount；GetResource；ReplaceResource。6–15 为 const；借用与持有引用勿合并。 |
| `IMILMedia : IUnknown` `:722–826` | **3–23** Open、Stop、Close、GetPosition、SetPosition、SetRate、SetVolume、SetBalance、SetIsScrubbingEnabled、IsBuffering、CanPause、GetDownloadProgress、GetBufferingProgress、HasVideo、HasAudio、GetNaturalHeight、GetNaturalWidth、GetMediaLength、NeedUIFrameUpdate、Shutdown、ProcessExitHandler。URL 为 LPCWSTR；位置和时长 LONGLONG；百分比/rate/volume/balance double；高宽 UINT；开关/查询为 bool，不是 BOOL。 |
| `IMILWmpFactory : IUnknown` `:834–840`；`IMILEventProxy : IUnknown` `:852–858`；`IMILDynamicResource : IUnknown` `:866–872` | 各 **3**：CreateWmpOcx(IWMPPlayer**)；RaiseEvent(BYTE*,ULONG)；IsDynamicResource(bool*)。 |
| `IWGXBitmapSource : IUnknown` `:881–906` | **3–7** GetSize；GetPixelFormat(MilPixelFormat::Enum*)；GetResolution；CopyPalette；CopyPixels(MILRect、stride、buffer bytes、像素指针)。不能换用同槽 WIC GUID 输出。 |
| `IWGXBitmapLock : IUnknown` `:915–931` | **3–6** GetSize；GetStride；GetDataPointer(UINT*,BYTE**)；GetPixelFormat(MilPixelFormat::Enum*)。指针使用期与锁对象相连，非复制像素。 |
| `IWGXBitmap : IWGXBitmapSource` `:941–994` | **8–14** Lock(MILRect,DWORD,IWGXBitmapLock**)；SetPalette；SetResolution；AddDirtyRect(RECT*)；GetDirtyRects → bool（MilRectU 借用指针、0–5 计数、in/out token）；SourceState → Enum const（FullSystemMemory/NoSource/DeviceBitmap = 0/1/2）；GetUniquenessToken → void const。`c_maxBitmapDirtyListSize=5` 不占槽。 |

合计 **92 个自有声明槽**，不加继承重复，不把前置、两函数原型、默认参数、宏、枚举或外置实现计入 I14b 方法。

<a id="i14-p03-consumption"></a>
## NE03 · 生产接线与已证差集

| 族 | 原生／托管边与候选落点 |
|---|---|
| Factory／RT／Bitmap RT | 原 `api_factory.cpp:203,332` 有 caps 和事件代理 QI；`core/api/exports.cpp:77–101` 转发媒体与位图创建。托管 `RenderTargetBitmap.cs:119,234` 走生产导入。候选 `Abi/BitmapRenderTargetExports.cs:32–59` 对应 factory 8 槽、bitmap target 11 槽；`:338–395` 有 caps、已有位图转接与格式筛选。Factory slot 3 和该软件 target Begin3D/End3D 明确返回 `NotImplemented`（`:330–336`），不能外推到所有目标。候选 `:56–58,163–193` 将 Bitmap RT 的 7–9 合到同一位图获取体，公开 GetBitmap 取 9 后 QI 到 WIC 并释放中间引用；原接口刻意区分普通源、缓存源、可写位图，不以候选合槽证明这三条行为等价。 |
| AV／事件 | 原 `exports.cpp:77–88` 的公开媒体创建进 factory 槽 7；候选 `BitmapRenderTargetExports.cs:398` 的槽 7 返回 `NotImplemented`，但 `Abi/MediaExports.cs:11–23` 同名公共导出直接调用 `SystemMediaSource.Create`，非槽 7。`MediaPlayerState.cs:780,838,880–903` 走公共导入；原 `WmpPlayer.h:30`、`fakepp.h:32` 发布接口；候选 `IndependentMediaIdentity.cs:14,1219–1245` 相同 IID 与 3–23 槽，14/15 共用 Progress，签名对位不证明进度语义。EventProxy 原 `eventproxy.cpp:158,231` 有 RaiseEvent/QI，候选 `EventProxyExports.cs:27–35,76–112` 同 IID、3 槽；payload/proxy 寿命回链 M01，不重计或开放 Balance/Rate。 |
| EffectList | 原 `effectlist.h:26` 发布，`:473` 对应 `effectlist.cpp` 的 NoAddRef 实现，I11 已记录参数/使用方。候选 `MilEffectList.cs:55–76,166` 同 IID 与 3–16 顺序，`GetId`/`GetSize` 是 CLSID/参数大小；Clear、GetParamRef、GetResourcesNoAddRef 仍 void。释放时序、持有/借用由 M06 核，不以槽匹配判通过。 |
| WGX bitmap 家族与 DynamicResource | 原 `common/scanop/bitmap.cpp:62,237,306` 为 QI、脏历史、token，`bitmapwrappers.h:369` 有锁包装；`systembitmap.cpp:106` 发布动态资源，`hwbitmapcolorsource.cpp:3207` 查询。候选 `SoftwareBitmap.Mil.cs:21–52` 与 `WicBitmapAdapter.cs:57–88` 的 MIL 视图对应 15 槽、MIL lock 7 槽；WIC 视图在 4 用 Guid*，MIL 用 int*。`SoftwareBitmap.Mil.cs:90–110` 改变 token 后给空矩形列表并令调用者全量回退，不复制原有界历史；`Direct3D9BitmapColorSource.cs:1436–1448` 实际读槽 14。候选 `Direct3D9BitmapTexturePopulationPreparer.cs:275–295` 只证 QI+槽 3 消费，命中非必然。本槽组同时注意 `MilRectU` 与候选 `MilRectL` 的类型差及 RECT vs MILRect 的语义差。 |
| HWND／Mesh／Shader／WmpFactory／仅 IID | 原 `desktoprt.cpp:130,526` 对 HWND QI，`api_mesh3d.h:24`、`api_mesh3d.cpp:469` 发布/消费 Mesh3D 数据，`api_shader.cpp:252,376,469` 与 `api_shader.h:143,186,235` 提供派生 QI/GetClass。候选 `Direct3D9SoftwareGdiPresenter.cs:346,419–425` 和 `Direct3D9SurfaceRenderTarget.cs:3735–3778` 是呈现行为入口，`Generated3DResources.cs:266–268,291` 是材料/网格资源，并非这些 COM 身份。原 `CAVLoader::CreateWmpOcx`（`avloader.cpp:347,883`，`wmpstateengine.cpp:1489`）只是命中同名调用；未将其绑定到声明槽。Mesh、CompositionService、RemoteCompositionConnection、Serializable 只有前置/IID（Serializable 仅 IID），不从名称造实现。 |

在候选生产根 `WpfGfxShape/Code/WpfGfxShape` 按 IID 完整字面、接口名与标志性槽（如 `CreateWmpOcx`、`GetInvalidRegions`）查找：10 个 IID 有发布或引用边（9 个发布族 IID、DynamicResource 仅查询），其余 11 个未建立同 IID 的直接候选边：Mesh、Mesh3D、WmpFactory、RenderTargetHWND、四个 Shader、CompositionService、RemoteCompositionConnection、Serializable。反向独立 WIC 视图、内部目标视图及公开绕行导出不作 I14b 原声明槽；扩展、未定位和实际运行等价分开，不新增 Confirmed 或 NotImplemented 状态。I14 负责合同处置；外置定义、资源/配置与消费者沿原 owner，只回链。

<a id="i14-p03-disposition"></a>
## 静态门与正式待证

**限定静态补差：** [软件位图目标槽 7／8／10](i14b-software-bitmap-target-slots-delta.md)先落盘并全文回读后结转。三键完成生产、表项、定义及直接消费／有界负证的双向回配，净减 3 条静态余边；不新增定义或正式勾选。NE04／NE05 以下仍由 I14 持有。

- [x] **NE01–NE03 静态闭合**：I14a [P01](i14-p01-hresult-contract.md) + [P02](i14-p02-data-layout.md)，I14b P03；两个既有物理键全对账。本包 21 IID／17 接口／92 自有声明槽／2 配对原型，0 本地方法定义；I14 全组仅 P01 五条，累计 **5／5**，M10 **549／549**；完整分母 `Unknown / MethodInventoryIncomplete`。原物理分母不变。
- [ ] **I14-NE04 `NeedsEvidence`**：实际预处理、SDK 类型、IID 链接、有效导出、x86/x64 调用约定/槽及布局；对照 GUID 的发布端与消费端、别名指针、bool/BOOL、MILRect/RECT/MilRectU 以及 P02 布局。源码推算不代替实际收据。
- [ ] **I14-NE05 `NeedsEvidence`**：实际 QI、引用及锁寿命、脏矩形借用/全量回退、接口与公开导出分路、媒体属性与事件、硬软目标和效果资源行为，以及 [P02 数据分支](i14-p02-data-layout.md#结转判据) 和 P01 的错误传播；未运行。I14 正式组门、I 域、M10 与全局正式门不勾。四格 `NotRun`，`Stage3=GlobalLocked`。
