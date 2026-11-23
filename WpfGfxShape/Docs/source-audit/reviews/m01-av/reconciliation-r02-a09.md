# M01 R02/A09 有限既有文档覆盖对账

[计划](../../plans/m01-av/stage2-reconciliation.md) · [唯一动态登记](index.md)

## 范围、规范键与来源

仅核既有文档，不读生产/测试源码或候选正文，不新增行为审查。owner=M01/A09；F015=`core/av/DummyPlayer.cpp`，F016=`core/av/DummyPlayer.h`；类型DummySurfaceRenderer，branch=default，实际配置Unknown。D={M01-F015-M001–M013}∪{M01-F016-M001–M009}，22唯一既有键。完整签名/SAL/调用约定以[显式库存](../../inventory/m01-av/methods-a09.md)、[宏库存](../../inventory/m01-av/methods-a09-002.md)为规范；下表缩写不替代签名。

已全文读取上述两页、[types](../../inventory/m01-av/types-a09.md)、[显式真实框](../../checklists/m01-av/methods-a09.md)、[宏真实框及支持门](../../checklists/m01-av/methods-a09-002.md)、[I012](../../issues/m01-av/M01-AV-I012.md)及以下16份报告，截断处已续读至末尾。适用[工作流](../../workflow/review-rules.md)、[框规则](../../checklists/rules.md)、[归属规则](../../inventory/ownership.md)。历史报告中的源码核读陈述仅为传承证据，本轮不复验原体。

P1–P13依次为[M001](M01-A09-M001.md)、[M002](M01-A09-M002.md)、[M003](M01-A09-M003.md)、[M004](M01-A09-M004.md)、[M005](M01-A09-M005.md)、[M006](M01-A09-M006.md)、[M007](M01-A09-M007.md)、[M008](M01-A09-M008.md)、[M009](M01-A09-M009.md)、[M010](M01-A09-M010.md)、[M011](M01-A09-M011.md)、[M012](M01-A09-M012.md)、[M013](M01-A09-M013.md)。P14=[F016 M001–M003](M01-A09-F016-M001-M003.md)，P15=[F016 M004–M006](M01-A09-F016-M004-M006.md)，P16=[F016 M007–M009](M01-A09-F016-M007-M009.md)。报告批号不是methodId；P14–P16每份三独立实体，不另造F015 M014等键。

## 逐键库存—独立段—真实Reviewed框核对

每行均实际找到唯一库存Reviewed、签名对应的报告专属段及真实签名[x]，并反查owner/位置。C简称Identity=Core/Av/IndependentMediaIdentity.cs、Sample=Core/Av/SystemVideoSample.cs、FrameOwner=Core/Av/IndependentVideoFrameOwner.cs、Slave=Core/Av/VideoSlave.cs、Composition=Core/Av/VideoComposition.cs、Hardware=Core/GeneratedHardwareVisualRenderer.cs、D3D=Core/Direct3D9SurfaceRenderTarget.cs；仅报告所列RelatedCandidate切片。

| methodId | 签名识别 / 定义或实例位置 | 报告独立段及source边界 | candidate边界 | 真实框 |
|---|---|---|---|---|
| M01-F015-M001 | static HRESULT Create(MediaInstance*,DummySurfaceRenderer**) / cpp29–61 | P1显写键/完整签名；仅既有摘要承接，失败输出/引用细节未证 | 无精确候选文件/行号；初始化失败/无样本/跳绘制摘要 | F015-M001 [x] |
| M01-F015-M002 | HRESULT STDMETHODCALLTYPE BeginComposition(CMilSlaveVideo*,BOOL,BOOL,LONGLONG*,BOOL*) / cpp66–93 | P2：空ready输出E_INVALIDARG；成功消费一次更新位，不改sample时间 | Slave132–176；Composition32–49；Identity98–130；Hardware187–207 | F015-M002 [x] |
| M01-F015-M003 | HRESULT STDMETHODCALLTYPE BeginRender(CD3DDeviceLevel1*,IWGXBitmapSource**) / cpp95–114 | P3：输出源并AddRef，忽略设备；关联黑像素CopyPixels | Sample22–84；Identity98–130；Hardware187–207；D3D3609–3680 | F015-M003 [x] |
| M01-F015-M004 | HRESULT STDMETHODCALLTYPE EndRender(void) / cpp116–122 | P4：仅S_OK，不释放输出引用 | Sample22–84；D3D3609–3680；Hardware187–207，调用方scope非dummy实现 | F015-M004 [x] |
| M01-F015-M005 | HRESULT STDMETHODCALLTYPE EndComposition(CMilSlaveVideo*) / cpp124–130 | P5：仅S_OK，忽略caller，不清ready/时间 | Slave178–195；Composition51–58；Sample22–84 | F015-M005 [x] |
| M01-F015-M006 | HRESULT STDMETHODCALLTYPE GetContentRect(MilPointAndSizeL*) / cpp132–153 | P6：原点0，最近成功尺寸；空地址失败不写输出 | D3D3682–3695浮点bounds；Hardware187–207；GeneratedVisualRenderer866–890 | F015-M006 [x] |
| M01-F015-M007 | HRESULT STDMETHODCALLTYPE GetContentRectF(MilPointAndSizeF*) / cpp155–177 | P7：UINT显式转float，空地址失败；最近成功尺寸 | D3D3682–3695；Identity98–130，无sample责任未证 | F015-M007 [x] |
| M01-F015-M008 | void STDMETHODCALLTYPE SetIDirect3DDevice9(IDirect3DDevice9*) / cpp179–188 | P8：确切no-op；h75–77 STDMETHOD_声明不造第二键 | Sample22–84外部renderer租约；名称无命中不证缺实现 | F015-M008 [x] |
| M01-F015-M009 | HRESULT STDMETHODCALLTYPE HrFindInterface(REFIID,void**) / cpp202–232 | P9：仅renderer IID，局部不AddRef；外层QI负责清零/加引用 | Identity898–933媒体身份，非已证renderer映射 | F015-M009 [x] |
| M01-F015-M010 | 构造(MediaInstance*) / cpp237–248 | P10：GetID，媒体AddRef，空源/尺寸0/ready=false；构造不建黑帧 | Identity11–55、90–150；Sample6–65 | F015-M010 [x] |
| M01-F015-M011 | 析构(void) / cpp250–257 | P11：先Release源再媒体，仅自身份额 | Sample6–84；Identity375–383、819–863、892–896、915–948，深层关闭未证 | F015-M011 [x] |
| M01-F015-M012 | HRESULT InitializeDummySource(UINT,UINT) / cpp259–285 | P12显写键：先分配，成功才换源/尺寸；NULL失败保留旧值 | FrameOwner1–89；Sample1–85；Identity98–150、898–948，解码帧非dummy证明 | F015-M012 [x] |
| M01-F015-M013 | void ForceFrameUpdate(UINT,UINT) / cpp287–305 | P13显写键：先ready=true，失败不回滚；固定AVMediaFailed/E_OUTOFMEMORY | 沿用P2/P12候选，未新核事件提交/消费闭包 | F015-M013 [x] |
| M01-F016-M001 | ULONG STDMETHODCALLTYPE AddRef(void) / h42；milcom.h54 | P14 M001：转InternalAddRef，基类初始0、原子递增 | Identity914–918注册表锁计数 | F016-M001 [x] |
| M01-F016-M002 | ULONG STDMETHODCALLTYPE Release(void) / h42；milcom.h55 | P14 M002：归零同步delete，析构释放自身份额 | Identity920–948异步退休，更深寿命未证 | F016-M002 [x] |
| M01-F016-M003 | HRESULT STDMETHODCALLTYPE QueryInterface(REFIID,void**) / h42；milcom.h56–57 | P14 M003：外层成功AddRef，失败清零；空输出E_INVALIDARG | Identity898–912媒体QI，不同身份/错误边界 | F016-M003 [x] |
| M01-F016-M004 | __allocator inline void* __cdecl operator new(size_t) / h33；MemUtils.h222 | P15 M004：WPFAlloc，非清零 | Identity132–145单身份槽分配/注册 | F016-M004 [x] |
| M01-F016-M005 | __allocator inline void* __cdecl operator new[](size_t) / h33；MemUtils.h223 | P15 M005：WPFAlloc，不提供cookie/元素构造证明 | Identity132–145不是数组入口证明 | F016-M005 [x] |
| M01-F016-M006 | inline void __cdecl operator delete(void*) / h33；MemUtils.h224 | P15 M006：WPFFree，非NULL真实释放，不调用析构 | Identity139–145、935–948仅身份槽释放 | F016-M006 [x] |
| M01-F016-M007 | inline void __cdecl operator delete[](void*) / h33；MemUtils.h225 | P16 M007：真实释放存储，cookie/元素析构属表达式责任 | Identity139–145、935–948非数组配对证明 | F016-M007 [x] |
| M01-F016-M008 | inline void* __cdecl operator new(size_t,void*) / h33；MemUtils.h226 | P16 M008：原样返回pv，不清零、不分配 | Identity132–145不接收caller存储 | F016-M008 [x] |
| M01-F016-M009 | inline void __cdecl operator delete(void*,void*) / h33；MemUtils.h227 | P16 M009：释放第一参数，忽略第二参数，非标准no-op | Identity139–145注册失败清理非外部placement配对证明 | F016-M009 [x] |

反查P1–P13各一专属签名段，P14–P16各三完整methodId专属段，共22；支持上下文不另生方法。显式13个及宏9个真实[x]逐一回到唯一库存与报告。仅此已读文档集合，D−报告专属签名键、报告专属签名键−D、D−真实Reviewed键、真实Reviewed键−D均为空。该空差集不证明source证据充分、配置或候选全域闭合；P1证据缺口保持Pending。

## 声明、宏、配置及问题登记（不修复）

- cpp13定义与h对应13声明逐签名去重；M013声明width/height与定义mediaWidth/mediaHeight只是参数名差异。h102–104 private拷贝构造、106–109 private赋值仅声明，本地无体，不造Reviewed；外部定义/引用支持闭包Unknown。MediaInstance/CDummySource与基类/接口依赖不是本组新增类型/方法。
- h42 DECLARE_COM_BASE三实例，h33 DECLARE_METERHEAP_ALLOC六实例，外部模板/基类只作支持转引，不重计。ALLOC不是A07/A08的CLEAR：本类placement new不清零；不同类实例不合并、不继承Reviewed。无NOTIMPL实例、无另写inline不等于宏体零。生成实体Unknown，不机械填0。
- S01–S05仍[ ]：PCH/include、DummyPlayer.tmh/WPP、Mt、TRACE/IFC/RRETURN、分配器DBG/PERFMETER、ProcessHeap绑定、实际props/targets/SDK/链接配置、消费者/线程/资源寿命及候选闭包未验收。types中的Debug/Release×arm64/Win32/x64只是历史配置读取；default不替代实际配置，arm64不变更本任务验收范围。
- Q01物理登记陈旧：[files-001](../../inventory/m01-av/files-001.md):26–27（本轮定向文本核实）F015/F016仍NE、待分类/入口A、P、待建，与已有方法/报告不同；留第三阶段处理，不改库存或计数。
- Q02历史摘要/当前尾文冲突：methods-a09.md:5仍写余9宏NotReviewed，:23及显式框:21仍写283/292、13/22、宏0/9；types:9仍“初始全部未审”，:13保留展开known292。宏库存:19和宏框:25已为22/22、292/292。I012:3/7已写宏9完成，:55却说以顶部及索引283/292为准且余9宏未审。以上为历史/续接质量残留，不采为当前调度；仅登记，不全面改写历史。
- Q03 P1证据等级不足：M01-A09-M001.md:7明确仅承接既有摘要、非重读源码；:13未提供可复核失败输出/HRESULT/清理及引用次数；:23候选无精确文件/行号。库存/真实[x]确实存在，但不认证它满足完整原体/候选取证门；最小后续证据是原失败输出/引用分支记录及适用候选精确锚点。本轮不重审、不撤销既有Reviewed，不要求修复。
- Q04显式methodId质量：P2–P11正文有完整签名/路径/行域，但未显写对应完整M01-F015-M002–M011字符串；按唯一owner/签名回连无缺键。P1/P12/P13及P14–P16有显式键。待后续统一处理，不把报告批号当methodId。
- 原→候选：22键仅报告限定切片；M001摘要不挂I012，不能虚构链接。I012覆盖F015 M002–M013及F016九实例，仍NeedsEvidence、Confirmed0、NotImplemented0。黑帧/无sample、最近成功尺寸/极值、ready失败保留/消费、sample时间、设备no-op适用性、renderer IID/QI错误输出、同步释放/异步退休、事件送达/错误消费、数组cookie及placement存储配对均待证；禁止fallback不免除对照，也不由此要求新增fallback。
- 候选→原：CandidateOnly、全候选域/责任owner与反向闭包未枚举，Pending / Unknown而非0。有限22/22不能推出完整分母或双向全覆盖。

## 有限交付、验证及唯一续接

- [x] A09有限既有文档逐键与反向归属核账：22库存Reviewed、16报告22独立段、22真实Reviewed框；仅文档对账，P1摘要缺口单列。
- [ ] A09完整支持/配置/候选双向覆盖验收：Pending / Unknown / NeedsEvidence，S01–S05不勾。
- [ ] R02完整批、M01及全13模块第二阶段父验收：未满足，不勾。

A09保持Reviewed22/known22；新增known0/Reviewed0，M01局部Reviewed1026/known1026不变，完整分母Unknown / MethodInventoryIncomplete。既有计划/索引登记八组123键，本轮不重复A07/A08调查；加22为九组145方法/配置键（59+14+26+24+22），51−9=42组未核。85物理文件不宣称全覆盖。Q01–Q04非阻塞，精确登记留第三阶段处理；有限账完成不是源码审查完成、R02整批验收或完整替换验收完成。

本账写后全文回读，并回读计划/索引全部本次改动及计划完整父门区，确认仅A09有限子门新增[x]；R01/R02完整父门、支持门、M01/全13模块父门未勾。x86 managed、x64 managed、x86 native、x64 native全部NotRun（纯文档无需跑）。无源码读取/修改、构建/测试/发布、终端脚本、委派、沙箱、artifacts整理或输出配置改动；不重复current导航纠偏。Balance/Rate不抢占，Stage3GlobalLocked至全部13模块第二阶段全完且另获授权，不解锁、不修复、不推等价或缺实现。

唯一下一为R02/A10有限既有文档对账，待监督者串行分派：CWmpPlayer，F078=`core/av/WmpPlayer.cpp` M001–M029，F079=`core/av/WmpPlayer.h` M001–M009，共38既有键。已核types和库存续页入口及实际文件名，尚未核A10全部报告/真实框。入口[inventory methods-a10.md](../../inventory/m01-av/methods-a10.md)、[002](../../inventory/m01-av/methods-a10-002.md)、[003](../../inventory/m01-av/methods-a10-003.md)、[types-a10](../../inventory/m01-av/types-a10.md)，checklists/m01-av同名三页；报告M01-A10-M001.md至M010.md、M011-M015.md、M016.md至M020.md、M021-M025.md、M026.md至M029.md、M030-M032.md、M033-M035.md、M036-M038.md。宏报告批号M030–M038须回连F079 M001–M009；问题I013关联入口在库存002已确认，内容未核。交付`reconciliation-r02-a10.md`，同步计划与本索引，不提前勾R02完整父门。
