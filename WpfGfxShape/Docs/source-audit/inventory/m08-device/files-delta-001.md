# M08 当前工作区独立增量库存 001

<a id="m08-delta-inventory"></a>

[实物与原账双向差集](../reconciliation/m08-h-physical-baseline-delta.md) · [根覆盖规则](../ownership.md) · [独立审查路径](../../checklists/m08-device/delta-001.md)。原始根为 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`；下表保留实际大小写。154 个直属实物对 133 个原文件，原账无悬空，当前差集 21；与原 197 文件不重叠。仅登记当前工作区已证事实，revision/dirty/hash 及出现时间仍 Unknown。

`core/hw/**` 既有规则已唯一匹配 M08；`NeedsAssignment` 隔离针对未匹配路径，不适用。规则未要求为已匹配路径建立独立现况记录前先冻结历史版本；本页不是替换基线或全根重对账。`HDnn` 为独立组，`M08-HDFnnn` 为新稳定 fileId，按下表固定，未复用曾撤下的 ID；工作区搜索未发现该前缀既有键。物理行 **21/21**，增量组 **11**；原组 126、原文件 197、原方法键 1,849 不变。

| fileId | 原始物理路径 | owner／组 | 分类 | 纳入依据（项目/包含行） | 方法枚举／审查入口 |
|---|---|---|---|---|---|
| M08-HDF001 | `core/hw/d3dglyphrun.cpp` | M08／HD01 | Handwritten | 字形运行实现；项目 67 | [6 键](methods-hd01.md#hd01-methods)／[HD01](../../checklists/m08-device/delta-001.md#hd01) |
| M08-HDF002 | `core/hw/d3dglyphrun.h` | M08／HD01 | Handwritten | 字形运行声明/内联；hw.h 88 | [15 键](methods-hd01.md#hd01-methods)／[HD01](../../checklists/m08-device/delta-001.md#hd01) |
| M08-HDF003 | `core/hw/d3dlockabletexture.cpp` | M08／HD02 | Handwritten | 可锁纹理实现；项目 68 | [14 键](methods-hd02.md#hd02-methods)／[HD02](../../checklists/m08-device/delta-001.md#hd02) |
| M08-HDF004 | `core/hw/d3dlockabletexture.h` | M08／HD02 | Handwritten | 锁与配对声明/内联；hw.h 24 | [3 键](methods-hd02.md#hd02-methods)／[HD02](../../checklists/m08-device/delta-001.md#hd02) |
| M08-HDF005 | `core/hw/d3dlog.cpp` | M08／HD03 | Handwritten | D3D 日志实现；项目 69 | [4 DBG 键](methods-hd03.md#hd03-methods)／[HD03](../../checklists/m08-device/delta-001.md#hd03) |
| M08-HDF006 | `core/hw/d3dlog.h` | M08／HD03 | Handwritten | D3D 日志接口/宏；hw.h 30 | [3 DBG 键](methods-hd03.md#hd03-methods)／[HD03](../../checklists/m08-device/delta-001.md#hd03) |
| M08-HDF007 | `core/hw/d3dregistry.cpp` | M08／HD04 | Handwritten | D3D 注册表读取实现；项目 70 | [8 键](methods-hd04.md#hd04-methods)／[HD04](../../checklists/m08-device/delta-001.md#hd04) |
| M08-HDF008 | `core/hw/d3dregistry.h` | M08／HD04 | Handwritten | 注册表接口；precomp.hpp 68 | [0 显式键；声明及宏支持](methods-hd04.md#hd04-methods)／[HD04](../../checklists/m08-device/delta-001.md#hd04) |
| M08-HDF009 | `core/hw/d3drenderstate.cpp` | M08／HD05 | Handwritten | 设备渲染状态实现；项目 71 | [36 体／36 主键](methods-hd05.md#hd05-methods)／[HD05](../../checklists/m08-device/delta-001.md#hd05) |
| M08-HDF010 | `core/hw/d3drenderstate.h` | M08／HD05 | Handwritten | 设备渲染状态类别；hw.h 19 | [43 体／40 主键](methods-hd05.md#hd05-methods)／[HD05](../../checklists/m08-device/delta-001.md#hd05) |
| M08-HDF011 | `core/hw/d3dresource.cpp` | M08／HD06 | Handwritten | 资源/管理实现；项目 72 | [38 键](methods-hd06.md#hd06-methods)／[HD06](../../checklists/m08-device/delta-001.md#hd06) |
| M08-HDF012 | `core/hw/d3dresource.h` | M08／HD06 | Handwritten | 资源类型与宏；hw.h 21 | [7 键](methods-hd06.md#hd06-methods)／[HD06](../../checklists/m08-device/delta-001.md#hd06) |
| M08-HDF013 | `core/hw/d3dstats.cpp` | M08／HD07 | Handwritten | 计数实现；项目 73 | [7 DBG 键](methods-hd07.md#hd07-methods)／[HD07](../../checklists/m08-device/delta-001.md#hd07) |
| M08-HDF014 | `core/hw/d3dstats.h` | M08／HD07 | Handwritten | 计数接口及条件支持；hw.h 29 | [0 显式键；声明及宏支持](methods-hd07.md#hd07-methods)／[HD07](../../checklists/m08-device/delta-001.md#hd07) |
| M08-HDF015 | `core/hw/d3dsurface.cpp` | M08／HD08 | Handwritten | D3D 表面实现；项目 74 | [8 键](methods-hd08.md#hd08-methods)／[HD08](../../checklists/m08-device/delta-001.md#hd08) |
| M08-HDF016 | `core/hw/d3dsurface.h` | M08／HD08 | Handwritten | 表面声明/内联；hw.h 23 | [7 键](methods-hd08.md#hd08-methods)／[HD08](../../checklists/m08-device/delta-001.md#hd08) |
| M08-HDF017 | `core/hw/HwBrushContext.cpp` | M08／HD09 | Handwritten | 画刷上下文实现；项目 87 | [2 键](methods-hd09.md#hd09-methods)／[HD09](../../checklists/m08-device/delta-001.md#hd09) |
| M08-HDF018 | `core/hw/HwBrushContext.h` | M08／HD09 | Handwritten | 上下文声明/内联；hw.h 39 | [9 键](methods-hd09.md#hd09-methods)／[HD09](../../checklists/m08-device/delta-001.md#hd09) |
| M08-HDF019 | `core/hw/HwBrushPool.cpp` | M08／HD10 | Handwritten | 画刷池实现；项目 88 | [17 键](methods-hd10.md#hd10-methods)／[HD10](../../checklists/m08-device/delta-001.md#hd10) |
| M08-HDF020 | `core/hw/HwBrushPool.h` | M08／HD10 | Handwritten | 画刷池声明/内联；hw.h 73 | [7 键](methods-hd10.md#hd10-methods)／[HD10](../../checklists/m08-device/delta-001.md#hd10) |
| M08-HDF021 | `core/hw/HwCaps.h` | M08／HD11 | Handwritten | hw.h 80；实读 1–64，四内联体 | 源级枚举完成／[方法账](methods-delta-001.md#hd11-methods) · [HD11](../../checklists/m08-device/delta-001.md#hd11) |

分类待证不等于排除。十个实现/头对以项目原文、聚合头或 PCH 与当前路径互证，仅证明静态纳入理由，不证明有效构建。每个审查入口反查本页唯一物理行；21 文件均有显式源体分项；[增量总对账](delta-001-reconciliation.md#delta-closeout)单列规范键及余差，不授权运行。增量正式完整方法分母 `Unknown / MethodInventoryIncomplete`。
