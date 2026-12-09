# M08 H20／D／C1 — `CD3DVidMemOnlyTexture` 显存纹理包装

<a id="h20-vidmem-texture-review"></a>

[组清单](checklist-001.md#h20-task) · [权威局部账](index.md#h20-vidmem-texture-local) · [物理归属](../../inventory/m08-device/files-001.md#L35-L36) · [队列](../../plans/m08-device/queue-001.md#L23)。整类实读 [H20a][cpp] 1–178、[H20b][hdr] 1–61。只审普通图形资源生命周期及条件计量入口；签名均属 `CD3DVidMemOnlyTexture`，省略 SAL。

| 局部键 | 签名／定义与声明 | 有限静态证据 |
|---|---|---|
| H20a:30 | `HRESULT Create(const D3DSURFACE_DESC *, UINT, bool, CD3DDeviceLevel1 *, CD3DVidMemOnlyTexture **, HANDLE * const)` · [a:29–71][create-new]／b:27–34 | `DEFAULT` 池是断言前提；设备工厂接收描述、级数及可选共享句柄。取得纹理后调用现有纹理重载，无论后续结果均在共同出口归还临时 COM 引用；本重载不预清包装出参。 |
| H20a:84 | `HRESULT Create(IDirect3DTexture9 *, bool, CD3DDeviceLevel1 *, CD3DVidMemOnlyTexture **)` · [a:83–123][wrap]／b:36–41 | 分配包装后先 `AddRef`，再以设备资源管理器和现有纹理初始化。初始化成功后断言第零层为 `DEFAULT`，按标记登记可淘汰，再转交包装引用并清本地槽。失败侧清理本地包装，不写调用方包装槽；不接管传入纹理的原有引用。 |
| H20a:132 | `CD3DVidMemOnlyTexture()` · [a:132–135][lifetime]／b:44 | 空体；纹理与层面缓存状态由基类建立，不在派生构造中分配或登记。 |
| H20a:144 | `~CD3DVidMemOnlyTexture()` · [a:144–148][lifetime]／b:45 | 无执行语句；不另调 `InternalDestroy`，归还行为沿 H17 基类析构。 |
| H20a:158 | `HRESULT Init(CD3DResourceManager *, IDirect3DTexture9 *)` · [a:157–176][init]／b:47–50 | 断言两个输入，委托 `CD3DTexture::Init` 并传播失败；派生实现不另查询层面、不上传。 |
| H20b:53 | `PERFMETERTAG GetPerfMeterTag() const` · [b:52–57][meter] | 仅 `PERFMETER` 下的内联虚函数，返回显存纹理计量标签；不证明该条件进入生产配置。 |

<a id="h20-adjacent-handoffs"></a>
### 相邻交接（仅回链）

- [H17 纹理](methods-h17-texture.md#h17-texture-review)负责级数检查、第零层描述、逐层大小记账与持有纹理引用；H17 的失效回调归还原生纹理，缓存包装归基类析构。H20 不另实现释放／失效。`SetAsEvictable` 仅请求进入管理器的可淘汰路径，不是立即失效；见 [H01 资源合同](index.md#h01-local)及[直接入口][evict].
- [H76 显存纹理管理](methods-h76-vidmem-texture-manager.md#h76-vidmem-texture-manager-review)的[上传入口][upload]在成员失效时先归还旧包装，按需创建可淘汰纹理；随后走 H17 `GetID3DSurfaceLevel(0)` **直取裸面，不走 H18 包装缓存**，整面更新后请求 mipmap，最终归还临时表面引用。该结论限这条上传边，不外推到位图全部入口。[H18 包装桥](methods-h18-texture-surface.md#h18-texture-surface-review)仍是 H17 的另一条层面路径。
- [位图色源][bitmap]转交淘汰标记和共享句柄；[目的纹理][destination]及[纹理目标][target]创建时明确不可淘汰、单级且不传共享句柄；[位图导入][wrap-use]直接包装现有纹理、标记不可淘汰。各调用方与设备、管理器、层面实现均不重计。

### 候选位置与待证

- [`Direct3D9Device.cs`][device] 4329–4336 转发已有纹理及淘汰标记；[`Direct3D9Texture.cs`][candidate] 50–68、92–159 预清输出，查级数／描述、计算大小、持有一份引用，再按标记设为可淘汰。两处输出写入时点与原生不能直接等同。
- 候选设备 4281–4327、4516–4554 有通用及共享入口：非注入的设备调用成功后交给包装工厂，传 `isEvictable: false`，正常返回路径上释放临时接口；4353–4373 的位图入口在成功后另设可淘汰，但无共享参数。不将两个入口合成为一条已证的生产路径。
- [聚合头][aggregate]与[项目列项][project]只证明静态接线。`DEFINE_RESOURCE_REF_COUNT_BASE` 在 [H01 头文件][refcount]转发 `AddRef`/`Release`，不另计；配对声明、隐式成员、分配／计量宏及外组调用也不加键。宏与有效配置、实际创建／共享句柄路径、失败输出消费与引用余额、回收调度、生产绑定、候选等价及验收均留 H20/C1 `NeedsEvidence`。
- **对账：** 非条件显式定义 5 个，`PERFMETER` 条件显式定义 1 个，已定位的显式差集为零。表内均为原生 `SourceLocated / Reviewed`（有限静态），无新增 `Confirmed` 或 `NotImplemented`。组 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dvidmemonlytexture.cpp
[hdr]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dvidmemonlytexture.h
[create-new]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dvidmemonlytexture.cpp#L29-L71
[wrap]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dvidmemonlytexture.cpp#L83-L123
[lifetime]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dvidmemonlytexture.cpp#L132-L148
[init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dvidmemonlytexture.cpp#L157-L176
[meter]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dvidmemonlytexture.h#L52-L57
[evict]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dresource.cpp#L179-L206
[refcount]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dresource.h#L163-L165
[upload]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L275-L341
[bitmap]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwbitmapcolorsource.cpp#L2609-L2621
[destination]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L481-L496
[target]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturert.cpp#L293-L310
[wrap-use]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwUtils.cpp#L46-L67
[aggregate]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.h#L25
[project]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.vcxproj#L79
[device]: ../../../../Code/WpfGfxShape/Core/Direct3D9Device.cs#L4281-L4372
[candidate]: ../../../../Code/WpfGfxShape/Core/Direct3D9Texture.cs#L50-L159
