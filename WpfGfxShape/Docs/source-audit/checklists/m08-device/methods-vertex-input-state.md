# M08 H57 FVF／顶点流／索引流

<a id="vertex-input-state-review"></a>

[串行交付记录](../../reviews/m01-av/index.md#m08-vertex-input-state-next) · [H57 组任务](checklist-003.md#h57-task) · [H57a／H57b](../../inventory/m08-device/files-002.md#L38-L39) · [权威账](index.md#vertex-input-state-local)。限普通 FVF、顶点流 0 和索引流；不展开绘制、缓冲区创建、锁定或多流行为。

| 原定义签名（均属 `CHwRenderStateManager`） | 文件与范围 | 静态合同 |
| --- | --- | --- |
| `HRESULT SetFVFInline(DWORD)` | [H57b 364–379](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L364-L379) | 槽 0 已知且同值即返回 `S_OK`；其余直传强写结果。 |
| `BOOL IsFVFSet(DWORD) const` | [H57b 497–505](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L497-L505) | 只查询本地槽 0 是否已知同值，不读设备、不改变状态。 |
| `HRESULT ForceSetFVF(DWORD)` | [H57a 458–477](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L458-L477) | 直接提交 FVF；共同出口以同一 HRESULT 更新槽 0，并返回结果。 |
| `HRESULT SetStreamSource(IDirect3DVertexBuffer9 *, UINT)` | [H57b 557–572](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L557-L572) | 缓冲指针（可空）和步幅两个槽都已知且同值才跳过；任一未命中即提交整对。 |
| `HRESULT ForceSetStreamSource(IDirect3DVertexBuffer9 *, UINT)` | [H57a 1423–1452](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1423-L1452) | 向设备提交固定流号 0、固定偏移 0 及传入的指针和步幅；共同出口用同一 HRESULT 更新两个槽。 |
| `HRESULT SetIndices(IDirect3DIndexBuffer9 *)` | [H57b 574–586](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.h#L574-L586) | 文本上查询索引槽是否已知同值；未命中就强写（可空）。不能把这条判重分支当作已建立缓存。 |
| `HRESULT ForceSetIndices(IDirect3DIndexBuffer9 *)` | [H57a 1461–1474](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1461-L1474) | 向设备提交索引缓冲并返回 HRESULT；不更新索引槽，不区分成功、失败或空绑定。 |

**失败与判重边界。** 复用 [H67 `UpdateState`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwStateTable.h#L438-L472)：FVF 或顶点流提交失败，仅清各自请求槽的已知位（顶点流两个槽均清）；成功才记录请求值。`m_indexStream` 的其余本地引用只有初始化和支持标记（[H57a 170–173](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L170-L173)、[2077](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L2077)），未见成功提交建立已知值。不给索引流套用 FVF／顶点流的写回或失败失效合同，也不推断设备失败后实际保留的绑定。

**计数与停止点。** 仅计物理文件＋限定名＋参数类型及 `const` 的七个原定义：H57a **3**、H57b **4**。与 H57 前四批的定义无交集。[设备包装](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3drenderstate.h#L383-L401)、[默认清流](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRenderStateManager.cpp#L1869-L1884)、声明、H67 及绘制调用只作边证。生产绑定、原生缓冲寿命、候选映射、运行验收及完整方法分母不在本批。
