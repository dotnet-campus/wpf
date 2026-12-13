# D04-P01 DLL PCH 生产与消费

Owner `M10-S2-D04` · [领取](d03-p01-dll-resource.md#next) · [物理键](../../inventory/m10-abi/files-001.md#L44) · [原队列](../../plans/m10-abi/queue-001.md#L31) · [原账](checklist-002.md#d04-task) · [权威账](index.md#d04-local) · [动态](../../reviews/m01-av/index.md#m10-d04-p01-next)。同一 PCH 合同合批，两个文件键分记。

| 物理键 | 实读 | 本地内容与处置 |
|---|---|---|
| D04a | `core/dll/precomp.cpp:1–6` 至 EOF | :6 仅包含 `<precomp.hpp>`，无本地方法或宏/条件定义；PCH 创建翻译单元。 |
| D04b | `core/dll/precomp.hpp:1–21` 至 EOF | :7–20 仅包含 SDL、`std.h` 及 common、scanop、glyph、geometry、API、meta、targets、SW、AV 等头；geometry 在 :14、:17 重复，只记一条目标边，不据此认定传递定义重复。无本地方法、宏定义或条件块。 |

`wpfgfx.vcxproj:42–46,66–70` 声明 PCH 默认 `Use`、头名 `precomp.hpp`、本目录搜索路径和 `precomp.cpp` 的 `Create` 覆盖；`dllentry.cpp:15` 为明确消费者。[D01-P03](d01-p03-entry-support.md) 已核 common 头到 `MILCoreDllMain` 声明的可见性边；不重计，亦不复审其他包含目标的方法。项目 `:3–35` 声明 Debug/Release × Win32/x64/arm64 并导入属性；该架构列表不是生效宏表，arm64 不纳入本轮验收。

D04 保留实际 x86/x64 宏集、传递包含及 PCH 有效配置待证；下一动作是追导入配置和显式/隐式宏，核实 PCH 生产与消费在各适用配置下使用同一头、相容设置及定义可见性。实际项目配置归 D07。2 个支持文件键，方法 +0／+0；组仍 `PendingExpansion`，正式分母和门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D05-P01：依[队列](../../plans/m10-abi/queue-001.md#L32)只盘点 `core/dll/wpfgfx.def` 原出口首窗（1–80，遇 EOF 即止），标记预处理边界与未闭合范围，不提前审其他 owner 定义或认证候选出口。
