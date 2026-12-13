# M09／M05 — meta 静态库项目文本支持

<a id="m05-meta-project-evidence"></a>

[原队列 A／C6](../../plans/m09-targets/queue-001.md#L23) · [物理键 M05（Build）](../../inventory/m09-targets/files-001.md#L33) · [项目全文 1–63][project]

| 核对项 | 项目文本结论与边界 |
|---|---|
| 配置及目标（L2–32、36–41） | 默认 `Build`，列出 Debug／Release × Win32／x64／arm64 六项；本地统一声明 `StaticLibrary`、`CLRSupport=false`、`TargetName=meta`。平台名是声明，ARM64 不扩入既有验收范围。 |
| 导入与宏（L33–35、62） | 依次声明 C++ 默认 props、`$(WpfCppProps)`、C++ props，末尾导入 C++ targets。项目本体没有 `Condition` 或 `PreprocessorDefinitions`。引用 [M14 已交付的共享配置接缝](m14-meta-pch.md#m14-pch-config-evidence)：Win32→x86，x64／arm64 保留同名，分别有 `_X86_`／`_AMD64_`／`_ARM64_` 文本分支；非托管 Debug 声明 `DBG=1`（另有 `_DEBUG`、`DEBUG`），Release 声明 `NDEBUG`。不把导入文本当作有效宏集。 |
| PCH 与项目项（L42–61） | 默认 `Use`、头名 `precomp.hpp`，在继承的包含目录后附加 `$(MsBuildThisFileDirectory)`；唯一显式 `Create` 是 `precomp.cpp`（M14a）。另外六个无条件 `ClCompile` 项为 `desktophwndrt.cpp`（M01a）、`desktoprt.cpp`（M02a）、`dummyrt.cpp`（M03a）、`metabitmaprt.cpp`（M11a）、`metaiterator.cpp`（M12a）、`metart.cpp`（M13a）；均无本地逐项 PCH 覆盖。本地无按架构裁剪的项目项，不推断导入后的项集。 |
| 直接支持接缝 | PCH 六个消费者的包含行、上游同 GUID `ProjectReference` 均只回链 [M14 既有记录](m14-meta-pch.md#m14-pch-config-evidence)；项目引用不证明链接或运行绑定。不重审 M14、M04、M03 或其他项目项的方法。 |

交付边界为整个 M05 项目本体：**1 个支持包／1 个既有物理键**；XML 本体无可计方法定义，已定位／有限静态 Reviewed、`Confirmed`／`NotImplemented` 均净增 **0／0**。不新建方法框，不以项目文本替代正式覆盖。[组内简表](checklist-001.md#m05-task) · [权威账](index.md#m05-local)

<a id="m05-ne01"></a>

- [ ] **M05-NE01（owner=M09／M05）**：有效项目求值、最终宏／架构分支、导入后的项与 PCH 参数、静态库生产链接绑定及 x86／x64 兼容验收仍 `NeedsEvidence`。有另行授权及相应证据才复核；不合并 M03／M04／M14 待证。M05 仍 `PendingExpansion`，三个子门及 A、M09、全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。

[project]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/meta.vcxproj#L1-L63
