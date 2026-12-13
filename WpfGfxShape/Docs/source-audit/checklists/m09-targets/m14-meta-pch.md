# M09／M14 — meta PCH 入口与聚合头

<a id="m14-meta-pch-evidence"></a>

唯一串行、有限原生文本支持。[原队列 A／C6](../../plans/m09-targets/queue-001.md#L32) · [原物理键 M14a／M14b](../../inventory/m09-targets/files-001.md#L45)。两键仍归 M09／M14、原分类 `NE`。

- [x] [M14a `core/meta/precomp.cpp` 1–6][entry]：文件全文仅许可证、空行及 L6 的 `#include <precomp.hpp>`，没有本地条件分支或定义。它是文本上的 PCH 入口；尖括号包含的有效搜索路径及其是否实际生成 PCH 不能由该行单独证明。
- [x] [M14b `core/meta/precomp.hpp` 1–63][header]：头注释说明其为本子目录汇集编译依赖。L18–39 依序接入 `wpfsdl`、公共类型和安全字符串头、common／scanop／glyph／geometry／API；L42–48 接入 targets／sw／hw／av 和本地 `meta.h`；L50–59 接入调整头、迭代器及 control。L52 先包含 `metaadjustobject.h`，L53–55 随后的 bitmap source、aliased clip、transforms 头均有依赖它的注释。该文件全文未见本地条件指令、包含保护或方法体；所含头的宏、声明和定义仍归各自原物理键，不在此递归计数。
- **消费者文本**：[M13a `metart.cpp:25`][consumer] 用引号包含同目录的 `precomp.hpp`，仅作代表性文本边；不重计 M13 或把单点回链外推为完整消费者集合。

本包覆盖两文件的本地文本，结转口径为 **1 个支持包／2 个既有物理键**；本包已定位显式定义／有限静态 Reviewed 增量 **0／0**，不是 M14 的正式方法分母证明。物理分母不变，`Confirmed`／`NotImplemented` 净增 0。

<a id="m14-pch-config-evidence"></a>

## 项目声明与直接消费者配置接缝

本次只补原支持包；[入口、聚合顺序和已记 `metart.cpp` 文本边](#m14-meta-pch-evidence)回链，不重审或重计。

- **项目声明。** [M09／M05 `meta.vcxproj`][proj] L3–32 列 `Debug`／`Release` × `Win32`／`x64`／`arm64`、`StaticLibrary`、`CLRSupport=false`。L33–35、62 声明导入 C++ 默认 props、`$(WpfCppProps)`、C++ props 与 targets。L42–48 无条件声明 `Use`、`PrecompiledHeaderFile=precomp.hpp`，并在继承的 `AdditionalIncludeDirectories` 后追加 `$(MsBuildThisFileDirectory)`；L49–53 对 `precomp.cpp` 单项声明 `Create`，其 [L6][entry] 用尖括号。L54–61 的其余六项没有本地 PCH 覆盖，项目文本指向默认 `Use`。`meta.vcxproj` 归 [M05](../../inventory/m09-targets/files-001.md#L33)，仅引用，不结转 M05。
- **直接消费者差集。** 在 `core/meta` 内对照项目 L55–60 与字面 `#include`：`desktophwndrt.cpp:26`（M01a）、`desktoprt.cpp:29`（M02a）、`dummyrt.cpp:26`（M03a）、`metabitmaprt.cpp:26`（M11a）、`metaiterator.cpp:23`（M12a）、`metart.cpp:25`（M13a，既有）均用引号包含 `precomp.hpp`。项目这六个非创建项与同目录的六个引号命中双向无差；唯一额外命中是上面的创建项，不算使用项。只核包含行，不展开消费者方法或传递包含。
- **配置接缝。** [`Sdk.props:55`][sdk-props] 将 `WpfCppProps` 指向 `Wpf.Cpp.props`；[共享 props][cpp-props] L19–21 把 `Win32` 映射为 `x86`，`x64`／`arm64` 取同名架构，L212–215 分支声明 `_X86_`／`_AMD64_`／`_ARM64_`（按相应架构）；L50–51、288–305 分别声明非托管 Debug 的 `DBG=1`（并有 `_DEBUG`、`DEBUG`）及 Release 的 `NDEBUG`。这些是导入文本条件，不据此断言最终宏集或 PCH 选项。[`wpfgfx.vcxproj:130–132`][dll-proj] 的同 GUID `ProjectReference` 仅为上游项目引用，不是 PCH 直接使用项，也不是链接产物证据。

一次补记同一支持包；新增支持包／物理键及已定位显式定义／有限静态 Reviewed 均 **0／0**，`Confirmed`／`NotImplemented` 净增 0。[权威账](index.md#m14-local) · [唯一续接](../../reviews/m01-av/index.md#m09-m01-hwnd-contract-next)。

<a id="m14-ne01"></a>

- [ ] **M14-NE01（owner=M09／M14）**：项目声明和同目录直接消费者文本已定位；有效项目求值、最终包含路径及同名头解析、实际 PCH 创建／使用参数及产物、生产消费者绑定、x86／x64 分支生效和兼容验收仍 `NeedsEvidence`。仅在另获授权并取得有效配置与绑定证据后复核，不以文本替代。M14 仍 `PendingExpansion`，三个子门、A、M09 和全局正式门未勾；四格 `NotRun`，`Stage3=GlobalLocked`。

[proj]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/meta.vcxproj#L1-L63
[sdk-props]: ../../../../../eng/WpfArcadeSdk/Sdk/Sdk.props#L55
[cpp-props]: ../../../../../eng/WpfArcadeSdk/tools/Wpf.Cpp.props#L19-L21
[dll-proj]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/dll/wpfgfx.vcxproj#L130-L132

[entry]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/precomp.cpp#L1-L6
[header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/precomp.hpp#L1-L63
[consumer]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/meta/metart.cpp#L25
