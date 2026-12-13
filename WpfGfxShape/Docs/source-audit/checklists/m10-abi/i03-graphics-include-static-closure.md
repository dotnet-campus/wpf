# M10 I03 — 图形 include 生成项目静态收口

[原账](checklist-003.md#i03-task) · [物理键](../../inventory/m10-abi/files-002.md#L28) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-i03-closeout-next)。

单原键 `include/GraphicsInclude.nativeproj:1–39` 的 XML 全文与零本地方法回链 [P01](i03-p01-graphics-include-project.md)。项目经 PrepareForBuild 接入目标，列两份 SchemaFile 与脚本输入，中间 h/cs 和发布 cs 输出；生成器的代码、两份 schema 和 M12 产物维持各原 owner。

Copy 同时发布 h/cs，但发布 h 未列入目标 Outputs。将这个声明差异和未见外部包含闭包的边界保留，不推断增量漏产必然发生。项目注释指向 PresentationCore，配置中的 Common/Graphics 同名件并不证明从发布目录消费；导入和路径不得按文本名视作已求值。

<a id="i03-disposition"></a>
静态父项可勾：1 原键、零本地方法，导入声明、输入输出、Copy 和消费边界已处置。正式 `NeedsEvidence`：生效导入、实际调用与包含闭包、增量失效、产物及消费者绑定。方法 +0／+0，M10 **562／562**，四格 `NotRun`，`Stage3=GlobalLocked`。
