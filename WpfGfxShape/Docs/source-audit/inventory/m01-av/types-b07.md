# M01 B07 物理结构与类型分区

状态：PhysicalStructureLocated / MethodInventoryIncomplete / PendingExpansion；不是全方法Ready。基准revision/hash=Unknown。

## 当前进度：001–010已知目录收尾

001–009已登记98显式类外定义（主类90、嵌套8）；[010](methods-b07-010.md)新增15头宏本地定义，[checklist 010](../../checklists/m01-av/methods-b07-010.md)已全文回读，全部未勾。当前B07 known113 / Reviewed0 / NotReviewed113；M01 known515 / Reviewed402 / known未审113。完整B07/M01/全局分母及父支持闭包Unknown；MethodInventoryIncomplete / SupportClosureUnknown，非全组Ready。

[头声明对账](b07-header-closure.md)已创建并关联001–010；四inline归F082/B08，不重复计数。复制构造、复制赋值h:259–266、WMPPlayState版IsStatePartOfSet h:588–594、SetPauseTimeOnPresenter h:291–294四项仅声明待证，不计known、不判无实现。宏底层、继承/模板/隐式成员、配置/ABI/WPP/生成/实例及候选闭包仍Unknown/NeedsEvidence；不宣称全局完整。

唯一下一首行为M01-F080-M001 Create单方法（cpp:46–80，h:54–61，见001）；本轮不领取、不行为审查。目录创建完成不代表审查完成，不再要求为目录收尾重读整个4650行cpp。所有方法/Stage2父框未勾；x86/x64/托管NotRun；全部13模块二阶段完成且另获授权前Stage3GlobalLocked。以下物理结构保留定位用途，008及更早计数、待展开和下一M082均为历史快照，由本节及头声明对账页覆盖，不是当前领取入口。
S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`。唯一owner：F080=`wmpstateengine.cpp`，F081=`WmpStateEngine.h`。F082=`WmpStateEngine.inl`归B08，h:816仅包含/交叉引用，不复制inline方法计数。

## 完整物理文件边界

| 文件 | 行域 | 结构/分类 |
|---|---|---|
| F080 | 1–29 | 许可证/说明；22–23 precomp.hpp、WmpStateEngine.tmh；25 SEEK_GRANULARITY=0.001；27–28 两项MtDefine |
| F080 | 30–1252 | Public methods区域；首定义Create签名46–55，001页12定义截至SetCanPause:518，002页20定义为520–1150 SetDownloadProgress至NewPresenter；003页3定义1164–1249 GetSurfaceRenderer至Shutdown，public至1252已枚举 |
| F080 | 1253–1292 | Protected methods区域，004页已枚举HrFindInterface:1255–1266、Run:1278–1290两完整定义 |
| F080 | 1293–4406 | Private methods及主类状态转换/能力/事件/SignalSelf区域；005页已登记1295–2125构造至BeginNewTransition共10完整定义；006页续登记2138–2819共11连续完整定义；007页续登记2830–3418共13连续完整定义，止于Arc_ActionStateComplete；008页续登记3431–4117共10连续完整定义，止于FinishSeekToArc；1329–1331 DBG条件待证，其余待展开 |
| F080 | 4407–4434 | 嵌套节点SubArcMethodItem::Create，含引导注释；签名4416–4422 |
| F080 | 4435–4569 | 嵌套SubArcMethodStack定义区域（构造从4436开始，IsEmpty结束4569）；方法目录待独立页 |
| F080 | 4570–4650 EOF | 回到主类：SetSafeForScripting签名4580–4584、定义至4619；RaisePrerolledIfNecessary签名4621–4625、定义至4648；末空行 |
| F081 | 1–43 | 许可证/说明、pragma once:22、MtExtern:24–25、DBG_CODE重定义27–39；CMediaEventProxy/SharedState前置声明41–42 |
| F081 | 44–214 | 主类public声明，含分配/COM宏49/52；AddItem:67–71为B08 inline引用 |
| F081 | 215–233 | protected HrFindInterface / Run声明 |
| F081 | 234–315 | private SubArcMethod成员函数指针typedef235–239；构造/析构/Init；复制和赋值仅声明259–266；OCX、错误与转换入口 |
| F081 | 317–377 | 单步arc、多步arc声明 |
| F081 | 379–492 | action-state arc声明 |
| F081 | 495–606 | 能力、进度、事件、辅助/映射声明；574–594及602–606 static inline仅引用B08，不计B07定义 |
| F081 | 608–740 | immutable/general/外部Avalon/shared/WMP/state-thread/UI状态字段；CriticalSectionGuard_t:739 |
| F081 | 741–795 | 嵌套栈类，内含节点744–756；字段758–760；public方法声明762–794 |
| F081 | 797–814 | 主类尾部栈实例/状态/config/shutdown字段；811–813 DBG_ANALYSIS字段；814主类结束 |
| F081 | 815–817 EOF | 816包含B08 inl |

## 类型与非方法条目

| 类型/条目 | 定位与归属 | 处置 |
|---|---|---|
| CWmpStateEngine : public CStateThreadItem, public CMILCOMBase | h:44–814；cpp主类区域及尾部回返 | 主类方法已登记001–008八页81定义；其余PendingExpansion |
| CWmpStateEngine::SubArcMethodStack | h:741–795；cpp:4436–4569 | 嵌套栈，单独展开；不得藏入主类一项 |
| CWmpStateEngine::SubArcMethodStack::SubArcMethodItem : ListNodeT<SubArcMethodItem> | h:744–756；cpp:4416–4434 | 节点静态Create与分配宏分开登记 |
| SubArcMethod / CriticalSectionGuard_t | h:235–239 / 739 | typedef，不作为显式可执行方法 |
| CMediaEventProxy / SharedState | h:41–42 | 仅前置声明，不新增类型实现/方法分母 |
| 复制构造/赋值 | h:259–266 | DeclarationOnly；全树定义定位Unknown，不计本页known，不断言无定义 |
| 自由函数/额外局部类型/闭包 | cpp全文件剩余定义区 | 未完成逐签名排除，PendingExpansion / 数量Unknown；不能写零 |
| DECLARE_METERHEAP_CLEAR / DECLARE_COM_BASE / MtExtern / MtDefine | h:24–25,49,52,746；cpp:27–28 | 宏展开可执行体、继承COM/基类及分配ABI闭包Unknown，单独支持队列，不凭宏名虚造签名 |
| DBG_CODE / DBG / DBG_ANALYSIS / SEEK_GRANULARITY / WPP | h:27–39,811–813；cpp:23,25,1329–1331 | 配置/生成支持未审；变体分母Unknown |

证据：分段读取完整h结构；cpp首部、首批签名/边界、区域标记文本检索与尾部边界读取；未逐行深读整份cpp，未做方法行为判定。中段内部函数/条件编译完整闭包仍PendingExpansion，不把本表当全签名目录。
候选仅沿用queue-b文件级入口IndependentMediaIdentity.cs、IndependentAudioPlaybackOwner.cs、IndependentVideoPlaybackOwner.cs；方法级mapping=NeedsEvidence，候选未审。
此前E001–E005-03 known71；本轮E005-04新增10连续完整定义M072–M081，inventory 008（27行）/checklist 008（23行）均逐文件先写后立即全文回读。B07累计known81 / Reviewed0 / NotReviewed81；M01 known473→483，Reviewed402不变。支持/类型不加方法数；声明及B08 inline去重。完整B07、M01及未枚举全局分母Unknown。
003页核实cpp:1151–1252 public余段，004页核实1253–1292 protected，头声明/SAL/宏拼写及__override对账；无显式#if/#else定义变体不代表全配置闭包，Run的DBG_CODE仍为待证支持项。候选仅粗入口、精确映射NeedsEvidence，未审；Confirmed新增0、NotImplemented新增0。
005页按cpp实际顺序完整登记1295–2125；头声明去重，析构virtual拼写差异保留；DBG初始化列表不拆方法。006页按实际顺序登记2138–2819 action入口、等待、PostSeek及stop出发arc；逐定义完整边界/h声明核实，F082完整1–98四inline归B08不重计。007页按实际顺序登记2830–3418 pause/play出发arc及scrub共13完整定义，h声明/F082去重；配置未知单列，宏/继承/ABI/WPP/配置/生成/实例闭包仍Unknown。008页续登记3431–4117能力查询、属性arc、URL与seek共10完整定义，逐项完整签名/精确body边界/h声明去重，在seek-and-scrub子区前自然收页。精确下一E005-05/M082：`HRESULT CWmpStateEngine::BeginSeekToAndScrubArc(void)`，cpp签名4129–4133、body4134–4148，h:364–367；仅续接定位，尚未登记，不加known；4118–4128为间隔/引导注释。下一页按实际顺序最多20个完整定义、自然子区优先。宏、仅声明、嵌套及尾部回返仍PendingExpansion。
后续见[展开队列](../../plans/m01-av/b07-expansion-queue.md)、[首方法页](methods-b07-001.md)、[第二方法页](methods-b07-002.md)、[第三方法页](methods-b07-003.md)、[第四方法页](methods-b07-004.md)、[第五方法页](methods-b07-005.md)、[第六方法页](methods-b07-006.md)、[第七方法页](methods-b07-007.md)及[第八方法页](methods-b07-008.md)（[同号checklist](../../checklists/m01-av/methods-b07-008.md)、[review索引](../../reviews/m01-av/index.md)）。Stage2父框不勾；x86/x64/托管NotRun；全部13模块二阶段全局完成且另获授权前Stage3GlobalLocked。无委派、终端、脚本、构建测试、源码修改或artifacts整理。
