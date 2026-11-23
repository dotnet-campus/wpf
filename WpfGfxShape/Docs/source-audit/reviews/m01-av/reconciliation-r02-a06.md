# M01 R02/A06 有限既有文档覆盖对账

[计划](../../plans/m01-av/stage2-reconciliation.md) · [登记](index.md)

## 范围与键

仅对账已存在文档，不读取源码/候选正文，不重新作行为审查。A06物理owner为M01-F044 `core/av/milav.inl`；F043 `milav.h`仍属A05，仅作声明支持。定义集合D为M01-F044-M001–M014，branch全部default，14个显式定义，不是14个实例化闭包。完整签名与声明定位逐项以[方法库存](../../inventory/m01-av/methods-a06.md)和[真实签名框](../../checklists/m01-av/methods-a06.md)为规范；模板T=template<class Base,class DllRefCount>，R=RealComObject<Base,DllRefCount>。下表构造arity指该规范表中逐个列出的按值P1…Pn签名，不合并重载。

已全文读上述库存/签名框、[类型支持](../../inventory/m01-av/types-a06.md)及以下四份报告；长输出截断的第二批门禁已续读。报告中的历史源码读取是传承证据，本次未复验原体。

- P1=[M001–005](M01-A06-M001-005.md)，五个完整methodId标题专属段。
- P2=[M006–010](M01-A06-M006-010.md)，五个完整methodId标题专属段。
- P3=[M011](M01-A06-M011.md)，独立报告。
- P4=[M012–014](M01-A06-M012-014.md)，三个完整methodId标题专属段。

## 逐键三向核对

下列每一行均在唯一方法库存为Reviewed，在真实签名框找到同完整methodId的[x]，且在指定报告找到独立段；不是凭14=14判定。S位置是报告声称完整读过的inl范围，h声明不作第二定义。C均为报告实际限定的候选切片，不代表全域映射。

| methodId（前缀M01-F044-） | 精确键识别 / S定义行 | 专属段与source证据 | candidate边界 | 真实Reviewed框 |
|---|---|---|---|---|
| M001 | static inline void NoDllRefCount::AddRef(void) / 18–25 | P1 M001：空DLL策略与Construct上下文 | SystemMediaModule 1–2；Identity初值/注册，不能代对象AddRef | M001 [x] |
| M002 | static inline void NoDllRefCount::Release(void) / 27–34 | P1 M002：空策略与析构调用 | 同P1；未闭模块卸载链 | M002 [x] |
| M003 | T R::RealComObject(void) / 39–46 | P1 M003：Base()后Construct，失败边界依实例 | Identity 132–150无参身份注册非通用Base | M003 [x] |
| M004 | T template<typename P1> R::RealComObject(__in P1 p1) / 48–56 | P1 M004：一参按值Base后Construct | P1已读切片无一参通用桥证据 | M004 [x] |
| M005 | T template<typename P1,typename P2> R::RealComObject(__in P1 p1,__in P2 p2) / 58–67 | P1 M005：两参Base、复制/撤销待证 | AttachEvents非构造映射 | M005 [x] |
| M006 | T R三参模板构造（P1–P3按值__in） / 69–79 | P2 M006：三参Base后Construct | 132–150无参注册不能证三参合同 | M006 [x] |
| M007 | T R四参模板构造（P1–P4按值__in） / 81–92 | P2 M007：四参Base；不以工厂参数代实例 | 同P2范围，四参所有权未闭 | M007 [x] |
| M008 | T R五参模板构造（P1–P5按值__in） / 94–106 | P2 M008：五参完整体；实例数非0结论 | 无五参通用桥证据 | M008 [x] |
| M009 | T R六参模板构造（P1–P6按值__in） / 108–121 | P2 M009：六参Base后Construct | 无六参失败/初始化映射证据 | M009 [x] |
| M010 | T R::~RealComObject(void) / 123–130 | P2 M010：策略Release后Base析构 | Identity关闭/延迟释放非模板析构等价 | M010 [x] |
| M011 | T HRESULT STDMETHODCALLTYPE R::QueryInterface(__in REFIID riid,__deref_out void **ppv) / 132–165 | P3完整体合同、错误宏及两个Base上下文 | Query 898–912；错误/输出/身份差异只为局部事实 | M011 [x] |
| M012 | T ULONG STDMETHODCALLTYPE R::AddRef(void) / 166–174 | P4 M012：InterlockedIncrement对象计数 | 914–918锁/Registry计数非策略AddRef | M012 [x] |
| M013 | T ULONG STDMETHODCALLTYPE R::Release(void) / 176–191 | P4 M013：减零delete，返回局部计数 | 921–948及关闭桥；延迟释放映射待证 | M013 [x] |
| M014 | T inline void R::Construct(void) / 193–204 | P4 M014：初值1再策略AddRef | 初值/注册局部相似不证模块策略 | M014 [x] |

P1候选C=Core/Av/SystemMediaModule.cs:1–2、IndependentMediaIdentity.cs:1–74、132–150；P2为同Module及Identity:1–56、132–150、805–956、1219–1230；P3/P4为Identity:1–56、132–150、805–863、865–956、1219–1230。P1不借P2扩大自身证据域。报告均source=SourceLocated、mapping/finding=NeedsEvidence/I009、review=Reviewed；本账不改状态。

反查P1的M001–005、P2的M006–010、P3的M011、P4的M012–014均返回同一F044定义键；报告的Construct/Release/Base上下文不生成额外已审键。反查14个真实[x]各有上表唯一库存和报告段。就这一已读文档集合，D−报告专属键、报告专属键−D、D−真实Reviewed键、真实Reviewed键−D均为空；不将此差集推广到未知实例或物理文件全体。

## 陈旧账与质量Pending分开

- 物理库存[files-001](../../inventory/m01-av/files-001.md) F044行仍`NE / 待分类/入口A / P / 待建`，与已建方法库存/报告不一致；只记录物理登记陈旧，不修实质。
- types-a06末段仍写10/14、M011–014 NotReviewed与下一M011；这是早批摘要陈旧。四份报告和当前真实签名框/方法库存支持14/14，不用旧摘要回退计数，也不修改历史文档。
- source质量：四报告各有完整签名、原体事实、行域及边界，未发现仅以摘要代原体事实的孤立methodId；这仅是文档质量检查，不是源码复验。报告真实性/完整适用域仍待证，不能由SourceLocated推出等价。
- 仅声明：D001/D002为F043禁复制构造/赋值声明，与A05同一物理项；不计定义known/Reviewed，全树定义/使用闭包Unknown。
- 支持：S001包含者与CMILAV跨组owner、S002 COM宏、S003 SAL/IFCN/RRETURN/原子API、S004全部模板实例、S005候选域、S006完整验收分别Pending；两个NoDllRefCount typedef不证明全部实例。
- 配置：default只指本地无#if；SDK/PCH/宏展开、实际编译链接与x86/x64适用性Unknown，不以模板声明或报告签名展开替代实际配置证据。
- 原→候选：14键只有局部身份桥证据，通用Base/策略/实例/生产调用者对应未闭。候选→原：全候选域与CandidateOnly未枚举，Unknown而非0；不得以候选切片全部有名字就判闭包完成。

## 有限交付与未完成门

本页完成的只是逐methodId库存—报告专属段—真实框与双向文档归属核对。A06保持Reviewed14/known14；M01 Reviewed1026/known1026不增，完整分母Unknown / MethodInventoryIncomplete。完整支持、配置与双向候选验收Pending，A06完整验收、R02父门、M01第二阶段父门均不勾。

下一最小证据仅继续A07既有文档对账；上列Unknown留作证据门，不在本任务回源码审查。全13模块第二阶段结束且另获授权前Stage3GlobalLocked，不修复；x86/x64/托管NotRun。无委派、终端、脚本或程序运行。
