# A12 API PCH 有限证据账

Owner `M10-S2-A12` · [队列](../../plans/m10-abi/queue-001.md#L23) · [物理清单](../../inventory/m10-abi/files-001.md#L35-L36) · [签名账](checklist-001.md#a12-task) · [权威账](index.md#a12-local)。前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/`；A12a=`precomp.cpp`，A12b=`precomp.hpp`。

<a id="p01"></a>
## P01 PCH 源／头首窗：仅盘点

[领取](a11-utils.md#p04-next) · [动态](../../reviews/m01-av/index.md#m10-a12-p01-next)。实读 A12a:1–6（EOF）及 A12b:1–80。A12a:6 仅包含 `precomp.hpp`，不是方法定义。A12b 首窗仅包含及注释：:21–24 平台／通用头，:28–42 公共渲染支持，:46 API 汇总，:50–63 目标／软件／硬件／meta，:67–79 类型、brush 与音视频／资源；这些是直接 include 线索，不把传递定义归作 A12。两窗未出现显式定义或跨窗定义起点；本包 +0／+0，不对整组方法分母作零结论。

<a id="p01-next"></a>
唯一后继 A12-P02：仅盘点 A12b:81–160（遇 EOF 即止）；A12a 不重复盘点。

<a id="p02"></a>
## P02 PCH 头尾窗：仅盘点

[领取](#p01-next) · [动态](../../reviews/m01-av/index.md#m10-a12-p02-next)。已读 A12b:81–83（EOF）：:81 直接包含 `uce\DpiProvider.h`，:82–83 空白；未见显式定义或局部宏定义。不展开包含头内的定义；至此 A12a/A12b 的物理文本均读至 EOF，有限显式键 0，不是正式分母或有效绑定证明。+0／+0。

<a id="p02-next"></a>
唯一后继 A12-P03：只核 PCH 生产者、直接消费者及项目文本条件，做两物理键的有限支持处置与对账；不构建、不验收有效配置。

<a id="p03"></a>
## P03 PCH 支持与有限双向对账

[领取](#p02-next) · [动态](../../reviews/m01-av/index.md#m10-a12-p03-next)。`api.vcxproj:42–54` 的无局部条件项给出 `precomp.cpp` → Create `precomp.hpp`，其余 C++ 项默认 Use；:55–68 列 12 个候选消费者（含 `api_shader.cpp`／`api_utils.cpp`，两处源 include 已分别回读）。:46 将项目目录附加到既有 include 列表；不推断最终查找已解析。:3–27 描述 Debug/Release 与 Win32/x64/arm64，:33–35/69 有属性和 targets 导入，本文本不是求值后的命令或输出。

A12a:6 指向 A12b；A12b:21–81 提供平台／渲染类型和聚合头，:46 的 API 汇总保留 A14、项目归 A13，不重计传递方法。按原队列 :23、物理清单 :35–36 和 P01/P02 回核，A12a/A12b 各有一条支持处置，双向物理差集与重复均为零；0 个有限显式签名，无方法审查回链待补。+0／+0，A12 **0／0**、M10 **289／289**。

<a id="a12-ne01"></a>
**A12-NE01**：待核导入后的有效包含／宏、每个架构的实际 PCH 绑定和替代候选；仅按本地项目元数据定位生产者、消费者。下一步追项目导入及覆盖，按配置对证。A12 `PendingExpansion`、正式分母未知、正式门未勾，四格 `NotRun`、`Stage3=GlobalLocked`。

<a id="p03-next"></a>
唯一后继 A13-P01：按[原队列](../../plans/m10-abi/queue-001.md#L24)及[物理键](../../inventory/m10-abi/files-001.md#L37)，只读盘点 `api.vcxproj` 内配置、项目项、架构条件与导入；不执行或求值。