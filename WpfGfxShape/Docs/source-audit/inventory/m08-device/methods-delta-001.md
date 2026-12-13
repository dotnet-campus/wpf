# M08 独立增量方法账 001：HD11

<a id="hd11-methods"></a>

[物理行 M08-HDF021](files-delta-001.md#m08-delta-inventory) · [组验收入口](../../checklists/m08-device/delta-001.md#hd11)。实读 [`HwCaps.h` 1–64](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwCaps.h#L1-L64) 至 EOF，按 `HwCaps` 命名空间及定义位置枚举。四个内联定义都取 `const D3DCAPS9 &`，无本头局部条件分支；`MIL_FORCEINLINE` 只作宏支持。以下是有限静态原始合同，不是生产可达性或候选等价。

| methodId | 原签名／位置 | 有限静态实证 | 状态 |
|---|---|---|---|
| M08-HDF021-M001 | `bool HwCaps::IsLDDMDevice(const D3DCAPS9 &)`，30–36 | 对 `Caps2` 的 `D3DCAPS2_CANSHARERESOURCE` 位做非零比较；不查询设备或驱动。 | SourceLocated / Reviewed / Unmapped |
| M08-HDF021-M002 | `bool HwCaps::IsSWDevice(const D3DCAPS9 &)`，38–43 | 只判 `DeviceType == D3DDEVTYPE_SW`；不是 HAL/软件回退的完整分流。 | SourceLocated / Reviewed / Unmapped |
| M08-HDF021-M003 | `bool HwCaps::CanMaskColorChannels(const D3DCAPS9 &)`，45–51 | 对 `PrimitiveMiscCaps` 的 `D3DPMISCCAPS_COLORWRITEENABLE` 位做非零比较，不提交写掩码。 | SourceLocated / Reviewed / Unmapped |
| M08-HDF021-M004 | `bool HwCaps::CanHandleBlendFactor(const D3DCAPS9 &)`，53–59 | 对 `SrcBlendCaps` 的 `D3DPBLENDCAPS_BLENDFACTOR` 位做非零比较，不检查目标混合能力。 | SourceLocated / Reviewed / Unmapped |

头 25–28 的 `CheckDeviceLevel1` 无体，与 `d3ddevice.cpp:1388–1488` 配对，保留 [H02-B05/M002](../../checklists/m08-device/checklist-001.md#h02-b05) 原键，不迁移或重计。`d3ddevice.h:547/549/554/555` 是 CD3DDeviceLevel1 的四个不同限定域包装定义，只回 H02，不是这四条的别名。按位置反查本头除此四体外仅命名空间、注释和声明；新增源级枚举及静态 Reviewed 各 4，原 1,849 键不动。四条候选路径/签名/定位均未取证，finding=NoneRecorded，批次 HD11，x86/x64 原生及托管四格均 NotRun。实际 SDK、有效宏、生产调用、候选等价和正式验收仍待证。
