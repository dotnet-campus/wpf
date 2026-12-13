# M10 D02／D04–D07：主 DLL 构建与导出支持余差

以[原问题账](module-issue-reconciliation-a16-d07.md#d01-d07-issues)为分母：5 个原 owner，6 个原文件键，15 个既有包，8 个开放簇（D02、D04、D06、D07 各 1，D05 为 4）。[D01](d01-entry-lifecycle-delta.md)和[D03](d03-native-version-producer-delta.md)只回链。以下只补文本前置与取证边界。

## 仓内前置与有限负证

- **D02：历史消费未定位，而非已判弃用。** 复用 [P01](d02-p01-dll-sources.md)。对可检索文本交叉查 `dllsources.inc`、三项 `WGXCORE_*LIBS`（IMPORT/LINK/TARGET）及 `WGX_CORE_OBJ_PATH`，除文档外只命中该 `.inc`。`:11` 是自记，`:13–16` 仅注释指向 `wgxcore.dll` 的 `TARGETLIBS`，没有找到父 sources、这些表的外部变量提供或链接消费者。现代项目的直接库及项目引用不是该链；例如历史 `gdi32p.lib` 对现代 `gdi32.lib`，历史 `d3dx9.lib` 也不是现代默认图形分支的输入证明。
- **D04：分开本地 PCH 与导入前置。** [原创建/消费](d04-pch-static-closure.md)与 [M02 Q05 共享链](../../reviews/m02-composition/M02-Q05-build-include-support.md)复用。`WpfGfx/Graphics.Paths.props:3–5`、`Graphics.props:14–39` 给 `std.h` 的 `Include` 和 `api\api_include.h` 等的 `core` 候选搜索根；本地项目追加 DLL 目录和共享 tracing resources。`Wpf.Cpp.targets:17–28` 再声明共享/传输头的 `Exists` 路径、版本目录及强制 `ddbanned.h`；仓内 `src/.../Shared/inc/WPFSDL.h` 是 `wpfsdl.h` 的候选头。`Wpf.Cpp.props:19–21,202–215,288–309` 的架构／配置前置与 M02 同源，`Graphics.props:37` 的 Debug `PERFMETER=1` 不等于最终展开。DEF 项的 `NotUsing` 仅作用于 DEF；SDK 另一个 `NotUsing` 仅在生成程序集属性项，不覆盖 DLL 的 `precomp.cpp` 或 `dllentry.cpp`。
- **D06：两种 solution 入口。** [子 solution](d06-wpfgfx-solution-static-closure.md)只列 x86/x64；仓库根 `Microsoft.Dotnet.Wpf.sln:195,1243–1256` 同 GUID，Debug/Release 均将 x86 映射为 Win32、x64 映射为 x64，另明确有 arm64 ActiveCfg/Build。只根方案另有 arm64 不等于两边有效产物相同；不扩验收架构。
- **D07：导入分支、引用和消费分开。** 复用 [M02 Q05](../../reviews/m02-composition/M02-Q05-build-include-support.md) 与 [D07 原账](d07-wpfgfx-project-static-closure.md)。仓内 `Sdk.props:12,34,55–56` 引目录、后缀及 DEF 工具；`Sdk.targets:8,27` 引目录和 VC targets。`FolderPaths.props:11–14` 给图形根；`FolderPaths.targets:4–13,22–23` 区分仓内、transported 及 tracing；OSVersionHelper 两种表达式在仓内 `WpfSharedDir=$(WpfSourceDir)Shared\` 情形指向同一实存文件，仍保留 `Exists`、外部覆盖和 solution GUID 差，未求值。`Graphics.props:5,66–106,123–127` 的默认 DirectXMath 分支在非静态项目追加 D3D9/D3DCompiler，非 arm64 有重命名选项；旧 D3DX 分支是 `Lib` 元数据，且路径默认 `Unavailable` 并带条件错误。`Wpf.Cpp.props:251–273` 的 `Link` 再有本机机器型与显式 CRT 条件，不能把 D07 本地 14 库当全部链接输入。入口与 RC 分别归 D01/D03，api/uce/util 直接引用不当作已链接。`WpfProjectReference.targets:64–69,110–133` 为同一项目给 Content 映射及存在性过滤，并非某消费者已经绑定；测试侧 `tests/UnitTests/Directory.Build.targets:23,50–52` 的包装路径复制项与直接项目引用也不是同一取证结果。
- **D05：生成项与生产方法分账。** 复用 [P11](d05-p11-support-reconciliation.md)、[106 条同名签名](module-candidate-signature-delta.md)和 [参考版本/额外名称边界](module-candidate-residual-contracts.md)。`VersionSuffix.props:3` 声明 `_cor3`，接 `wpfgfx.vcxproj:40` 和生成目标的 `DLL_NAME=$(TargetName)`。`GenerateModuleDefinitionFile.targets:4–11,19–34,42–75` 的最终无条件赋值为 `true`：默认两步路线，旧单步目标仅在值为 `false` 时适用；两步清空该项强制包含、不走普通对象的库/链接输入，产出 `.i` 后再移给 Link。`wpfgfx.def` 未见预处理条件块；Q02 的 `PRERELEASE` 定义侧分支和 AMD64 intrinsic 别名仍回 [P09](d05-p09-player-messages-commands.md)／[P10](d05-p10-geometry-tail.md)，不另计 DEF 名，也不从 `_AMD64_` 的 props 声明推断编译器预定义或选支。A16 的布局、所有权及失败语义回原行为簇；候选 `WpfGfxShape.csproj:3–23,37–42` 的 NativeAOT 与两种诊断条件、CsWin32 包输入不是 PE 或生成声明全集。

## 尚未物化的产物与正式递延

| 原归口 | 有效输入／产物（不是运行结果） | 运行待证 |
|---|---|---|
| D02 | 历史父 sources、外部 `WGX_*`/SDK 路径及 `$(O)` 提供证据缺失；若能取得，先核变量求值、`TARGETLIBS` 及实际链接；不以现代 D07 代填。 | 不因历史注释开运行门。 |
| D04／D06 | 按入口及 x86/x64 冻结导入和 VC/SDK；记录两端最终搜索路径、宏、实际同头与 `.pch`，再将实际配置和架构身份与各自 DLL 对齐。头搜索根、声明和 PCH 实物分别记。 | 方案或 PCH 记录不证明 DLL 已加载。 |
| D07 | 需解析 VS/VC/SDK、可选私有工具、`Exists` 选支、实际项目输出/库、RC 与链接入口；资源生成留 D03，入口符号留 D01。先取实际输入及原 PE，未物化的外部提供项不算仓内缺实现。 | 实际加载、初始化或退出留 D01，不在此执行。 |
| D05（四簇） | 源树未定位 `wpfgfx.i`，不宣称其他输出目录不存在。须冻结两架构原有效 `.i`、链接消费、原/候选生成与 PE；反配缺失、额外、修饰及绑定，区分宏和编译器提供项。106 是原正向文本对照，候选生成侧及有效全集仍未知。 | 按原簇核真实调用、布局/封送、失败、句柄、引用与回调，不转移 A16/Q02 owner。 |

**差集裁决：** 这 5 个 owner 的已登记仓内构建／导出支持前置余差已处置，限定差集为 0；D02 可检索树内未定位的历史边作为外部证据缺口保留。15 包、8 正式簇均沿原 owner，不销项、不增键、不重计 106 条。模块完整签名、候选有效全集及未登记问题分母仍 `Unknown`；四格 `NotRun`、`Stage3=GlobalLocked`。调度只见[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。
