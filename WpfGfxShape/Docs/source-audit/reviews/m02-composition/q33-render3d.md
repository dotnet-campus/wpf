# M02-S2-Q33：3D 渲染上下文证据账

[签名与支持](../../checklists/m02-composition/methods-q33.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/C/Q33。

<a id="q33-b01"></a>
## B01 · 上下文构析

F061:M001（40）空构造体，由成员默认构造和 h:69 清零堆提供初态；F060:M002（64–67）只删除 walker，不释放借用 drawing/state/target。候选 `Direct3D9GeometryRenderer.cs:596–622` 是设备绘制边，不是拥有该 walker 的上下文。待核部分初始化、重复绘制与末次销毁时资源归属。

<a id="q33-b02"></a>
## B02 · 工厂（独占）

F060:M001（34–55）先分配上下文，再分配默认顺序 walker；两次空分配均经 IFCOOM。成功才写输出并转移所有权，失败只删除本地对象，不清调用者输出；部分清理由 B01 析构承担。`drawingcontext.cpp:5833–5836` 惰性创建后绘制。候选 B01 设备绘制边未定位等价工厂；待核两步失败的输出、释放次数和重试。

<a id="q33-b03"></a>
## B03 · 渲染入口（独占）

F060:M003（84–134）保存借用对象和尺寸；按 viewport 的 2D、projection/view 的 3D 行列式乘积选择负值 CCW、否则 CW。清矩阵栈、压初始 world，再 Walk；失败传播，未回滚 cull/world，留下一次入口清栈。DBG 只清成员 drawing context，其余是局部参数赋值。候选 Core 的 `Direct3D9Device.cs:2692` 有 cull 状态项，`Direct3D9GeometryRenderer.cs:596–622` 有绘制路径，均不证同样的行列式初始化。待核反射/零值、压栈与遍历失败及重用时状态。

<a id="q33-b04"></a>
## B04 · 子图前序（独占）

F060:M004（152–192）先写 TRUE，节点有变换则取 realization、压栈并写 WorldTransform3D；无内容也继续遍历子节点。有内容用局部 CModelRenderWalker，传借用绘图上下文、目标、状态与宽高；设备失败经 IFC 原样进入调用方，不在本体退栈或恢复 world。候选 `Direct3D9GeometryRenderer.cs:596–622` 的设备分派非 visual 前序。待核无内容但有子图、有变换的失败恢复、状态可见性和 HRESULT。

<a id="q33-b05"></a>
## B05 · 子图后序

F060:M005（210–226）只在当前节点有变换时弹矩阵并把栈顶恢复给共享 world，始终返 S_OK，无本地锁或引用变化。与 B04 正常配对，不是失败回滚；候选设备层 B04 不证后序恢复。待核嵌套变换、无变换及中途停止时的 world。

<a id="q33-b06"></a>
## B06 · 清零堆分配与归还

F061:69 / `MemUtils.h:229–233`：M002/M003 标量和数组分别将字节数、ProcessHeap、本类计量交 WPFAllocClear；M004/M005 归还同堆，无本地判空或 HRESULT。B02 只证标量边，候选 B01 设备路径未定位该堆。待核清零、OOM、数组绑定和匹配释放。

<a id="q33-b07"></a>
## B07 · 定位构造与删除

F061:M006/M007（69；`MemUtils.h:234–235`）在输入地址清 cb 字节并回同址；配对 delete 忽略第二参数并归还首地址到 ProcessHeap。无本地检查。B02 普通 new 与 B06 候选设备路径非定位调用。待核实际绑定、容量与失败构造时堆归属。

<a id="q33-s01"></a>
## S01 · 编译与绘制分派支持

F060:16–18 引 PCH/定义计量，`uce.vcxproj:84` 编译、`uce.h:81` 聚合，F061:28/69 声明消费。125–131 DBG 见 B03；ModelRenderWalker 的 `core/resources/modelrenderwalker.cpp:51` 为外部分派，不计本组。候选设备边参见 B03/B04，待核实际 PCH 配置、调试行为及分派映射。

<a id="q33-s02"></a>
## S02 · 布局与声明支持

F061:22 前置声明、28 配对计量，34–36 为回调基类及 friend；43–66 声明回连 F060，69 的六个实例归 B06/B07。72–78 的 walker 由 B02 创建、B01 销毁；矩阵栈及三借用指针、尺寸由 B03–B05 生产消费，不等于目标或 context 所有权。候选设备边不证结构布局；待核包含解析、有效堆与双架构 ABI。

<a id="q33-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L23) ↔ [队列](../../plans/m02-composition/queue-002.md#L17) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q33-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q33.md) ↔ 本账。F060 五类外定义、F061 一个内联与六堆实例，共 12 个已勾签名；S01/S02 不增键，配对声明、共享模板、外部 walker 与 Q31 不重计。局部遗漏、重复、未分派均为 0。借用寿命、绕序、设备失败、布局/配置及候选映射由 M02/C/Q33 保留正式待证；父门不动，四格 NotRun，Stage3GlobalLocked。
