# M02-S2-Q31：3D 预渲染证据账

[签名与支持](../../checklists/m02-composition/methods-q31.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。owner M02/C/Q31。

<a id="q31-b01"></a>
## B01 · 上下文构析

F057:M001（39）空构造体，成员仍默认构造，walker 指针初态依赖 h:41 清零堆；F056:M003（110–113）只删除所持 walker，不删除视图矩阵或 light data 借用。候选 `Generated3DResources.cs:261–265` 为灯光/模型对象，不是该临时上下文。待核部分初始化和重复使用后的释放次数与外部输入寿命。

<a id="q31-b02"></a>
## B02 · 工厂（独占）

F056:M001（33–54）分配上下文后分配默认顺序 walker，两步空指针均走 IFCOOM。成功才写出并转移对象；失败仍保留调用方输出，清局部对象并由析构处理已拥有 walker。`drawingcontext.cpp:5768` 是惰性取得调用边。候选 B01 定位的是模型/灯光资源，不证同构工厂。待核两分配点失败的输出哨兵、持有与重试，不判缺实现。

<a id="q31-b03"></a>
## B03 · 预渲染计算（独占）

F056:M002（71–101）借用视图/灯光数据，保存裁剪开关；无条件读取 near/far 初值并清内部 render 标志。Walk 成功才回写两平面并把 render-needed OR 给调用者；失败不回写但不撤销 walker 已填的灯光。Cleanup 清变换栈，成功分支先断言已空，不清借用指针。候选 Core 搜索 DepthSpan/NearPlane/CollectLights 定位 `Generated3DResources.cs:31–36` 的相机包字段，非这条深度累积流程。待核失败输出、重复调用、借用寿命与禁平面时的输入（见 B04）。

<a id="q31-b04"></a>
## B04 · 计算重载

F057:M008（50–68）传 false 和两个未显式初始化的局部 float；B03 无条件读取它们，不能因调用者不取平面输出而推定读取已初始化。M009（70–87）传 true 和调用方平面引用。两者传同一灯光、视图、render 标志及 HRESULT，不另持引用或修正结果。B03 的候选相机字段并非这两个调用合同。待证平面初值前提、禁平面分支影响和失败输出，不改变源码。

<a id="q31-b05"></a>
## B05 · 子图前序（独占）

F056:M004（131–190）先写 TRUE 不剪枝；节点有变换才取 realization 并压栈。有内容即标 render-needed，取世界栈顶并在局部模型 walker 中收灯光；仅开关 true 时以更近/更远 span 扩大范围。IFC 失败传播且不在本体退栈，B03 清栈；已写输出和部分灯光不据此撤销。候选 `Generated3DResources.cs:261–265` 只证相关资源和变换依赖，B03 搜索未定位本层顺序。待核空内容、嵌套变换、灯光累积失败及近平面/远平面顺序。

<a id="q31-b06"></a>
## B06 · 子图后序

F056:M005（205–220）借 walker 当前节点，断言 walker/节点有效，只在节点仍有变换时退栈，返回 S_OK；不重算或释放灯光/视图，无失败恢复。与 B05 正常配对，失败由 B03 清栈。候选 `Generated3DResources.cs:261–265` 的依赖表示非这种后序接口。待核有/无变换、循环退出和 B05 失败时的清理边。

<a id="q31-b07"></a>
## B07 · 清零堆分配与归还

F057:41 展开 `MemUtils.h:229–233`：M002/M003 分别将标量/数组字节数、本类计量和 ProcessHeap 送 WPFAllocClear，直接返回结果；M004/M005 分别将标量/数组地址交同堆 WPFFree，无本地判空或 HRESULT。B02 只证标量调用及空分配处理；候选 `Generated3DResources.cs:261–265` 为托管资源，不证原生堆。待核实际清零、计量、数组绑定及匹配释放。

<a id="q31-b08"></a>
## B08 · 定位构造与删除

F057:M006/M007（41；`MemUtils.h:234–235`）：定位 new 在给定地址清 cb 字节并回同址；配对 delete 忽略第二地址并归还 ProcessHeap。无本地判空与容量验证。B02 普通 new 和 B07 托管资源都不是此绑定；待核实际调用、堆域和失败构造释放。

<a id="q31-s01"></a>
## S01 · F056 编译与遍历支持

F056:15–17 引 PCH、定义 MILRender 计量，F057:27/41 声明和消费。`uce.vcxproj:82` 列出编译项，`precomp.hpp:87` 经 `uce.h:80` 聚合。B03 的 visual walk 与 B05 的模型 walk 是不同层，后者回连 `core/resources/prerenderwalker.cpp:75`，不纳入 Q31 分母；候选 B03/B05 的相机包、灯光资源不是该分派的同层映射。待核实际包含解析、计量与两层遍历的配置/ABI。

<a id="q31-s02"></a>
## S02 · F057 布局、声明与堆支持

F057:21 前置类型，27 计量声明回连 F056，33–41 的回调基类和 friend 仅关系声明，清零堆实例留 B07/B08。h:44–108 非内联声明配对 F056，两个重载有体独立计。111–119 的 walker 所有权见 B02/B01，视图/灯光借用、变换栈与深度/渲染位由 B03–B06 生产消费；`uce.h:80` 是聚合边。候选资源/相机包不是 ABI 佐证。待核双架构布局、堆、输入寿命与禁平面分支。

<a id="q31-reconciliation"></a>
## 局部静态对账

[物理登记](../../inventory/m02-composition/files-002.md#L19) ↔ [队列](../../plans/m02-composition/queue-002.md#L15) ↔ [组门](../../checklists/m02-composition/checklist-002.md#q31-expansion-next) ↔ [签名/支持](../../checklists/m02-composition/methods-q31.md) ↔ 本账。F056 五个类外定义、F057 三内联与六清零堆实例合计 14，B01–B08 全勾且有证据；S01/S02 不增键，跨组 walker、配对声明、共享宏不重复。局部遗漏、重复及未分派均为 0。平面初值读取、两层遍历与借用、配置/ABI 及候选映射由 M02/C/Q31 保留正式待证，父门不勾，四格 NotRun，Stage3GlobalLocked。
