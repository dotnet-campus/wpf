# M01 F08 真实支持分类子框

[唯一库存](../../inventory/m01-av/support-f08.md) · [独立短支持review](../../reviews/m01-av/M01-F08-support.md)

- [x] F048 precomp.cpp1–6 EOF、F049 precomp.hpp1–114 EOF分别全文读取；cpp本地0不推hpp/依赖0。
- [x] S01–S09包含/宏分类完整登记；hpp62条include、4对象宏、无本地条件/guard；保留INITGUID及.c包含风险，不展开全include行为。
- [x] D01完整声明及分号无体证据登记，DeleteMediaType定义/链接owner保留Unknown，不判缺实现。
- [x] S06宏模板含执行语句，定义物理归F049；A07/A08/C06/E01展开方法沿原使用owner引用去重，不另计模板/实例Reviewed。
- [x] 本地独立具名体/inline/模板函数定义0证据与宏模板区别已记录，无新body，不伪造NotReviewed方法ID；新发现先精确登记再有限批。
- [x] 库存与独立报告已写后立即全文回读；候选Core/Av仅粗入口，CandidateOnly / NeedsEvidence，Confirmed0。
- [ ] SDK/实际包含/INITGUID/.c实体/宏展开/ABI/PCH/编译链接及DeleteMediaType闭包：Unknown / NeedsEvidence。
- [ ] 全消费者/候选双向映射及完整方法/配置分母验收：Unknown / NeedsEvidence。
- [ ] F08/M01/全部13模块第二阶段父验收：Unknown。

勾选仅有限文本分类而非验收或方法Reviewed；不新增known/定义Reviewed，动态累计仅见[唯一review index](../../reviews/m01-av/index.md)，完整分母Unknown / MethodInventoryIncomplete。下一仅[覆盖对账R01：A01–A05五组](../../plans/m01-av/stage2-reconciliation.md)，本次未执行；按4–8组交付短账，不假M01验收。声明支持、宏/生成/实际配置、双向候选和F13 Opaque独立Pending，分类完成不是问题验收关闭。revision/hash/dirty Unknown；x86/x64/托管NotRun。无委派、终端脚本、运行、源码修改或artifacts整理。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权，不修复、不推等价、不等价或缺实现。
