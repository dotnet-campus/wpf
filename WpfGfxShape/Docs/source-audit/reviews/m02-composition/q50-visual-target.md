# M02-S2-Q50：视觉目标 HWND 关联证据账

[签名](../../checklists/m02-composition/methods-q50.md) · [续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/D/Q50。

<a id="q50-b01"></a>
## B01 · 关联 HWND（独占）

F090:M001（24 起）在 composition-engine 临界区内查找 HWND，未登记则添加并返回 Add 的 HRESULT，重复返回 E_ACCESSDENIED；无 IsWindow/NULL 检查，不取得窗口寿命或目标引用。候选 `HwndBindingExports.cs:26–34` Stdcall 导出在 CompositionGate 内 HashSet.Add，重复拒绝且 OOM 映射。待核两架构签名、锁域、句柄复用及分配失败不登记，不能由源码判等价。

<a id="q50-b02"></a>
## B02 · 解除 HWND 关联

F090:M002 在 composition-engine 临界区内查找 HWND，缺项 E_INVALIDARG，存在则移除并保持 S_OK；不关闭窗口或释放目标。候选 `HwndBindingExports.cs:36–41` 在共享 gate 内把 HashSet.Remove 的布尔结果映射为相同两类 HRESULT。待证同句柄再关联、重复解除及锁域，不把移除键当销毁窗口。

<a id="q50-s01"></a>
## S01 · 导出、表与锁

F090:14–16 是 PCH 与全局 HWND 数组，`uce.vcxproj:96` 编入。`core/dll/wpfgfx.def:116–117` 列出入口，原 `HwndTarget.cs:565,571` 声明导入；两个体访问同 composition-engine 临界区。候选 `HwndBindingExports.cs:26–41` 的 Stdcall 与共享 gate 是近邻，Q38 的内容提示与本表无关。待核实际链接导出、进程内初始化/关闭及 ABI，数组数据不增加方法键。

<a id="q50-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L53) ↔ [队列](../../plans/m02-composition/queue-002.md#L34) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q50-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q50.md) ↔ 本账。F090 两个自由函数均勾，S01 不增加定义；全局数组和导出声明不重计。本组无遗漏、重复或未分派。锁、导出与候选映射待证，父门未勾，四格 NotRun，Stage3GlobalLocked。余下未展开的原队列组为 Q01、Q02、Q51，按原队列先补 Q01。
