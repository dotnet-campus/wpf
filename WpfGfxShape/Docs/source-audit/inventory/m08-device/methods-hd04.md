# HD04 D3D 注册表接口：独立静态证据

<a id="hd04-methods"></a>

[物理账](files-delta-001.md) · [审查入口](../../checklists/m08-device/delta-001.md#hd04)。实读 `core/hw/d3dregistry.cpp` 1–335、`core/hw/d3dregistry.h` 1–82 至 EOF。键前缀 `M08-HDF`；全部 `SourceLocated / Reviewed / Unmapped`，只扣源级显式定义差集。

| 键 | `CD3DRegistryDatabase` 静态限定签名／物理行 | 静态合同 |
|---|---|---|
| 007-M001 | `HRESULT CD3DRegistryDatabase::IsAdapterEnabled(UINT, bool*)` 40–74 | 先清输出，断言已初始化，越界 `E_INVALIDARG`，合法时错误数小于 5 才启用。 |
| 007-M002 | `HRESULT CD3DRegistryDatabase::DisableAdapter(UINT)` 84–113 | 越界同上，合法时直接设 5。 |
| 007-M003 | `HRESULT CD3DRegistryDatabase::HandleAdapterUnexpectedError(UINT)` 124–160 | 越界同上；未达 5 才加一，首次达门槛记诊断，不直接执行软件绘制。 |
| 007-M004 | `bool CD3DRegistryDatabase::ShouldSkipDriverCheck()` 172–175 | 返回旗标；本对文件只见假初值，未见赋真。 |
| 007-M005 | `void CD3DRegistryDatabase::EnableAllAdapters(bool)` 185–191 | 全部设 0 或 5。 |
| 007-M006 | `HRESULT CD3DRegistryDatabase::InitializeFromRegistry(IDirect3D9*)` 204–218 | 断言未初始化，调用驱动初始化，按 HRESULT 成败写已初始化位。 |
| 007-M007 | `HRESULT CD3DRegistryDatabase::InitializeDriversFromRegistry(IDirect3D9*)` 228–312 | 取适配器数，经检查的乘法后分配计数数组。开键失败回退全启用并置成功；以 4 字节缓冲查询，成功且非 DWORD 或非零则全禁用，其余全启用。失败释放数组并置空；非空键句柄统一关闭。 |
| 007-M008 | `void CD3DRegistryDatabase::Cleanup()` 322–330 | 释放数组，重置初始化位、数量、指针；不写 skip 位。 |

## 条件、支持与反查

无本对文件本地预处理替代体或显式模板实例。008:39–67 八外定义声明回配表中八体，头无显式函数体；008:70–77 静态字段配实现 22–25；007:29 阈值数据。007:16 与 008:14 对应计量，007:201 为计数数组计量；008:33 的 `DECLARE_METERHEAP_ALLOC` 按 `MemUtils.h:221–227` 单列六个宏体位（标量、数组和 placement new/delete），不计显式键。断言、SAL、错误处理、诊断和计量宏不是独立方法。

项目 70、实现 14 PCH、`precomp.hpp` 68 仅证静态纳入。`core/common/engine.h:45` 默认 `fCurrentUser=TRUE`，`engine.cpp:43–54` 打开 HKCU `Software\Microsoft\Avalon.Graphics`、`KEY_QUERY_VALUE`，成功返回可关闭句柄；该外定义不迁入本账，不读取实际注册表值。

## 候选证据与差集

`Code/WpfGfxShape/Core/Direct3D9RegistryDatabase.cs`：构造 `(uint, Func<Direct3D9RegistryValue>)` 17–29、`Create(uint)` 31–34、`ReadDisableHardwareAcceleration()` 74–95 对照默认启用、HKCU、非零 DWORD/类型分流；读侧用托管键与异常过滤，不证明原四字节查询的所有失败情形。`IsAdapterEnabled(uint)` 36–43、`DisableAdapter(uint)` 45–52、`HandleAdapterUnexpectedError(uint)` 54–64 对照阈值与饱和递增；锁住实例数组，越界抛异常，非原静态状态和 HRESULT。`Direct3D9Objects.CreateDeviceManager(Direct3D9DisplaySetManager)` 248–260 已见创建并传入这三委托的托管静态接线；并非运行命中或原 `Cleanup`／skip 读口的映射证据。未确立八键映射，不判未实现。

组内 8 显式体位＝8 规范键（实现 8、头 0），双向显式差集为空；六宏体位单列。外部配置、有效宏、生产验收仍待证；四格 `NotRun`，`Stage3=GlobalLocked`。
