# M01 第二阶段有限批次草案 001

已枚举逻辑组的有限批计划及状态：B001–B005已有静态审查记录，无运行；B004既有结论先落地，随后仅B005新增静态核读。B006为唯一下一待分派，B007–B008仍GateClosed。十三模块阶段一及全根对账前置已满足，不自动授权其他批次；未创建空reviews。
原方法详见[methods-001](../../inventory/m01-av/methods-001.md)，每批1方法，不用一整大类扩大范围。
计划记录路径统一相对Docs/source-audit：`reviews/m01-av/<batchId>.md`（约定，不作现有链接）。

| batchId | 原methodId | 类/方法数 | 复杂度/审查边界 | 计划记录路径 | 状态 |
|---|---|---|---|---|---|
| M01-B001 | M01-F012-M001 | CompositionNotifier/1 | 构造注入、默认字段与Init拆并切片 | reviews/m01-av/M01-B001.md | SourceLocated / CandidateMapped / Reviewed / NoneRecorded；NotRun |
| M01-B002 | M01-F012-M002 | CompositionNotifier/1 | 析构/非引用MediaInstance寿命，Unmapped非NotImplemented | reviews/m01-av/M01-B002.md | SourceLocated / Unmapped / Reviewed / Issue：I001 NeedsEvidence；NotRun |
| M01-B003 | M01-F012-M003 | CompositionNotifier/1 | Init失败、锁初始化与owner连接，独占 | reviews/m01-av/M01-B003.md | SourceLocated / CandidateMapped / Reviewed / Issue：I001 NeedsEvidence；NotRun |
| M01-B004 | M01-F012-M004 | CompositionNotifier/1 | RegisterResource；重复注册/分配失败/HRESULT/对象身份 | reviews/m01-av/M01-B004.md | SourceLocated / CandidateMapped / Reviewed / Issue：I001 NeedsEvidence；NotRun |
| M01-B005 | M01-F012-M005 | CompositionNotifier/1 | 注销/不存在/注册生命周期 | reviews/m01-av/M01-B005.md | SourceLocated / CandidateMapped / Reviewed / Issue：I001 NeedsEvidence；NotRun |
| M01-B006 | M01-F012-M006 | CompositionNotifier/1 | 复杂callback/锁/重入/UI标记/事件顺序，独占 | reviews/m01-av/M01-B006.md | 唯一下一待串行另派；NotReviewed / NotRun |
| M01-B007 | M01-F012-M007 | CompositionNotifier/1 | callback失效与并发注销/所有权，独占 | reviews/m01-av/M01-B007.md | GateClosed |
| M01-B008 | M01-F012-M008 | CompositionNotifier/1 | UI帧标记与后续通知交接 | reviews/m01-av/M01-B008.md | GateClosed |

方法页批次短名B001–B008均指本表M01-B001–M01-B008，不是已审状态。
每批记录source/mapping/review/finding与x86/x64正交状态；当前Reviewed5/既有8，余3 NotReviewed；x86/x64及托管全部NotRun。
其余M01方法尚未完整枚举，模块方法分母及批次总数Unknown / MethodInventoryIncomplete；后续按1–5方法或复杂单方法追加，不提前生成无签名大批。
当前问题仅I001：NeedsEvidence 1、Confirmed0；B002–B005关联同一问题，不重复计数，不把风险当缺陷；第三阶段修复必须独立分派。
