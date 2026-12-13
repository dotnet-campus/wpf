# M08 H 当前工作区物理差集（独立于 S/X）

以原始根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/` 下 `core/hw/` 的直属枚举为 A，[C14 H 键](../../checklists/coverage-008-m08.md)展开三份原库存路径为 I；大小写不敏感比较完整路径，不比较 basename。当前直属 **154 文件／2 目录**，清单 **133 直属文件**全部存在，`I−A=∅`；`A−I` 为以下 **21 条**，无重复。两个子目录与 DirectXLayer 已由 [S/X 独立回读](../../checklists/m08-device/module-method-key-reconciliation-sx.md)对齐（28＋36），当前实物共 218，原账 197。

| 历史键（仅用于追溯） | 当前直属路径（相对 `core/hw/`） | 仓内接线旁证 |
|---|---|---|
| H07a/b | `d3dglyphrun.cpp`、`d3dglyphrun.h` | 项目 67；聚合头 88 |
| H08a/b | `d3dlockabletexture.cpp`、`d3dlockabletexture.h` | 项目 68；聚合头 24；头 69 可读、有条件体 |
| H09a/b | `d3dlog.cpp`、`d3dlog.h` | 项目 69；聚合头 30 |
| H10a/b | `d3dregistry.cpp`、`d3dregistry.h` | 项目 70；PCH 68 |
| H11a/b | `d3drenderstate.cpp`、`d3drenderstate.h` | 项目 71；聚合头 19 |
| H12a/b | `d3dresource.cpp`、`d3dresource.h` | 项目 72；聚合头 21 |
| H13a/b | `d3dstats.cpp`、`d3dstats.h` | 项目 73；聚合头 29 |
| H14a/b | `d3dsurface.cpp`、`d3dsurface.h` | 项目 74；聚合头 23 |
| H33a/b | `HwBrushContext.cpp`、`HwBrushContext.h` | 项目 87；聚合头 39；实现 30 有定义 |
| H34a/b | `HwBrushPool.cpp`、`HwBrushPool.h` | 项目 88；聚合头 73 |
| H35 | `HwCaps.h` | 聚合头 80 |

结论：21 条均是**当前真实存在且当前账缺列**，不是本轮枚举误读，也不是外模块归属；[owner 规则](../ownership.md)对 `core/hw/**` 全归 M08，无例外。原 [Part 02 删除记录](part-02-m05-m08.md#L78)与当前实物冲突，但原 revision/hash 为 Unknown，不能判定文件何时加入／恢复，也不能反推旧轮肯定误读。项目与包含仅为静态旁证，不证明编译生效。差集仍是对原 197 的 A−I，不恢复旧 ID、不改原历史分母。已按根规则在[独立增量库存](../m08-device/files-delta-001.md#m08-delta-inventory)登记 21/21 条路径与 11 组；相对原账与增量账的并集，当前 M08 物理缺列为 0。历史来源仍未证，不阻塞当前登记。审查续接只见[唯一动态](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
