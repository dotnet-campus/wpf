# 原始根物理路径对账索引

状态：**FileInventoryReconciled / Stage1PlansReady / MethodInventoryIncomplete**。
原始根R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`。全根1356唯一物理文件、976模块限定唯一组；类型/方法分母Unknown，未审方法NotReviewed。x86/x64=NotRun，OverallOpen；不是Reviewed/Equivalent/Passed。
revision/dirty/hash=Unknown，不称冻结快照。结论组合各分片的工作区目录观察与清单，不代表同时刻内容快照。

## 各模块实际分母与分片

| 模块 | 唯一物理范围（相对R） | 实际文件/组 | 路径证据 |
|---|---|---:|---|
| M01 | core/av/** | 85/51 | [Part 01](reconciliation/part-01-m01-m04.md) |
| M02 | core/uce/** | 91/51 | Part 01 |
| M03 | core/resources/** | 201/105 | Part 01 |
| M04 | core/geometry/** | 60/37 | Part 01 |
| M05 | core/sw/**、common/scanop/** | 74/44 | [Part 02](reconciliation/part-02-m05-m08.md) |
| M06 | common/effects/**、core/fxjit/** | 136/86 | Part 02 |
| M07 | core/glyph/** | 13/8 | Part 02 |
| M08 | core/hw/**、common/DirectXLayer/** | 197/126（原快照） | Part 02；当前另有[独立增量 21 文件／11 组](m08-device/files-delta-001.md)，不回填原快照或恢复旧 ID |
| M09 | core/targets/**、core/meta/** | 33/21 | [Part 03](reconciliation/part-03-m09-m11.md) |
| M10 | core/api/**、core/dll/**、core/control/**、include其余全部 | 70/51 | Part 03；排除Generated/processed |
| M11 | core/common/**、core/regkeys/**、common/DynamicCall/**、common/shared/**、shared/** | 229/229 | Part 03 |
| M12 | codegen/**、tools/**、include/Generated/**、include/processed/** | 122/122 | [Part 04](reconciliation/part-04-m12-m13.md) |
| M13 | DbgXHelper/**、exts/**；R/core/common各自直属文件 | 45/45 | Part 04；common指R/common，不是core/common |
| 总计 | 下述独立范围闭包已证 | 1356/976 | 437+420+332+167文件；244+264+301+167组 |

各分片实际集合与全部文件清单双向逐路径一致：最终漏项0、悬空0、重复路径0、模块限定fileId重复0、未归属0。M12三页40/50/32，M13一页45，本轮均完整读取及逐路径双向核对，无文件行需改。M01–M11沿用Parts 01–03完整递归对账证据，不冒称本轮重新读取其全部清单。

## 独立外层枚举与范围闭包证据

本轮分别非递归枚举R、R/core、R/common、R/include，上限100，均未达上限、无截断。以下穷尽每个直属目录及每个直属文件；目录的owner表示整个递归子树，分区容器注明下一层。由此独立检查外层遗漏，而非将13个数字相加当证明。

### R：8目录、3文件

| 类型 | 全部实际名称 | 唯一owner/已核证据 |
|---|---|---|
| 目录 | codegen | M12 / Part 04完整递归 |
| 目录 | common | 分区容器，见下表5目录/0文件 |
| 目录 | core | 分区容器，见下表15目录/1文件 |
| 目录 | DbgXHelper | M13 / Part 04完整递归 |
| 目录 | exts | M13 / Part 04完整递归 |
| 目录 | include | 分区容器，见下表2目录/21文件 |
| 目录 | shared | M11 / Part 03完整递归 |
| 目录 | tools | M12 / Part 04完整递归 |
| 文件 | Directory.Build.Props、Graphics.Paths.props、Graphics.props | M13:F042–F044 / Part 04 |

### core：15目录、1文件

| 类型 | 全部实际名称 | 唯一owner/已核证据 |
|---|---|---|
| 目录 | api | M10 / Part 03 |
| 目录 | av | M01 / Part 01 |
| 目录 | common | M11 / Part 03，含其exts |
| 目录 | control | M10 / Part 03 |
| 目录 | dll | M10 / Part 03 |
| 目录 | fxjit | M06 / Part 02 |
| 目录 | geometry | M04 / Part 01 |
| 目录 | glyph | M07 / Part 02 |
| 目录 | hw | M08 / Part 02，197总分母的一部分 |
| 目录 | meta | M09 / Part 03 |
| 目录 | regkeys | M11 / Part 03 |
| 目录 | resources | M03 / Part 01 |
| 目录 | sw | M05 / Part 02 |
| 目录 | targets | M09 / Part 03 |
| 目录 | uce | M02 / Part 01 |
| 文件 | Directory.Build.Props | M13:F045 / Part 04 |

### common：5目录、0文件

| 类型 | 全部实际名称 | 唯一owner/已核证据 |
|---|---|---|
| 目录 | DirectXLayer | M08 / Part 02 |
| 目录 | DynamicCall | M11 / Part 03 |
| 目录 | effects | M06 / Part 02 |
| 目录 | scanop | M05 / Part 02 |
| 目录 | shared | M11 / Part 03 |
| 文件 | 无 | M13直属规则实际为0，不伪造文件/组 |

### include：2目录、21文件

| 类型 | 全部实际名称 | 唯一owner/已核证据 |
|---|---|---|
| 目录 | Generated | M12 / Part 04，11文件、无子目录 |
| 目录 | processed | M12 / Part 04，5文件、无子目录 |
| 文件 | exports.cs、gencode.pl、GraphicsInclude.nativeproj | M10 / Part 03 |
| 文件 | InternalGUIDs.h、spec_string.h、std.h | M10 / Part 03 |
| 文件 | wgx_av_types.w、wgx_core_dllname.cs、wgx_core_dllname.h | M10 / Part 03 |
| 文件 | wgx_core_types.w、wgx_core_types_compat.cs、wgx_effect_types.h | M10 / Part 03 |
| 文件 | wgx_error.cs、wgx_error.h、wgx_exports.cs | M10 / Part 03 |
| 文件 | wgx_render.cs、wgx_render.h、wgx_render_types.h | M10 / Part 03 |
| 文件 | wgx_sdk_version.cs、wgx_sdk_version.h、wincodec_private.h | M10 / Part 03 |

## 闭包结论与边界

独立外层枚举的每一项均唯一落入ownership明确目录边界或直属文件规则。R的core/common/include三个容器已穷尽展开；其余根目录直接对应已核完整子树，所有分区后代由Parts 01–04递归完整证据承接。include明确例外优先，core/common与R/common不混同，R/exts与core/common/exts不混同。因此没有剩余外层目录、未展开分支或未匹配实际路径，NeedsAssignment隔离集合为空，无需新增owner规则。
这是“独立范围闭包 + 每模块递归完整路径对账”的组合证明，不是总数相同、ID连续或13模块求和的替代证明。最终全根差集/重复/owner冲突/未归属均0，才升级文件状态；未来新增路径仍须NeedsAssignment隔离并补规则/清单后重新核，不能自动继承本结论。
Parts 01–03的Partial/Pending是当时历史范围状态，由本索引与Part 04接续，不改写历史证据。Part 03首次目录返回冲突及最终补核限制保留；全局revision/dirty/hash仍Unknown。

下一唯一阶段二首批计划：M01 CompositionNotifier的1–3方法；以既有M01-B001–B003及M01-F012-M001–M003为有限入口，复杂Init单独批。正式审查前核签名/定义/条件分支/候选证据；本轮不开始审，不新建review，不将known list当全模块分母。方法Unknown / NotReviewed / MethodInventoryIncomplete，修复仍第三阶段。
本轮未子委派、未终端/脚本/程序/构建/测试/发布、未读源码内容/方法、未改源码、未读取或整理artifacts。全部新改文档写后回读。
