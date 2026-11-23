# R06/E02：F017/F018 21 键有限既有文档对账

[物理库存](../../inventory/m01-av/files-001.md#L28) · [类型/支持](../../inventory/m01-av/types-e02.md) · [组父门](../../checklists/m01-av/checklist-002.md#L58) · [E02-I001](../../issues/m01-av/M01-E02-I001.md)。唯一类型 `CDXVAManagerWrapper`；原路径 `core/av/dxvamanagerwrapper.cpp` 与 `.h`。下列签名/定位均回连既有库存，不读源码。两页库存均为本地 default，无文件内条件变体；实际配置未知。

| owner / 唯一库存 | 键及专属报告 | 真实 Reviewed 框 |
|---|---|---|
| [F017 显式库存](../../inventory/m01-av/methods-e02-001.md#L12) | M001–M012，按序 [001](M01-E02-M001.md)、[002](M01-E02-M002.md)、[003](M01-E02-M003.md)、[004](M01-E02-M004.md)、[005](M01-E02-M005.md)、[006](M01-E02-M006.md)、[007](M01-E02-M007.md)、[008](M01-E02-M008.md)、[009](M01-E02-M009.md)、[010](M01-E02-M010.md)、[011](M01-E02-M011.md)、[012](M01-E02-M012.md)；证据从构造/工厂/锁初始化延至设备重置、句柄、服务和内部 QI 钩子，候选限报告所载身份、sample/render 作用域及局部同步。 | [12 个框](../../checklists/m01-av/methods-e02.md#L6) |
| [F018 宏库存](../../inventory/m01-av/methods-e02-002.md#L9) | M001–M003 ↔ [H001–H003](M01-E02-H001-H003.md)，M004–M006 ↔ [H004–H006](M01-E02-H004-H006.md)：h34 CLEAR 实例，MemUtils.h:230–235，分配/释放及 placement 各分键；候选仅身份槽分配/释放旁证。M007–M009 ↔ [H007–H009](M01-E02-H007-H009.md)：h43 COM 实例，milcom.h:54–57；候选仅媒体身份 AddRef/Release/QI 及相应 vtable。 | [9 个框](../../checklists/m01-av/methods-e02.md#L21) |

两页 21 库存键、15 份报告 21 专属单元、21 个真实 Reviewed[x] 正反对应，六向键差集仅限既有文档为空。F018 的 12 配对声明只回连 F017；`Reason/resetToken` 和 `ppv/ppvObject` 是声明/定义形参名称差异，不另造重载。既有类型页未列其他独立仅声明成员。基类 Internal 方法、meter/WPP/SDK、M08 设备和 M11 共享模板仅支持，不重计。类型页关于基类 QI 的旧未读摘要由 H007–H009 报告的必要实现旁证补充，不关闭正式支持门。物理行 `NE/P/待建` 和历史宏未审、旧 PendingExpansion 不覆盖实框。

候选精确映射仍 NeedsEvidence；I001 与 E02-S001–S004 不勾。实际 `dxvamanagerwrapper.tmh`、PCH/WPP、DBG/PERFMETER、SDK/ABI 与生成/链接 Unknown。原→候选尚缺实际 reset token、句柄代际/阻塞/引用、服务 IID、失败清理及 COM owner；候选→原尚缺媒体身份的延后关闭、sample lease、Monitor/锁外通知的原侧对应或 CandidateOnly 处置。最小正式补证为一条真实 SDK 消费者配对（QI→设备锁/服务→解锁与 Release），标注 HRESULT/输出和引用责任；工厂疑似失败路径不升级 Confirmed。

本组有限覆盖组 +1、键 +21；组外片、known/Reviewed/Confirmed/NotImplemented 均 +0。正式父门不勾，四格 NotRun，Stage3GlobalLocked。下一有限组 E03（F034/F035）。
