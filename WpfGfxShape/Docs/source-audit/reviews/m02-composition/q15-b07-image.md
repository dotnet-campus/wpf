# M02-S2-Q15 / B07：图像分派

[支持清单](../../checklists/m02-composition/methods-q15.md#q15-b07)。唯一 owner M02/E/Q15；独立方法增量 0。共用 B02 前提：原版定长检查限于 `DEBUG`；按命令 handle、类型查找目标，失败走 malformed packet；原结构交处理器，`IFC` 传播失败。本批实读 F027:204–318，无变长负载。

| F027 | 原版独立合同 | 候选独立合同 |
| --- | --- | --- |
| 204–231 `D3DImage` | `TYPE_D3DIMAGE` → `ProcessUpdate` | 精确长度合格才替换 interop/software 源槽；失败仍有释放、通知路径，不推断恢复旧槽。 |
| 233–260 `D3DImagePresent` | 同类型 → `ProcessPresent`，不是更新命令 | 精确长度后借用 interop 源发起呈现，空源成功跳过，呈现失败返回；回调替换资源后不安装过时的后备源。 |
| 262–289 `BitmapSource` | `TYPE_BITMAPSOURCE` → `ProcessSource` | 精确长度且资源未释放后交 `ProcessSource`，不走失效分支。 |
| 291–318 `BitmapInvalidate` | 同类型 → `ProcessInvalidate` | 精确长度且资源未释放，存在位图时按标志传矩形或空值；通知变化并返回结果。 |

候选范围：`WpfGfxShape/Code/WpfGfxShape/Core/GeneratedProtocol.cs:412,728–756` 走状态分派与资源类型匹配；`GeneratedD3DImageResource.cs:92–146`、`GeneratedBitmapSourceResource.cs:63–93` 为实际直接处理边。待证：两侧包来源和引用移交、候选通道负责释放的边界、原生实际 `DEBUG`/布局，以及呈现/通知的最终消费。只交付所列四段，正式门未勾、四格 NotRun、Stage3GlobalLocked。
