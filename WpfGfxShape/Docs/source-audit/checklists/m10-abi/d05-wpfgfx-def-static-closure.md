# M10 D05 — 主图形 DLL 定义文件静态收口

[原账](checklist-002.md#d05-task) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-d05-closeout-next)。

唯一原键 `core/dll/wpfgfx.def`。[P01](d05-p01-def-first.md)／[P02](d05-p02-def-tail.md) 的 59＋47 条覆盖至 EOF；各出口原定义、候选声明及分族证据只回链 [P11](d05-p11-support-reconciliation.md) 和 P03–P10。106／106 是原文件文本条目对应，不代表有效出口数量或候选集合相等；不把条件分支、别名或定义方的方法计入 D05，也不复计支持增量。

项目生产／消费回链 [D07](d07-wpfgfx-project-static-closure.md) 和 P11：`.def` 经声明的目标生成 `.i`，链接读取中间目录 `.i`；`DLL_NAME` 来自声明的目标名传递，不是已证的预处理宏值。候选 AOT 和诊断探针配置保留 P11 的各自边界，不从诊断声明推生产出口。完整的文本映射与运行证据分账。

<a id="d05-disposition"></a>
静态父项可勾：1 原键、106 条既有文本映射、零本地方法。正式 `NeedsEvidence` 保留生效宏／`.i`、x86/x64 原与候选 PE、真实调用绑定及 ABI／生命周期。方法 +0／+0，M10 **562／562**；正式组门不勾，四格 `NotRun`，`Stage3=GlobalLocked`。
