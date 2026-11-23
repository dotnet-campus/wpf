# M01 方法分页 002：eventproxy

## 范围、证据与计数

owner=M01；revision/hash=Unknown；前页[001](methods-001.md)。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；C=`WpfGfxShape/Code/WpfGfxShape/`。
F019=eventproxy.cpp:1–267、F020=eventproxy.h:1–107均全文；宏引用MemUtils.h:221–227见[类型页](types-002.md)。
本页18个已知可执行实体：具名10（构造2/析构1/其他7），局部lambda调用体2，宏inline运算符6。
声明定义合并；F019流水M001–M012与F020流水M001–M006独立，不重编F012旧编号。
分支default=本组无显式条件分支；计量/WPP与ABI配置仍Unknown。WPP展开未完成，模块方法分母Unknown。
候选缩写E=Core/Av/EventProxy.cs、A=Abi/EventProxyExports.cs，均拼接C。
映射CandidateMapped8 / NeedsEvidence2 / Unmapped8 / NotImplemented0；累计及剩余状态只引用[唯一真源索引](../../reviews/m01-av/index.md)；所有执行NotRun。独立签名框及未知支持见[methods-d02](../../checklists/m01-av/methods-d02.md)。

## 方法清单

| methodId | fileId+原类型/完整签名/定位/分支 | source | 候选路径/签名/定位 | mapping | review | finding | x86 | x64 | 批次 |
|---|---|---|---|---|---|---|---|---|---|
| M01-F019-M001 | CEventProxyDescriptor::CEventProxyDescriptor() cpp:33–38；h:33；default | SourceLocated | E:5–11值类型default/new零初始化合同；E:64先初始化后覆盖字段，非同名显式构造 | CandidateMapped | Reviewed | NoneRecorded | NotRun | NotRun | [B009](../../reviews/m01-av/M01-B009.md) |
| M01-F019-M002 | CEventProxy::CEventProxy() cpp:45–66；h:55；default | SourceLocated | E:16–29 private EventProxy()及字段初始化 | CandidateMapped | Reviewed | Issue：I002 NeedsEvidence | NotRun | NotRun | [B010](../../reviews/m01-av/M01-B010.md) |
| M01-F019-M003 | CEventProxy::~CEventProxy() cpp:73–125；h:56 virtual；default | SourceLocated | E:101–135 uint Release()的零引用切片 | NeedsEvidence | Reviewed | Issue：I002 NeedsEvidence | NotRun | NotRun | [B011](../../reviews/m01-av/M01-B011.md) |
| M01-F019-M004 | static HRESULT CEventProxy::Create(__in_ecount(1) const CEventProxyDescriptor &epd, __deref_out_ecount(1) CEventProxy **ppEventProxy) cpp:132–151；h:66–69；default | SourceLocated | E:31–51 static int Create(in EventProxyDescriptor descriptor, out EventProxy? proxy)；A:38–72 Create入口 | CandidateMapped | Reviewed | Issue：I002 NeedsEvidence | NotRun | NotRun | [B012](../../reviews/m01-av/M01-B012.md) |
| M01-F019-M005 | HRESULT CEventProxy::RaiseEvent(BYTE *pb, ULONG cb) cpp:158–174；h:87–90 STDMETHOD；default | SourceLocated | E:145–167 int RaiseEvent(byte* bytes, uint length)；A:111–117 ABI转发 | CandidateMapped | Reviewed | Issue：I002 D项 NeedsEvidence | NotRun | NotRun | [B013](../../reviews/m01-av/M01-B013.md) |
| M01-F019-M006 | void CEventProxy::Shutdown(void) cpp:181–200；h:92–95；default | SourceLocated | E:169–175 void Shutdown() | CandidateMapped | Reviewed | Issue：I002 D项 NeedsEvidence | NotRun | NotRun | [B014](../../reviews/m01-av/M01-B014.md) |
| M01-F019-M007 | ULONG CEventProxy::AddRef() cpp:206–209；h:81–82 STDMETHOD_；default | SourceLocated | E:89–99 uint AddRef()；A:96–101 ABI转发 | CandidateMapped | Reviewed | Issue：I002 E项 NeedsEvidence | NotRun | NotRun | [B015](../../reviews/m01-av/M01-B015.md) |
| M01-F019-M008 | ULONG CEventProxy::Release() cpp:211–222；h:84–85 STDMETHOD_；default | SourceLocated | E:101–135 uint Release()；A:104–108 ABI转发 | CandidateMapped | Reviewed | Issue：I002 B项 NeedsEvidence | NotRun | NotRun | [B016](../../reviews/m01-av/M01-B016.md) |
| M01-F019-M009 | HRESULT CEventProxy::QueryInterface(REFIID riid, void **ppvObject) cpp:224–251；h:76–79 LPVOID* ppvObject/STDMETHOD；default | SourceLocated | A:78–93 static int QueryInterface(NativeObject* self, Guid* iid, nint* output) | CandidateMapped | Reviewed | Issue：I002 F项 NeedsEvidence | NotRun | NotRun | [B017](../../reviews/m01-av/M01-B017.md) |
| M01-F019-M010 | HRESULT CEventProxy::Init(__in_ecount(1) const CEventProxyDescriptor &epd) cpp:253–266；h:58–61；default | SourceLocated | E:31–51 Create中descriptor存储/初始化切片，未见独立Init | NeedsEvidence | Reviewed | Issue：I002 C项 NeedsEvidence | NotRun | NotRun | [B018](../../reviews/m01-av/M01-B018.md) |
| M01-F019-M011 | CEventProxy::~CEventProxy()::<ExceptionFilter>::operator()(LPEXCEPTION_POINTERS exInfo) const -> DWORD；cpp:82–102；default | SourceLocated | Unmapped；候选E:101–135/A:104–108无同类SEH筛选 | Unmapped | Reviewed | Issue：I002 B项 NeedsEvidence | NotRun | NotRun | [B019](../../reviews/m01-av/M01-B019.md) |
| M01-F019-M012 | CEventProxy::~CEventProxy()::<Dispose>::operator()(CEventProxyDescriptor& epd) const -> void；cpp:112–122；捕获&ExceptionFilter；default | SourceLocated | Unmapped；E:101–135释放/ finally及A:104–108 catch/FailFast非同类SEH包装 | Unmapped | Reviewed | Issue：I002 B项 NeedsEvidence | NotRun | NotRun | [B020](../../reviews/m01-av/M01-B020.md) |
| M01-F020-M001 | CEventProxy::__allocator inline __bcount(cb) void * __cdecl operator new(size_t cb)；h:64宏调用→MemUtils.h:222；default；D02 M013 | SourceLocated | E:41–49/A:48仅不同分配域线索 | Unmapped | Reviewed | NoneRecorded；宏支持待证 | NotRun | NotRun | [B021/M001](../../reviews/m01-av/M01-B021-M001.md) |
| M01-F020-M002 | CEventProxy::__allocator inline __bcount(cb) void * __cdecl operator new[](size_t cb)；h:64→MemUtils.h:223；default；D02 M014 | SourceLocated | E:31–51/A:38–72仅单对象分配线索，无数组对应证据 | Unmapped | Reviewed | NoneRecorded；UnmappedNeedsEvidence，宏支持待证 | NotRun | NotRun | [B021/M002](../../reviews/m01-av/M01-B021-M002.md) |
| M01-F020-M003 | CEventProxy::inline void __cdecl operator delete(void * pv)；h:64→MemUtils.h:224；default；D02 M015 | SourceLocated | E:101–135/A:66–70仅descriptor/root/identity清理，非对象存储映射 | Unmapped | Reviewed | NoneRecorded；UnmappedNeedsEvidence，宏支持待证 | NotRun | NotRun | [B022/M003](../../reviews/m01-av/M01-B022-M003.md) |
| M01-F020-M004 | CEventProxy::inline void __cdecl operator delete[](void * pv)；h:64→MemUtils.h:225；default；D02 M016 | SourceLocated | E:31–136/A:38–73仅单对象/descriptor/root/identity，无数组释放对应证据 | Unmapped | Reviewed | NoneRecorded；UnmappedNeedsEvidence，宏支持待证 | NotRun | NotRun | [B022/M004](../../reviews/m01-av/M01-B022-M004.md) |
| M01-F020-M005 | CEventProxy::inline __bcount(cb) void * __cdecl operator new(size_t cb, __bcount(cb) void * pv)；h:64→MemUtils.h:226；default；D02 M017 | SourceLocated | E:31–136/A:38–73另分配及赋字段，未证调用者pv上的placement对应 | Unmapped | Reviewed | NoneRecorded；UnmappedNeedsEvidence，宏支持待证 | NotRun | NotRun | [B023/M005](../../reviews/m01-av/M01-B023-M005.md) |
| M01-F020-M006 | CEventProxy::inline void __cdecl operator delete(void* pv, void*)；h:64→MemUtils.h:227；default；D02 M018 | SourceLocated | E:101–136/A:38–73仅生命周期/ABI失败清理，未证placement失败pv及分配域对应 | Unmapped | Reviewed | NoneRecorded；UnmappedNeedsEvidence，WPFFree非空操作，支持验收待证 | NotRun | NotRun | [B024/M006](../../reviews/m01-av/M01-B024-M006.md)；历史规划B023 |

## 去重、未决与门

lambda的限定名为稳定文档锚，不声称编译器生成类型的ABI名；显式函数体独立计数，不额外计隐式转换/构析。
宏方法键=F020调用点+限定类型+展开签名+default；宏定义物理owner仍M11，不复制其整文件分母。
本组显式自由函数0；无仅声明未定义的成员；函数指针字段不计方法；宏生成总数仍Unknown。
M001的三字段值初始化合同已由B009核读，CandidateMapped不等于Equivalent；描述符未见显式析构定义，不新增方法。ABI/配置/真实发布链仍独立待证。M002初值切片已审，WPP/跟踪映射待证；M003已核析构/零引用/身份清理切片，关闭SEH及线程合同仍NeedsEvidence，见[I002](../../issues/m01-av/M01-AV-I002.md)；M010已由B018核对Init拆并、字段接管先于锁初始化及失败Dispose链；候选锁/分配顺序不同，外部所有权合同与锁失败可达性仍NeedsEvidence。
影响是构析支持/生命周期映射不能完整；下一动作按I002逐项补配置、运行时关闭及持有/最终释放合同，验收待证、静态尚未穷尽；不确证缺陷。
8个Unmapped并不证明缺实现，不将GC或NativeMemory分配自动当原运算符映射。
原批次拆分见[草案002](../../plans/m01-av/batches-002.md)，历史GateClosed不覆盖当前明确分派；当前交付及唯一续接见[唯一真源索引](../../reviews/m01-av/index.md)，未审方法不自动授权。
模块累计26已知定义：CandidateMapped15 / NeedsEvidence2 / Unmapped9；已审分子见唯一真源，模块总分母Unknown，不给覆盖率。
18实体已全部展开独立签名框，不是完整生成/配置闭包；未知支持单列未勾，不填零。未枚举范围见[queue-d](../../plans/m01-av/queue-d.md)，另三组方法数Unknown。
本轮匿名体独立交付以方法行及[唯一真源索引](../../reviews/m01-av/index.md)为准；后续宏实体位置及候选线索见[规划](../../plans/m01-av/d02-remaining.md)，未审保持NotReviewed。D01/D02/D子域/M01父门未完成；Stage3=GlobalLocked直到全部审查完成。
x86/x64/托管=NotRun；每方法交付后实际回读同步文档，不追认历史全量回读；无终端、脚本、构建、测试、发布、运行、子委派、源码/expected修改或artifacts整理。
