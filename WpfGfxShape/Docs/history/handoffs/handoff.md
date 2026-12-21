目标：WpfGfxShape 可直接替换原版 `wpfgfx.dll`，且可观察行为一致。

按[阶段三工作清单](../../source-audit/stage3-worklist/README.md)逐项对照原版，验收通过后勾选。交接时只替换下方断点，不追加历史。

当前断点：[M10 ABI](../../source-audit/stage3-worklist/m10-abi/README.md) · M10-0026：核对 MILCreateFactory 初始化失败时的出参保留与临时引用释放。按原版逻辑验收，不以补齐测试矩阵为前提。
