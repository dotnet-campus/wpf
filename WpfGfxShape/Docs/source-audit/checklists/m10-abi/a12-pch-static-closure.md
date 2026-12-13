# M10 A12 — API 预编译头静态收口

[原账](checklist-001.md#a12-task) · [权威账](index.md#a12-local) · [原账差集](static-open-difference.md) · [动态](../../reviews/m01-av/index.md#m10-a12-closeout-next)。本次整合既有 [P01–P03](a12-pch.md#p03)，不重计已登记的支持键。

## 全量物理键与零方法判据

| 原键（`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/`） | 全文核对与处置 |
|---|---|
| A12a `precomp.cpp:1–6` | 唯一活动内容 :6 为 `<precomp.hpp>`，PCH 创建翻译单元；没有本地方法、宏定义或条件块。 |
| A12b `precomp.hpp:1–83` | :21–24 为平台/通用头，:28–42 为渲染公共区，:46 API 聚合，:50–63 渲染目标／SW／HW／meta，:67–81 图形类型、资源、AV 与 DPI；均是 include 与注释，无本地方法、宏定义或条件块。 |

两键均至 EOF，与[物理清单 :35–36](../../inventory/m10-abi/files-001.md#L35-L36)和[队列 :23](../../plans/m10-abi/queue-001.md#L23)双向一致，无第三物理键、跨窗定义、重复或待补签名。聚合头仍属 A14、项目仍属 A13、传递定义留原 owner，不能从 include 推出零有效代码。

## 生产／消费与候选差集

`api.vcxproj:29–40,42–54,55–69` 声明静态库、属性/targets 导入、默认 `Use` 与 `precomp.hpp`、项目目录追加、`precomp.cpp` 单项 `Create` 覆盖，以及 12 个其余 C++ 项。`api_shader.cpp` 与 `api_utils.cpp` 的直接 include 回链见 P03。原项目声明 Debug/Release × Win32/x64/arm64；无局部 PCH 条件并不证明导入求值后无覆盖，ARM64 不纳入本轮验收。

候选 `WpfGfxShape/Code/WpfGfxShape/WpfGfxShape.csproj:1–44` 为 Microsoft.NET.Sdk、net10.0、NativeAOT 共享库，显式引用部分原生 shader 资源，不等同于引入 A12 PCH；在 `WpfGfxShape/Code` 搜索 `PrecompiledHeader`、`core.api.precomp`、`api.vcxproj` 无命中。静态处置为原生编译支持路径与候选 SDK 路径不同，无直接配对 PCH；不判生产缺陷、缺实现或有效配置等价。

<a id="a12-disposition"></a>
## 结转与正式待证

A12 全物理键、零本地方法、直接生产／消费、归属及原候选静态差集已处置，可勾静态父项。保留 [A12-NE01](a12-pch.md#a12-ne01) `NeedsEvidence`：需实际导入求值与冻结的 x86/x64 PCH 创建／消费配置，确认搜索解析、宏集、同头绑定及传递定义可见性，再核候选有效替代路径。未取得这些证据前，A12 正式门、A 域、M10 和全局门均不勾。2 个既有物理键不重计，方法 +0／+0，A12 0／0，M10 562／562；四格 `NotRun`，`Stage3=GlobalLocked`。
