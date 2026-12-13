# M08 H02 纹理需求与管理池接线

<a id="h02-texture-pool-review"></a>

[原差项索引](h02-remainder-inventory.md)；按 H02b 物理定义与限定签名补齐两个普通键，既审 Init、Ex 读口和纹理创建仅回链。

| 新增原定义 | 本地合同 |
| --- | --- |
| [`HRESULT CD3DDeviceLevel1::GetMinimalTextureDesc(D3DSURFACE_DESC *, bool, DWORD) const` b504–511](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.h#L504-L511) | 明确调用全局助手而非自身递归；用该包装保存的 D3D 设备、当前记录的显示格式和能力快照，连同调用者描述、alpha 及 flags 原样下传，直接返 HRESULT。本层不复制描述、不预清、不重试，描述是否改写由外部助手决定。 |
| [`D3DPOOL CD3DDeviceLevel1::GetManagedPool() const` b610](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.h#L610) | 只按值读保存的池，不重新询问设备。已审 [Init 接线](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.cpp#L425-L430)是在查询 Ex 后按 Ex 指针是否非空选择内部 managed 枚举或普通 `D3DPOOL_MANAGED`；不从访问器推出最终底层池的解析、设备调用或回收行为。 |

两器完整归属本地需求与配置读口，旧键不重计；宏/条件、候选、实际绑定及运行留证。净增两普通键，不改变 H02 整组余差。
