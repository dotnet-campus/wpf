# M01 分类与known完整性待证

[51组总览](stage2-remaining.md) · [真实未展开队列](stage2-remaining-expansion.md) · [物理001](../../inventory/m01-av/files-001.md)/[002](../../inventory/m01-av/files-002.md)

## 物理分类未闭合（不是方法未审数）

物理inventory仍记H10 / Build3 / Data1 / NE71；本轮不以已有方法报告擅改生成/手写/第三方来源分类。以下为实际NE71按逻辑组分列，fileId均M01-F前缀；不重复owner。

| 组 | NE物理fileId |
|---|---|
| A01、A02、A03、A04 | F001–002、F006–007、F039–040、F041 |
| A05、A06、A07、A08 | F042–043、F044、F074–075、F072–073 |
| A09、A10 | F015–016、F078–079 |
| B01、B02、B03、B04 | F045–046、F047、F058–059、F067–068 |
| B05、B06、B07、B08 | F083–084、F085、F080–081、F082 |
| C02、C03、C04、C05 | F021–022、F026–027、F050–051、F056–057 |
| C06、C07 | F023–024、F025 |
| D03、D04、D05 | F060–061、F037–038、F076–077 |
| E01、E02、E03、E04 | F014、F017–018、F034–035、F036 |
| E05、E06、E07、E08 | F031–032、F062–063、F053–054、F055 |
| F04、F05、F09、F10 | F008–009、F029–030、F064–065、F066 |
| F11、F12 | F069–070、F071 |

上述NE位于41组，不等于41组尚无清单；F04/F05已有有限分类，物理来源NE标签仍待证，不能再列作真实未展开组。非NE的C01/D01/D02/F06/F07/F08（H10）、F01–F03（Build3）仍有支持/配置门；F13/Data1仅分类，不代表内容已解析。没有已证Generated/ThirdParty排除。

## known完整性全部待证

局部known累计不是完整模块分母。全部51组的完整配置/生成/类型/方法/支持分母及最终双向覆盖仍未证明；已有42组详细清单也不能写InventoryComplete或支持验收完成。所有父门未勾，Unknown留NeedsEvidence。

- A01–A10：声明与定义/宏实例去重已有局部证据；物理来源、真实包含/SDK配置、模板实例及CandidateOnly反向闭包未完成。
- B01–B08：状态/模板/匿名体及宏已有局部记录；B06定义复用B05清单、B08不重复头声明。全实例/条件展开、配置/SDK ABI及双向映射待证。
- C01–C07：详细局部清单不替代时钟/排程/EVR的全部支持与候选验收；C06仅声明/宏/配置独立待证。总框旧PendingExpansion不能推翻已有登记。
- D01–D05：WPP/tmh、SDK/ABI、声明定义owner、线程/回调及业务接入验收未闭合；D03/D04已有声明处置不新增定义Reviewed。
- E01–E08：设备/宏、buffer派生/生命周期、队列/视图与候选新增边界待证；E04已归F036，E08已有报告，均不能按旧清单“全未审”重复计数。
- F01–F08：有限支持分类完成，非支持验收；F08见[报告](../../reviews/m01-av/M01-F08-support.md)/[库存](../../inventory/m01-av/support-f08.md)/[真实框](../../checklists/m01-av/support-f08.md)，0独立具名body不抹掉宏执行文本。DeleteMediaType声明owner/消费者、INITGUID及.c包含实体、宏实例/实际配置/PCH分别Pending / NeedsEvidence，未知生成实体不填0。
- F09–F12：模板实例、SAL/SDK/包含/实际配置、声明闭包及逐方法映射待证；局部已审不关闭支持门。
- F13/F052：Opaque / NeedsEvidence；图页/嵌入内容/可执行性、来源/适用性和真实消费者待证，见[支持review](../../reviews/m01-av/M01-F13-support.md)与[子框](../../checklists/m01-av/support-f13.md)。

## 不重复旋转规则

下一仅[覆盖对账R01：A01–A05五组](stage2-reconciliation.md)，核既有文档而非重新审方法；各批立即交付短账及差集，不等待全模块全核。真实ID/报告/Reviewed框一致且finding/mapping为NeedsEvidence，可列既有静态交付账完成，但问题、声明支持、生成配置及双向候选验收仍各自Pending。未调查项不能勾完整对账门或组父框；F13独立Opaque。已有known方法仅出现新证据/特定未勾项时另行有限取证，不把known相等写成M01完成。动态累计仅见[唯一review index](../../reviews/m01-av/index.md)；物理页旧标签不代表本轮全量验证。

x86/x64/托管NotRun；Stage3GlobalLocked，全部13模块第二阶段结束且另获授权前禁止修复。无委派、终端脚本、运行、转换、源码/二进制修改或artifacts整理。
