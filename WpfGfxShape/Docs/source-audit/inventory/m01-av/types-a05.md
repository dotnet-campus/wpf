# M01 A05 类型、文件与声明去重

范围：[queue-a A05](../../plans/m01-av/queue-a.md)，唯一 owner=M01。S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；C=`WpfGfxShape/Code/WpfGfxShape/`。基准 revision/hash Unknown。
已完整读取 F042=S+milav.cpp:1–271、F043=S+milav.h:1–160；F044=S+milav.inl:1–206 仅为包含定义归属核对，不领取 A06 审查。A05 本地显式定义完整枚举=4；完整配置/宏闭包 Unknown，模块 MethodInventoryIncomplete，分母 Unknown。

| 文件/类型 | 完整范围与处置 |
|---|---|
| F042 milav.cpp | 自由函数 AvDllInitialize、AvDllShutdown 各1；CMILAV 静态方法 CreateMedia、ChoosePlayer 各1；无本地构析、运算符、模板、匿名可执行体或可执行 inline 定义。 |
| F043 milav.h:25–27 | MediaInstance、CMediaEventProxy、CEventProxy 前向声明；不新增方法。 |
| F043 CMILAV:29–45 | CreateMedia h:33–37 ↔ cpp:74–98；ChoosePlayer h:40–44 ↔ cpp:105–270；声明定义各只计一次。无显式构析。 |
| F043 NoDllRefCount:47–62 | static inline void AddRef(void) h:51–55 ↔ F044:18–25；static inline void Release(void) h:57–61 ↔ F044:27–34；均归 A06/F044，不计 A05 分母。 |
| F043 RealComObject<Base,DllCount>:64–157 | 模板基类 Base；字段 LONG m_cRef h:156。DllCount 与定义模板参数 DllRefCount 为位置对应的形参命名，不据名称不同报缺陷。下表12个定义归 A06，2个禁拷贝声明另列。 |
| F043:159 | include ../av/milav.inl；14个跨组定义不因包含重复计数，不把头文件标为“无可执行影响”。 |

## 全部跨组模板声明（owner A06/F044，尚未审查）

限定类型 T=`RealComObject<Base,DllCount>`；下列完整形参均保留声明 SAL。

| 声明完整签名 | F043 声明 | F044 定义 |
|---|---|---|
| template<class Base,class DllCount> T::RealComObject(void) | 69–71 | 39–46 |
| template<class Base,class DllCount> template<typename P1> T::RealComObject(__in P1 p1) | 73–76 | 48–56 |
| template<class Base,class DllCount> template<typename P1,typename P2> T::RealComObject(__in P1 p1,__in P2 p2) | 78–82 | 58–67 |
| template<class Base,class DllCount> template<typename P1,typename P2,typename P3> T::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3) | 85–90 | 69–79 |
| template<class Base,class DllCount> template<typename P1,typename P2,typename P3,typename P4> T::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3,__in P4 p4) | 92–98 | 81–92 |
| template<class Base,class DllCount> template<typename P1,typename P2,typename P3,typename P4,typename P5> T::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3,__in P4 p4,__in P5 p5) | 100–107 | 94–106 |
| template<class Base,class DllCount> template<typename P1,typename P2,typename P3,typename P4,typename P5,typename P6> T::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3,__in P4 p4,__in P5 p5,__in P6 p6) | 109–117 | 108–121 |
| template<class Base,class DllCount> T::~RealComObject(void) | 119–121 | 123–130 |
| template<class Base,class DllCount> HRESULT STDMETHODCALLTYPE T::QueryInterface(__in REFIID riid,__deref_out void **ppv) | 123–126 | 132–165 |
| template<class Base,class DllCount> ULONG STDMETHODCALLTYPE T::AddRef(void) | 128–130 | 166–174 |
| template<class Base,class DllCount> ULONG STDMETHODCALLTYPE T::Release(void) | 132–134 | 176–191 |
| template<class Base,class DllCount> inline void T::Construct(void) | 150–154 | 193–204 |

## 仅声明、COM、导出与配置支持

- D001：template<class Base,class DllCount> T::RealComObject(__in const RealComObject &)，h:141–143；D002：template<class Base,class DllCount> RealComObject & T::operator=(__in const RealComObject &)，h:145–148。private，h:138–140 明示禁止复制；本次读取三文件无定义，不新增可执行分母；全树定义/使用闭包 Unknown，不推 NotImplemented。
- AvDllInitialize/Shutdown 的声明实际位于 internal.h:90–98（跨组引用，不新增 fileId）；AvDllCanUnloadNow/GetClassObject internal.h:100起不在 A05 两文件定义，不能当作本组缺实现。
- STDMETHOD/STDMETHOD_ 在 h:123–134 是 COM 方法声明宏，以上展开逻辑返回类型与调用约定；实际 SDK 宏/架构展开、导出表与 ABI 仍 NeedsEvidence。A05 两文件未见显式 __declspec(dllexport)/导出函数宏；这不证明未导出。
- cpp:21 precomp.hpp、22 milav.tmh：编译上下文/WPP生成 include；IFC/RRETURN/TRACEFID/EXPECT_SUCCESSID/LogAVDataX、SetInterface/ReplaceInterface/ReleaseInterface 的定义闭包及生成 producer/consumer 尚未全部取证，支持门不勾。
- M004 配置变体 default（非 DBG&&PRERELEASE）与 DBG&&PRERELEASE；后者 cpp:117–148、167–255、258–266 包含注册表选择/CFakePP及清理。两变体分别记录适用性为 x86/x64 未核实，不伪造额外已审数；SDK/构建配置与可达性 Unknown。
- 候选入口 SystemMediaModule.cs:1–2 仅退休说明、无可调用内容；IndependentMediaIdentity.cs:1–74 为媒体身份/事件关联切片；StateThread.cs:14–72 为事件线程延迟取得切片。均不能由文件存在认定整个 A05 映射。CandidateOnly 全候选域清单未闭合，不记零、不挤入原方法分母。

[方法页](methods-a05.md) · [完整签名框及支持门](../../checklists/m01-av/methods-a05.md)。A05=4个本地显式定义；A06=14个关联定义，仅交叉归属，不新增本轮 known。所有支持父门保持未勾；x86/x64/托管 NotRun，Stage3 GlobalLocked。
