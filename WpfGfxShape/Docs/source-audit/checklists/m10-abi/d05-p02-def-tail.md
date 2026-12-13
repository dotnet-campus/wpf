# D05-P02 DLL 导出定义余窗与生成边

Owner `M10-S2-D05` · [领取](d05-p01-def-first.md#next) · [原账](checklist-002.md#d05-task) · [权威账](index.md#d05-local) · [动态](../../reviews/m01-av/index.md#m10-d05-p02-next)。仅文本与生成声明，不审其他 owner 方法。

实读 `core/dll/wpfgfx.def:81–141` 至 EOF，按物理行登记 47 条：:82–83 消息（2）、:85–88 资源引用（4）、:90–99 通道/命令（10）、:101–112 几何（12）、:114 性能（1）、:116–117 Visual（2）、:119–120 Content（2）、:122 投影（1）、:124–127 互操作位图（4）、:129–130 字形（2）、:132–134 WIC（3）、:136 性能 ID（1）、:138–140 渲染选项（3）。余窗无别名、序号、DATA、显式条件或本地方法。与 [P01](d05-p01-def-first.md) 的 :1–80 无重叠，合计 106 条原文本声明，名称无重复，最后一条在 :140；不等同有效导出数。

`eng/WpfArcadeSdk/tools/GenerateModuleDefinitionFile.targets:55–85` 补齐两步路径：预处理项不参与 Link/Lib 编译输入；生成目标在 Link 前声明将输出移到中间目录；清理目标在 VS 条件下声明删除临时输出。连同 P01 的输入、宏与链接消费声明，生产/消费边已在文本层闭合；未取得有效 Win32/x64 `.i`、实际绑定或 PE 出口。后续按原出口族与候选源码矩阵逐片对照，实际配置和产物仍 `NeedsEvidence`。

方法 +0／+0；D05 `PendingExpansion`，正式分母和门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D05-P03：只对 `wpfgfx.def:10–14` 的引用/查询与工厂四个文本出口，回链已审原定义 owner、查候选静态出口声明；不重复审方法或认定实际 PE 绑定。
