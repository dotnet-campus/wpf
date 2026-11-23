# M01 A04 每签名检查框

[完整方法清单](../../inventory/m01-av/methods-a04.md) · [类型/支持](../../inventory/m01-av/types-a04.md) · [真实queue](../../plans/m01-av/queue-a.md)。F041 MediaInstance.inl:1–25已全文核实；完整显式方法2，先全部展开为NotReviewed，不从类/属性定位推已审。

- [x] M01-F041-M001 `inline CompositionNotifier& MediaInstance::GetCompositionNotifier(void)` — inl:6–14 / F040 h:58–62；SourceLocated / CandidateMapped / Reviewed，finding=NeedsEvidence I008；[独立review](../../reviews/m01-av/M01-A04-M001.md)已先落盘完整回读。
- [x] M01-F041-M002 `inline CMediaEventProxy& MediaInstance::GetMediaEventProxy(void)` — inl:16–24 / F040 h:52–56；SourceLocated / CandidateMapped / Reviewed，finding=NeedsEvidence I008；[独立review](../../reviews/m01-av/M01-A04-M002.md)已先落盘完整回读。A04显式方法2/known2，不代表支持/验收门满足。

## 支持与独立验收门

- [x] 全文件显式定义枚举，两个inline与A03声明/包含者去重；无本地宏定义/额外类/自由函数/本地分支，见类型页及[A03支持处置](../../reviews/m01-av/a03-support-disposition.md)。仅清单支持处置，不增加Reviewed。
- [ ] 继承宏、生成/SDK/DBG/架构实际配置闭包与支持合同核实。
- [ ] 候选逐方法双向映射、所有权/在途引用、CandidateOnly全量闭合。
- [ ] NeedsEvidence逐项验收完成。
- [ ] A04全部方法已审且支持/映射验收门全部满足。

完整模块方法分母Unknown / MethodInventoryIncomplete，父门不勾。累计与唯一下一签名见[review真源](../../reviews/m01-av/index.md)。x86/x64/托管NotRun；Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。无委派、终端、脚本、运行、构建、测试、源码修改或artifacts整理。
