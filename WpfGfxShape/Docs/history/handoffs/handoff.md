目标：WpfGfxShape 可直接替换原版 `wpfgfx.dll`，且可观察行为一致。

按[阶段三工作清单](../../source-audit/stage3-worklist/README.md)逐项对照原版，验收通过后勾选。交接时只替换下方断点，不追加历史。

当前断点：[媒体 ABI](../../source-audit/stage3-worklist/m10-abi/README.md) · M10-0017，下一步核对播放中的再缓冲状态。
