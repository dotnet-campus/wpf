# I03-P01 图形 include 生成项目

Owner `M10-S2-I03` · [领取](i02-p04-generator-cpp-reconciliation.md#next) · [物理账](../../inventory/m10-abi/files-002.md#L28) · [原账](checklist-003.md#i03-task) · [权威账](index.md#i03-local) · [动态](../../reviews/m01-av/index.md#m10-i03-p01-next)。原 `WpfGfx/include/GraphicsInclude.nativeproj:1–39` 全文，只读 XML。无本文件源方法；目标、任务、include 作支持。

- `:1–18` 默认目标 Build、`ToolsVersion=dogfood`；产品设置和 Native targets 从外部根导入，TargetType 为 PROGRAM，MidlDefines 追加既有值。`SchemaFile` 明列 `wgx_core_types.w`、`wgx_av_types.w`，由 PrepareForBuild 依赖项加入生成目标；不代替各 schema 核读。
- `:22–29` `GenerateCodeFromSchemas` 输入为 schema 项及 `gencode.pl`，输出声明为各自中间 h/cs 和发布 cs。按存在性条件建中间目录，用配置的 PerlCommand 将 schema 身份与中间文件路径交 I02 producer。没有从此目标文字证明外部包含全部成为增量输入。
- `:31–36` 注释指向 PresentationCore；实际 Copy 同时发布 h 和 cs 至 `WpfIntraGraphicsIncPath`，而 Outputs 未列发布 h。`PresentationCore.csproj:34–41` 所读配置列 `Common/Graphics` 的同名类型文件，不能替代发布目录的有效绑定证据。不把 Copy 项当已发生或产物已核。

仅支持 +1，方法 +0／+0。外部 targets 与有效路径、包含闭包增量行为、发布 h 的失效处理以及实际消费均 `NeedsEvidence`；后续核导入与静态产物来源，不执行目标。I03 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I04-P01：从 `WpfGfx/include/InternalGUIDs.h` 核 GUID 声明与直接消费者，保持接口身份、实际绑定和其他项目归属分开。
