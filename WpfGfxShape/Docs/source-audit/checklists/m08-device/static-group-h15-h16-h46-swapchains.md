# M08 H15／H16／H46 交换链与 HWND：静态整组对账

<a id="h15-h16-h46-static-closure"></a>

以[原物理六键](../../inventory/m08-device)回查各组，沿工厂、DC 包装、窗口换代三段交接复用旧证；不扩 H02/H42 的呈现或消费者职责。

| 原组 | 本地正文与支持核对 |
| --- | --- |
| H15 | [原差集](methods-h15-swapchain-release.md#h15-普通显式差集与保留项)为 a9/b2 普通体。另静态核对[头文件条件体](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dswapchain.h#L84-L111)：`DBG` 的 `UINT DbgGetNumBackBuffers() const` 按值读后备面计数，不访问原生链；`PERFMETER` 的 `virtual PERFMETERTAG GetPerfMeterTag() const` 返回交换链计量标签。两者不改对象状态，不混入普通计数；`GetFrontBuffer` 留声明，不判缺实现。 |
| H16 | [全职责旧证](methods-h16-swdc-lifecycle.md#去重与待证)为 a5/b0，工厂先建 DC，初始化选入 top-down DIB，借还不销毁成员 DC，析构归还成员；b 只含配对声明、友元与状态字段。构造的 pragma 只影响诊断，不增加正文。 |
| H46 | [全文件旧证](methods-h46-hwnd-handoff.md#h46-hwnd-handoff-review)为 a8/b0，窗口/显示模式、交换链尺寸与换代、呈现上下文及清理均在原签名账；仅友元工厂声明、计量与分配宏、隐式析构支持，无另一个本地工厂。分配与释放实现不迁入本组。 |

三个原组本地正文、条件及支持差集闭合；24 个既有普通键不重计，两条件体单列源码支持，不推断有效配置或运行。生产引用身份、呈现调用接线、候选和验收继续留证，正式门不动。
