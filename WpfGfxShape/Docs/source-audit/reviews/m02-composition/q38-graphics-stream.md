# M02-S2-Q38：图形流资源 API 证据账

[签名](../../checklists/m02-composition/methods-q38.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/A/Q38。

<a id="q38-b01"></a>
## B01 · 枚举图形流客户端（独占）

F070:M001（50–107）旧 OS 返回 E_INVALIDARG 且不读写 UUID；其余加载 DWM、解析 WINAPI 入口，成功后以原输出指针直接调用，分派失败前不清输出；仅非 E_INVALIDARG 的失败跟踪。候选 `SystemPolicyExports.cs:23–28,47–67` 由外层 Vista 门调用索引 0；内部先清托管 out、System32 加载，区分缺模块/缺入口，调用写临时 GUID 并 finally 释放模块。待核结束枚举、导入失败、输出哨兵及双架构调用约定，不认定等价。

<a id="q38-b02"></a>
## B02 · HWND 内容提示

F070:M002/M003（115–144、152–181）分别尝试 attach/detach；旧系统、加载失败或缺入口都跳过，调用结果忽略，恒返 S_OK，无 HWND 所有权转移。候选 `HwndBindingExports.cs:13–25,43–56` 缓存模块及入口、忽略提示结果；独立视觉绑定表不是这两个导出的行为。待核首次/后续解析、缺符号与失败时返回和调用次数、Stdcall ABI。

<a id="q38-s01"></a>
## S01 · F070 动态签名与编译支持

F070:16 引 PCH，`uce.vcxproj:89` 编译；18–29 四个 WINAPI typedef 中客户端、attach、detach 被 B01/B02 使用，transform hint 在本单元未见调用。35 定义临界区对象，UCE 同名检索只见定义，不推定为三入口的锁；62–64 仪表数组仅排除枚举结束诊断，不改 HRESULT。均无本地方法增键。候选 B01/B02 的动态加载并非布局和锁定证明。待证有效编译、动态 ABI 及全局对象的实际绑定。

<a id="q38-s02"></a>
## S02 · F071 声明与包含支持

F071:1–25 除许可、注释和 pragma 外，仅 18–21 声明枚举入口；client 与定义 uIndex 的参数名不同不影响签名。`uce.h:89` 聚合，绑定 F070:B01，不产生头部可执行定义。候选私有 helper 与其导出调用见 B01，非直接包含合同；待核实际链接与两架构 UUID 布局。

<a id="q38-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L33) ↔ [队列](../../plans/m02-composition/queue-002.md#L22) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q38-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q38.md) ↔ 本账：F070 三个自由函数，F071 零本地定义；三签名与两支持片均已勾，配对声明及动态类型不增键。本组无遗漏、重复或未分派。M02/A/Q38 保留动态 ABI、加载、配置及候选映射待证；父门未勾、四格 NotRun、Stage3GlobalLocked。
