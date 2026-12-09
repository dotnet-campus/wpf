# M08 H44／A／C9：显卡标识与直接匹配（有限静态）

<a id="h44-graphics-card-table-review"></a>

[物理归属](../../inventory/m08-device/files-002.md#L14) · [队列](../../plans/m08-device/queue-001.md#L44) · [组清单](checklist-002.md#h44-task) · [权威账](index.md#h44-graphics-card-table-local)。本包只收显卡标识声明及其直接消费者；版本策略仅标明与匹配的交接，不展开。

| 支持证据 | 源码所示 |
|---|---|
| [厂商枚举][vendors] `GraphicsCardVendor` | 未知值 `0`、Intel `0x8086`、NVIDIA `0x10de`。 |
| [设备枚举][cards] `GraphicsCard` | 未知值 `0`、Intel 845G `0x2562`、NVIDIA 5900 `0x330`、NVIDIA 5700 `0x342`。两枚举均有 [`MIL_FORCE_DWORD`][force] 尺寸约定占位，不是匹配 ID。头文件 1–48 行没有记录数组、查找例程或版本字段；“显卡表”在此指两组 ID 常量。 |
| [显示快照初值][defaults]及[标识字段][fields] | `CDisplay` 构造时分别写厂商和设备的 Unknown 值；快照保存两个 `DWORD`，对应访问器只读原值。 |
| [原生显示侧直接匹配][display-match] | `CDisplay::CheckBadDeviceDrivers()` 取得适配器标识后存入厂商和设备 ID；只在 Intel 厂商与 845G 设备两个等值条件同时成立时走该匹配的失败分支。清理出口由 HRESULT 是否失败设置 `m_fIsBadDriver`；最终标识查询失败也产生该标志，并在写入 ID 前退出，所以标志本身不表示命中 845G。当前原生树未找到 NVIDIA 厂商与两型号枚举常量的直接匹配引用，不据此断言外部不可用。 |
| [原生设备侧直接匹配][device-match] | 设备侧先看近期驱动状态，再看显示侧不兼容标志。只有进入已标记分支才复用 Intel＋845G 对值选择诊断文本；该匹配不改变该分支的失败结果。[既审 H02 B06](checklist-001.md#h02-b06)只回链，不重计。 |
| [候选显示侧同值匹配][candidate] | `ReadDisplayDriverSnapshots` 对可查询的适配器以相同的厂商／设备对值判断，并将负查询结果也纳入 `IsBadDriver`。候选在该查询分支写出参 ID；原生最终查询失败路径在写 ID 前退出。只确认静态同值匹配，不宣称查询、失败快照、诊断或生产绑定等价。 |

**归属与计数。** 两条枚举声明作为一包数据支持，不计方法。显示侧归 [M11-F021/F022](../../inventory/m11-foundation/files-001.md#L34)，设备侧归 H02；候选仅为静态对照。本包不新增跨组 Reviewed。H44 文件内普通显式定义为 0，局部 known／原生静态 Reviewed 均 **0 → 0**，不外推正式分母。物理账及 `Confirmed`／`NotImplemented` 净增 0。

**停止点。** H44 仍 `PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`。C9 正式映射、有效配置与生产绑定、双架构验收均 `NeedsEvidence`；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

[vendors]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwGraphicsCards.h#L25-L32
[cards]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwGraphicsCards.h#L37-L45
[force]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/include/wgx_render_types.h#L27
[defaults]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/display.cpp#L2334-L2335
[fields]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/Display.h#L473-L498
[display-match]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/display.cpp#L2921-L2990
[device-match]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3ddevice.cpp#L1648-L1673
[candidate]: ../../../Code/WpfGfxShape/Core/Direct3D9DisplaySetFactory.cs#L366-L397
