# M02-S2-Q15 / B10：MediaPlayer 定长分派（独占）

[支持清单](../../checklists/m02-composition/methods-q15.md#q15-b10)。唯一 owner M02/E/Q15；独立方法增量 0。

F027:581–608 的 `MediaPlayer` 在 DEBUG 核 `sizeof(MILCMD_MEDIAPLAYER)`，按 Handle 和 `TYPE_MEDIAPLAYER` 查 `CMilSlaveVideo`，空结果报 malformed；将原头及表交 `ProcessUpdate`，IFC 传播失败。没有独立 payload，分派体不取得或释放媒体引用；不审下游播放实现。

候选 `WpfGfxShape/Code/WpfGfxShape/Core/GeneratedProtocol.cs:412,728–750` 走状态路由及媒体类型匹配。`SameThreadChannel.cs:513–515,542–560` 以精确长度和活资源判断包引用是否交付；未交付才在通道尾部释放包。`GeneratedMediaPlayerResource.cs:142–204` 校验活性、长度、类型和指针宽度；写通知位后可因空媒体、查询接口或注册失败退出。成功安装时把局部 media 清零表示转交，并释放旧媒体；尾部归还仍持有的 media/provider。不能仅据分派认定两侧包所有权或失败回滚一致。待证：追原版处理器与发送方的引用合同、实际 DEBUG/ABI、查表到消费的绑定及回调效果。仅本切片已审；正式门未勾、四格 NotRun、Stage3GlobalLocked。
