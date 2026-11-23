# M02-S2-Q15 / B02：固定资源更新与默认出口（支持批）

[支持清单](../../checklists/m02-composition/methods-q15.md#q15-b02)。唯一 owner M02/E/Q15；独立方法增量 0。

原生 `core/uce/generated_process_message.inl:3646–3681`：`BitmapCache` 在 `DEBUG` 检查定长包；随后按 `TYPE_BITMAPCACHE` 查目标，失败经 IFC 返回 malformed packet，该查找不受此 `DEBUG` 门限制；成功委托 `ProcessUpdate` 并传播失败。默认分支诊断未知命令并经 IFC 返回 malformed packet。目标资源的字段校验和寿命不由分派保证。这两段符合 `commandprocessmessage.cs:98–119,134–161,308–414` 的模板，不另计方法。

候选 `WpfGfxShape/Code/WpfGfxShape/Core/GeneratedProtocol.cs:475–476,507–521` 的 `BitmapCache` 用定长模板；未绑定更新委托先返回 UnknownPacket，已绑定时长度错误返回 MalformedPacket，否则转交通用更新委托；未知命令默认 MalformedPacket。候选查类型及更新发生在随后阶段，本批不把相同的返回类别当作等价。待证：追实际更新委托至资源表/字段、错误优先顺序和 ABI；Win32/x64 的原生 DEBUG 条件仍待证。只关本支持批，正式门未勾，四格 NotRun、Stage3GlobalLocked。
