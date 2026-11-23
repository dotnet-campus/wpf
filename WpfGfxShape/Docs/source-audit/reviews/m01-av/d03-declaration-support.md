# D03 声明/支持边界小批：D001–D005

[方法inventory](../../inventory/m01-av/methods-003.md) · [独立支持框](../../checklists/m01-av/methods-d03.md) · [组父门](../../checklists/m01-av/checklist-002.md) · [唯一索引](index.md) · [验收问题I003](../../issues/m01-av/M01-AV-I003.md)

唯一执行者串行，仅5项静态声明处置，不修复、不审派生方法、不新增方法Reviewed。S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；C=`WpfGfxShape/Code/WpfGfxShape/Core/Av/`。实读S+StateThread.h:1–229（分段）、StateThread.cpp:846–885及下列派生定义入口；C+StateThread.cs:1–40。已读历史公共宏证据只作支持边界引用，不追认本轮重新核读宏体。

## 五项独立静态处置

- [x] M01-F061-D001 · `virtual void CStateThreadItem::Run(void) = 0`，h:65–69，受保护的非模板纯虚成员声明，无本地体；不能把纯虚合同当缺实现。cpp:859–882清queued、解锁后通过pItem调用Run再Release，是基类接口消费者。派生实现是其他owner的定义，不归入D03的36定义。C+StateThread.cs:9–14为IAvEventWorkItem.Run接口及事件线程分支说明，仅合同定位，不证明全派生映射。处置=DeclarationDispositionComplete / mapping NeedsEvidence / I003。
- [x] M01-F061-D002 · `CStateThreadItem::CStateThreadItem(__in const CStateThreadItem &)`，h:71–78，private禁复制声明；不是默认构造、模板或隐式生成体。用户已声明该复制构造，不再自动产生同签名定义；private限制普通外部复制，并不等于`= delete`。若成员/友元实际需要此未定义函数，仍须另证，不能凭声明认定可达链接缺陷。处置=DeclarationDispositionComplete，不造方法定义或缺实现问题。
- [x] M01-F061-D003 · `CStateThreadItem & CStateThreadItem::operator=(__in const CStateThreadItem &)`，h:80–83，同一private区域/禁复制赋值注释；用户声明的非模板复制赋值，无本地体，不是隐式生成赋值。与D002不同的符号，独立处置；包含者或友元真实赋值需求未证，不声称所有使用边穷尽。处置=DeclarationDispositionComplete，不造运行体。
- [x] M01-F061-D004 · `CStateThread::CStateThread(__in const CStateThread &)`，h:150及191–196，private禁复制声明；不是h:160–164双指针参数构造的跨文件定义。用户声明的非模板复制构造，无本地体，不计隐式生成方法。普通外部不可复制；内部/友元需求不能由无命中推零。处置=DeclarationDispositionComplete。
- [x] M01-F061-D005 · `CStateThread & CStateThread::operator=(__in const CStateThread &)`，h:198–201，private用户声明的非模板复制赋值，无本地体；不是COM引用或指针赋值，也不是隐式生成方法。声明意图与D004一致，各自独立入账；真实ODR使用/适用配置未证，不判缺实现。处置=DeclarationDispositionComplete。

## 跨文件定位与owner边界

在`src/Microsoft.DotNet.Wpf/src`搜索`CStateThreadItem::`、`CStateThread::`及直接继承线索；在`src/Microsoft.DotNet.Wpf`搜索`const CStateThread(Item)? &`（允许空白）仅命中h:77/82/195/200四声明。分行限定符不能靠单行完整签名正则排除，因此另查限定类名和Run入口；结果只支持“所查源码范围未定位四复制成员定义或基类Run体”，不是全配置/生成代码不存在证明。

Run派生定义入口实读，完整方法行为留给各自文件owner，未新增Reviewed或新methodId：

| 定义owner（S相对路径） | 实读入口证据 | 本批处置 |
|---|---|---|
| mediaeventproxy.cpp / .h（D04 F037/F038） | cpp:283–307，CMediaEventProxy::EventItem::Run体始于289；继承搜索h:65 | 转下一D04完整清单及有限方法批，本批仅交叉引用 |
| ClockWrapper.cpp / .h | cpp:932–947，TimerWrapper::PresenterInvoker::Run；继承搜索h:119 | 保留原文件owner审查，不在D03计数 |
| UpdateState.cpp / .h | cpp:311–329，UpdateState::Run；继承搜索h:15 | 同上 |
| wmpstateengine.cpp / WmpStateEngine.h | cpp:1278–1290，CWmpStateEngine::Run；继承搜索h:44 | 同上 |
| WmpStateEngineProxy.inl / .h | inl:86–108，WmpStateEngineProxyItem<Class, Datatype>::Run模板定义；继承搜索h:27 | 模板体属该owner，实例化集合未证，不把基类声明改列模板定义 |

## 独立验收待证门（未完成，不阻塞上述声明静态处置）

- [ ] D03-S001：StateThread.tmh实际生成内容/数量、WPP目标与PCH包含闭包；IFC/RRETURN/RIP/Assert、STDMETHOD/SDK/SAL及DBG/PERFMETER、x86/x64、异常/new选项的实际适用展开仍缺证。所读手写声明不证明全配置可执行清单。
- [ ] D03-S002：MtExtern/MtDefine及静态数据初始化，List/ListNodeT、CGuard/CUnGuard共享模板producer/consumer及适用配置闭包仍缺证；不将共享模板算成这5个声明的体。
- [ ] D03-S003：IUnknown派生实现、派生生命周期与候选新增边界仍缺证。具体CandidateOnly待核：IAvEventWorkItem/IDisposable合同、唯一所有权Queue、单事件线程分支与原双线程/可重排队Item的映射；未建立原四禁复制声明到托管引用语义的逐项等价。不能因没有同名算符判NotImplemented。
- [ ] D03-S004 / I003：真实业务接入、关闭/取消/重排队/所有权，以及数组/placement实际使用与分配域/失败回收需求仍验收待证。下一取证为各owner的实际调用和适用配置，非无限重复宏包装；不宣称静态取证已穷尽。
- [ ] D03-S005：完整组闭包及最终双向覆盖对账未完成。本小批文档同步/回读不代替该门。

## 交付与续接

五个声明仅支持处置完成，方法Reviewed增量0；累计62/known62，完整M01方法/未审分母Unknown / MethodInventoryIncomplete。D03-S001–S005、D03及M01完整父门不勾；未知不当作全完成。I001/I002/I003仍NeedsEvidence，Confirmed0、NotImplemented0，不新增问题。

下一唯一逻辑组为D04 F037 mediaeventproxy.cpp / F038 mediaeventproxy.h：补未读头尾，建立嵌套EventItem及完整签名/定义清单，再按1–5项有限批交付；本批不启动D04。D03已列待证保留独立门，不以Unknown阻止继续未审文件。

同步范围为本页、methods-d03、methods-003、checklist-002、review索引、I003、公共宏证据尾部及queue-d陈旧续接；修改后逐份回读。未使用子委派、终端、脚本、运行、构建、测试、发布；未改源码/expected或整理artifacts。x86/x64/托管NotRun；Stage3=GlobalLocked，直至全部13模块第二阶段全局门完成，且不自动授权修复。
