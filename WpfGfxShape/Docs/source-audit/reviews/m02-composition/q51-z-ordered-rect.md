# Q51 / F091 紧凑静态证据账

Owner M02/C/Q51 · [签名和支持清单](../../checklists/m02-composition/methods-q51.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`；候选根 `WpfGfxShape/Code/WpfGfxShape/Core/`。

<a id="q51-b01"></a>
## B01 — F091:M001 默认构造（1 方法）

`core/uce/ZOrderedRect.h:20–23` 调用 `CMilRectF()`，随后赋 `ZIndex = 0`。`common/shared/MILRect.h:1060–1067 → 122–129` 的两级默认构造只做编译期基类尺寸检查；`include/processed/wgx_core_types.h:1280–1286` 的基部是无成员初值的四个 `FLOAT`。因此该调用链不初始化边界，不能当作空矩形哨兵；预先清零的存储可能恰有零值，不是构造合同。没有显式失败返回、分配、借用、锁、回调或设备依赖。基类尺寸断言不证明派生布局。

候选 `Direct3D9SurfaceRenderTarget.cs:15` 的四浮点 `MilRectF` 无 Z 字段；其 `default` 零坐标不等于原构造写过四边。C7 的 `GeneratedGeometryBounds.cs:7–21` 用无穷极值初始化累加器，未加入任何点时给出 `default` XYWH；用途与构造不同。原始直接消费者未定位，不推断存在未初始化读取。若定位到边界读者，核实其是否在读取前写满四边、是否依赖显式空值，并另核对实际 ABI。`mapping/finding=NeedsEvidence`。

<a id="q51-b02"></a>
## B02 — F091:M002 矩形与 Z 标注构造（1 方法，独占）

`core/uce/ZOrderedRect.h:25–28` 将有效的 `const MilRectF&` 交给 `CMilRectF(r)`；正常分支经 `common/shared/MILRect.h:1132–1139 → 228–236` 按字段复制 LTRB，不排序、不调整倒置或退化边、不筛 NaN/无穷；非零、负值及两个 `int` 极值都直接写入 `ZIndex`。引用仅在构造过程中使用，不保留；无显式失败、分配、锁或设备依赖。若任一 `_PREFIX_` / `_PREFAST_` 已定义，则省略转发初始化，由基类默认构造，四边不由这条链写入，`ZIndex` 仍赋值。无证据证明分析器条件进入正式目标。

候选 C7 只证 `GeneratedImageContentBounds.cs:189–196` 的 `TryClip → GeneratedGeometryBounds.TryGet`；后者 `14–21,58–79` 计算双精度变换边界、忽略非正宽高并检查有限性，输出 XYWH，调用者还可能求交。它和仅存四个浮点的 `Direct3D9SurfaceRenderTarget.cs:15` 都不是已证 Z 标注构造。若找到实际替换调用边，判据为常规配置下传入的 LTRB 不交换、不归一化，且 Z 原值独立保留；分析器配置须单列，不能从源分支推出目标结果。具体 ABI 和消费者仍待证；不将几何近邻与存储合同的差异立为 Confirmed。`mapping/finding=NeedsEvidence`。

<a id="q51-s01"></a>
## S01 — 声明、包含/配置和排序（1 支持片，0 方法）

- **声明与物理范围：** F091:1–19,29–33 是注释、公开继承声明、公开 `int ZIndex` 字段及类尾；没有本地枚举、单独配对声明、比较器、运算符、排序策略或宏体。构造定义归 B01/B02；注释中的 `CCoverageSet` 不构成调用证据。
- **模板本体与特化：** `common/shared/MILRect.h:95–101,122–129,228–236,1060–1067,1132–1139` 是共享定义/分析器分支，1171 的 `CMilRectF` 是 `TMilRect_<FLOAT, MilRectF, MilPointAndSizeF>` 的别名。B01/B02 引用两条具体构造调用边，不是显式实例化或新模板定义；不把别名、生成的 `MilRectF` 成员声明或隐式特殊成员当成本地方法。
- **包含与配置：** F091 提供类型，`core/uce/uce.h:75–82` 在合成层无条件直接包含；`core/uce/precomp.hpp:87`、`core/resources/precomp.hpp:70` 是已定位的上游包含点，不是对象构造点。`uce.vcxproj:33–35,43–51,98` 的搜索命中证实 props/targets 导入和 PCH Use/Create；不证明导入展开后的 `_PREFIX_` / `_PREFAST_` 值、实际发射实例或架构布局。配置文件及聚合头只作交叉引用。
- **排序负证据：** WpfGfx 文本搜索 `CZOrderedRect|ZOrderedRect.h|CCoverageSet` 只命中定义、注释与直接包含；独立 `ZIndex` 命中在 F091。候选 `WpfGfxShape/Code` 搜 `CZOrderedRect|ZOrderedRect|CCoverageSet|ZIndex` 无命中；`Direct3D9TriangleWaffler.cs:33–44,119–144` 的 `SortByScore` 排的是三角形顶点浮点分值，不是矩形 Z。C7 边界调用见 B02，未证排序方向、并列 Z 处理、边界参与条件或排序实际存在。负命中不覆盖外部、未展开导入或改名调用，不能判缺实现。
- **处置：** 静态支持片已交付；正式支持/映射待证。若能从目标编译单元或生成输入定位真实生产者/消费者，再追构造、比较、边界读取与候选替换边；若能证实际排序，再按该消费者合同核并列、负值、极值与重叠边界。实际目标宏、x86/x64 布局和候选映射尚无验收证据。

<a id="q51-reconciliation"></a>
## 组末局部静态对账

[物理登记 F091](../../inventory/m02-composition/files-002.md#L54) ↔ [队列 Q51](../../plans/m02-composition/queue-002.md#L35) ↔ [组任务](../../checklists/m02-composition/checklist-002.md#q51-expansion-next) ↔ [两个签名、一个支持片](../../checklists/m02-composition/methods-q51.md) ↔ 本账 B01/B02/S01。F091:1–33 恰由 S01:1–19,29–33、B01:20–23、B02:25–28 覆盖，24 行为空行。两个定义键都独立勾选；仅此物理文件入组。Q12 的 F021/F022 脏区和 Q34 的 F062/F063 内容边界仅用作相邻责任边界，均无定义迁入；共享模板、配置、包含层和 CandidateOnly 近邻不增加分母。

本组净增两个静态 Reviewed 定义，无新增 Confirmed 或 NotImplemented；[待证归口和下一取证](#q51-s01)保持未决，不将静态交付当正式处置。模块登记累计见[权威汇总](../../checklists/m02-composition/index.md)；Q51 无本地未展开定义不等于模块完整定义分母已核定。正式组、子域、模块和全局门不动，x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。组末结束后仅登记[既有 M02 模块级双向对账门](../../checklists/m02-composition/index.md#m02-module-reconciliation)为唯一后继，不启动。
