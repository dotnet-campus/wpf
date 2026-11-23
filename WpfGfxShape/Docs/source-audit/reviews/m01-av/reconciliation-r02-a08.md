# M01 R02/A08 有限既有文档覆盖对账

[计划](../../plans/m01-av/stage2-reconciliation.md) · [唯一动态登记](index.md)

## 范围、规范键与来源

仅核既有文档，不读生产/测试源码或候选正文，不新增行为审查。owner=M01/A08；F072=`core/av/Wmp11ClientSite.cpp`，F073=`core/av/Wmp11ClientSite.h`；类型均Wmp11ClientSite，branch=default（实际配置Unknown）。D={M01-F072-M001–M009}∪{M01-F073-M001–M015}，24唯一既有键。完整签名、SAL、调用约定及声明位置以[库存第一页](../../inventory/m01-av/methods-a08.md)、[库存第二页](../../inventory/m01-av/methods-a08-002.md)为规范；真实框为[第一页](../../checklists/m01-av/methods-a08.md)、[第二页](../../checklists/m01-av/methods-a08-002.md)。下表缩写不替代完整签名，重载逐键保留。

已全文读取两页库存、两页真实框、[types-a08](../../inventory/m01-av/types-a08.md)、[I011](../../issues/m01-av/M01-AV-I011.md)及以下12份报告；截断处已续读至末尾。适用规则见[工作流](../../workflow/review-rules.md)、[框规则](../../checklists/rules.md)、[归属规则](../../inventory/ownership.md)。历史源码读取仅为传承证据，本轮不复验原体。

- P1–P8分别为[M001](M01-A08-M001.md)、[M002](M01-A08-M002.md)、[M003](M01-A08-M003.md)、[M004](M01-A08-M004.md)、[M005](M01-A08-M005.md)、[M006](M01-A08-M006.md)、[M007](M01-A08-M007.md)、[M008](M01-A08-M008.md)。
- P9=[M009–M013](M01-A08-M009-M013.md)；P10=[M014–M018](M01-A08-M014-M018.md)；P11=[M019–M021](M01-A08-M019-M021.md)；P12=[M022–M024](M01-A08-M022-M024.md)。报告序号不是methodId：P9 M009属F072-M009，M010–M013属F073-M001–M004，P10–P12依次属F073-M005–M015。

## 逐键库存—独立段—真实Reviewed框核对

每行均实际找到唯一库存Reviewed、对应签名报告独立段及真实签名[x]，不以24=24替代核对。P4/P5正文未显写完整methodId，但完整签名、cpp/h路径行域与库存唯一对应；按owner/签名回连，不把文件批号充作键。C简称Identity=Core/Av/IndependentMediaIdentity.cs、Source=Core/Av/SystemMediaSource.cs、Exports=Core/Av/MediaExports.cs，均仅报告限定候选切片。

| methodId | 签名识别 / 定义或实例位置 | 报告独立段及source事实 | candidate边界 | 真实框 |
|---|---|---|---|---|
| M01-F072-M001 | 构造(UINT) / cpp20–26 | P1 M001：uiID入字段，初始AddRef | Identity132–147构造/注册 | F072-M001 [x] |
| M01-F072-M002 | virtual析构() / cpp35–38 | P2 M002：仅TRACEF，虚析构链 | Identity889–950，132–182部分取得；关闭体未全读 | F072-M002 [x] |
| M01-F072-M003 | static HRESULT Create(UINT,Wmp11ClientSite**) / cpp47–70 | P3 M003：前序证据落地；成功转移初始引用，失败不写输出 | Exports11–23→Source12–29→Identity132–145 | F072-M003 [x] |
| M01-F072-M004 | HRESULT STDMETHODCALLTYPE QueryService(REFGUID,REFIID,void**) / cpp80–84 | P4完整签名段：忽略service GUID转公共QI | Source12–29；Identity899–912、921–948、1219–1246 | F072-M004 [x] |
| M01-F072-M005 | HRESULT STDMETHODCALLTYPE HrFindInterface(REFIID,void**) / cpp94–152 | P5完整签名段：三接口成功、五显式拒绝、未知IID日志；不自行AddRef | Identity14–15、899–948、1219–1246 | F072-M005 [x] |
| M01-F072-M006 | HRESULT STDMETHODCALLTYPE GetServiceType(BSTR*) / cpp154–168 | P6：NoDialogs新BSTR，OOM写NULL；不校验地址 | Source1–29；Identity1–25、899–948、1219–1247 | F072-M006 [x] |
| M01-F072-M007 | HRESULT STDMETHODCALLTYPE GetScriptableObject(BSTR*,IDispatch**) / cpp170–178 | P7：E_NOTIMPL，不写双输出 | 同P6切片；无脚本宿主替代证明 | F072-M007 [x] |
| M01-F072-M008 | HRESULT STDMETHODCALLTYPE GetContainer(LPOLECONTAINER FAR*) / cpp189–197 | P8：E_NOTIMPL，不写容器输出 | 同P6切片；媒体表非容器合同 | F072-M008 [x] |
| M01-F072-M009 | HRESULT STDMETHODCALLTYPE GetMoniker(DWORD,DWORD,IMoniker**) / cpp204–213 | P9 M009：E_NOTIMPL，不写ppmk | Source1–29；Identity1–25、132–149、899–948、1219–1247 | F072-M009 [x] |
| M01-F073-M001 | ULONG STDMETHODCALLTYPE AddRef(void) / h47；milcom.h54 | P9 M010：转InternalAddRef，原子递增 | Identity11–20、132–149、914–918、1219–1224 | F073-M001 [x] |
| M01-F073-M002 | ULONG STDMETHODCALLTYPE Release(void) / h47；milcom.h55 | P9 M011：归零同步delete this | Identity920–948异步退休，BeginClose完整体未核 | F073-M002 [x] |
| M01-F073-M003 | HRESULT STDMETHODCALLTYPE QueryInterface(REFIID,void**) / h47；milcom.h56–57 | P9 M012：空输出E_INVALIDARG；成功AddRef、失败清零 | Identity898–912；入口职责未证 | F073-M003 [x] |
| M01-F073-M004 | HRESULT STDMETHODCALLTYPE GetApplicationName(BSTR*) / h57；precomp.hpp65 | P9 M013：RIP后若继续则E_NOTIMPL，不写pName | Source1–29；Identity899–948、1219–1247 | F073-M004 [x] |
| M01-F073-M005 | HRESULT STDMETHODCALLTYPE GetCustomUIMode(BSTR*) / h58；precomp.hpp65 | P10 M014：NOTIMPL实例，不写pFile | Source1–29；Identity899–912、1219–1247 | F073-M005 [x] |
| M01-F073-M006 | HRESULT STDMETHODCALLTYPE OnShowWindow(BOOL) / h67；precomp.hpp65 | P10 M015：忽略fShow，诊断后拒绝 | 同P10切片；UiFrame槽不证明显示通知 | F073-M006 [x] |
| M01-F073-M007 | HRESULT STDMETHODCALLTYPE RequestNewObjectLayout() / h68；precomp.hpp65 | P10 M016：不布局，诊断后拒绝 | 同P10切片；尺寸槽不证明OLE布局 | F073-M007 [x] |
| M01-F073-M008 | HRESULT STDMETHODCALLTYPE SaveObject() / h69；precomp.hpp65 | P10 M017：不保存，诊断后拒绝 | 同P10切片；媒体关闭非持久化证明 | F073-M008 [x] |
| M01-F073-M009 | HRESULT STDMETHODCALLTYPE ShowObject() / h70；precomp.hpp65 | P10 M018：不显示/激活，诊断后拒绝 | 同P10切片；无显示owner闭包 | F073-M009 [x] |
| M01-F073-M010 | inline分配operator new(size_t) / h37；MemUtils.h230 | P11 M019：WPFAllocClear，失败/调试配置待证 | Identity132–145单nint分配/注册 | F073-M010 [x] |
| M01-F073-M011 | inline分配operator new[](size_t) / h37；MemUtils.h231 | P11 M020：清零分配；cookie/元素协议未证 | Identity132–145、899–948非数组证明 | F073-M011 [x] |
| M01-F073-M012 | inline void __cdecl operator delete(void*) / h37；MemUtils.h232 | P11 M021：WPFFree，非NULL真实释放 | Identity132–145、920–948自身块退休 | F073-M012 [x] |
| M01-F073-M013 | inline void __cdecl operator delete[](void*) / h37；MemUtils.h233 | P12 M022：真实释放，不解释cookie | Identity132–145、920–948非数组配对证明 | F073-M013 [x] |
| M01-F073-M014 | inline placement operator new(size_t,void*) / h37；MemUtils.h234 | P12 M023：memset(pv,0,cb)，不分配 | Identity132–145无外部pv/cb入口 | F073-M014 [x] |
| M01-F073-M015 | inline void __cdecl operator delete(void*,void*) / h37；MemUtils.h235 | P12 M024：WPFFree首参数，非no-op | Identity139–145、920–948非外部区配对证明 | F073-M015 [x] |

反查P1–P8各一专属签名段、P9五段、P10五段、P11三段、P12三段，共24，逐一回到上表唯一owner/库存；报告支持上下文不另生Reviewed。两页真实[x]为9+15=24，各有库存及专属段。仅对此已读文档集合，D−报告专属签名键、报告专属签名键−D、D−真实Reviewed键、真实Reviewed键−D均为空；精确证据/支持/配置及原候选全域差集仍Pending，不宣称全域空差集。

## 声明、宏、配置与缺口登记

- 头文件九声明与F072九定义按类型/签名去重；HrFindInterface的ppv/ppvObject参数名差异不造重载。CEvrFilterWrapper仅前向声明，不计定义。F073三个COM、六NOTIMPL、六CLEAR分配实例共15键；无另写inline不等于宏体为零。共享milcom/MemUtils模板及基类实现沿外部owner支持转引，不另计A08定义；A07 CWmpClientSite与A08 Wmp11ClientSite是不同类实例，不能合并或继承Reviewed。
- [支持门S01–S05](../../checklists/m01-av/methods-a08.md)均仍[ ]：PCH/include、tmh/TRACEF、Mt、RIP/RRETURN/检测、DBG/PERFMETER、SDK与导入配置、消费者/线程/寿命及候选闭包尚未完整验收。types列Debug/Release×arm64/Win32/x64仅历史配置读取，不证明实际编译链接值或运行通过；default不替代实际配置。生成实体Unknown，不机械填零。
- Q01物理登记陈旧：[files-002](../../inventory/m01-av/files-002.md):36–37，F072/F073仍NE / 待分类/入口A / P / 待建，与已有方法页及报告登记不同。只登记，留第三阶段处理，不回退或增加计数。
- Q02历史计数/续接残留：methods-a08.md:19、methods-a08-002.md:25、宏框:21及I011“当前第二批”仍有Reviewed270/known270的旧时点；库存/框/I011另保留259/264/267及M014/M019等历史下一项。它们不是当前M01计数或当前调度，当前仅以index首节为准，不全面改写历史。
- Q03 source定位质量：P11 M019“错误/所有权”引用Create cpp47–71，而规范库存、真实框与P3为47–70；多出71行的切片/体边界适用性Pending。本轮不读源码核实，不改原证据，不凭该偏移否认独立方法段归属。
- Q04显式键可追溯质量：P4/P5正文只有完整签名/路径/行域、无完整M01-F072-M004/M005字符串；本账已通过唯一签名回连，有限归属无缺键，但显式methodId质量待后续统一处理，不把报告文件批号等同methodId，不修改既有报告。
- 原→候选：24键均仅有限切片，I011仍NeedsEvidence、Confirmed0、NotImplemented0。三宿主接口责任/替代owner、service GUID、IID身份/失败输出及HRESULT、NoDialogs/BSTR、OLE拒绝策略、外部宿主卸载/线程重入、同步delete与异步退休、数组cookie/异常展开、placement外部存储与进程堆配对分别待证。原E_NOTIMPL及有限无同名不证明候选缺实现，差异不自动确认为缺陷。
- 候选→原：全候选域与CandidateOnly责任未枚举，Pending / Unknown而非0；不从24/24推双向覆盖或完整分母。

## 有限交付、验证与续接

- [x] A08有限既有文档逐键及反向归属核账：24/24库存、12报告24独立段、24真实Reviewed框，均已读；仅文档交付，不认证source真实性、等价或配置闭包。
- [ ] A08完整支持/配置/候选双向覆盖验收：Pending / Unknown / NeedsEvidence。
- [ ] R02完整批、M01及全13模块第二阶段父验收：未满足，不勾。

A08保持Reviewed24/known24，本轮新增known0/Reviewed0；M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。既有计划与A07末账登记七组99键（R01 19+27+6+2+5=59，A06 14，A07 26）；本轮只复核该交付登记及算术、不重新调查A07。加A08 24后为八组123键，51−8=43组未核；85物理文件不宣称全覆盖。Q01–Q04非阻塞，仅登记留第三阶段处理，不为赶进度勾完整门。

用户路线保持第二阶段快速串行推进；不请求Balance授权、不恢复Balance/Rate修复路线。Stage3GlobalLocked至全部13模块第二阶段全完且另获授权，不解锁、不修复。x86 managed、x64 managed、x86 native、x64 native均NotRun（纯文档）；无源码读取/修改、构建/测试/发布、终端脚本、子委派、沙箱或artifacts/输出配置操作。

写后验证：本账全文、计划本次改动及完整父门区、唯一索引当前节已逐段回读；核对24唯一键/归属、12报告链接、两页框、123有限累计/43未核、有限子门与完整父门区分一致。未改的长篇历史索引/current不重新审计；两个current导航已指向唯一索引/计划，本轮不重复纠偏。

唯一下一由监督者另派R02/A09有限既有文档对账，本执行者不执行：F015 DummyPlayer.cpp M001–M013十三键、F016 DummyPlayer.h M001–M009九宏实例键，类型DummySurfaceRenderer，共22既有键（仅库存入口预核，不是R02已核）。入口为[methods-a09](../../inventory/m01-av/methods-a09.md)、[续页](../../inventory/m01-av/methods-a09-002.md)、types-a09.md及checklists同名两页；13份M01-A09-M001.md至M013.md及三份M01-A09-F016-M001-M003.md、M004-M006.md、M007-M009.md，问题账[ I012 ](../../issues/m01-av/M01-AV-I012.md)。这些入口/报告文件名已确认存在，报告内容与真实框留下一批核实。交付reconciliation-r02-a09.md并同步本计划/唯一索引；A09 ALLOC宏不同于A08 CLEAR，不按共享模板合并类实例或推计数。
