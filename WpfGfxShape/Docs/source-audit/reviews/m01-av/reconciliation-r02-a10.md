# M01 R02/A10 有限既有文档覆盖对账

[计划](../../plans/m01-av/stage2-reconciliation.md) · [唯一动态登记](index.md)

## 范围与已读证据

仅核既有文档，不读原版/候选/测试源码，不新增行为审查。owner=M01/A10，类型CWmpPlayer；F078=`core/av/WmpPlayer.cpp`，F079=`core/av/WmpPlayer.h`，branch=default，实际配置Unknown。D={M01-F078-M001–M029}∪{M01-F079-M001–M009}，38唯一既有键。完整签名/SAL/调用约定以三页库存为规范，下表仅作签名识别，不替代完整签名。

已全文读取[工作流](../../workflow/review-rules.md)、[框规则](../../checklists/rules.md)、[归属规则](../../inventory/ownership.md)、[A09交付账](reconciliation-r02-a09.md)，并读取计划/唯一索引当前登记及父门；未重复调查A07/A08。A10已全文读取库存[首页](../../inventory/m01-av/methods-a10.md)、[002](../../inventory/m01-av/methods-a10-002.md)、[003](../../inventory/m01-av/methods-a10-003.md)、[types](../../inventory/m01-av/types-a10.md)，真实框[首页](../../checklists/m01-av/methods-a10.md)、[002](../../checklists/m01-av/methods-a10-002.md)、[003](../../checklists/m01-av/methods-a10-003.md)，[I013](../../issues/m01-av/M01-AV-I013.md)全159行及以下24份报告；截断尾部均续读。物理登记只定向读取files-002:38–46。报告内历史源码“实读”是传承证据，本轮不复验原体或候选。

P1–P10依次为[M001](M01-A10-M001.md)、[M002](M01-A10-M002.md)、[M003](M01-A10-M003.md)、[M004](M01-A10-M004.md)、[M005](M01-A10-M005.md)、[M006](M01-A10-M006.md)、[M007](M01-A10-M007.md)、[M008](M01-A10-M008.md)、[M009](M01-A10-M009.md)、[M010](M01-A10-M010.md)。P11=[M011–M015](M01-A10-M011-M015.md)五独立段；P12–P16依次为[M016](M01-A10-M016.md)、[M017](M01-A10-M017.md)、[M018](M01-A10-M018.md)、[M019](M01-A10-M019.md)、[M020](M01-A10-M020.md)。P17=[M021–M025](M01-A10-M021-M025.md)五独立段；P18–P21依次为[M026](M01-A10-M026.md)、[M027](M01-A10-M027.md)、[M028](M01-A10-M028.md)、[M029](M01-A10-M029.md)。P22=[M030–M032](M01-A10-M030-M032.md)、P23=[M033–M035](M01-A10-M033-M035.md)、P24=[M036–M038](M01-A10-M036-M038.md)，各三独立段。报告M030–M038是批内序号，对应F079 M001–M009，不是F078 M030等新键。

## 逐键库存—独立报告段—真实Reviewed框

每行均核到唯一库存Reviewed、同owner/完整签名报告专属段及同键真实[x]，并由段/框反查库存。C简称Identity=`Core/Av/IndependentMediaIdentity.cs`，其余候选路径以各报告为准；全部仅RelatedCandidate / mapping及finding NeedsEvidence（I013）。cpp区间为报告完整体或所列读取区间，不混同精确token边界。

| methodId | CWmpPlayer签名识别 / source位置 | 报告专属段/source边界 | candidate限定边界 | 真实框 |
|---|---|---|---|---|
| M01-F078-M001 | 构造(MediaInstance*) / cpp22–36 | P1：初始ID、引用持有，非启动线程 | Identity19–55、86–94、132–145；SystemMediaSource1–29 | 首页 M001 [x] |
| M01-F078-M002 | 析构() / cpp45–57 | P2：shutdown断言，三接口及URL释放 | Identity819–863、892–896、920–948异步退役 | 首页 M002 [x] |
| M01-F078-M003 | static HRESULT STDMETHODCALLTYPE Create(MediaInstance*,bool,CWmpPlayer**) / cpp66–97 | P3：成功才写输出，失败Release临时对象 | MediaExports11–23；SystemMediaSource10–29；Identity20、57–75、132–145 | 首页 M003 [x] |
| M01-F078-M004 | HRESULT Init(bool) / cpp99–133 | P4：SharedState初始化、engine/update转交 | SystemMediaSource10–29；Identity11–75、89–94、132–145 | 首页 M004 [x] |
| M01-F078-M005 | HRESULT STDMETHODCALLTYPE Open(LPCWSTR) / 库存144–188；P5含签名134–188 | P5：同串短路、NULL与空串、失败不回滚 | Identity147–219、950–956 | 首页 M005 [x] |
| M01-F078-M006 | HRESULT STDMETHODCALLTYPE Stop() / cpp198–219 | P6：目标Stop后AddItem，非执行完成 | Identity971–976、761–817 | 首页 M006 [x] |
| M01-F078-M007 | HRESULT STDMETHODCALLTYPE Close() / cpp229–260 | P7：清缓存/URL后提交，非Shutdown | Identity957–960、819–863 | 首页 M007 [x] |
| M01-F078-M008 | HRESULT STDMETHODCALLTYPE SetRate(double) / cpp269–293 | P8：零暂停、非零目标，局部helper边界 | Identity977–982、491–557 | 首页 M008 [x] |
| M01-F078-M009 | HRESULT STDMETHODCALLTYPE GetNaturalHeight(UINT*) / cpp303–320 | P9：共享缓存读，无本层null门 | Identity1179–1196、1051–1053、1093 | 首页 M009 [x] |
| M01-F078-M010 | HRESULT STDMETHODCALLTYPE GetNaturalWidth(UINT*) / cpp329–346 | P10：独立缓存读，非成对快照 | Identity1181–1196、1051–1053、1093 | 首页 M010 [x] |
| M01-F078-M011 | HRESULT STDMETHODCALLTYPE SetVolume(double) / cpp357–390 | P11 M011：先转换/后校验、目标锁与提交分离 | Identity984–1008、467–489；WasapiSharedOutput185–192 | 首页 M011 [x] |
| M01-F078-M012 | HRESULT STDMETHODCALLTYPE SetBalance(double) / cpp400–434 | P11 M012：提交前整数转换，非对称舍入 | Identity986–1008、467–489；WasapiSharedOutput50–67、185–190 | 首页 M012 [x] |
| M01-F078-M013 | HRESULT STDMETHODCALLTYPE SetIsScrubbingEnabled(bool) / cpp436–458 | P11 M013：目标bool后提交 | Identity1009–1024、800–814 | 首页 M013 [x] |
| M01-F078-M014 | HRESULT STDMETHODCALLTYPE GetMediaLength(LONGLONG*) / cpp467–487 | P11 M014：锁内长度缓存/S_OK | Identity1197–1218、1059–1080 | 首页 M014 [x] |
| M01-F078-M015 | HRESULT STDMETHODCALLTYPE SetPosition(LONGLONG) / cpp498–528 | P11 M015：ticks转秒，临时位置/目标先发布 | Identity965–970、761–817、1055–1057 | 首页 M015 [x] |
| M01-F078-M016 | HRESULT STDMETHODCALLTYPE GetPosition(LONGLONG*) / 库存532–575；完整体539–571 | P12：10ms刷新、超时缓存，失败不写输出 | Identity1022–1043、slot6:1226 | 002 M016 [x] |
| M01-F078-M017 | HRESULT STDMETHODCALLTYPE GetSurfaceRenderer(IAVSurfaceRenderer**) / 库存576–590；完整体578–585 | P13：engine/presenter透传、dummy及输出初值风险 | VideoSlave12–18仅provider合同，197–209资源getter实现 | 002 M017 [x] |
| M01-F078-M018 | HRESULT STDMETHODCALLTYPE RegisterResource(CMilSlaveVideo*) / 库存591–610；完整体596–609 | P14：notifier重复接纳；本层无null门 | CompositionNotifier22–46；VideoSlave12–18仅声明 | 002 M018 [x] |
| M01-F078-M019 | HRESULT STDMETHODCALLTYPE UnregisterResource(CMilSlaveVideo*) / 库存611–632；完整体620–631 | P15：void转发后S_OK，非回调排空 | CompositionNotifier48–85；VideoSlave12–18仅声明 | 002 M019 [x] |
| M01-F078-M020 | HRESULT STDMETHODCALLTYPE IsBuffering(bool*) / 库存633–657；完整体640–657 | P16：共享bool缓存/S_OK | Identity1135–1143、1128–1133、slot12；MediaExports52–53、90 | 002 M020 [x] |
| M01-F078-M021 | HRESULT STDMETHODCALLTYPE CanPause(bool*) / cpp664–686 | P17 M021：CHECKPTRARG及能力缓存 | Identity1078–1093、1051–1053、1236；MediaExports55–56、90 | 002 M021 [x] |
| M01-F078-M022 | HRESULT STDMETHODCALLTYPE GetDownloadProgress(double*) / cpp693–723 | P17 M022：10ms刷新/下载超时缓存 | Identity1111–1133、1237；MediaExports58–59、91 | 002 M022 [x] |
| M01-F078-M023 | HRESULT STDMETHODCALLTYPE GetBufferingProgress(double*) / cpp730–761 | P17 M023：独立buffering缓存/超时回退 | Identity1111–1133、1237与下载共入口；MediaExports61–62、91 | 002 M023 [x] |
| M01-F078-M024 | HRESULT STDMETHODCALLTYPE HasVideo(bool*) / cpp770–793 | P17 M024：读缓存，不采用always true注释 | Identity1095–1110、1238；MediaExports64–65、90 | 002 M024 [x] |
| M01-F078-M025 | HRESULT STDMETHODCALLTYPE HasAudio(bool*) / cpp802–824 | P17 M025：独立音频存在缓存 | Identity1145–1178、1235；MediaExports67–68、90 | 002 M025 [x] |
| M01-F078-M026 | HRESULT STDMETHODCALLTYPE NeedUIFrameUpdate() / 库存825–853；完整体833–849 | P18：共享notifier请求/直接消费边 | Identity599–612、583–597、1242；CompositionNotifier64–85、101–107非已证接线 | 002 M026 [x] |
| M01-F078-M027 | HRESULT STDMETHODCALLTYPE Shutdown() / 库存854–900；完整体860–895 | P19：先置标志、同步代理等待、保留engine | Identity957–960、819–863入口不等聚合任务 | 002 M027 [x] |
| M01-F078-M028 | HRESULT STDMETHODCALLTYPE ProcessExitHandler() / 库存901–924；完整体905–918 | P20：事件代理Shutdown，不是播放器Shutdown | Identity961–962、865–890；MediaEventProxy73–147；EventProxy145–175 | 002 M028 [x] |
| M01-F078-M029 | HRESULT STDMETHODCALLTYPE HrFindInterface(REFIID,void**) / 库存925–967；完整体928–965 | P21：两个独立if；基类公开QI失败清输出 | Identity898–912、14–18、1219–1246 | 002 M029 [x] |
| M01-F079-M001 | ULONG STDMETHODCALLTYPE AddRef(void) / h46；milcom.h54 | P22 M030 / F079-M001：InternalAddRef | Identity914–918、slot1 | 003 M001 [x] |
| M01-F079-M002 | ULONG STDMETHODCALLTYPE Release(void) / h46；milcom.h55 | P22 M031 / F079-M002：归零同步delete | Identity920–948、slot2异步回收 | 003 M002 [x] |
| M01-F079-M003 | HRESULT STDMETHODCALLTYPE QueryInterface(REFIID,void**) / h46；milcom.h56–57 | P22 M032 / F079-M003：基类及派生查找、成功AddRef | Identity898–912、slot0 | 003 M003 [x] |
| M01-F079-M004 | __allocator inline void* __cdecl operator new(size_t) / h35；MemUtils.h230 | P23 M033 / F079-M004：WPFAllocClear，非ALLOC | Identity132–145单身份存储 | 003 M004 [x] |
| M01-F079-M005 | __allocator inline void* __cdecl operator new[](size_t) / h35；MemUtils.h231 | P23 M034 / F079-M005：清零原始存储，非数组构造协议 | Identity132–145、920–948无数组配对证明 | 003 M005 [x] |
| M01-F079-M006 | inline void __cdecl operator delete(void*) / h35；MemUtils.h232 | P23 M035 / F079-M006：WPFFree，不自行析构 | Identity139–144、920–948 | 003 M006 [x] |
| M01-F079-M007 | inline void __cdecl operator delete[](void*) / h35；MemUtils.h233 | P24 M036 / F079-M007：释放存储，cookie/元素析构另证 | Identity132–145、920–948仅单身份 | 003 M007 [x] |
| M01-F079-M008 | inline void* __cdecl operator new(size_t,void*) / h35；MemUtils.h234 | P24 M037 / F079-M008：memset(pv,0,cb)，非原样返回 | Identity132–145未接收外部pv/cb | 003 M008 [x] |
| M01-F079-M009 | inline void __cdecl operator delete(void*,void*) / h35；MemUtils.h235 | P24 M038 / F079-M009：释放第一参数，非no-op | Identity139–144注册失败回收非外部placement失败配对 | 003 M009 [x] |

反查P1–P10十段、P11五段、P12–P16五段、P17五段、P18–P21四段、P22–P24九段，共24报告38独立段，均显写完整methodId并有完整签名。三页真实框15+14+9=38，每框对应唯一库存行。仅此已读集合：D−报告键、报告键−D、D−Reviewed框键、Reviewed框键−D均为空；未发现有限集合内重复键或孤立段/框。空差集只表示文档键可回连，不认证原体/候选取证充分，更不是实际配置或全域闭包。

## 声明、支持、配置与质量登记（不修复）

- types:7记29显式定义及h配对声明，只计F078一次；h无额外仅声明未配对显式成员、无手写inline，UpdateState前置声明/依赖类型不造定义键。签名参数名dRate/dblRate差异不造重载。上述仅传承既有文档分类，未从源码重新枚举。
- h46 DECLARE_COM_BASE三实例、h35 DECLARE_METERHEAP_CLEAR六实例归F079；模板本身/CMILCOMBase及其他类实例不重计，也不从A07/A08继承Reviewed。CLEAR非A09 ALLOC；placement清零与失败delete真实释放分别记录，宏存在不等于实际数组/placement调用可达。
- S01–S05及A10父组真实[ ]保留：WmpPlayer.tmh/WPP、TRACE/Mt、PCH/SDK/ABI/IFC及实际编译链接、SharedState/基类/engine/update/MediaInstance寿命、CandidateOnly及问题验收未闭合。无本地显式#if只是default已知集合，宏展开/生成实体/实际配置Unknown，不填0。
- Q01物理登记陈旧：[files-002](../../inventory/m01-av/files-002.md):42–43 F078/F079仍NE、待分类/入口A、P、待建，与已有38库存/报告不一致。仅登记留第三阶段，不改文件库存或分母。
- Q02历史状态冲突：methods-a10.md:4–5仍有“初始NotReviewed/其余23项尚未定向定位”；methods-a10-002.md:4与真实框002:21仍29/38、余9宏NotReviewed；首页真实框:4仍15/38、余23。types:13是初始38未审及292→330；宏页及宏框已有38/38。I013:51记录38/38，:155却“仅上述M001–M010”，:159仍302/330、10/38、下一M011未审；顶部B03历史累计377亦非当前模块累计。以实际逐行库存/框及唯一索引为准，不将旧尾文调度或降级Reviewed；留第三阶段统一处理。
- Q03支持证据行域冲突：P12 M016将UpdateState.cpp:218–297记为完整UpdateTransientsSync，P17 M022/M023同签名记218–289完整体。owner/方法键不冲突，但支持完整体终点无法仅凭文档确定。最小后续证据为同revision精确签名/起止及票据/等待分支锚点；本轮不读源码判哪项正确。
- Q04定位精度待补：库存首页M005为cpp144–188，P5明确完整声明及体134–188；不同读取口径可回连同签名，但库存未像002页解释“读取区间”。不推缺定义；后续核统一revision下签名/体起止标识。其余002页宽区间与报告精确体已明确区分，不误报为缺键。

上述Q01–Q04非阻塞、只登记，不修改既有报告/问题单/真实框，不撤销或新增Reviewed，不声称修复完成。

## 双向Pending与交付门

原→候选38键均仅报告限定RelatedCandidate切片。构造/工厂层级与canOpen策略、失败输出/引用、六项缓存清除/发布、目标提交与执行时点、10ms刷新、renderer/provider接线、注册/在途回调、UI请求消费、同步关闭/异步退役、退出屏障、QI身份/ABI、数组及外部placement所有权分别沿报告和I013保持NeedsEvidence。P13–P15的provider声明不是实现；未定位同合同不推缺实现。Balance/Rate仅核既有报告键及边界，不继续实质核实或修复授权路线。

候选→原：CandidateOnly、全候选域和责任owner/反向闭包未枚举，Pending / Unknown而非0。I013保留NeedsEvidence、验收待证、Confirmed0、NotImplemented0；登记风险不等于已完成静态穷尽或问题验收。

- [x] A10有限既有文档逐键及反向归属核账：38库存Reviewed、24报告38独立段、38真实Reviewed[x]。
- [ ] A10完整支持/配置/候选双向覆盖及问题验收：Pending / Unknown / NeedsEvidence，S01–S05不勾。
- [ ] R02完整批验收及整批stage2-reconciliation-r02.md：尚未交付，不因五项有限账完成勾父门。
- [ ] R01完整父门、M01及全13模块第二阶段父验收：未满足，不勾。

A10保持Reviewed38/known38；本轮新增known0/Reviewed0，M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。既有九组145键加38=十组183方法/配置键（59+14+26+24+22+38），51−10=41组有限对账未核；85物理文件不宣称全覆盖。R02五组有限账合计124键，不等于R02完整验收。

本账写后分段全文回读，回读计划/索引全部本次变更及计划完整父门区；仅A10有限子门新增[x]，其他完整门不勾。x86 managed、x64 managed、x86 native、x64 native全部NotRun（纯文档无需运行）。无源码读取/修改、终端脚本、构建/测试/发布、委派、沙箱、artifacts整理、输出配置改动或current导航重复。Stage3GlobalLocked至全部13模块第二阶段全完且另获授权，不解锁、不修复、不推等价或缺实现。

## 唯一下一有限组（仅入口已核，未开展对账）

R03/B01：F045=`core/av/playerstate.cpp` M001–M012，共12既有定义键（含自由比较/字符串函数）；F046=`core/av/playerstate.h`配对声明及支持分类，不新增定义。入口库存[methods-b01.md](../../inventory/m01-av/methods-b01.md)、[methods-b01-002.md](../../inventory/m01-av/methods-b01-002.md)、[types-b01.md](../../inventory/m01-av/types-b01.md)，checklists/m01-av同名两方法页。现有报告文件已核名：M01-B01-M001.md至M007.md及M01-B01-M008-M012.md，共8份、预期12独立段；本轮未读这些报告或真实框内容，不能算已核。F047 playerstate.inl七inline归B02，不并入B01；F046两个private复制/赋值仅声明、配置/消费者支持单列。待监督者串行分派，交付reconciliation-r03-b01.md并同步计划/唯一索引；不重新展开源码或重复原有审查，不提前勾R03完整父门。
