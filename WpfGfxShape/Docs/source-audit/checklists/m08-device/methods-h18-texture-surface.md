# M08 H18／D／C1 — `CD3DTextureSurface` 纹理与表面桥

<a id="h18-texture-surface-review"></a>

[组清单](checklist-001.md#h18-task) · [权威局部账](index.md#h18-texture-surface-local) · [物理归属](../../inventory/m08-device/files-001.md#L32-L33) · [队列](../../plans/m08-device/queue-001.md#L21)。范围为一个整类，仅原生普通对象状态、生命周期和图形接口；[H18a `.cpp`][cpp] 1–136、[H18b `.h`][hdr] 1–54。

| 局部键 | 签名与定位 | 有限静态证据 |
|---|---|---|
| H18a:30 | `HRESULT CD3DTextureSurface::Create(CD3DResourceManager *, IDirect3DSurface9 *, CD3DSurface **)` · a:29–63／b:24–28 | 先创建派生包装，为包装取得初始引用，再执行 `Init`。成功通过基类类型的输出槽交接这份包装引用；失败清理局部包装引用后才写输出，返回 HRESULT。包装引用与传入的 D3D 表面引用是两条独立生命周期。 |
| H18a:72 | `CD3DTextureSurface::CD3DTextureSurface(IDirect3DSurface9 * const)` · a:72–77／b:32 | 将同一 D3D 表面交 `CD3DSurface` 构造，派生体为空；本类不创建 D3D 表面，也不保存纹理对象成员。 |
| H18a:87 | `HRESULT CD3DTextureSurface::Init(CD3DResourceManager *)` · a:86–108／b:34–36 | `GetDesc` 写继承的 `m_d3dsd`；成功后才以大小 `0` 调用 `CD3DResource::Init`。零是登记记账值，不是表面描述尺寸；源码注释把所有层的大小记账归给纹理包装。 |
| H18a:122 | `void CD3DTextureSurface::ReleaseD3DResources()` · a:121–133／b:50 | 注释限定由资源管理器调用；断言要求已失效或无包装引用，并核对 `IsValid()` 与 `m_fResourceValid`。随后释放继承的 D3D 表面接口；本体不写有效标志、不销毁纹理包装。 |
| H18b:39 | `PERFMETERTAG CD3DTextureSurface::GetPerfMeterTag() const` · b:38–43 | 仅 `#if PERFMETER` 内显式定义，返回 `Mt(D3DResource_TextureSurface)`；只记条件源定义，未推断生产配置启用。 |

### 直接接口交接（旁证，不计键）

- [`CD3DTexture::GetD3DSurfaceLevel` 193–244][caller] 在缓存缺项时通过 `GetSurfaceLevel` 取得临时 D3D 表面引用，把 H18 工厂交出的包装引用存入同一层的缓存槽；给调用方写包装并额外 `AddRef`，清理阶段归还临时 D3D 表面引用。缓存命中不重建包装。这只佐证交接，不展开 H17。
- [`CD3DSurface` 构造／析构 71–89][base] 对构造传入的 D3D 表面独立 `AddRef`，析构只释放仍非空的成员。[`ReleaseInterface`／`ReleaseInterfaceNoNULL` 67–71][release] 前者释放且清空槽，后者只释放。因此工厂失败将空包装写入输出，资源释放回调清空表面槽，基类析构不会重复归还已清空的槽；有效标志的切换时机与调度不从本回调推定。

普通显式定义 5（H18a 4、H18b 1），差集为零。声明、隐式析构、分配及计量宏和外部调用边不计；不展开基类、管理器或其他构件。正式完整分母 `Unknown / MethodInventoryIncomplete`，H18 保持 `PendingExpansion`，候选映射 `NeedsEvidence`；生产配置、绑定及双架构验收待证，运行四格 `NotRun`，Stage3=`GlobalLocked`。不分析漏洞。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/D3DTextureSurface.cpp
[hdr]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/D3DTextureSurface.h
[caller]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dtexture.cpp#L193-L244
[base]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dsurface.cpp#L71-L89
[release]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/UtilMisc.h#L67-L71
