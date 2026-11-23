# M02-S2-Q15 / B01：F027 首段传输分派（支持批）

[支持清单](../../checklists/m02-composition/methods-q15.md#q15-b01)。唯一 owner M02/E/Q15；独立方法增量 0。原生根 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`。

- 生产：`codegen/mcg/generators/commandprocessmessage.cs:63–121,134–212,215–414` 按填充后的命令生成 case；定长比较相等、变长比较最小头长，大小门在 `DEBUG`；变长余量传给专用处理器。模板排除 RenderData 指令等，样本不能代证所有参与生成的输入或实际宏配置。
- 消费：`core/uce/composition.cpp:375–415` 在 `ProcessPartitionCommandBatch` 中以解码后的类型、地址、长度及通道/表执行内联 switch，然后取下一包。F027 `15–55` 同步刷新和资源清理均是定长，`DEBUG` 长度不符走 malformed packet；两条都直接委托 CComposition 专用方法，失败经 IFC 走外层 Cleanup，而非正常 break。F027 本身不额外获得或释放通道引用。处理器分别沿用 [Q08/M023](M02-F013-M023.md) 和 [Q08/M022](M02-F013-M022.md)，不重审或重计；正常路由不等于刷新已完成或资源已释放。
- 候选 `WpfGfxShape/Code/WpfGfxShape/Core/GeneratedProtocol.cs:395–410,542–553,800–826` 按小端命令号分派，两条固定长度校验不受 DEBUG 包围，长度不符不执行委托；同步不传字段，清理委托接收包中的 Channel，返回委托结果。上下文未提供委托时默认返回成功，不能据路由推知生产绑定和实际清理。待证：追生产 writer/委托绑定、通道身份、完成信号及失败/所有权，并核实际原版生成产物、DEBUG 条件和 ABI。

本批仅覆盖两条分派和相关支持合同；无方法 Reviewed 净增，映射及支持验收不关闭。正式门未勾、四格 NotRun、Stage3GlobalLocked。
