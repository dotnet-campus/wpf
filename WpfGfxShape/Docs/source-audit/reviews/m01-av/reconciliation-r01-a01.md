# M01 R01 / A01 既有文档覆盖对账

## 范围与结论

仅A01：M01-F001 `core/av/activate.cpp`、M01-F002 `core/av/activate.h`，物理owner=M01。此次只读既有文档，不读取原源码或候选正文，不委派、不执行终端/脚本/构建/测试/程序，不修复。前调用Function failed不作交付依据；本页为本次实际落盘的有限19方法对账记录。

- [x] A01既有19方法的库存、报告存在性及正文证据边界、实际Reviewed框双向对账完成；另核4个声明分类框。此框只表示有限文档账完成。
- [ ] A01完整覆盖/支持/配置/候选双向验收：Pending / NeedsEvidence。
- [ ] R01父项：A02–A05本次未核，不勾。

A01仍为Reviewed19/known19；本次新增known=0、定义Reviewed=0；M01 Reviewed1026/known1026不变，不把四声明计入方法数。完整分母Unknown / MethodInventoryIncomplete。全部方法仍SourceLocated / UnmappedNeedsEvidence / Reviewed，I006 NeedsEvidence；不是Equivalent、Passed、Confirmed或NotImplemented。x86/x64/托管NotRun。全部13模块第二阶段完成且另获授权前Stage3GlobalLocked，不修复。

## 已读依据与键

- [计划](../../plans/m01-av/stage2-reconciliation.md)、[组/fileId归属](../../plans/m01-av/queue-a.md)、[物理库存](../../inventory/m01-av/files-001.md):12–13。
- [类型与支持库存](../../inventory/m01-av/types-a01.md):1–41；[唯一方法库存](../../inventory/m01-av/methods-a01.md):1–32，19行；[真实方法/支持框](../../checklists/m01-av/methods-a01.md):1–44，19方法[x]+4分类[x]，四支持/父门均[ ]。
- [当前report索引](index.md):1–13明确M01 1026/1026及对账边界；不采用类型/方法页166/193或早期报告的历史累计和历史下一项作当前计数/调度。
- 下表所链14份方法报告及[声明支持报告](a01-declaration-support.md)均已阅读全文。报告称“已读源码”的内容属于既有报告的证据陈述，本次不重新认证源码、候选正文、revision或实际编译配置。

下表I=唯一方法库存，K=真实签名框；“一致”逐行表示I存在且唯一、review=Reviewed，K同完整签名为[x]且链接同报告，报告有本ID专属段及source/candidate边界。F001定义owner为cpp；其h匹配声明不另计。F001条件D=报告/库存记本体无显式条件分支，不是预处理配置闭包已证。F002 owner为activate.h:78宏实例；真实模板定义MemUtils.h:229–235，不能另造共享owner或追加6个方法。所有签名如下。

## 19方法证据对账表

候选路径无特别标注均指报告中的 `Core/Av/IndependentMediaIdentity.cs`；相关上下文不等于逐方法映射。

| methodId / 完整签名 | 定义、声明、条件/owner | 已存在且已读报告及source边界 | 报告candidate边界与仍缺证据 | I / K双向核对 |
|---|---|---|---|---|
| M01-F001-M001 `MFLockWrapper::MFLockWrapper(void)` | cpp28–39；h30–32；D/F001 | [M001–002](M01-A01-M001-002.md) M001段；完整体及Locks.h52–79、attributesbase.h构造/锁上下文 | SystemMediaModule.cs1–2占位；Identity9–19锁字段、Sample34–66启动仅相关；缓存锁HRESULT/构造失败发布对应Pending | 一致：I Reviewed；K[x]；同报告M001段 |
| M01-F001-M002 `MFLockWrapper::~MFLockWrapper(void)` | cpp41–46；h34–36；D/F001 | [M001–002](M01-A01-M001-002.md) M002段；完整空体及基类DeInit/属性销毁顺序，非无实现 | 同首段有限入口；Sample127–149关闭不是锁析构；静默销毁/候选析构Pending | 一致：I Reviewed；K[x]；同报告M002段，不重计整页 |
| M01-F001-M003 `HRESULT MFLockWrapper::Init(void) const` | cpp48–55；h38–41；D/F001 | [M003](M01-A01-M003.md)；完整缓存返回及构造/工厂必要上下文 | 占位1–2、Identity9–19及Core/Av有限名称搜索；非延迟初始化映射，成功/失败传播Pending | 一致：I Reviewed；K[x]；报告专属ID |
| M01-F001-M004 `void MFLockWrapper::Lock(void)` | cpp57–72；h43–46；D/F001 | [M004](M01-A01-M004.md)；完整体、Locks.h90–94、属性锁委派/发布门 | Identity65–75 AttachEvents及占位，仅相关托管lock；失败缓存跳过/构造期调用对应Pending | 一致：I Reviewed；K[x]；报告专属ID |
| M01-F001-M005 `void MFLockWrapper::Unlock(void)` | cpp74–84；h48–51；D/F001 | [M005](M01-A01-M005.md)；完整体、Locks.h102–106、包装配对上下文 | Identity65–75及占位，不是外部LockStore配对证明；线程归属/配对Pending | 一致：I Reviewed；K[x]；报告专属ID |
| M01-F001-M006 `static HRESULT MFActivate::Create(__in UINT uiID, __in CWmpStateEngine *pWmpStateEngine, __deref_out MFActivateObj **ppMFActivateObj)` | cpp99–130；h80–86；D/F001 | [M006](M01-A01-M006.md)独占页；完整工厂、milav.inl初始引用与Release上下文；失败不保证清空输出 | Identity132–145构造/Create及占位，无HRESULT/out/引擎/锁检查映射；输出契约、初始引用和失败释放Pending | 一致：I Reviewed；K[x]；复杂方法独立报告 |
| M01-F001-M007 `HRESULT STDMETHODCALLTYPE MFActivate::DetachObject(void)` | cpp142–161；h88–89；D/F001 | [M007](M01-A01-M007.md)；完整体、UtilMisc/Locks支持；仅移出缓存后锁外Release | Identity9–56、819–863 BeginClose及占位；不是presenter分离入口；重激活、外部引用/重入Pending | 一致：I Reviewed；K[x]；报告专属ID |
| M01-F001-M008 `HRESULT STDMETHODCALLTYPE MFActivate::ShutdownObject(void)` | cpp172–196；h91–92；D/F001 | [M008](M01-A01-M008.md)；完整体和锁/释放支持，先引擎后presenter，非等待外部退役 | Identity819–863异步BeginClose仅相关；两COM引用身份、在途QI、重复关闭/异步完成Pending | 一致：I Reviewed；K[x]；报告专属ID |
| M01-F001-M009 `HRESULT STDMETHODCALLTYPE MFActivate::ActivateObject(__in REFIID riid, __deref_out void **ppv)` | cpp207–248；h94–97；D/F001 | [M009](M01-A01-M009.md)独占页；完整体、NewPresenter1128–1150、COM QI132–165上下文；未闭合presenter类型/ABI | Identity132–145、898–912 Query、819–863 BeginClose仅相关；惰性缓存、真实返回IID/输出/并发关闭双向映射Pending | 一致：I Reviewed；K[x]；复杂方法独立报告 |
| M01-F001-M010 `void * MFActivate::GetInterface(__in REFIID riid)` | cpp263–283；h101–104；D/F001 | [M010](M01-A01-M010.md)；完整三接口钩子、公共QI/引用上下文；借用地址非外部QI | Identity898–912、9–20两IID Query仅相关；三接口/规范IUnknown/ABI与关闭后查询Pending | 一致：I Reviewed；K[x]；报告专属ID |
| M01-F001-M011 `MFActivate::MFActivate(__in UINT uiID, __in CWmpStateEngine *pWmpStateEngine)` | cpp286–297；h106–109；D/F001 | [M011](M01-A01-M011.md)；完整体、引擎SetInterface与基类构造上下文；不代表Init成功 | Identity9–55、132–145构造/Create仅相关；uiID、引擎引用、NULL/重入与失败对应Pending | 一致：I Reviewed；K[x]；报告专属ID |
| M01-F001-M012 `MFActivate::~MFActivate(void)` | cpp299–308；h111–113；D/F001 | [M012](M01-A01-M012.md)；完整体及释放/基类析构顺序；Release返回后才置NULL | Identity914–948 Release/FreeIdentityAsync、819–863及892–896关闭仅相关；两引用及同步析构/异步退役映射Pending | 一致：I Reviewed；K[x]；报告专属ID |
| M01-F001-M013 `HRESULT MFActivate::Init(void)` | cpp324–342（报告读取310–344）；h129–132；D/F001 | [M013](M01-A01-M013.md)；完整体、instrumentationapi.h IFC/RRETURN及锁/工厂上下文；非预创建presenter | Identity9–55、132–145仅相关；缓存HRESULT、失败传播与异常边界、重复检查及发布/销毁Pending | 一致：I Reviewed；K[x]；报告专属ID |
| M01-F002-M001 `__allocator inline __bcount(cb) void * __cdecl MFActivate::operator new(size_t cb)` | h78实例；MemUtils.h230；宏/F002 | [F002 M001–003](M01-A01-F002-M001-003.md) M001段；完整宏体与inl/cxx清零链，PERFMETER分支上下文不等于实际配置已证 | Identity132–145；ReaderCallback36–43分配仅相关；真实对象大小/对齐/清零及OOMPending | 一致：I Reviewed；K[x]；专属M001段 |
| M01-F002-M002 `__allocator inline __bcount(cb) void * __cdecl MFActivate::operator new[](size_t cb)` | h78实例；MemUtils.h231；宏/F002 | [F002 M001–003](M01-A01-F002-M001-003.md) M002段；完整宏体及分配链；cb非已证纯元素总大小 | 同页单身份/回调分配；无数组cookie、逐元素生命周期映射；数组调用/ABIPending | 一致：I Reviewed；K[x]；专属M002段 |
| M01-F002-M003 `inline void __cdecl MFActivate::operator delete(void * pv)` | h78实例；MemUtils.h232；宏/F002 | [F002 M001–003](M01-A01-F002-M001-003.md) M003段；完整宏体、Heap::Free295–306；非空delete | Identity920–948、ReaderCallback77–81释放仅相关；同堆配对、析构/静默及异常清理Pending | 一致：I Reviewed；K[x]；专属M003段 |
| M01-F002-M004 `inline void __cdecl MFActivate::operator delete[](void * pv)` | h78实例；MemUtils.h233；宏/F002 | [F002 M004–006](M01-A01-F002-M004-006.md) M004段；完整宏体和Free链；包装不逐元素析构/识别cookie | Identity132–145、920–948及ReaderCallback36–43、77–81；单身份非数组，数组ABI/配对Pending | 一致：I Reviewed；K[x]；专属M004段 |
| M01-F002-M005 `inline __bcount(cb) void * __cdecl MFActivate::operator new(size_t cb, __bcount(cb) void * pv)` | h78实例；MemUtils.h234；宏/F002 | [F002 M004–006](M01-A01-F002-M004-006.md) M005段；完整体为memset清零并返回pv，不是ALLOC宏的no-op | Identity132–145与ReaderCallback36–43为新分配，非供给存储placement；实际调用、容量/对齐/异常Pending | 一致：I Reviewed；K[x]；专属M005段 |
| M01-F002-M006 `inline void __cdecl MFActivate::operator delete(void * pv, void *)` | h78实例；MemUtils.h235；宏/F002 | [F002 M004–006](M01-A01-F002-M004-006.md) M006段；完整宏体WPFFree，非标准placement no-op；实际异常选择未证 | Identity139–145、920–948及ReaderCallback77–81仅相关；placement异常重载选择、存储来源/单次释放Pending | 一致：I Reviewed；K[x]；专属M006段 |

## 4项仅声明支持分类（不计19方法）

四行共用[支持报告](a01-declaration-support.md):7–17和[真实分类框](../../checklists/m01-av/methods-a01.md):30–35，均已核报告存在及逐项段、类型库存声明和框签名一致。

| 支持ID / 完整声明 | 位置/owner | 报告性质、实际分类框及边界 |
|---|---|---|
| M01-F002-D001 `MFLockWrapper::MFLockWrapper(__in const MFLockWrapper &)` | h58–60 / F002 | private非纯虚禁拷贝；DeclarationOnly / NonCopyableSupport；[x]仅声明分类。默认构造不当成此重载定义 |
| M01-F002-D002 `MFLockWrapper & MFLockWrapper::operator=(__in const MFLockWrapper &)` | h62–65 / F002 | private非纯虚禁赋值；同分类；[x]仅声明分类。参数/限定operator搜索未定位对应体不是全配置无定义证明 |
| M01-F002-D003 `MFActivate::MFActivate(__in const MFActivate &)` | h120–122 / F002 | private非纯虚禁拷贝；同分类；[x]仅声明分类。UINT/引擎构造不作本项定义 |
| M01-F002-D004 `MFActivate & MFActivate::operator=(__in const MFActivate &)` | h124–127 / F002 | private非纯虚禁赋值；同分类；[x]仅声明分类。无可见对应体不推NotImplemented |

既有报告说明全树名称和src参数/限定operator搜索边界，并承认单文件展示截断与外部生成/配置未证；本次不重新搜索源码。四项只可列“分类账完成”，不赋予定义Reviewed，不增加known，不证明消费者/实现owner/配置闭包，不由19个方法[x]推出四支持门验收通过。

## 集合差集、漏重与反查

令I为methods-a01的19唯一methodId，R为14份方法报告的专属方法段ID，K为真实19个方法[x]的ID。已逐行核得：

- I=R=K={M01-F001-M001…M013，M01-F002-M001…M006}；I−R、R−I、I−K、K−I均为空集，仅限上述文档定义集合。
- 反向逐报告：M001–002页对应2段；M003至M013各1段共11页；两个F002页各3段。14份报告共19段，均有真实键和owner。构造/工厂/兄弟、共享锁/COM模板、候选仅上下文，不据其提及追加已审项。
- 反向逐[x]：19方法框均有库存行和同一报告对应段，无悬空方法框；4声明分类框均有类型库存与支持报告对应行，不混入K。该限定集合内漏链/重复方法键未发现，非全源码遗漏数为0。
- F001的13声明不重计；F002六个实例方法保留F002 owner，MemUtils共享宏模板不再计六次；前向声明T003、别名T004不新增手写方法。继承/生成/跨组全部去重闭包仍Pending，不能以此推出全模块无漏重。
- 物理库存files-001的F001/F002仍为NE、方法枚举P、方法页“待建”，与已存在的types/methods/真实框登记不一致。fileId/路径/owner相符，但物理表状态链滞后；本次只登记质量待补，不修改原库存。不能声称所有库存状态双向完全一致。

## 质量待补 / Pending（不修复、不关闭）

| 项 | 已有证据的边界 / 缺口 | 状态与下一最小证据 |
|---|---|---|
| 物理库存状态链 | files-001 F001/F002仍P/待建，方法库存实际19行Reviewed | Pending：后续文档维护时核准并同步物理行及链接；本次保留原样 |
| 历史进度与索引 | types/methods及各报告保留149/166、166/193等历史累计/下一项；当前index首节1026/1026才是计数真源 | Pending质量：历史上下文不得冒充当前；本次只在本页及计划建立有限交付入口，不改历史、不增计数 |
| revision/hash与source真实性 | 报告记录完整本体位置，但revision/hash Unknown；本次未读源码 | Pending：补绑定审计版本与可复核证据，不能把报告陈述升级为新源码验证 |
| 宏/生成与实际配置 | 六宏段有具体执行文本及分配链；MtDefine/MtExtern、TRACE/IFC/RRETURN、activate.tmh/precomp、PERFMETER/DBG/SDK/PCH/编译链接闭包未证 | Unknown / Pending：实际生成输入、预处理/编译配置及展开实体列表；本次不运行、不假造零实体 |
| 继承/模板/COM/M10 | CCriticalSection、CMFAttributesImpl、RealComObject/NoDllRefCount仅必要上下文 | NeedsEvidence：完整owner/实例化、接口身份/ABI、M10导出及消费者支持闭包 |
| 原→候选 | 19项全部UnmappedNeedsEvidence；占位、有限搜索、RelatedCandidate不能证明对应或缺实现 | Pending：真实候选入口、19键逐项映射及各行合同缺口；I006不关闭 |
| 候选→原 | 仅Identity/Create/Query/BeginClose/Free等局部及回调相关证据，未建立候选全量集合 | Pending：CandidateOnly完整清单、反向owner及新增/替代/排除理由，不写零缺口 |
| 4声明支持闭包 | 私有非纯虚分类及有限源码搜索已交付，不是全生成/外部配置无定义证明 | Pending：实现owner/消费者与配置范围；分类[x]不提升为父验收[x] |
| 运行与完整覆盖 | x86/x64/托管NotRun；完整分母Unknown | Pending / MethodInventoryIncomplete；不认定运行通过、等价或Confirmed |

## 交付门与下一项

本次完成的是19方法+4声明分类的有限既有文档账，不是A01全证据门。物理库存滞后及支持、配置、双向候选缺口均显式保留Pending，因此A01支持父门、R01父门、M01第二阶段及全13模块父门继续未勾。未调查A02–A05，不生成整批R01完成结论。

唯一下一：R01 / A02（F006 avloader.cpp、F007 avloader.h）的既有文档覆盖对账，仍不读源码/候选正文、不运行、不扩展方法审查、不修复。本页写后逐段回读，再更新并回读stage2-reconciliation计划；计数1026/1026不变。
