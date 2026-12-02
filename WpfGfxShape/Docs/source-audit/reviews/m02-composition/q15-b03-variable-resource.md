# M02-S2-Q15 / B03：GuidelineSet 变长资源分派

[支持清单](../../checklists/m02-composition/methods-q15.md#q15-b03)。owner M02/E/Q15；独立方法增量 0。

F027 `3612–3644`：`DEBUG` 分支检查最小头长；头后指针与剩余字节数交给处理器。目标 `Handle` 以 `TYPE_GUIDELINESET` 查询，空结果经 IFC 退到包含者 Cleanup；成功时调用 `ProcessUpdate`，同比传播失败。分派不验证 X/Y 内容，不额外持有资源。生成模板 `commandprocessmessage.cs:134–166,308–345` 仅用于解释此片段，不展开生成器审查。

候选 `WpfGfxShape/Code/WpfGfxShape/Core/GeneratedProtocol.cs:474,523–540,859–865` 使用变长模板：已绑定委托时无条件检查最小长度，以 handle 和从偏移 8 开始的字段及 payload 转交通用更新；生产上下文找不到当前表返回 HandleLookupFailed。`GeneratedVisualTargetResources.cs:71–74,93–107` 写出 X/Y 字节长度和连续数据，资源端校验动态位、元素对齐和总长度后复制并通知变化。两边的 payload 切片起点不同，不能把原版头后 payload 与候选偏移 8 直接对等。[B03 补证并入紧凑组账](q15-b01-transport.md#q15-b03-update-contract)：已静态追到两边更新、通知和直接消费边界；实际产物/宏/ABI、外部可观察结果和消费映射仍待证。仅本支持批及静态补证完成；正式门未勾、四格 NotRun、Stage3GlobalLocked。
