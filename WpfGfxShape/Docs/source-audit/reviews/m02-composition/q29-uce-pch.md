# M02-S2-Q29：UCE 预编译头证据账

[支持清单](../../checklists/m02-composition/methods-q29.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/F/Q29。

<a id="q29-s01"></a>
## S01 · F052 PCH 生产单元

F052:1–6 只有许可和 `#include <precomp.hpp>`。`uce.vcxproj:29–52` 声明 native 静态库、默认 Use/precomp.hpp、加项目目录，单独令 precomp.cpp Create；`partitionthread.cpp:15` 是所读消费实例。包含体不是此 cpp 的新定义。候选 `WpfGfxShape/Code/WpfGfxShape` 搜索 PrecompiledHeader 未命中，不据此判整个解决方案缺少兼容层。正式待核实际 x86/x64 属性继承、解析路径及生产/消费 PCH 对齐，不执行构建。

<a id="q29-s02"></a>
## S02 · SDK、宏屏蔽与渲染依赖（独占）

F053:20–36 先引安全/基础 SDK、D2D、字符串及进程 API，再接共享类型/DLL 名、common 与 scanop。26 的对象宏 NO_WINGDIP_PATH_SEPARATOR 本地无函数体，27–29 的 wingdip 包含恒禁用；不能从宏名推断哪个外部头实际消费。43–45 取消三个同名宏，避免后续声明被替换，不代表相关 API 消失。55–75 接入 glyph、geometry、api、meta、targets、sw/hw、av、control、effects；这些层的体仅按原物理文件计。候选同名宏搜索阴性（S01 范围），不判缺实现。待核有效 SDK/头顺序、宏污染与 Windows ABI；不扩审跨模块实现。

<a id="q29-s03"></a>
## S03 · GUID、聚合与延迟调用（独占）

F053:78–80 仅在未定义时定义 `_USE_MATH_DEFINES`；82–85 先引 objbase，再定义 INITGUID 并引 guiddef。两者是预处理状态，不是本地可执行签名；不能仅凭顺序认定所有先前 IID 重发。87–91 聚合 UCE 与资源、DelayCall、DpiProvider，真正定义按对应物理文件计；Q24 使用 DPI 提供器，Q28 使用 UCE 聚合声明。候选 `BitmapRenderTargetExports.cs:11–15` 用显式 Guid 字段，`HardwareRenderTargetExports.cs:15–16` 是显式 DllImport，只是相关互操作边，不证明相同的 GUID 生成、延迟导入或加载失败合同。待证实际 SDK 宏展开、符号唯一性、导入失败/回退与两架构 ABI。

<a id="q29-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L15) ↔ [队列](../../plans/m02-composition/queue-002.md#L13) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q29-expansion-next) ↔ [支持清单](../../checklists/m02-composition/methods-q29.md) ↔ 本账。F052 全文归 S01；F053 有效指令分属 S02、S03，其他为空白或注释。两个物理文件、三支持片、零本地签名，无漏项、重复或未分派；包含体不回灌分母。M02/F/Q29 保留生效配置、实际 PCH/GUID/导入及候选映射待证，正式父门不动，四格 NotRun，Stage3GlobalLocked。
