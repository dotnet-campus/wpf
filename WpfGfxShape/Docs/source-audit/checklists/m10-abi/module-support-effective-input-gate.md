# M10 I03 支持门：历史导入、产物来源与挂起条件

唯一归口 `M10-S2-I03`，[原项目支持](i03-graphics-include-static-closure.md)和[I02/I03 前置对账](i02-i03-schema-generation-support-delta.md)只回链。本次核的是生效导入及“生产 → Copy → 消费”，不是重新审脚本，也不是要求重生。范围为仓内 `WpfGfx/include/GraphicsInclude.nativeproj:3,15,22–36` 所列链、已登记文件名查找及 Docs 中该目标/路径的已有记录。没有把工作区以外或不可见的历史产物判为不存在。

| 阶段／来源 | 已见与缺件 | 恢复时所需现成输入 |
|---|---|---|
| 导入与目标求值 `:3,15,18` | 复用前轮两次精确文件名负证：工作区未定位 `Microsoft.WPF.Product.Settings.targets` 或 `Microsoft.DevDiv.Native.targets`；Docs 已有记录未给出实际导入来源和求值收据。不以现代 SDK 的 Perl 路径表达式充当历史项目的属性提供者。 | 对应基线的两份导入内容及来源/哈希，或保留这两份导入正文与来源的已展开项目；附 `_NTDRIVE`、`_NTROOT`、最终导入链、`PrepareForBuildDependsOn`、`PerlCommand`、工作目录和两个版本后缀的有效记录。 |
| 生成与复制 `:22–36` | 缺同一次调用的已解析输入/输出清单与发布件来源。现有文件名枚举仅见 schema、四份 `include/processed` 快照、两份 `Common/Graphics` 托管件及 Core 兼容片；未见可回配到该目标的独立中间/发布 `wgx_{av,core}_types.{h,cs}`。发布 `.h` 未列 `Outputs` 是声明差异，不是已发生漏产。 | 同一基线的有效 `SchemaFile`、解析后的 `include_header` 路径及哈希、`IntermediateOutputDirectory`、`WpfIntraGraphicsIncPath`、目标触发/跳过及 Copy 记录；两个 basename 的中间与发布 `.h/.cs` 文件或可核字节及各自路径/哈希。 |
| 消费 | [`include/processed` 来源与复制规则](i07-av-schema-static-closure.md#i07-support)只证历史中间快照及现代“目的不存在才复制”；[Core 和 AV 的 Common 项](i09-core-schema-static-closure.md#i09-projection)另证可见直接路径，不能据名称或内容相似绑回 I03 某次发布。 | 同一链的原生实际 include 解析/带来源行预处理记录及托管已求值 `Compile` 路径和输入哈希；若求值证明某配置走 Common 或快照而不是历史发布，则按配置记录非消费，不强求历史线与现代线相等。 |

**责任与门。** I03 收证并回配外部导入、目标、Copy 与消费；I02 持脚本及解析职责，I07/I09 持模板，M12 持生成/processed 原物理件，实际生产项目提供其消费记录。不新建 owner、不销原簇、不改方法分母。I03 既有仓内静态父项保持；I03 的生效生成/发布正式验收、M10 第三项「非方法支持／生成／构建／资源／schema」和相应逐项 `NeedsEvidence` 处置、全链与父门保持未勾。此为**静态产物待证**，没有给“只能运行”的交付处置；`NotRun` 不构成阻塞。等上述输入可读再恢复此片，不重复在同一树搜缺件。

**与独立静态职责分离。** I03 材料不影响同模块 I14b 位图目标的无名槽文本回配。仅登记于[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)；不跨模块、不并发领取、不重做 A16-P19/P20 已证槽 9／4。
