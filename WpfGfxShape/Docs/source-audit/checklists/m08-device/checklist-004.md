# M08 组页004

[模块索引](index.md) · [规则](../rules.md) · [queue001](../../plans/m08-device/queue-001.md) · [queue002](../../plans/m08-device/queue-002.md) · [路径002](../../inventory/m08-device/files-002.md) · [路径003](../../inventory/m08-device/files-003.md) · [上一页](checklist-003.md) · [下一页](checklist-005.md)

21组/27文件；全部 PendingExpansion，方法 Unknown / MethodInventoryIncomplete，NotReviewed。三个子门依次要求完整签名/定义行/条件/原methodId及共享去重、逐签名每批1–5方法（复杂方法独占）及支持/生成合同和映射缺口处置、方法/review/问题/待证/父项与唯一续接同步回读。零方法须读取及producer/consumer证据；无法解析保持NeedsEvidence；Unmapped不得跳审或凭同名缺失判缺实现。不预造空review。

[原基线方法键反查结转](index.md#m08-method-keys-local)不改本页旧签名合同或正式勾项。

- [ ] <a id="h75-task"></a>M08-S2-H75 — H75a/H75b；[queue H75](../../plans/m08-device/queue-001.md#L75)；PendingExpansion。[字段表示与平行四边形收尾结转](index.md#h75-final-four-local)已落盘；已定位的显式余键清零，完整分母及配置、映射与验收仍待证。后继见[唯一串行入口](../../reviews/m01-av/index.md#m08-h56-raster-geometry-next)。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h76-task"></a>M08-S2-H76 — H76a/H76b；[queue H76](../../plans/m08-device/queue-001.md#L76)；PendingExpansion。[普通显存纹理管理逐签名简表](methods-h76-vidmem-texture-manager.md#h76-vidmem-texture-manager-review) · [权威局部结转及待证](index.md#h76-vidmem-texture-manager-local)。普通显式定义无余键；组及三个子门不变。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h77-task"></a>M08-S2-H77 — H77a/H77b；[queue H77](../../plans/m08-device/queue-001.md#L77)；PendingExpansion。[普通软件快照与状态读取](methods-h77-software-snapshot.md#h77-software-snapshot-review) · [用户脏区与更新模式三键](methods-h77-software-snapshot.md#h77-snapshot-bounded-remainder) · [权威累计结转及待证](index.md#h77-dirty-update-local)。已定位普通显式余键归零；组及三个子门不变。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
[H78／H79 静态关组](index.md#h25-h78-h79-static-local)（两原组分别记账，正式子门不改）。

<a id="h78-pch-support"></a>
- [ ] M08-S2-H78 — H78a/H78b；[queue H78](../../plans/m08-device/queue-001.md#L78)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。

  **PCH 直接接线，仅属 [H25 同合同](checklist-001.md#h25-shared-config)。** [原归属 H78a/H78b / NE](../../inventory/m08-device/files-002.md#L80)。同目录 `precomp.cpp` 1–6，L6 只有 `#include <precomp.hpp>`；`precomp.hpp` 1–92 为直接 include 聚合，15–64 跨基础、图形和 AV，66–90 含资源、`shaders.h` 及 ETW。H25 42–55 声明 Create/Use 的接线；不随 include 转移归属或审方法。实际逐配置的头解析、继承/覆盖、宏与消费者绑定待证；后续须核对有效 PCH 元数据和 include 解析。未推零方法或 PCH 产物。

<a id="h79-shader-target-support"></a>
- [ ] M08-S2-H79 — H79；[queue H79](../../plans/m08-device/queue-001.md#L79)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。

  **生成与资源声明，仅属 [H25 同合同](checklist-001.md#h25-shared-config)。** [原归属 H79 / B](../../inventory/m08-device/files-002.md#L82)。`ShaderAssemblies.targets` 1–26 声明 InitialTargets、追加 BuildDependsOn、源/中间目录、RC 模板与资源路径；FXC host 在 `Architecture == ARM64` 时声明为 x64，否则沿 Architecture。29–74 有八条 Shader 声明（同一 VS 源分别用 `vs_2_0`、`vs_3_0`，另六条 `ps_2_0`）；76–84 声明生成的 `Inputs`/`Outputs`、`BeforeTargets=Build`、`AfterTargets=CopyResourceFile`、工具/目录存在条件与 Exec，以及复制目标的 `DependsOnTargets=GenerateShaderAssemblies`。这些字段不证明实际调度。H25 48–59、131–135 接 RC 与资源输入；[H24 原归属](../../inventory/m08-device/files-001.md#L41) `hw.rc` 8–11 只作为直接消费者引用（含 `ShaderAssemblies\EmbeddedShaders.RC`），不展开 RC/ID、模板或 shader 源。

  **实际绑定待证（H79）。** 有效 target 图/顺序、SDK 工具路径与 host、每配置输入/输出路径、模板解析及资源 ID 到消费者关系均未证；分别核对有效 target 元数据和原 owner 的 producer/consumer 对应，不从声明推导文件存在、生成成功、嵌入或链接。H24、shader 各组与工具留原位，不计本批交付。

- [ ] <a id="h80-task"></a>M08-S2-H80 — H80；[queue H80](../../plans/m08-device/queue-001.md#L80)；PendingExpansion。[ID 宏与消费者文本边](support-h80-h81-text-shader-resource.md#h80-h81-text-shader-resource-review)与 H81 [一次结转](index.md#h80-h81-text-shader-resource-local)；[H80 静态关组](index.md#h80-static-local)，有效头解析、生成来源及 CA 绑定待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h81-task"></a>M08-S2-H81 — H81；[queue H81](../../plans/m08-device/queue-001.md#L81)；PendingExpansion。[16 条 RCDATA 声明对应](support-h80-h81-text-shader-resource.md#h80-h81-text-shader-resource-review)与 H80 [一次结转](index.md#h80-h81-text-shader-resource-local)；载荷未读，构建嵌入及最终绑定待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h82-task"></a>M08-S2-H82 — H82a/H82b；[queue H82](../../plans/m08-device/queue-001.md#L82)；PendingExpansion。[普通图元软件回退整类证据](methods-h82-software-fallback.md#h82-software-fallback-review) · [权威局部结转及待证](index.md#h82-software-fallback-local) · [静态整组对账](static-group-h70-h82-software-fallback.md#h70-h82-static-closure)。组及三个子门不变。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h83-task"></a>M08-S2-H83 — H83a/H83b；[queue H83](../../plans/m08-device/queue-001.md#L83)；PendingExpansion。[线段分格首片](methods-h83-waffler.md#h83-line-waffler-review)已交付并[一次结转](index.md#h83-line-waffler-local)；[三角形完整职责](methods-h83-waffler.md#h83-triangle-waffler-package)已静态交付并[一次结转](index.md#h83-triangle-waffler-local)；[线段配置与 sink 交接](methods-h83-line-configuration.md#h83-line-configuration-review)已补三条定义并[一次结转](index.md#h83-line-configuration-local)，原九键未重审。完整分母、有效配置、生产绑定、映射与验收仍待证；组及三个子门不变。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h84-task"></a>M08-S2-H84 — H84；[queue H84](../../plans/m08-device/queue-001.md#L84)；PendingExpansion。[全文文档支持](support-h84-waffling-notes.md#h84-waffling-notes-review)已交付并[一次结转](index.md#h84-waffling-notes-local)，零定义；正式验收仍待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="s01-task"></a>M08-S2-S01 — S01；[queue S01](../../plans/m08-device/queue-002.md#L11)；PendingExpansion。[整组静态支持](support-s01-historical-shader-build.md#s01-historical-shader-build-review)已[结转](index.md#s01-historical-shader-build-local)，零定义；正式门不勾。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="s02-task"></a>M08-S2-S02 — S02；[queue S02](../../plans/m08-device/queue-002.md#L12)；PendingExpansion。[历史／当前生成说明](support-s09-s02-shader-source-notes.md#shader-source-notes-review)与 S09 同批按原键[一次结转](index.md#s09-s02-shader-source-notes-local)；零定义，[静态关组](index.md#effect-support-static-local)，正式验收仍待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="s03-task"></a>M08-S2-S03 — S03；[queue S03](../../plans/m08-device/queue-002.md#L13)；PendingExpansion。[RC 模板证据](support-s03-s04-effect-resources.md#s03-s04-effect-resource-review)与 S04 共一[支持包](index.md#s03-s04-effect-resource-local)，本组零定义，[静态关组](index.md#effect-support-static-local)；复制、RC 包含和嵌入待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="s04-task"></a>M08-S2-S04 — S04；[queue S04](../../plans/m08-device/queue-002.md#L14)；PendingExpansion。[ID 声明证据](support-s03-s04-effect-resources.md#s03-s04-effect-resource-review)与 S03 共用同一[结转](index.md#s03-s04-effect-resource-local)，本组零定义，[静态关组](index.md#effect-support-static-local)；生产绑定及 C6 映射待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
[效果源原组 S05–S08、S10–S11 静态关组](index.md#m08-static-group-difference)；各原任务及正式子门不变。

- [ ] <a id="s05-task"></a>M08-S2-S05 — S05；[queue S05](../../plans/m08-device/queue-002.md#L15)；PendingExpansion。[DropShadow PS](methods-s05-drop-shadow-ps.md#s05-drop-shadow-ps-review)已静态交付并[一次结转](index.md#s05-drop-shadow-ps-local)；[同文件 VS](methods-s05-s06-s07-s11-s12-effects-vs.md#effects-vs-support-review)已静态交付并[结转](index.md#effects-vs-support-local)，有效绑定、C6 映射与正式验收仍待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="s06-task"></a>M08-S2-S06 — S06；[queue S06](../../plans/m08-device/queue-002.md#L16)；PendingExpansion。[HorizontalBlur PS](methods-s06-s11-single-input-blur-ps.md#single-input-blur-ps-review)已静态交付并[一次结转](index.md#s06-s11-single-input-blur-ps-local)；[同文件 VS](methods-s05-s06-s07-s11-s12-effects-vs.md#effects-vs-support-review)已静态交付并[结转](index.md#effects-vs-support-local)，有效绑定、C6 映射与正式验收仍待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="s07-task"></a>M08-S2-S07 — S07；[queue S07](../../plans/m08-device/queue-002.md#L17)；PendingExpansion。[HorizontalBlurMulti PS](methods-s07-s12-multi-blur-ps.md#multi-blur-ps-review)已静态交付并[一次结转](index.md#s07-s12-multi-blur-ps-local)；[同文件 VS](methods-s05-s06-s07-s11-s12-effects-vs.md#effects-vs-support-review)已静态交付并[结转](index.md#effects-vs-support-local)，有效绑定、C6 映射与正式验收仍待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="s08-task"></a>M08-S2-S08 — S08；[queue S08](../../plans/m08-device/queue-002.md#L18)；PendingExpansion。[PassThrough PS](methods-s08-s10-pass-through.md#pass-through-review)已静态交付并[一次结转](index.md#s08-s10-pass-through-local)；实际配置与正式验收待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="s09-task"></a>M08-S2-S09 — S09；[queue S09](../../plans/m08-device/queue-002.md#L19)；PendingExpansion。[源目录说明](support-s09-s02-shader-source-notes.md#shader-source-notes-review)与 S02 同批按原键[一次结转](index.md#s09-s02-shader-source-notes-local)；零定义，[静态关组](index.md#effect-support-static-local)，正式验收仍待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="s10-task"></a>M08-S2-S10 — S10；[queue S10](../../plans/m08-device/queue-002.md#L20)；PendingExpansion。[ShaderEffects VS](methods-s08-s10-pass-through.md#pass-through-review)已与 S08 同包静态交付并按原组[一次结转](index.md#s08-s10-pass-through-local)；两种目标 profile 不重计，实际配置与正式验收待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="s11-task"></a>M08-S2-S11 — S11；[queue S11](../../plans/m08-device/queue-002.md#L21)；PendingExpansion。[VerticalBlur PS](methods-s06-s11-single-input-blur-ps.md#single-input-blur-ps-review)已静态交付并[一次结转](index.md#s06-s11-single-input-blur-ps-local)；[同文件 VS](methods-s05-s06-s07-s11-s12-effects-vs.md#effects-vs-support-review)已静态交付并[结转](index.md#effects-vs-support-local)，有效绑定、C6 映射与正式验收仍待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
