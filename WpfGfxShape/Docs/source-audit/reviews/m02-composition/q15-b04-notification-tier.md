# M02-S2-Q15 / B04：分区通知与 tier 请求

[支持清单](../../checklists/m02-composition/methods-q15.md#q15-b04)。唯一 owner M02/E/Q15；独立方法增量 0。

F027 `57–98` 的两条定长 case 均在 `DEBUG` 内检查精确长度，不符经 IFC 结束外层处理；正常路径按原包结构转型，以当前通道及句柄表直接委托 [通知注册](M02-F013-M021.md) 或 [tier 请求](M02-F013-M027.md)，无目标资源查找、payload 分离或引用转移，返回失败经 IFC 传播。处理器继续归 Q08，不重审。

候选 `WpfGfxShape/Code/WpfGfxShape/Core/SameThreadChannel.cs:516–549` 在通用 router 前用命令号 3/枚举 ChannelRequestTier 分派，无条件要求 8 字节；通知把整数字段归一为布尔值，tier 从当前字段构造消息并投递。长短错误进分区首错记录；调用形式不能代证原版监听寿命或 ABI。能力消息的候选来源 `ChannelGraphicsCapabilities.cs:17–63`。待证：跨线程/生产者绑定、通知退订和消息成功合同、实际 DEBUG/布局。仅此切片已读，正式门未勾，四格 NotRun、Stage3GlobalLocked。
