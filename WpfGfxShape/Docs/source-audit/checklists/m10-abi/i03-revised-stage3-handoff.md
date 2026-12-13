# M10 I03 · 生效生成、Copy 与消费：阶段三待授权移交

归口 `M10-S2-I03`；直接承接[已挂起的原账](module-support-effective-input-gate.md)以及[动态交接](../../reviews/m01-av/index.md#m10-module-static-verification-next)。已有脚本、模板及物理件只回链，不重审、不重搜缺件。

- **原合同。** `include/GraphicsInclude.nativeproj:3,15,22–36` 按生效导入链选解析器、schema、头和版本，生成 `wgx_{av,core}_types.{h,cs}`，再从中间目录复制到图形 include 发布目录；必须区分目标声明、实际发布字节与原生/托管真正选中的输入。
- **仓内现状与影响。** [原账三段证据](module-support-effective-input-gate.md)只有 schema、历史 processed 快照和可见 Common 投影等，没有两份历史导入及一条对应的 `生成 → Copy → 消费` 收据。现代规则只在目的不存在时复制，且可见 Common 是另一条路径。发布头未列 `Outputs` 是声明差异，尚不能判定增量构建确实留旧头、选错输入或候选缺实现；这些情形会改变协议/布局或产生错误归因。
- **阶段三取证入口。** 从原 `GraphicsInclude.nativeproj` 的两份历史 targets 或带来源及正文的展开项目取得同基线导入哈希和 `_NTDRIVE`、`_NTROOT`、`PrepareForBuildDependsOn`、`PerlCommand`、工作目录、版本后缀。保存实际 `SchemaFile`、`include_header` 解析结果和哈希，两个目录属性、生成触发/跳过与每个 Copy 的来源、目的及字节哈希。同配置取原生实际 include/预处理来源行及托管求值后的 `Compile` 路径和哈希；分别标明 x86/x64 和原/候选实际消费。使用历史发布、Common 或快照哪个，由收据决定，不按文件名推定。
- **判据与结果。** 在授权配置下比较干净生成、无修改增量、修改输入和发布头缺失后的恢复：消费件须回配实际选定的版本及输入，且与发布/直接输入字节一致。若证明目标选错、陈旧或 Copy 漏产，在对应目标依赖/输出或消费项修复并按原配置复验；若证实配置走 Common/快照且其消费及合同一致，记录该配置不走历史发布并按证据处置，不强行改项目；缺导入、版本或实际消费收据时继续 `NeedsEvidence`，不以快照或一次构建成功代替。

边界：I02 持脚本/解析，I07/I09 持模板，M12 持生成/processed 实物，生产项目提供消费。这里只把已挂起职责转换为可执行取证任务，不结正式 I03 支持门，不改四格 `NotRun` 或 `Stage3=GlobalLocked`。
