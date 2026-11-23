# R06/E05：F031/F032 15 键有限既有文档对账

[物理库存](../../inventory/m01-av/files-001.md#L42) · [类型与支持](../../inventory/m01-av/types-e05.md) · [真实框](../../checklists/m01-av/methods-e05.md) · [I001](../../issues/m01-av/M01-E05-I001.md)。`CHWMFMediaBuffer` 的 F031 `hwmediabuffer.cpp` 与 F032 `hwmediabuffer.h` 各有独立 owner；签名、SAL、行域与条件沿库存。

| 库存键与行域 | 专属既有报告（按键顺序） | 真实 Reviewed[x] |
|---|---|---|
| [F031 M001–M005](../../inventory/m01-av/methods-e05-001.md#L10)，cpp30–255 内五体 | [构造](M01-E05-M001.md)、[析构](M01-E05-M002.md)、[GetBitmapSource](M01-E05-M003.md)、[DoneWithBitmap](M01-E05-M004.md)、[Init](M01-E05-M005.md)：设备/引用、bitmap 输出及交还、初始化。 | [5 框](../../checklists/m01-av/methods-e05.md#L8) |
| [F031 M006–M009](../../inventory/m01-av/methods-e05-001.md#L15)，cpp268–519 内四体 | [CreateMixerTexture](M01-E05-M006.md)、[CacheTextureOnBitmap](M01-E05-M007.md)、[GetSurfaceDescription](M01-E05-M008.md)、[CopyBitmap](M01-E05-M009.md)：纹理、缓存、描述及拷贝；候选仅局部设备/帧管线窗口。 | [4 框](../../checklists/m01-av/methods-e05.md#L13) |
| [F032 M001–M006](../../inventory/m01-av/methods-e05-002.md#L9)，h29 实例，模板230–235 | [H001–H003](M01-E05-H001-H003.md#L6)、[H004–H006](M01-E05-H004-H006.md#L6)：标量/数组分配释放、placement 清零与失败释放；托管对象/像素数组及 COM 释放不是类存储合同。 | [6 框](../../checklists/m01-av/methods-e05.md#L19) |

两页库存的 9+6 键对应 11 份报告的 15 个专属单元、15 个真实框；六向差集仅限既有文档为空。九配对声明回连 F031；两禁复制声明、CopyBitmap 默认值、共享宏模板、继承 COM/基类与 M08 设备支持不另计。物理库存 NE/P/待建及旧 PendingExpansion 只属历史质量差异。

I001、S001–S004 与正式父门未勾；`hwmediabuffer.tmh`、PCH、SDK/ABI、meterheap/线程配置 Unknown。原→候选缺 HAL 设备/surface→缓存/锁/交还、成功失败引用及分配/释放配对；候选→原缺帧快照、借用/关闭、托管分配对应的原 owner/调用者。最小正式补证为一条实际设备→表面→取用/归还→最后释放链与候选同层调用链。有限组 +1、键 +15，组外片及 known/Reviewed/Confirmed/NotImplemented +0。四格 NotRun，Stage3GlobalLocked；下一 E06。
