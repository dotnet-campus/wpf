# D07-P01 DLL 项目配置与直接消费边

Owner `M10-S2-D07` · [领取](d06-p01-dll-solution.md#next) · [物理键](../../inventory/m10-abi/files-001.md#L48) · [原队列](../../plans/m10-abi/queue-001.md#L34) · [原账](checklist-002.md#d07-task) · [权威账](index.md#d07-local) · [动态](../../reviews/m01-av/index.md#m10-d07-p01-next)。只核 `core/dll/wpfgfx.vcxproj:1–162` 的声明，不求值或执行。

- :3–35 声明 Debug/Release × Win32/x64/arm64、`DynamicLibrary`、`CLRSupport=false`，按文本导入 C++ 默认 props、`WpfCppProps`、C++ props。四个 x86/x64 solution 映射见 [D06](d06-p01-dll-solution.md)；arm64 不在此 solution 的映射内。
- :40–57 声明目标名 `wpfgfx$(WpfVersionSuffix)`、PCH、资源包含目录、`.i` 链接输入及 14 个显式依赖库（保留继承项）；`winmm.dll` 和 `WindowsCodecs.dll` 声明为延迟加载。:59–74 分 Debug／Release 选择入口桩名，仅 `Architecture=x86` 追加 `@12`；`precomp.cpp` 创建 PCH，`dllentry.cpp` 为编译输入，`milcore.rc` 为资源输入。相关证据见 [D01](d01-p03-entry-support.md)、[D03](d03-p01-dll-resource.md)、[D04](d04-p01-dll-pch.md)。
- :75–154 对 OSVersionHelper 声明存在/不存在两条互斥路径，另声明 fxjit、api/common、control util、resources、av、geometry、共享库、hw/glyph/meta、sw/targets、uce 等直接项目引用。OSVersionHelper 在 `WpfGfx.sln:8` 的 GUID 与项目引用元数据不同；只记录文本差异，不能推断解析失败、命中分支或实际库绑定。Collector、PixelShader、Platform 的 `Include` 文本带尾空格，亦不推断有效路径。
- :155–162 声明 `.def` 输入、`.i` 输出、生成 targets 与 C++ targets 导入；与 :52 链接输入形成静态链，回连 [D05](d05-p11-support-reconciliation.md)。实际导入、资源编译、配置与宏、项目解析和链接命令、入口/库/PE 绑定皆待证；后续以授权取得的有效项目和配置/产物记录核对，不用声明替代。

新增 1 个支持包、1 个 D07 原文件键，方法 +0／+0，M10 **363／363**。D07 `PendingExpansion`，正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C01-P01：按[原队列 C01](../../plans/m10-abi/queue-001.md#L35)盘点 control DLL 入口定义和初始化／失败／卸载边，按签名限批，实际绑定继续待证。
