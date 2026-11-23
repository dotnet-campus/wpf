# M01 R01 / A02 既有文档覆盖对账

## 范围、依据与结论

仅A02：M01-F006 `core/av/avloader.cpp`、M01-F007 `core/av/avloader.h`，物理owner=M01。本次只核既有文档，不读取原源码或候选正文，不委派、不执行终端、脚本、程序、构建或测试，不新增方法审查、不修复。

- [x] A02有限文档对账：27个既有唯一定义逐methodId核库存、21份报告专属段及27个真实Reviewed[x]；支持分类另列。
- [ ] A02完整覆盖、支持、配置及双向候选验收：Pending / NeedsEvidence。
- [ ] R01父验收：A03–A05未核，整批报告未交付，不勾。

依据已实际读取：[queue-a](../../plans/m01-av/queue-a.md)全文、[types-a02](../../inventory/m01-av/types-a02.md)全文、[methods-a02](../../inventory/m01-av/methods-a02.md)全部方法行及续接、[真实方法/支持框](../../checklists/m01-av/methods-a02.md)全部方法行及支持门、下表21份方法报告全文、[支持报告](a02-support-disposition.md)全文、[物理库存](../../inventory/m01-av/files-001.md):1–24与[当前索引](index.md):1–15。历史报告计数和“下一方法”不是当前调度。

键规则：下表Mnnn均为完整methodId `M01-F006-Mnnn`，精确完整签名及SAL/参数类型逐项以methods-a02对应行和真实签名框为键；表内为可读短名，不产生新键。M001–M013属CAVLoader（static HRESULT，M002为static void），M014–M027属CAVLoaderInternal（构造/析构无返回，其余HRESULT）。每行owner均F006；M001–M013声明在F007，M014–M027声明在F006类内。D=既有文档记本体无显式条件编译，不认证配置闭包。

## 逐27方法的报告专属段 / Reviewed框

S=既有报告所述source范围，不是本次重读源码；Q=SystemMediaModule.cs:1–2完整退役占位。Csample=MediaFoundationSample.cs相关上下文，Cdx=Core/DirectXSystemModule.cs:1–56。候选读取仅为报告的证据陈述，不认证revision或逐方法等价。I=唯一方法库存Reviewed；K=真实同签名[x]。全部行均D、SourceLocated / UnmappedNeedsEvidence / finding NeedsEvidence。

| methodId / 短名 | 定义cpp / 声明 | 已读报告专属段及source边界 | candidate范围与Pending | I / K |
|---|---|---|---|---|
| M001 Startup() | 129–135 / h32 | [M001](M01-A02-M001.md)独占；本体、engine123–207、Locks1–130与内部Init | Q；Csample1–103、117–185仅实例启动，管理锁/失败传播Pending | I Reviewed / K[x] |
| M002 Shutdown() | 146–153 / h33 | [M002](M01-A02-M002.md)独占；本体、内部278–419/698–897、engine/Locks | Q；Csample33–71、127–182；全局强制关闭/排空Pending | I Reviewed / K[x] |
| M003 GetEVRLoadRefAndCreateMedia(IMFSample**) | 165–171 / h35–37 | [M003](M01-A02-M003.md)独占；完整包装及内部431–474、装载/释放上下文 | Q；Csample1–182中Create/Close；NULL surface视频sample/模块引用Pending | I Reviewed / K[x] |
| M004 GetEVRLoadRefAndCreateDXSurfaceBuffer(REFIID,IUnknown*,BOOL,IMFMediaBuffer**) | 183–198 / h39–44 | [M004](M01-A02-M004.md)独占；包装及内部486–534、锁/清理 | Q；Csample Create/Close及1–182；surface/IID/方向/失败输出Pending | I Reviewed / K[x] |
| M005 GetDXVA2LoadRefAndCreateVideoAccelerationManager(UINT*,IDirect3DDeviceManager9**) | 211–218 / h51–54 | [M005](M01-A02-M005.md)独占；包装及内部546–606、735–880 | Q；Csample1–71、127–182；token/manager/引用配对Pending，有限检索不是全域缺实现 | I Reviewed / K[x] |
| M006 GetEVRLoadRefAndCreateEnhancedVideoRendererForDShow(IUnknown*,IUnknown**) | 230–237 / h46–49 | [M006](M01-A02-M006.md)独占；内部618–687、EvrFilterWrapper464–511 | Q；Csample1–67、127–183；聚合outer/inner及EVR工厂映射Pending | I Reviewed / K[x] |
| M007 GetEVRLoadRef() | 248–252 / h56 | [M007](M01-A02-M007.md)独占；包装及内部698–724、释放/Init | Q；Csample1–67、127–183；共享EVR计数/外部调用闭包Pending | I Reviewed / K[x] |
| M008 GetDXVA2LoadRef() | 263–267 / h58 | [M008](M01-A02-M008.md)独占；内部735–762及构造/Init/释放 | Q；Csample1–67、127–183；DXVA2引用/重试/计数边界Pending | I Reviewed / K[x] |
| M009 GlobalGetEVRLoadRef() | 278–291 / h64 | [M009](M01-A02-M009.md)独占；标志、内部Get、EvrFilterWrapper464–511、GlobalRelease | Q；Csample1–67、127–183；进程全局标志、失败重试/串行化Pending | I Reviewed / K[x] |
| M010 ReleaseEVRLoadRef() | 302–306 / h60 | [M010](M01-A02-M010.md)独占；内部773–791/831–851；三个有限消费者片段 | Q；Csample1–183、Cdx；共享引用不等于SafeHandle，配对/排空Pending | I Reviewed / K[x] |
| M011 ReleaseDXVA2LoadRef() | 317–321 / h62 | [M011](M01-A02-M011.md)独占；内部释放/清理；dxvamanagerwrapper25–132；工厂602仅检索 | Q、Cdx；共享计数/工厂失败配对Pending；报告清理上下文863–881与库存862–880有行界差异未认证 | I Reviewed / K[x] |
| M012 GlobalReleaseEVRLoadRef() | 332–344 / h66 | [M012](M01-A02-M012.md)独占；全局标志、Get及内部Release/Cleanup | Q、Cdx；全局旗标/HRESULT、失败恢复与Shutdown排空Pending | I Reviewed / K[x] |
| M013 CreateWmpOcx(IWMPPlayer**) | 346–350 / h68 | [M013](M01-A02-M013.md)独占；内部882–897至EOF；wmpstateengine1455–1525仅局部 | Q；其他COM文本仅检索未读；IWMPPlayer映射/公寓/清理Pending | I Reviewed / K[x] |
| M014 CAVLoaderInternal() | 361–375 / cpp33 | [M014](M01-A02-M014.md)独占；构造、字段29–118、Locks1–174、Startup/Init | Q；无逐构造映射；全局初始化所有者/退出顺序Pending | I Reviewed / K[x] |
| M015 ~CAVLoaderInternal() | 386–393 / cpp34 | [M015](M01-A02-M015.md)独占；guard作用域、DeInit、全局/Init/Shutdown | Q；无锁析构映射；初始化失败可达性/退出排空Pending | I Reviewed / K[x] |
| M016 Init() | 404–419 / cpp36 | [M016–020](M01-A02-M016-020.md) M016独立段；本体、Locks62–79、Startup | Q；Csample只是上下文；管理锁初始化/合法重试/失败退出Pending | I Reviewed / K[x] |
| M017 GetEVRLoadRefAndCreateMedia(IMFSample**) | 431–474 / cpp38–40 | [M016–020](M01-A02-M016-020.md) M017独立段；本体、Get/Release/Cleanup与TW32局部 | Q；Csample1–88、91–160非全文；NULL surface/错误保存/输出/配对Pending | I Reviewed / K[x] |
| M018 GetEVRLoadRefAndCreateDXSurfaceBuffer(REFIID,IUnknown*,BOOL,IMFMediaBuffer**) | 486–534 / cpp42–47 | [M016–020](M01-A02-M016-020.md) M018独立段；本体及util.cpp26–51强制失败辅助 | Q；同批有限Csample；surface所有权/方向/失败输出/锁外调用Pending | I Reviewed / K[x] |
| M019 GetDXVA2LoadRefAndCreateVideoAccelerationManager(UINT*,IDirect3DDeviceManager9**) | 546–606 / cpp49–52 | [M016–020](M01-A02-M016-020.md) M019独立段；本体、735–820/862–880与跨缓存 | Q；同批有限Csample；token/日志last-error/manager引用与卸载Pending | I Reviewed / K[x] |
| M020 GetEVRLoadRefAndCreateEnhancedVideoRendererForDShow(IUnknown*,IUnknown**) | 618–687 / cpp54–57 | [M016–020](M01-A02-M016-020.md) M020独立段；本体及函数指针/COM工厂 | Q；同批有限Csample；聚合/输出/公寓/错误保存/双向映射Pending | I Reviewed / K[x] |
| M021 GetEVRLoadRef() | 698–724 / cpp59 | [M021](M01-A02-M021.md)独占；本体、Locks1–174、TW32720–787局部 | Q；Csample1–88、115–160；装载计数/错误/DLL搜索/配置Pending | I Reviewed / K[x] |
| M022 GetDXVA2LoadRef() | 735–762 / cpp61 | [M022](M01-A02-M022.md)独占；本体、Release/Cleanup/Shutdown、TW32局部 | Q；Csample1–88、115–160；DXVA2/token及跨缓存/排空Pending | I Reviewed / K[x] |
| M023 ReleaseEVRLoadRef() | 773–791 / cpp63 | [M023](M01-A02-M023.md)独占；本体及Get/Cleanup/Shutdown、Locks | Q；Csample1–88、115–160；零计数可达性/COM与模块配对Pending | I Reviewed / K[x] |
| M024 ReleaseDXVA2LoadRef() | 802–820 / cpp65 | [M024–025](M01-A02-M024-025.md) M024独立段；本体、Get/Cleanup/Shutdown与Locks | Q；共享DXVA2计数释放/外部对象排空Pending | I Reviewed / K[x] |
| M025 CleanupEVR() | 831–851 / cpp67 | [M024–025](M01-A02-M024-025.md) M025独立段；本体、Release/Shutdown、宏支持边界 | Q；EVR卸载/四缓存复位/FreeLibrary失败合同Pending | I Reviewed / K[x] |
| M026 CleanupDXVA2() | 862–880 / cpp69 | [M026–027](M01-A02-M026-027.md) M026独立段；本体、Release/Shutdown、跨模块缓存 | Q；DXVA2卸载/状态复位/失败合同及排空Pending | I Reviewed / K[x] |
| M027 CreateWmpOcx(IWMPPlayer**) | 882–897 / cpp71 | [M026–027](M01-A02-M026-027.md) M027独立段；本体、包装、Locks及类声明/字段20–125 | Q；Csample1–88仅上下文；IWMPPlayer工厂/输出/COM公寓Pending | I Reviewed / K[x] |

M001–M005真实框有ID/完整签名及范围但无行内report链接；通过唯一库存链接与报告专属ID完成关联，此链接呈现差异只记录、不修改既有框。M004/M018声明末参ppBuffer、定义ppIMFBuffer是改名，不拆重载。表中source上下文不新增Reviewed，不把包装和内部实现混为同一键。

## 双向差集、支持及质量差异

定义集合I={M01-F006-M001…M027}。21报告的本组专属段集合R和27真实Reviewed框集合K与I逐键相等；I−R、R−I、I−K、K−I均为空，仅限已读文档集合。五方法合页按五个独立段、两份二方法合页各按两个独立段核，不按页重计；报告上下文提及的其他定义不纳入R。不存在F007重复定义键；全源码/生成/候选域差集仍Pending，不能填0。

F007的13个static匹配声明与F006的14个类内声明分别指向上述27定义；F007前向声明CEvrFilterWrapper及F006四个函数指针typedef（FnDllGetClassObject、MFCreateDXSurfaceBufferFunction、MFCREATEMEDIAFUNCTION、DXVA2CREATEVIDEOACCELERATIONMANAGER）只为支持，不计known/定义Reviewed。既有类型记录本地inline/自由函数等无显式体，只限记录范围，不证明生成实体为零。

支持S01–S06分类框均[x]且有支持报告对应行；S04/S05/S06勾选表示待证项已列账，不是宏、外部合同或候选闭包完成。真实四项宏配置、外部合同、候选双向清单、A02父门均[ ]，本次不改。

物理库存F006/F007仍为NE / P / 待建，与types-a02完整读取记录及27定义Reviewed方法库存不一致；queue通用“方法Unknown/待建立”也为旧状态。与A01同样记文档质量差异，不修库存、分类、方法或实质结论。revision/hash Unknown；M011上下文行界差异亦留待精确版本核验，不据文档差异改源码。

## Pending与下一最小证据

- Source：固定revision/hash，补precomp.hpp、avloader.tmh/WPP生成来源、Assert/TRACEFID/RRETURN/IGNORE_HR/IFC/TW32/LogAVDataX/TEXT/SAL及实际DBG/SDK/x86/x64/PCH编译链接配置；D不能替代此闭包。完整分母Unknown / MethodInventoryIncomplete。
- 支持：补CGuard/CCriticalSection合同、全局Startup失败/未启动退出/重复调用可达性、引用配对与COM对象/函数指针驻留、Shutdown并发排空及FreeLibrary失败合同；现有局部上下文不足，Pending / NeedsEvidence。
- 原→候选：27项均缺可认证逐方法合同与调用链，保持UnmappedNeedsEvidence。候选占位局部显式可调用方法及CandidateOnly=0只是既有支持报告对两行文件的结论，不外推其他候选。
- 候选→原：完整候选域、实际消费者/替代owner、CandidateOnly清单与逐项反向归属未建立，Pending / NeedsEvidence；有限关键词结果、Csample/Cdx上下文不算完整候选审查，不推NotImplemented。

本次known新增0、定义Reviewed新增0；A02 Reviewed27/known27，M01 Reviewed1026/known1026不变。I007仍NeedsEvidence；非Equivalent/Passed/Confirmed/NotImplemented。x86/x64/托管NotRun。GlobalStage3Locked（既有文档亦写Stage3GlobalLocked / Stage3 GlobalLocked）保持，全部13模块第二阶段完成且另获授权前不修复。

下一唯一R01/A03：F039 MediaInstance.cpp、F040 MediaInstance.h，仍只核既有文档并另交独立短账。本页有限账不勾A02完整验收或R01父项，不宣称51组/85文件全核。
