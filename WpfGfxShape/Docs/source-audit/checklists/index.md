# 第二阶段检查清单总表

本页维护检查清单与全局完成门，不排程；当前唯一任务及计数见[M01唯一动态索引](../reviews/m01-av/index.md)。

先读[执行规则与完成定义](rules.md)。清单创建及覆盖核对全部完成：**M01–M13 共976/976组、1356/1356物理文件，C14已完成**，见[全根覆盖汇总及13份coverage链接](coverage-root.md)。证据来源为前序独立核对子智能体完整核读13份coverage与root的结论，不是用户确认，也不是本轮重新调查。

集合完整、唯一owner一致；M08删除组不复活、不重编号，M10/M12边界及16文件不重计，M11/M13归属正确。创建完成不代表第二阶段完成。13模块审查/验收全部未勾，B001–B005累计5方法Reviewed，CompositionNotifier局部5/8、余3未审；M004/M005已有勾选及review，本轮仅文档同步，新增审查0。方法分母Unknown / MethodInventoryIncomplete；I001 NeedsEvidence、Confirmed0，OverallOpen；revision/hash Unknown，x86/x64/托管 NotRun。

## 历史续接与全局锁

原“下一唯一” **M01-B006 / M01-F012-M006 `void CompositionNotifier::NotifyComposition(void)`** 是历史续接，见[签名页](m01-av/methods-d01.md)；不作当前调度，其余批次不自动开放。

每个子智能体仅承担明确有限方法，串行交付；交付前实际勾已审方法项、按证据同步父门并回读。PendingExpansion、未审方法或未满足父条件不得勾选。仅Reviewed不代表Equivalent或模块验收完成。

**GlobalStage3Locked（Stage3=GlobalLocked）**：全部13模块第二阶段全局门达成后，才可另行授权第三阶段修复；禁止模块/组/批次提前修复。旧入口中的C02后继、C14 Partial及首批B001–B003均为历史。当前调度只见上方唯一动态索引，[current/next-code-task](../../current/next-code-task.md)仅转引。本轮仅文档编辑及回读，不子委派、不运行、不读取或修改源码。

## 13模块阶段二总表

下列空框仅表示模块审查/验收未完成；全部模块清单创建及覆盖已完成。逐模块coverage证据见[覆盖汇总](coverage-root.md)。

- [ ] M01 m01-av：51组/85文件；[完整清单](m01-av/index.md)。
- [ ] M02 m02-composition：51组/91文件；[完整清单](m02-composition/index.md)。
- [ ] M03 m03-resources：105组/201文件；[完整清单](m03-resources/index.md)。
- [ ] M04 m04-geometry：37组/60文件；[完整清单](m04-geometry/index.md)。
- [ ] M05 m05-raster：44组/74文件；[完整清单](m05-raster/index.md)。
- [ ] M06 m06-effects：86组/136文件；[完整清单](m06-effects/index.md)。
- [ ] M07 m07-text：8组/13文件；[完整清单](m07-text/index.md)。
- [ ] M08 m08-device：126组/197文件，不是旧137组/218文件；[完整清单](m08-device/index.md)。
- [ ] M09 m09-targets：21组/33文件；[完整清单](m09-targets/index.md)。
- [ ] M10 m10-abi：51组/70文件；[完整清单](m10-abi/index.md)。M12的16文件不重列或重计。
- [ ] M11 m11-foundation：229组/229文件；[完整清单](m11-foundation/index.md)。
- [ ] M12 m12-generation：122组/122文件；[完整清单](m12-generation/index.md)。
- [ ] M13 m13-support：45组/45文件；[完整清单](m13-support/index.md)。

## 清单创建交付记录（不是审查完成框）

C02–C13沿用既有创建交付记录；本轮不重做创建或方法审查。历史累计已统一为全13模块976组/1356文件，不再作为剩余任务调度。

- [x] C02：M02清单创建交付，51组/91文件。
- [x] C03：M03清单创建交付，105组/201文件。
- [x] C04：M04清单创建交付，37组/60文件。
- [x] C05：M05清单创建交付，44组/74文件。
- [x] C06：M06清单创建交付，86组/136文件。
- [x] C07：M07清单创建交付，8组/13文件。
- [x] C08：M08清单创建交付，126组/197文件；删除空组不复活、不重编号。
- [x] C09：M09清单创建交付，21组/33文件。
- [x] C10：M10清单创建交付，51组/70文件；保留M10/M12边界。
- [x] C11：M11清单创建交付，229组/229文件。
- [x] C12：M12清单创建交付，122组/122文件。
- [x] C13：M13清单创建交付，45组/45文件。
- [x] C14：全13模块及root覆盖核对完成，976组/1356文件集合完整、唯一owner一致；来源为前序独立核对子智能体完整核读，见[覆盖汇总](coverage-root.md)。仅创建覆盖交付，不升级方法、支持审查或模块验收。

## 第二阶段全局完成门（全部满足才可解除第三阶段全局锁）

- [x] C02–C14清单创建交付完成；没有未分派审查路径，976组全部有独立任务。
- [ ] 所有组完整方法签名展开；PendingExpansion为零，全部纳入原方法已静态Reviewed并勾方法框。
- [ ] 全部物理支持/生成/配置/数据项有证据及处置，不以零方法假设跳过。
- [ ] 候选映射缺口/疑似缺实现逐项排查记录；CandidateOnly及跨owner定义去重完整。
- [ ] 问题与待证清单完整；每个NeedsEvidence的模块验收处置符合rules，未作处置者继续阻塞父门；Checked不代表Equivalent。
- [ ] 13模块所有子门达到；inventory/queue/checklist/method/support/review/issues覆盖双向对账，无漏项/重复/未分派路径。
- [ ] 最终实际回读所有父完成条件与状态；运行仍按实际NotRun记录，不伪通过，不要求本阶段修复或执行验证。
