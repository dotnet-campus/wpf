# R06/E06：F062/F063 13 键有限既有文档对账

[物理库存](../../inventory/m01-av/files-002.md#L26) · [类型与支持](../../inventory/m01-av/types-e06.md) · [I001](../../issues/m01-av/M01-E06-I001.md)。`CSWMFMediaBuffer`：F062 `swmediabuffer.cpp` 与 F063 `swmediabuffer.h`；完整签名、行域、SAL/override 与条件沿库存。

| 库存 owner | 专属既有报告（按键顺序） | 真实 Reviewed[x] |
|---|---|---|
| [F062 M001–M003](../../inventory/m01-av/methods-e06-001.md#L8)，cpp27–124 内三体 | [构造](M01-E06-M001.md)、[析构](M01-E06-M002.md)、[GetBitmapSource](M01-E06-M003.md)：初始化、引用/清理、锁借用及输出。 | [3 框](../../checklists/m01-av/methods-e06.md#L6) |
| [F062 M004–M007](../../inventory/m01-av/methods-e06-001.md#L11)，cpp136–347 内四体 | [DoneWithBitmap](M01-E06-M004.md)、[Init](M01-E06-M005.md)、[CreateCompositionObjects](M01-E06-M006.md)、[AliasBitmap](M01-E06-M007.md)：归还、失败与别名；候选仅 sample、bitmap、复制/关闭窗口。 | [4 框](../../checklists/m01-av/methods-e06.md#L9) |
| [F063 M001–M006](../../inventory/m01-av/methods-e06-002.md#L8)，h29 实例/模板230–235 | [H001–H003](M01-E06-H001-H003.md#L5)、[H004–H006](M01-E06-H004-H006.md#L5)：标量/数组/placement，CLEAR 的原址清零与失败释放不是候选 GC/COM 合同。 | [6 框](../../checklists/m01-av/methods-e06.md#L13) |

7 显式＋6 宏在两页库存、9 份报告的 13 个专属单元与 13 真实框之间六向差集仅限文档为空。七配对声明回连 F062；别名参数名差异不新建键；两禁复制声明、基类/M08 与共享模板不重计。物理 NE/P/待建、001 的 7/13 与旧 PendingExpansion 为历史摘要；不覆盖 002 与真实框的逐键状态。

I001、S001–S004、正式父门未勾；实际 `swmediabuffer.tmh`、PCH、SDK/ABI、WPP/heap 配置 Unknown。原→候选缺表面锁→别名→归还/失败重试与释放；候选→原缺独立快照、MF buffer 及借用生命周期的原责任点。最小正式补证为一条同层锁借用→归还链，明确步长/容量、失败状态及最后引用。有限组 +1、键 +13，组外片与 known/Reviewed/Confirmed/NotImplemented +0。四格 NotRun，Stage3GlobalLocked；下一 E07。
