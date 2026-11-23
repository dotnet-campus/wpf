# B05 方法清单 1/2

[类型/去重来源](types-b05.md) · [2/2](methods-b05-002.md) · [完整签名框](../../checklists/m01-av/methods-b05.md)。S为类型页原路径；每行methodId前缀M01-F085-，唯一owner F085/B06，B05只是声明闭包入口。T=`WmpStateEngineProxyItem<Class, Datatype>`，成员模板前缀`template <typename Class, typename Datatype>`；Method=`HRESULT (Class::*)(Datatype)`。h声明均F084，inl体均F085。无本地条件分支；实例/宏配置Unknown。

当前Reviewed402 / known402，本清单9/9，NotReviewed为0；M001–M005保留既有登记，M006–M009的[四独立段报告](../../reviews/m01-av/M01-B06-M006-M009.md)已写入并全文回读后登记，证据同步[I016](../../issues/m01-av/M01-AV-I016.md)。模块分母Unknown。唯一owner F085/B06；B05只转引用，后续B06沿用同methodId、同报告及状态，不再增加这9项known或重计Reviewed。

| methodId | 完整签名 | 声明h / 定义inl | source / mapping / review | 候选来源 |
|---|---|---|---|---|
| M01-F085-M001 | T::WmpStateEngineProxyItem(__in UINT uiID, __in CWmpStateEngine *pCWmpStateEngine, __in Class *pClass, __in Method method, Datatype data) | 42–49 / 30–49 | SourceLocated / NeedsEvidence / Reviewed | queue-b：IndependentMediaIdentity.cs、StateThread.cs，精确proxy映射待证 |
| M01-F085-M002 | T::~WmpStateEngineProxyItem(void) | 51–54 / 60–74 | SourceLocated / NeedsEvidence / Reviewed | 同上，析构不自动等同Dispose |
| M01-F085-M003 | void T::Run(void) | 72–76 / 86–110 | SourceLocated / NeedsEvidence / Reviewed | 同上，结果槽/完成事件与候选Run/Dispose精确映射待证 |
| M01-F085-M004 | void T::Cancel(void) | 78–82 / 121–147 | SourceLocated / NeedsEvidence / Reviewed | 同上，shutdown结果、两槽释放及通知边界待证 |
| M01-F085-M005 | bool T::IsAnOwner(__in IUnknown *pIUnknown) | 84–88 / 158–183 | SourceLocated / NeedsEvidence / Reviewed | 同上，规范COM identity与owner筛选键映射待证 |

finding全部NeedsEvidence，非Equivalent/Passed/NotImplemented；Confirmed0。x86/x64/托管NotRun。支持与CandidateOnly闭包Unknown，父项不勾；Stage3GlobalLocked。末四项已审记录见第二页，9项仅显式模板定义而非完整模块分母。下一queue组仅名称：B07。
