# B05 方法清单 2/2

[首页/统计](methods-b05.md) · [类型/去重](types-b05.md)。T与Method含义同首页；以下同属M01-F085/B06，不重复归给F083/F084。原路径为类型页S/WmpStateEngineProxy.inl，声明为S/WmpStateEngineProxy.h。

| methodId | 完整签名/模板 | 声明h / 定义inl | source / mapping / review | 候选来源 |
|---|---|---|---|---|
| M01-F085-M006 | template <typename Class, typename Datatype> HRESULT T::CallMethod(__in bool waitForCompletion) | 56–60 / 194–260 | SourceLocated / NeedsEvidence / Reviewed | IndependentMediaIdentity.cs819–862/892–895/935–948；StateThread.cs74–86/143–168；等待失败、结果发布与完成边界待证 |
| M01-F085-M007 | template <typename Class, typename Datatype> HRESULT T::HrFindInterface(__in REFIID riid, __deref_out void **ppv) | 67–70 / 271–280 | SourceLocated / NeedsEvidence / Reviewed | IndependentMediaIdentity.cs898–912；公开QI与派生hook分工待证；STDMETHOD/IMP合并 |
| M01-F085-M008 | template <typename Class, typename Method, typename Datatype> HRESULT WmpStateEngineProxy::CallMethod(__in UINT uiID, __in CWmpStateEngine *pCWmpStateEngine, __in Class *pClass, __in Method method, Datatype data) | 104–113 / 291–321 | SourceLocated / NeedsEvidence / Reviewed | IndependentMediaIdentity.cs819–862/892–895/920–948；同步执行HRESULT、别名两槽引用及最终释放待证 |
| M01-F085-M009 | template <typename Class, typename Method, typename Datatype> HRESULT WmpStateEngineProxy::AsyncCallMethod(__in UINT uiID, __in CWmpStateEngine *pCWmpStateEngine, __in Class *pClass, __in Method method, Datatype data) | 115–123 / 332–362 | SourceLocated / NeedsEvidence / Reviewed | StateThread.cs74–86/143–168及IndependentMediaIdentity.cs819–862/935–948；排队返回非最终完成、状态通知实例与寿命映射待证 |

[四独立段报告](../../reviews/m01-av/M01-B06-M006-M009.md)已写入并全文回读后登记，关联[I016](../../issues/m01-av/M01-AV-I016.md)。页内4/4静态Reviewed，总Reviewed402 / known402，显式清单9/9，NotReviewed为0；完整模块分母Unknown，B05不重复计数。finding均NeedsEvidence，无Confirmed或NotImplemented判定。无本地#if，宏/配置/实例全集Unknown，CandidateOnly与父支持门不勾。x86/x64/托管NotRun；Stage3GlobalLocked直至全部13模块二阶段全审完且另获授权。下一queue组仅名称：B07。
