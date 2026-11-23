# M01 R02/A07 有限既有文档覆盖对账

[计划](../../plans/m01-av/stage2-reconciliation.md) · [唯一动态登记](index.md)

## 范围、规范键与来源

仅核既有文档，不读生产/测试源码或候选正文，不新增行为审查。owner=M01/A07；F074=`core/av/WmpClientSite.cpp`，F075=`core/av/WmpClientSite.h`，branch均default（实际配置Unknown）。D={M01-F074-M001–M013}∪{M01-F075-M001–M013}，共26键。完整签名、SAL、调用约定及声明位置以[库存第一页](../../inventory/m01-av/methods-a07.md)、[库存第二页](../../inventory/m01-av/methods-a07-002.md)为规范；真实勾选为[框第一页](../../checklists/m01-av/methods-a07.md)、[框第二页](../../checklists/m01-av/methods-a07-002.md)。下表缩写不替代规范签名，重载逐键保留。

已全文读两页库存、两页真实框、[types-a07](../../inventory/m01-av/types-a07.md)、[I010问题账](../../issues/m01-av/M01-AV-I010.md)和下列11份报告（截断处续读至末尾）。历史源码读取仅为传承证据，本轮不复验原体。

- P1=[F074 M001–003](M01-A07-M001-003.md)；P2=[M004–005](M01-A07-M004-005.md)；P3=[M006](M01-A07-M006.md)；P4=[M007–008](M01-A07-M007-008.md)。
- P5=[M009](M01-A07-M009.md)；P6=[M010](M01-A07-M010.md)；P7=[M011](M01-A07-M011.md)；P8=[M012–013](M01-A07-M012-013.md)。
- P9=[F075 M001–003](M01-A07-F075-001-003.md)；P10=[M004–008](M01-A07-F075-004-008.md)；P11=[M009–013](M01-A07-F075-009-013.md)。

## 逐键库存—独立段—真实Reviewed框核对

每行均实际找到唯一库存Reviewed、指定报告同methodId独立段及真实签名[x]，不是凭26=26判定。类限定均CWmpClientSite；cpp为F074，h为F075。C简称Identity=IndependentMediaIdentity.cs、Sample=MediaFoundationSample.cs、VideoOwner=IndependentVideoPlaybackOwner.cs、Source=SystemMediaSource.cs，均为报告限定的Core/Av候选切片，不外推全树。

| methodId | 签名识别 / 定义或实例位置 | 独立段及source事实 | candidate边界 | 真实框 |
|---|---|---|---|---|
| M01-F074-M001 | 构造(UINT,CWmpStateEngine*) / cpp21–34 | P1 M001：state强引用及load-ref | Identity132–145；Source10 | F074-M001 [x] |
| M01-F074-M002 | virtual析构() / cpp43–53 | P1 M002：成员/use-ref释放，graph仅观察 | Identity819–862、1219–1247异步关闭 | F074-M002 [x] |
| M01-F074-M003 | static HRESULT Create(UINT,CWmpClientSite**,CWmpStateEngine*) / cpp62–85 | P1 M003：成功转交引用，失败输出不预清 | Source12–29、Identity132–145 | F074-M003 [x] |
| M01-F074-M004 | HRESULT STDMETHODCALLTYPE QueryService(REFGUID,REFIID,void**) / cpp95–99 | P2 M004：忽略service GUID转QI | Identity899–912、1219–1247 | F074-M004 [x] |
| M01-F074-M005 | HRESULT STDMETHODCALLTYPE GetGraphCreationFlags(DWORD*) / cpp109–114 | P2 M005：OR保留旧位 | Sample292–317非WMP标志 | F074-M005 [x] |
| M01-F074-M006 | HRESULT STDMETHODCALLTYPE GraphCreationPostRender(IUnknown*) / cpp123–177 | P3独立段：清理路径后固定S_OK | Identity233–252、899–912、1219–1247；VideoOwner108–127；Sample315–352 | F074-M006 [x] |
| M01-F074-M007 | HRESULT STDMETHODCALLTYPE GraphCreationPreRender(IUnknown*,IUnknown*) / cpp187–231 | P4 M007：AddFilter成功后更新成员 | VideoOwner108–127；Sample292–366 | F074-M007 [x] |
| M01-F074-M008 | HRESULT HasMedia(IFilterGraph*,bool*,bool*) / cpp233–272 | P4 M008：初始化并聚合，部分失败继续 | Sample318–344；VideoOwner117–123；Identity233–252 | F074-M008 [x] |
| M01-F074-M009 | HRESULT FilterHasMedia(IBaseFilter*,bool*,bool*) / cpp274–322 | P5独立段：仅输出pin，累积结果 | Sample292–366；Identity233–252 | F074-M009 [x] |
| M01-F074-M010 | HRESULT PinHasMedia(IPin*,bool*,bool*) / cpp324–368 | P6独立段：全可枚举类型，Next终止归一成功 | Sample292–366；Identity233–252 | F074-M010 [x] |
| M01-F074-M011 | HRESULT STDMETHODCALLTYPE HrFindInterface(REFIID,void**) / cpp379–441 | P7独立段：子接口地址，外层QI承担AddRef/清输出 | Identity899–937、1219–1247 | F074-M011 [x] |
| M01-F074-M012 | HRESULT STDMETHODCALLTYPE GetContainer(LPOLECONTAINER FAR*) / cpp452–460 | P8 M012：E_NOTIMPL，不写输出 | Identity899–937、1219–1247 | F074-M012 [x] |
| M01-F074-M013 | HRESULT STDMETHODCALLTYPE GetMoniker(DWORD,DWORD,IMoniker**) / cpp467–476 | P8 M013：E_NOTIMPL，不写输出 | Identity899–912、1219–1247 | F074-M013 [x] |
| M01-F075-M001 | ULONG STDMETHODCALLTYPE AddRef(void) / h47；milcom.h54 | P9 M001：转InternalAddRef | Identity914–918、899–912、1219–1224、132–145 | F075-M001 [x] |
| M01-F075-M002 | ULONG STDMETHODCALLTYPE Release(void) / h47；milcom.h55 | P9 M002：转InternalRelease，归零删除 | Identity920–953、132–145 | F075-M002 [x] |
| M01-F075-M003 | HRESULT STDMETHODCALLTYPE QueryInterface(REFIID,void**) / h47；milcom.h56–57 | P9 M003：转InternalQueryInterface | Identity899–912、1219–1224 | F075-M003 [x] |
| M01-F075-M004 | HRESULT STDMETHODCALLTYPE OnShowWindow(BOOL) / h66；precomp.hpp65 | P10 M004：NOTIMPL实例，忽略fShow | Identity899–912、1219–1247 | F075-M004 [x] |
| M01-F075-M005 | HRESULT STDMETHODCALLTYPE RequestNewObjectLayout() / h67；precomp.hpp65 | P10 M005：诊断后若继续则E_NOTIMPL | Identity899–912、1219–1247 | F075-M005 [x] |
| M01-F075-M006 | HRESULT STDMETHODCALLTYPE SaveObject() / h68；precomp.hpp65 | P10 M006：无持久化/输出副作用 | Identity132–145、1219–1247 | F075-M006 [x] |
| M01-F075-M007 | HRESULT STDMETHODCALLTYPE ShowObject() / h69；precomp.hpp65 | P10 M007：非OnShowWindow，不显示对象 | Identity899–912、1219–1247 | F075-M007 [x] |
| M01-F075-M008 | inline分配operator new(size_t) / h36；MemUtils.h230 | P10 M008：WPFAllocClear | Identity132–145、920–953 | F075-M008 [x] |
| M01-F075-M009 | inline分配operator new[](size_t) / h36；MemUtils.h231 | P11 M009：数组分配后清零，cookie未证 | Identity132–145 | F075-M009 [x] |
| M01-F075-M010 | inline void __cdecl operator delete(void*) / h36；MemUtils.h232 | P11 M010：WPFFree实际释放 | Identity920–953、132–145 | F075-M010 [x] |
| M01-F075-M011 | inline void __cdecl operator delete[](void*) / h36；MemUtils.h233 | P11 M011：数组释放，非逐元素析构 | Identity132–145、920–953 | F075-M011 [x] |
| M01-F075-M012 | inline placement operator new(size_t,void*) / h36；MemUtils.h234 | P11 M012：memset已有pv后返回，不分配 | Identity132–145 | F075-M012 [x] |
| M01-F075-M013 | inline void __cdecl operator delete(void*,void*) / h36；MemUtils.h235 | P11 M013：释放首参数，非no-op | Identity139–145、920–953 | F075-M013 [x] |

反查P1–P8专属段共13键、P9–P11专属段共13键，各回到上表唯一owner和库存；支持上下文读取不另生成Reviewed。反查两页真实[x]共26，各有库存及独立段。仅在此已读文档集合内，D−报告专属键、报告专属键−D、D−真实Reviewed键、真实Reviewed键−D均为空。不是原/候选全域双向空差集。

## 声明、宏、配置与缺口登记

- D001前向声明CEvrFilterWrapper不计可执行定义；D002头文件13声明匹配F074的13定义。h参数pFilterGraph/ppv与定义参数名差异按类型/位置去重，不造重载。F075三个COM体、四NOTIMPL体、六分配体是本类宏实例13键；公共宏模板/基类实现仅支持，不向外部owner重复计数。显式inline0不代表宏体0；宏inline9、NOTIMPL4，cpp13，总26。
- S001–S003宏实例对应已有键；S004 PCH/tmh/MtExtern/MtDefine与pragma once仅支持；S005 SDK/SAL/调用约定/RIP/RRETURN/IFCOOM及DBG/PERFMETER配置、S006观察图地址与成员寿命、S007候选范围、S008包含/映射/验收均保留Pending / NeedsEvidence。default仅本地无#if；实际SDK/PCH/编译链接、生成实体及x86/x64 ABI适用域Unknown。
- Q01物理登记陈旧：[files-002](../../inventory/m01-av/files-002.md) F074/F075仍NE / 待分类/入口A / P / 待建，与现有方法账冲突。只登记，不据此回退或增加计数。
- Q02历史摘要陈旧：types-a07末段仍初始Reviewed220；库存第一页历史末段13/26、I010“下一取证”末段13/26均属历史，不覆盖各自当前26/26，更不覆盖M01索引1026/1026。规则页历史B014/B015入口亦不作当前调度；本轮只纠偏两个current导航，不全面改写历史。
- Q03 source文档定位质量：P9 Release引用站点析构cpp45–55，P10普通new上下文cpp73–85/构造21–35，与规范库存析构43–53、Create62–85、构造21–34存在行域偏移/切片边界不一致。独立段/键仍可归属，但精确行证据适用性Pending；登记后留后续授权取证，不回源码核实、不默改证据。
- 原→候选：26键均仅限定切片，MF媒体身份不等于WMP/OLE站点。外部宿主持有/回调线程与重入、失败输出、元数据部分成功、DeleteMediaType内部释放、数组cookie及placement缓冲区/匹配堆等沿I010仍NeedsEvidence。
- 候选→原：全候选域、CandidateOnly及替代责任未枚举，Pending / Unknown而非0。原E_NOTIMPL不是候选NotImplemented；结构、IID及分配器不同不是Confirmed缺陷。

## 有限交付、验证与续接

- [x] A07有限文档逐键及反向归属核账完成：26/26库存、26独立证据段、26真实Reviewed框；11报告已全文读。仅有限文档账，不认证source真实性、等价或配置闭包。
- [ ] A07完整支持/配置/候选双向覆盖验收：Pending / Unknown。
- [ ] R02完整批、M01及全13模块第二阶段父验收：未满足，不勾。

A07保持Reviewed26/known26，新增known0/Reviewed0；M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete；I010 NeedsEvidence、Confirmed0不变。Q01–Q03登记待处理，不阻塞A08有限文档核账，不为赶进度伪造完整验收。

用户最新要求：第二阶段尽快继续推进，发现问题登记留第三阶段修复；Balance/Rate核实或修复授权路线不得抢占当前任务。全13模块第二阶段全完且另获授权前Stage3GlobalLocked，不解锁、不修复。

本轮x86 managed、x64 managed、x86 native、x64 native全部NotRun（纯文档任务无需运行）；无源码读取/修改、构建/测试/发布、终端脚本、子委派或artifacts操作。

写后验证：本账72行原交付正文与R02计划全文已分段完整回读；索引新增当前节及两个current新增导航/历史分界完整回读，未改动的长篇历史未重新全文核验。核对26唯一键及owner、11报告链接、两页真实框、99有限累计、44未核组、各完整父门未勾与第三阶段锁一致；A08报告文件已列目录，I011路径已确认存在。此验证边界不冒称整个历史索引/current全文重新审计。

唯一下一由监督者另派R02/A08有限既有文档对账，本执行者不展开：F072 Wmp11ClientSite.cpp九显式键M001–M009，F073 Wmp11ClientSite.h十五宏实例键M001–M015，共24既有键（不是本轮已核24）。入口为methods-a08.md、methods-a08-002.md、types-a08.md及同名两页checklists；报告M01-A08-M001.md至M008.md、M009-M013.md、M014-M018.md、M019-M021.md、M022-M024.md，问题账M01-AV-I011.md。按各库存真实methodId核专属段与框，不将报告批号M019等错当F073 methodId；A07/A08共享宏模板只作支持去重，不合并类实例。交付reconciliation-r02-a08.md并同步本计划/唯一索引，仍不读源码或自行并行。
