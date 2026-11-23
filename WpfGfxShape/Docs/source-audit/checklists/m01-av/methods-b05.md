# B05 WmpStateEngineProxy 完整显式签名框

[类型/物理归属](../../inventory/m01-av/types-b05.md) · [清单1](../../inventory/m01-av/methods-b05.md) · [清单2](../../inventory/m01-av/methods-b05-002.md)。全部体的唯一owner=M01-F085/B06；本页B05声明闭包跨引用，B06不得再新增同9项。来源为h全127行、cpp全23行、inl全363行；不是仅搜索命中清单。所有模板成员前缀`template <typename Class, typename Datatype>`，Method=`HRESULT (Class::*)(Datatype)`。

- [x] M01-F085-M001 `WmpStateEngineProxyItem<Class, Datatype>::WmpStateEngineProxyItem(__in UINT uiID, __in CWmpStateEngine *pCWmpStateEngine, __in Class *pClass, __in Method method, Datatype data)`；inl30–49/h42–49。
- [x] M01-F085-M002 `WmpStateEngineProxyItem<Class, Datatype>::~WmpStateEngineProxyItem(void)`；inl60–74/h51–54。
- [x] M01-F085-M003 `void WmpStateEngineProxyItem<Class, Datatype>::Run(void)`；inl86–110/h72–76。
- [x] M01-F085-M004 `void WmpStateEngineProxyItem<Class, Datatype>::Cancel(void)`；inl121–147/h78–82。
- [x] M01-F085-M005 `bool WmpStateEngineProxyItem<Class, Datatype>::IsAnOwner(__in IUnknown *pIUnknown)`；inl158–183/h84–88。

M003–M005及M006–M009的[末四方法四独立段报告](../../reviews/m01-av/M01-B06-M006-M009.md)已实际写入并全文回读后登记；Reviewed402 / known402，本显式清单9/9。F085/B06唯一owner，B05不重复计数。以下四框仅静态Reviewed，不代表父支持闭包。
- [x] M01-F085-M006 `HRESULT WmpStateEngineProxyItem<Class, Datatype>::CallMethod(__in bool waitForCompletion)`；inl194–260/h56–60。
- [x] M01-F085-M007 `HRESULT WmpStateEngineProxyItem<Class, Datatype>::HrFindInterface(__in REFIID riid, __deref_out void **ppv)`；inl271–280/h67–70。
- [x] M01-F085-M008 `template <typename Class, typename Method, typename Datatype> HRESULT WmpStateEngineProxy::CallMethod(__in UINT uiID, __in CWmpStateEngine *pCWmpStateEngine, __in Class *pClass, __in Method method, Datatype data)`；inl291–321/h104–113。
- [x] M01-F085-M009 `template <typename Class, typename Method, typename Datatype> HRESULT WmpStateEngineProxy::AsyncCallMethod(__in UINT uiID, __in CWmpStateEngine *pCWmpStateEngine, __in Class *pClass, __in Method method, Datatype data)`；inl332–362/h115–123。

## 独立支持门（Unknown不勾）

- [ ] DECLARE_COM_BASE、DECLARE_METERHEAP_CLEAR及MtExtern/MtDefine生成集合/内存和引用计数合同闭包。
- [ ] precomp、THR/IFC/IFCOOM/RRETURN/RIP/EXPECT及ReleaseInterface、基类/SDK ABI与全部配置适用性闭包。
- [ ] 模板实例化、实际调用点、状态线程投递/取消/等待失败与跨线程最终释放合同闭包。
- [ ] 候选proxy精确映射与CandidateOnly反向闭包、问题处置及双向对账。
- [ ] B05父完成；B06仍按自己物理归属验收，不能借本页显式清单直接完成。

初始9框均未勾；仅报告实际写入并回读后可更新对应框。mapping全部NeedsEvidence，候选入口来自queue-b，非Equivalent/Passed。NotRun；Stage3GlobalLocked，全部13模块二阶段完成且另获授权前不修复。
