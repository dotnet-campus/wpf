# M01 A06 完整方法 inventory

[类型/支持](types-a06.md) · [签名框](../../checklists/m01-av/methods-a06.md)。S=src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/。全部14定义首次展开，初始Reviewed0/known14，既有报告及末四方法报告已完整回读，当前Reviewed14/known14；与A05 F043声明去重，不改变A05 5/5。所有branch=default（本地无#if），source=SourceLocated，mapping=NeedsEvidence，finding=NeedsEvidence；x86/x64/托管NotRun。模块完整分母Unknown / MethodInventoryIncomplete。模板前缀T=template<class Base,class DllRefCount>，限定类R=RealComObject<Base,DllRefCount>；以下T/R逐行展开即完整签名，绝非合并重载。

| methodId（均M01-F044-） | 精确签名 | inl定义 / h声明 | review | candidate / 报告 |
|---|---|---|---|---|
| M001 | static inline void NoDllRefCount::AddRef(void) | 18–25 / 51–55 | Reviewed | [首批M001独立段](../../reviews/m01-av/M01-A06-M001-005.md)，NeedsEvidence/I009 |
| M002 | static inline void NoDllRefCount::Release(void) | 27–34 / 57–61 | Reviewed | [首批M002独立段](../../reviews/m01-av/M01-A06-M001-005.md)，NeedsEvidence/I009 |
| M003 | T R::RealComObject(void) | 39–46 / 69–71 | Reviewed | [首批M003独立段](../../reviews/m01-av/M01-A06-M001-005.md)，NeedsEvidence/I009 |
| M004 | T template<typename P1> R::RealComObject(__in P1 p1) | 48–56 / 73–76 | Reviewed | [首批M004独立段](../../reviews/m01-av/M01-A06-M001-005.md)，NeedsEvidence/I009 |
| M005 | T template<typename P1,typename P2> R::RealComObject(__in P1 p1,__in P2 p2) | 58–67 / 78–82 | Reviewed | [首批M005独立段](../../reviews/m01-av/M01-A06-M001-005.md)，NeedsEvidence/I009 |
| M006 | T template<typename P1,typename P2,typename P3> R::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3) | 69–79 / 85–90 | Reviewed | [第二批M006独立段](../../reviews/m01-av/M01-A06-M006-010.md)，NeedsEvidence/I009 |
| M007 | T template<typename P1,typename P2,typename P3,typename P4> R::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3,__in P4 p4) | 81–92 / 92–98 | Reviewed | [第二批M007独立段](../../reviews/m01-av/M01-A06-M006-010.md)，NeedsEvidence/I009 |
| M008 | T template<typename P1,typename P2,typename P3,typename P4,typename P5> R::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3,__in P4 p4,__in P5 p5) | 94–106 / 100–107 | Reviewed | [第二批M008独立段](../../reviews/m01-av/M01-A06-M006-010.md)，NeedsEvidence/I009 |
| M009 | T template<typename P1,typename P2,typename P3,typename P4,typename P5,typename P6> R::RealComObject(__in P1 p1,__in P2 p2,__in P3 p3,__in P4 p4,__in P5 p5,__in P6 p6) | 108–121 / 109–117 | Reviewed | [第二批M009独立段](../../reviews/m01-av/M01-A06-M006-010.md)，NeedsEvidence/I009 |
| M010 | T R::~RealComObject(void) | 123–130 / 119–121 | Reviewed | [第二批M010独立段](../../reviews/m01-av/M01-A06-M006-010.md)，NeedsEvidence/I009 |
| M011 | T HRESULT STDMETHODCALLTYPE R::QueryInterface(__in REFIID riid,__deref_out void **ppv) | 132–165 / 123–126 | Reviewed | [M011独立报告](../../reviews/m01-av/M01-A06-M011.md)，NeedsEvidence/I009；宏实际展开待证 |
| M012 | T ULONG STDMETHODCALLTYPE R::AddRef(void) | 166–174 / 128–130 | Reviewed | [M012独立段](../../reviews/m01-av/M01-A06-M012-014.md)，NeedsEvidence/I009；宏实际展开待证 |
| M013 | T ULONG STDMETHODCALLTYPE R::Release(void) | 176–191 / 132–134 | Reviewed | [M013独立段](../../reviews/m01-av/M01-A06-M012-014.md)，NeedsEvidence/I009；宏实际展开待证 |
| M014 | T inline void R::Construct(void) | 193–204 / 150–154 | Reviewed | [M014独立段](../../reviews/m01-av/M01-A06-M012-014.md)，NeedsEvidence/I009 |

完整声明含DllCount形参而定义含DllRefCount，位置对应，不新增方法键。D001/D002仅声明、外部宏/配置/实例、CandidateOnly等独立列types-a06，均不挤入14方法分母。不从空策略体推出整个媒体加载/引用合同空操作或等价。M001–005报告已完整写后回读再勾框；候选限定Core/Av/SystemMediaModule.cs:1–2、IndependentMediaIdentity.cs:1–74、132–150（相对WpfGfxShape/Code/WpfGfxShape/），不是全域映射。首批新增Reviewed5至211/known220；本批M006–010五个独立段报告已完整写后回读，再逐签名勾框及置Reviewed，仅新增5至216/known220，known不再增加，非A05重复。候选补读IndependentMediaIdentity.cs:805–956、1219–1230的COM计数及延迟释放桥，不以同步delete与异步清理机制不同直接判合同缺陷。模板实例闭包与CandidateOnly仍Unknown，不填零。末四方法独立报告已完整回读，签名框M011–014均已勾；本次仅补登记既有交付216→220/known220，A06 Reviewed14/known14，不重复计审。M011失败输出/错误码和接口身份、M012原子计数与候选锁计数、M013同步delete与候选延迟清理、M014初始引用与模块策略均NeedsEvidence/I009，非Equivalent/Confirmed/NotImplemented；父组/支持/配置/实例/声明/CandidateOnly及验收门不勾。下一仅queue-a组名A07 — F074 WmpClientSite.cpp；F075 WmpClientSite.h，不展开。Stage3 GlobalLocked直到全部13模块第二阶段完成且另获修复授权。
