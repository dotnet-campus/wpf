# A14 API 聚合头有限证据账

Owner `M10-S2-A14` · [队列](../../plans/m10-abi/queue-001.md#L25) · [物理键](../../inventory/m10-abi/files-001.md#L38) · [签名账](checklist-001.md#a14-task) · [权威账](index.md#a14-local)。A14=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/api_include.h`。

<a id="p01"></a>
## P01 直接包含与局部可见性盘点

[领取](a13-project.md#p02-next) · [动态](../../reviews/m01-av/index.md#m10-a14-p01-next)。实读 A14:1–85（EOF）。:14 `pragma once`；:21–22 压入警告状态并禁用 4995，:80 恢复，边界覆盖 :29–45 的 11 项前置声明及 :50–78 的 15 项直接包含。:50 内部 GUID、:55 pixel JIT 公共头、:58 DPI；:64–78 含 12 个 API 本地头，:74–75 显式注明基础 brush 头先于 brush 头。:72 是 A15 物理键，不把被包含的定义归 A14。

本文件没有显式方法定义或局部条件分支；仅记录本文件声明顺序、警告作用域以及直接包含文本，不展开传递可见性。+0／+0，A14 **0／0**、M10 **289／289**。

<a id="p01-next"></a>
唯一后继 A14-P02：静态核对直接消费者并对单一聚合头作有限支持处置；按 include 原行回连其他 owner，不验收有效绑定。

<a id="p02"></a>
## P02 聚合头支持与有限双向对账

[领取](#p01-next) · [动态](../../reviews/m01-av/index.md#m10-a14-p02-next)。限 `WpfGfx` 子树按 `api_include.h` 反查，命中 11 处直接包含。以下均相对 `core/`：`api/precomp.hpp:46`（A12）、`dll/precomp.hpp:15`（D04）、`av/precomp.hpp:34`（:30 注释不重计）、`common/precomp.hpp:20`、`glyph/precomp.h:26`、`hw/precomp.hpp:43`、`meta/precomp.hpp:39`、`resources/precomp.hpp:52`、`sw/swlib/precomp.hpp:54`、`targets/precomp.hpp:27`、`uce/precomp.hpp:57`。这些是文本直连，不代表搜索路径已解析或消费者已编译。

前向回连：A14:64–66 → A01／A11／A05；:68–72 → A08／A09／A07／A06／A15；:74–76 → A02／A03／A10；:78 → A04。保留各头自身 owner，:50／55／58 为外部支持边。队列 :25 与清单 :38 的单一物理键有一条支持处置，双向差集与重复均为零；无签名和缺审查回链。+0／+0，A14 **0／0**、M10 **289／289**。

<a id="a14-ne01"></a>
**A14-NE01**：待按各直接消费者的实际包含目录、宏及配置核对解析到的头和可见声明；不外推至所有翻译单元或 ABI。A14 `PendingExpansion`，正式分母未知、正式门未勾，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="p02-next"></a>
唯一后继 A15-P01：按[原队列](../../plans/m10-abi/queue-001.md#L26)及[物理键](../../inventory/m10-abi/files-001.md#L39)，仅盘点 `api_rendercontext.h:1–80`（遇 EOF 即止），区别声明、内联定义和跨窗起点。
