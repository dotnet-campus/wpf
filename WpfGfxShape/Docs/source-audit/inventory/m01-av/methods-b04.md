# B04 方法1/2：工厂与目标请求

[完整类型/宏配置边界](types-b04.md) · [下页](methods-b04-002.md) · [签名框](../../checklists/m01-av/methods-b04.md)
原定义UpdateState.cpp=F067，声明UpdateState.h=F068，根路径见类型页。按cpp物理顺序分配唯一ID；16定义与16声明去重。所有source=SourceLocated，精确candidate mapping=NeedsEvidence；C0仅类型页真实文件入口，未审方法不冒称已对应。

| methodId（M01-F067-） | 完整签名 | cpp定义 / h声明 | review |
|---|---|---|---|
| M001 | static HRESULT UpdateState::Create(__in MediaInstance *pMediaInstance, __in CWmpStateEngine *pCWmpStateEngine, __in UpdateState **ppUpdateState) | 9–37 / 23–29 | [Reviewed](../../reviews/m01-av/M01-B04-M001.md) |
| M002 | void UpdateState::OpenHelper(__in LPCWSTR pwszURL) | 46–80 / 31–34 | [Reviewed](../../reviews/m01-av/M01-B04-M002.md) |
| M003 | void UpdateState::SetRateHelper(__in double dRate) | 89–108 / 36–39 | [Reviewed](../../reviews/m01-av/M01-B04-M003.md) |
| M004 | void UpdateState::SetTargetActionState(__in ActionState::Enum targetActionState) | 110–121 / 41–44 | [Reviewed](../../reviews/m01-av/M01-B04-M004-M005.md#m004--m01-f067-m004) |
| M005 | void UpdateState::SetTargetVolume(__in long targetVolume) | 123–134 / 46–49 | [Reviewed](../../reviews/m01-av/M01-B04-M004-M005.md#m005--m01-f067-m005) |
| M006 | void UpdateState::SetTargetBalance(__in long targetBalance) | 136–147 / 51–54 | [Reviewed](../../reviews/m01-av/M01-B04-M006-M009.md#m006--m01-f067-m006) |
| M007 | void UpdateState::SetTargetSeekTo(__in double targetSeekTo) | 149–160 / 56–59 | [Reviewed](../../reviews/m01-av/M01-B04-M006-M009.md#m007--m01-f067-m007) |
| M008 | void UpdateState::SetTargetIsScrubbingEnabled(__in bool isScrubbingEnabled) | 162–173 / 61–64 | [Reviewed](../../reviews/m01-av/M01-B04-M006-M009.md#m008--m01-f067-m008) |

当前M001–M016显式方法全部登记：[M014–M016三方法独立段报告](../../reviews/m01-av/M01-B04-M014-M016.md)已实际写入并全文回读，真实三签名框已勾并回读，下页逐方法登记已写后回读。**Reviewed393 / known393，B04 16/16已知显式方法**；known393不是完整M01分母，不代表父组完成。SourceLocated / Reviewed / RelatedCandidate，mapping/finding=NeedsEvidence，见[I015](../../issues/m01-av/M01-AV-I015.md)；源初始化失败交接、引用/Optional默认状态和析构局部顺序，与候选注册身份、共享锁、引用计数及异步最终释放的精确跨层责任待证。非Equivalent/Passed，Confirmed0、NotImplemented0，支持不重计。父支持/宏/配置/ABI/实例/CandidateOnly双向闭包/验收Unknown全部不勾；x86/x64/托管NotRun。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked，不修复。下一queue组仅读名字返回，不展开。

历史M001–M013已登记：[M013独立报告](../../reviews/m01-av/M01-B04-M013.md)已实际创建并全文回读，真实方法框已勾并回读：Reviewed390 / known393，B04 13/16；M014–M016共3项NotReviewed。源快照顺序消费/票号事件/错误尾部与候选直接命令、代次暂停、关闭及Task完成仅RelatedCandidate，mapping/finding=NeedsEvidence，见[I015](../../issues/m01-av/M01-AV-I015.md)。支持不重计，父Unknown不勾，NotRun，Stage3GlobalLocked；下一M014仅仅读真实签名`HRESULT UpdateState::Init(void)`，不读原体。

历史M001–M012已登记：[M012报告](../../reviews/m01-av/M01-B04-M012.md)已全文读完并核对真实签名框，累计Reviewed389 / known393、B04 12/16；M013–M016共4项NotReviewed。RelatedCandidate，mapping/finding=NeedsEvidence；QI派生hook与候选公开identity的身份/输出/引用跨层责任见[I015](../../issues/m01-av/M01-AV-I015.md)。父Unknown不勾，NotRun，Stage3GlobalLocked。下一仅M013独立复杂审查。以下为历史快照。

历史M001–M011登记：补读[M011独立报告](../../reviews/m01-av/M01-B04-M011.md)全文及真实已勾框后，补齐M011登记，B04 Reviewed11/16，累计Reviewed388 / known393；M012–M016共5项NotReviewed。M011为SourceLocated / Reviewed / RelatedCandidate，mapping/finding=NeedsEvidence，票号/限时等待、超时缓存消费、候选即时查询与错误通道精确映射见[I015](../../issues/m01-av/M01-AV-I015.md)。非Equivalent/Passed，Confirmed0、NotImplemented0；支持不重计，父Unknown不勾，NotRun，Stage3GlobalLocked。下一仅M012；以下为历史登记快照。

既有M001–M005登记保持；[M006–M009报告](../../reviews/m01-av/M01-B04-M006-M009.md)及[M010报告](../../reviews/m01-av/M01-B04-M010.md)全文实读、核对真实签名后登记五项：B04 Reviewed10/16，累计Reviewed387 / known393；M011–M016未审6。五项source=SourceLocated，RelatedCandidate，mapping/finding=NeedsEvidence，见[I015](../../issues/m01-av/M01-AV-I015.md)；不是Equivalent、Passed或NotImplemented，Confirmed0、NotImplemented0。目标量化/单位、校验与提交责任、瞬态刷新批次、Close前后意图及失败可见值精确映射待证；支持不重计。宏/配置闭包和完整M01分母Unknown；全部父门不勾、x86/x64/托管NotRun、Stage3GlobalLocked。仅同步既有报告状态，未新审方法；下一M011仅保留签名，不展开。全部13模块第二阶段完成且另获授权前不修复。
