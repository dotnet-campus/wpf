# R06/E03：F034/F035 16 键有限既有文档对账

[物理库存](../../inventory/m01-av/files-001.md#L45) · [类型与支持](../../inventory/m01-av/types-e03.md) · [真实签名框](../../checklists/m01-av/methods-e03.md) · [I001](../../issues/m01-av/M01-E03-I001.md)。唯一类型 `CMFMediaBuffer`；F034 `core/av/mediabuffer.cpp`，F035 `core/av/mediabuffer.h`。沿库存完整签名、物理位置、ABI 和配置，不读取源码。

| 唯一库存 owner | 对应报告 | 真实框 |
|---|---|---|
| [F034 M001–M004](../../inventory/m01-av/methods-e03-001.md#L8) | [构造](M01-E03-M001.md)、[析构](M01-E03-M002.md)、[surface Init](M01-E03-M003.md)、[工厂](M01-E03-M004.md)；分别核源体及候选创建、失败清理、surface/线性 buffer 窗口。 | [4 个](../../checklists/m01-av/methods-e03.md#L7) |
| [F034 M005–M009](../../inventory/m01-av/methods-e03-001.md#L12) | [5 个专属段](M01-E03-M005-M009.md)：Lock/Unlock/current getter/setter/max；候选仅已有 Read/Write/GetLengths 与 sample lease 窗口。 | [5 个](../../checklists/m01-av/methods-e03.md#L11) |
| [F034 M010–M013](../../inventory/m01-av/methods-e03-001.md#L17) | [4 个专属段](M01-E03-M010-M013.md)：失效、服务、设备、内部 QI；候选只覆盖取样、租约和查询旁证。 | [4 个](../../checklists/m01-av/methods-e03.md#L19) |
| [F035 M001–M003](../../inventory/m01-av/methods-e03-002.md#L7) | [AddRef](M01-E03-COM-E04-inline.md#f035-m001-addref)、[Release](M01-E03-COM-E04-inline.md#f035-m002-release)、[QI](M01-E03-COM-E04-inline.md#f035-m003-queryinterface)；h52 COM 实例，milcom.h:54–57 支持，候选限已记身份/引用窗口。 | [3 个](../../checklists/m01-av/methods-e03.md#L24) |

两页库存中的本组 16 键，对 7 份报告的 16 个本组专属段及 16 个真实 Reviewed[x]；六向键差集仅在既有文档中为空。共享库存、报告、框内的 F036-M001 保留给 E04，不算差集或本组增量。F035 13 个 cpp 配对声明回连 F034；GetContinuity 声明只回连 F036；3 纯虚（含独立 Init(void)）及 2 禁复制/赋值仅声明不计。基类、加载器和派生 owner 不重计；本组未登记自定分配宏。物理行 `NE/P/待建` 与旧 PendingExpansion 是历史质量差异，不抹去真实框。

正式验收：I001、E03-S001–S004 保持 Pending；实际 `mediabuffer.tmh`、PCH/生成、SDK/ABI、配置 Unknown。原→候选仍缺 surface 对线性缓冲、pitch/容量/输出、锁配对、设备/加载器寿命和 COM 的同层证明；候选→原仍缺 sample lease、组合查询/复制和关闭责任的反查。最小正式补证为一条实际 surface 创建→锁/长度→归还/最后引用链与候选对应链；不与有限队列混同。

有限覆盖组 +1、键 +16；组外片和 known/Reviewed/Confirmed/NotImplemented 均 +0。四格 NotRun，Stage3GlobalLocked，正式父门不勾。下一有限组 E04（F036）。
