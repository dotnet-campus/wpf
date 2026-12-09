# M07 / A-export · F006 字形聚合头静态证据

<a id="a-export-local"></a>

[组任务](checklist-001.md#a-export-task) · [物理清单 F006](../../inventory/m07-text/files-001.md#L20) · [原队列](../../plans/m07-text/queue-001.md#L13) · [模块账](index.md#a-export-local)。唯一 owner：M07 / A-export。本批只交付 F006；下列源码路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/`，其余文件仅作直接包含、声明或普通字形消费证据，不另领组或方法。

## 本体与直接边

- [F006 `glyph.h` L1–30](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/glyph/glyph.h#L1) 已全文核读。L22–23 仅前置声明 `CSWGlyphRun`、`CSWGlyphRunPainter`，可供指针或引用声明，不提供完整类型、成员或基类布局。L25–28 按序包含 `glyphruncore.h`（F009 实际物理名 `GlyphRunCore.h`，源码拼写有大小写差异）、`baseglyphrun.h`（F003）、`baseglyphpainter.h`（F002）、`perf.h`（F011）。本体无 include guard、条件/宏定义、导出标记、方法体或可执行内联；**本地定义 0，方法登记与 Reviewed 均增 0**。注释中的 exported 是头聚合描述，不是 DLL 导出表证据；包含所得定义仍归各自物理文件。
- 在 WpfGfx 根以 `#include` 路径尾 `glyph.h` 定位直接字面入口：`glyph/precomp.h:22`（F013）；`api/precomp.hpp:38`、`av/precomp.hpp:28`、`common/precomp.hpp:18`、`dll/precomp.hpp:13`、`hw/precomp.hpp:35`、`meta/precomp.hpp:31`、`resources/precomp.hpp:47`、`sw/swlib/precomp.hpp:46`、`uce/precomp.hpp:55`；另有 `targets/BaseSurfRT.cpp:464–472`，在 SW/HW 层数据的显式模板实例化前包含，未据此确认字形调用。除下列实证外，入口只表示包含边；不等同于实际启用的 PCH 或活跃调用。

## 实际源码消费者（普通字形路径）

| 消费者 | 源码可证接口 |
| --- | --- |
| 资源（M03） | `resources/precomp.hpp:47,71` 先引入 F006 再引入 `resources.h`；后者 L154 引入 `glyphrunslave.h`。`glyphrunslave.h:41–56` 的 `CGlyphRunResource` 公开继承 `CMilSlaveResource`、`CGlyphRunStorage`；`glyphrunslave.cpp:16,150–169` 的 `ProcessCreate` 调用存储基类的 `InitStorage`。`glyphrunslave.h:19,327–328,461` 另有自己的 SW run 前置声明和指针接口，不把 F006 判为该声明的唯一来源。 |
| 软件（M05） | `sw/swlib/precomp.hpp:46,64` 先 F006 后 `sw.h`（L51–52 引入两个 SW 定义头）。`swglyphrun.h:21` 公开继承 `CBaseGlyphRun`；`swglyphpainter.h:27–40` 的 painter 公开继承 `CBaseGlyphRunPainter`、`OpSpecificData`。`swlib/swrast.cpp:392,424` 在栈上创建 painter 并调用 `Init`；`swlib/swglyphpainter.cpp:59–88` 调用 `super::Init`，通过 realization 取得/登记 SW run，并读取 `IsEmpty` 与 filtered rectangle；`swlib/swglyphrun.cpp:51–67` 消费 `PrepareTransforms`、alpha 有效状态、`MakeAlphaMap` 与 `GetAlphaArray`。|
| 硬件（M08） | `hw/precomp.hpp:35,63` 先 F006 后 `hw.h`（L88–89 引入 D3D run/painter）。`d3dglyphrun.h:96`、`d3dglyphpainter.h:71–89` 分别公开继承 run/painter 基类；`hwsurfrt.cpp:2065–2072` 栈上创建并调用 `Paint`，`d3dglyphpainter.cpp:80–99` 用基类 `Init` 并读取 run 的 `IsEmpty` 与建议混合模式。|
| 条件计量（F011 / D-perf） | `perf.h:35–39,190–198` 的 `ENABLE_SIMPLE_PERF` 决定是否提供计量类型和有效宏展开；未定义时两宏展开为空。`sw/swlib/bilinearspan.cpp:48,651` 有实际宏使用点。只证源码分支及使用点，不推断最终宏值或计量已执行。 |

## 虚槽、布局与待证

- `baseglyphrun.h:28–102` 与 `GlyphRunCore.h:43–139` 的两个基类没有显式虚成员或基类；前者声明 `RECT`、状态字与动画字段，后者声明计数/标志、坐标、测量模式及字形数组和字体指针。这是 C++ 类型与字段声明，不是数组负载或命令头的二进制布局；也不约束派生类型是否多态。
- `baseglyphpainter.h:58–159` 中唯一显式虚成员是受保护析构；`Init`、`PrepareTransforms`、`MakeAlphaMap` 及访问器为非虚接口。SW 的同名 `Init` 是独立签名，不是虚覆盖；D3D 声明的析构沿基类保持虚语义，`Paint` 不是继承虚槽。资源侧另外声明了虚析构和 `IsOfType` 覆盖（`glyphrunslave.h:55–63`），不归入 `CGlyphRunStorage`。基类顺序、矩阵/状态/指针成员及虚声明只给出静态边界；未验证虚槽编号或数量、基类子对象位置、`this` 调整、尺寸、对齐、打包、调用约定、符号可见性或任何实际 ABI。
- **E1 · include/配置/ABI（NeedsEvidence）：** 未核实际编译器的搜索顺序、大小写解析、传递宏、PCH 复用和链接绑定，因此不能认证目标可见性与布局。另派时先对照目标配置的有效包含/编译/链接记录，再核对应工具链的布局与符号证据；见[A-build/A-pch 既有待证](support-a-build-pch.md#acceptance-pending)。
- **E2 · C0 映射（NeedsEvidence）：** [既有候选定位范围](../../plans/m07-text/mapping.md#L15)限 `WpfGfxShape/Code/WpfGfxShape` 两次字形/文本/计量符号搜索；C1/C2 有邻近类型，C0 未定位独立聚合/PCH 对等入口。本批未扩查候选，不把上述原端调用映射到未经核实的候选边；下一证据是按可见性、实际消费者及绑定逐项对照，不能由无同名命中判缺实现或等价。

本地声明和普通消费边已交付；传递实现、消费者方法体审查及正式支持/映射验收不在本批。无新方法键或确认问题，正式门未勾；x86 Managed / x64 Managed / x86 Native / x64 Native 均 NotRun，Stage3GlobalLocked。
