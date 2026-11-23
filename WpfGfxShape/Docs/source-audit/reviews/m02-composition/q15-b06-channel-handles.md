# M02-S2-Q15 / B06：通道资源句柄分派

[支持清单](../../checklists/m02-composition/methods-q15.md#q15-b06)。唯一 owner M02/E/Q15；独立方法增量 0。

F027 `141–202` 三个定长 case 仅在 `DEBUG` 下检查精确长度；通过后按各自类型解读命令，同传当前通道和句柄表，无分派层查目标或增减引用。分别委托 [创建](M02-F013-M025.md)、[删除](M02-F013-M024.md)、[复制](M02-F013-M026.md)，处理器失败经 IFC 走外层 Cleanup。复用处理器报告，不重计、不以分派证明句柄状态变化。

候选 `WpfGfxShape/Code/WpfGfxShape/Core/GeneratedProtocol.cs:395–410,542–553,817–850` 三条都经不受 DEBUG 限制的定长模板；创建和删除转交 handle/type，复制转交 original/targetChannel/duplicate。生产上下文绑定三个委托，创建有 GlyphRun 成功跳过，普通创建/删除在当前表缺失时返回 HandleLookupFailed；这些是处理器差异线索，不是本切片等价证明。待证：核实际包来源、跨通道选择、引用转移以及外层批失败后状态和 ABI。正式门未勾、四格 NotRun、Stage3GlobalLocked。
