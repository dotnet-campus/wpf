# M08 H17／D／C1 — `CD3DTexture` 纹理包装

<a id="h17-texture-review"></a>

[组清单](checklist-001.md#h17-task) · [权威局部账](index.md#h17-texture-local) · [物理归属](../../inventory/m08-device/files-001.md#L30-L31) · [队列](../../plans/m08-device/queue-001.md#L20)。整类范围：[H17a `.cpp`][cpp] 1–354、[H17b `.h`][hdr] 1–117。仅核普通纹理状态、引用和图形接口；逐签名计一次。`a/b` 分别为 `.cpp/.h`，`T` 为 [候选 `Direct3D9Texture.cs`][candidate]。

| 局部键 | 签名与定位 | 有限静态证据与候选位置 |
|---|---|---|
| H17a:28 | `CD3DTexture::CD3DTexture()` · a:28–32／b:82 | 仅置纹理槽与层面缓存槽为空，不登记、不取引用；T:41–68 把纹理与尺寸交给构造，按入口选择是否加引用，不是同一阶段。 |
| H17a:41 | `CD3DTexture::~CD3DTexture()` · a:41–53／b:83 | 有数组才逆序归还各层包装引用并释放数组，最后归还仍非空的原生纹理；T:362–377 把缓存清理并入资源回调且先释放纹理。 |
| H17a:63 | `HRESULT CD3DTexture::Init(CD3DResourceManager *, IDirect3DTexture9 *)` · a:62–93／b:85–88 | 读层数，1–32 之外以 `E_FAIL` 离开；读第零层描述成功才进 `InitResource`。T:92–159 `TryCreate` 同样检查层数，但第零层描述在逐层循环内读取一次；原版随后再读该层作记账。 |
| H17a:103 | `HRESULT CD3DTexture::InitResource(CD3DResourceManager *, IDirect3DTexture9 *)` · a:102–148／b:90–93 | 逐层读描述，像素大小为零返回 `D3DERR_WRONGTEXTUREFORMAT`；全部通过才以各层宽×高×像素大小之和登记，随后持有纹理引用。T:117–159、349–360 对应此合同，格式覆盖、登记时序和其他构造入口待证。 |
| H17a:158 | `void CD3DTexture::ReleaseD3DResources()` · a:157–163／b:101–102 | 只释放并清空原生纹理槽，不释放包装缓存、不写有效位；T:362–377 同时归还缓存引用。实际管理器调度与回调后的包装存续待证。 |
| H17a:174 | `void CD3DTexture::GetTextureSize(UINT *, UINT *) const` · a:173–183／b:26–29 | 有效性断言后分别写第零层宽、高；T:70–86 拆为两个有失效异常的属性。 |
| H17a:193 | `HRESULT CD3DTexture::GetD3DSurfaceLevel(UINT, CD3DSurface ** const)` · a:192–244／b:54–57 | `Device().Use` 后惰建清零缓存；命中复用，未命中把 H18 工厂引用存到同层。仅成功侧写调用方槽并额外加引用，清理总归还临时原生表面引用。T:170–218 对应缓存路径，但在记使用前初设出参为空并检查层号；分配失败合同待证。 |
| H17a:255 | `HRESULT CD3DTexture::UpdateMipmapLevels()` · a:255–293／b:74 | 单层不更新；自动能力路径发生成提示；否则从第零层逐级做全表面线性 `StretchRect`，成功后将目标移为下一源，首个失败转清理并归还当前源、目标。T:237–300 对应自动与逐级路径，实际设备及结果归一待证。 |
| H17a:307 | `void CD3DTexture::DetermineUsageAndLevels(const CD3DDeviceLevel1 *, TextureMipMapLevel, UINT, UINT, DWORD *, UINT *)` · a:306–350／b:17–24 | 单层给 `0/1`；自动生成给 `AUTOGENMIPMAP/0`；否则给 `RENDERTARGET/(Log2(max)+1)`。全层选择、二次幂尺寸及回退能力是断言前提。候选 [`GetRequiredTextureDescription`][usage] 有三组对应输出；前提在生产入口的落实待证。 |
| H17b:31 | `void CD3DTexture::GetD3DBaseTexture(IDirect3DBaseTexture9 **)` · b:31–40 | 有效性和纹理槽断言后写出基接口并 `AddRef`；T:161–168 仅借用，不作等价映射；实际带引用交接未定位。 |
| H17b:42 | `IDirect3DTexture9 *CD3DTexture::GetD3DTextureNoRef() const` · b:42–48 | 有效性和槽断言后借用同一纹理、不增引用；T:161–168 候选借用口，失效走异常。 |
| H17b:50 | `const D3DSURFACE_DESC &CD3DTexture::D3DSurface0Desc() const` · b:50 | 借内部第零层完整描述、无有效性断言；T:70–86 仅见分离的宽高，等价完整描述消费边未定位。 |
| H17b:52 | `UINT CD3DTexture::Levels() const` · b:52 | 返回已存层数、不重新查询；T:88、151 对应，需区分默认一层与工厂赋值。 |
| H17b:59 | `HRESULT CD3DTexture::GetID3DSurfaceLevel(UINT, IDirect3DSurface9 **) const` · b:59–72 | 借用纹理后直接转发 D3D `GetSurfaceLevel` 及结果，不走 H18 包装缓存。T:220–235 是经缓存包装再取得一份原生引用的候选接口，而非同路径。 |
| H17b:76 | `bool CD3DTexture::RequiresDelayedRelease() const` · b:76–79 | 恒真，只声明延迟释放要求；T:90 同样恒真，不据此推定实际调度相同。 |

### 交接与真实余项

- **复用 H18，不重计。** [H18 的工厂、表面引用及零大小登记](methods-h18-texture-surface.md#h18-texture-surface-review) 已覆盖缓存层面一侧；候选 [层面工厂][surface] 可见 `addReference: true`、`countResourceSize: false`，描述查询失败归还所取表面引用。H18 所见 H17 调用曾仅作旁证，H17a:193 在本批首次计入。
- **生命周期与失败输出（C1 `NeedsEvidence`）。** 静态可确认原生缓存归还在析构、候选在回调，且缓存查询失败时原生实现未写调用方输出、候选预置空。后续若补证，应沿原生及候选管理器和实际调用方核对失效、缓存持有、最后一份包装引用与输出消费；不把源码路径差异判为运行故障。
- **映射与绑定（C1 `NeedsEvidence`）。** 候选窗口限定为 T:32–300、341–378、层面工厂及用法选择。带引用的基接口与完整描述借用尚未定位等价边；[H20 的 H76 上传接缝](methods-h20-vidmem-texture.md#h20-adjacent-handoffs)已确认直取裸面、绕过 H18 缓存；其他位图消费边与候选绑定仍待证。格式表、有效配置／宏、生产入口（含第零层选路与记账）、能力及返回约定、x86/x64 接口绑定和验收待证；无证不判等价或缺实现。不拆派运行差异。
- **对账。** 普通显式 15（H17a 9、H17b 6），余键 0；声明、成员、计量/分配/断言宏、继承和外部调用不计，不推断配置展开。原生各行 `SourceLocated / Reviewed`（仅表内静态合同），无 `Confirmed`／`NotImplemented` 新增。组 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`，运行四格 `NotRun`，`Stage3=GlobalLocked`。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dtexture.cpp
[hdr]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dtexture.h
[candidate]: ../../../../Code/WpfGfxShape/Core/Direct3D9Texture.cs
[surface]: ../../../../Code/WpfGfxShape/Core/Direct3D9Surface.cs#L109-L165
[usage]: ../../../../Code/WpfGfxShape/Core/Direct3D9BitmapColorSource.cs#L507-L539
