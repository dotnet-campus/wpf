# M08 H57 深度模板绑定、尺寸与释放通知

<a id="depth-stencil-cluster-review"></a>

[唯一串行记录](../../reviews/m01-av/index.md#m08-h57-depth-stencil-cluster-next) · [职责范围](h57-remainder-clusters.md#depth-stencil-cluster) · [物理归属 H57a／H57b](../../inventory/m08-device/files-002.md#L38-L39)。以下均为 `CHwRenderStateManager` 的完整原定义，静态源审 `Reviewed`。

| 签名 | 原定义 | 静态合同 |
| --- | --- | --- |
| `HRESULT SetDepthStencilSurfaceInline(IDirect3DSurface9 *, UINT, UINT)` | [H57b 267–286](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L267-L286) | 槽 0 已知且指针相同（包括已知 `NULL`）即返回 `S_OK`，不提交也不更新尺寸；尺寸不参与判重。未知或不同则传原指针和宽高给强写，返回其结果。 |
| `HRESULT ForceSetDepthStencilSurface(IDirect3DSurface9 *, UINT, UINT)` | [H57a 545–569](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L545-L569) | 先提交设备；成功后记录调用方传入的宽高，公共清理段把指针记为已知。失败跳过尺寸写入，清理段标槽未知，返回原 HRESULT。失败不清旧尺寸，也不把失败请求当作已知绑定。 |
| `bool IsDepthStencilSurfaceSmallerThan(UINT, UINT) const` | [H57a 1058–1086](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1058-L1086) | 只读缓存，不查询设备。槽未知（读槽失败）保守返回 `true`；已知为空返回 `false`；已知非空时，缓存宽或高任一严格小于请求值才返回 `true`，相等不算不足。未知时不使用留存尺寸。 |
| `HRESULT ReleaseUseOfDepthStencilBuffer(IDirect3DSurface9 *)` | [H57b 294–308](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L294-L308) | 通知入参约定非空，只在槽 0 已知且指针匹配时强写 `(NULL, 0, 0)` 并返其 HRESULT；成功成为已知空且尺寸归零，失败仍按强写规则标未知。未知或不匹配时返回 `S_OK`，不提交、不改缓存。通知不等于释放表面引用。 |

**缓存与寿命边。** [H57b 764–767](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L764-L767) 的指针槽与宽高是分开存储的。H67 的[已知性与指针值](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L149-L191)、[无增引用读回](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L345-L375)和[按 HRESULT 更新](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L438-L472)说明 H57 缓存只借用指针，不管理表面引用；标为未知不同于已知空，也不证明实际设备已解绑。[H02 B09](checklist-001.md#h02-b09) 只回链既有包装、底层借用、表面归还及通知顺序；[B12](checklist-001.md#h02-b12) 只回链清屏前的尺寸消费，不重审、不重计。

**去重与停止点。** 以物理文件、限定名、参数类型及 `const` 对照既有九片，无重键：H57a **2**、H57b **2**。H57b 288–292、643–647 为配对声明，不另计；H67、字段、初始化、默认状态、支持标记和消费边不增键，不补造 methodId。候选逐键映射、生产绑定、有效配置、设备实际状态与运行验收仍待证；本片不更改正式门。
