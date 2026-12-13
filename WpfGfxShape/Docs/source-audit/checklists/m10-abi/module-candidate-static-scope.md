# M10 候选静态范围：启动片

[候选差集账](module-candidate-issue-difference.md) · [唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。以下仅确定候选清查的文本边界与首片线索，不核行为、不生成产物。文件路径相对 `WpfGfxShape/Code/WpfGfxShape`，项目外路径另注明。

| 分区 | 实读证据及边界 |
|---|---|
| 生产项目 | `WpfGfxShape/Code` 直属只有 `WpfGfxShape`；候选项目根列出 `Abi`、`Common`、`Core`、`Shared` 及两个直属文件。`WpfGfxShape.csproj:1–44` 为 SDK 项目，声明 net10.0、NativeAOT shared、自包含、`wpfgfx_cor3`；条件托管验收名不是另一个生产根。文件无显式 `Compile` 项，默认纳入只能作为文本清查边界，不是已求值项组。 |
| 项目外与生成 | 上级 `WpfGfxShape/Directory.Build.props:1–11` 将中间件与产物放在 `artifacts`；`Directory.Build.targets:1–12` 声明隔离校验。项目 :26–29 两条树外输入为 shader 嵌入资源，非 C# 出口；:33–40 的 Silk.NET 与 CsWin32 是包边界。`NativeMethods.txt:1–18` 样本列 Windows API 输入，不能当作候选出口；`Core/GeneratedProtocol.cs` 是树内可读文件，名字不能证明生成来源或有效选取。生成及 SDK/包输出未枚举，不能判无额外入口。 |
| 诊断 | 项目 :15–22 两开关各自默认 false，显式开启设置各自符号及发布目录；两条 K9 条件声明沿 [既有账](module-candidate-issue-difference.md#candidateonly两条-k9-线索的文本归属) 回链，不重计，也不证明实际启用。 |
| 树内候选 | `Abi` 直属列表 44 个文件，不是出口文件数；广搜 `UnmanagedCallersOnly`／`EntryPoint` 显示 `Core` 也有命名声明、无名回调和外部导入。工具截断了若干文件，不能据该次搜索给全集或断言 `Common`／`Shared` 无入口。 |

## 首片已定位与下一分片

- `Core/BoundsCheckProtection.cs:13–14` 已实读：`WpfGfx_SetDisableBoundsCheckProtection`，Stdcall，`void SetDisabled(int)`，该文件无可见局部条件。独立于 K9，暂列**待反配的命名候选**；在 `Docs/source-audit` 和 `src/Microsoft.DotNet.Wpf/src/WpfGfx` 的同名搜索未命中，不证明没有异名机制或外部原边，不列 CandidateOnly 定论。
- 无 `EntryPoint` 的 `UnmanagedCallersOnly`（如命中的 `Core/Av/EventProxy.cs:75,82`）另列回调／槽支持待辨，不自动计作命名出口。`Core/Direct3D9DisplayModeSnapshot.cs:188` 的 `LibraryImport` 是外部消费线索，不计作候选出口。别名、条件和声明来源各留原记录。
- **下一唯一分片：先扫 Abi 之外的 `Core`、`Common`、`Shared` 命名出口。** 把命中按目录和文件分片，截断处定向分窗；逐项列入口名、完整签名、调用约定、局部条件和项目接线，反配原 DEF/定义与跨模块 owner。该分片完成再做 `Abi` 44 文件队列，并单列无法仅从仓内文本确定的生成／外部出口。候选全集及双向差集仍 `Unknown`；不改变原方法计数、正式门、四格 `NotRun` 或 `Stage3=GlobalLocked`。
