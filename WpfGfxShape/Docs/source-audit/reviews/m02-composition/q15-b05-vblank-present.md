# M02-S2-Q15 / B05：VBlank 同步与呈现通知

[支持清单](../../checklists/m02-composition/methods-q15.md#q15-b05)。唯一 owner M02/E/Q15；独立方法增量 0。

F027 `99–139` 为两个完整定长 case。`DEBUG` 下长度不等即走 malformed HRESULT；其余正常转交当前通道、表和原结构地址，不拆 payload、不查目标资源。`IFC` 传播专用处理器失败；分别复用 [Q08/M028](M02-F013-M028.md)、[Q08/M029](M02-F013-M029.md)，不重复计定义。分派成功不代表 VBlank 已生效或呈现通知已发出。

候选 `WpfGfxShape/Code/WpfGfxShape/Core/SameThreadChannel.cs:522–549` 先于通用路由精确校验 8/12 字节，分别转交布尔模式和 64 位呈现时间；VBlank 返回值进入首错判断，成功通知入口不在这里等待实际呈现。待证：确认实际布局、其他通道传输模式、呈现消费者及原生 DEBUG 生效；不判等价。正式门未勾、四格 NotRun、Stage3GlobalLocked。
