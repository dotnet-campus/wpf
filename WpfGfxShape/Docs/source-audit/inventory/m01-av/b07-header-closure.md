# M01 B07 头声明与方法目录收尾

本页基于前序完整核读F081头1–817及001–009对应cpp定义的记录、010宏定义inventory；本轮不重新审查源码行为，不要求重读4650行cpp。010 checklist已全文回读，15项source/candidate均未勾。本页仅完成当前已知方法目录的声明对账，不代表审查完成或全支持闭包完成。

当前 R03/B07 E006–E008/E012 有限文档对账见[独立短账](../../reviews/m01-av/reconciliation-r03-b07-e006-e008-e012.md)：98条配对声明回连F080，15个宏实例沿S001，四项仅声明和四项F082转引不计入B07定义；不验收E012/支持闭包，不领取B08。动态计数和调度仅见[唯一动态索引](../../reviews/m01-av/index.md)，以下计数和旧“下一”均为历史记录。

## 唯一owner与声明对应

F080=wmpstateengine.cpp、F081=WmpStateEngine.h归B07；F082=WmpStateEngine.inl归B08。声明按owner+限定类型+方法名/参数类型/限定与定义合并，参数名、默认实参及声明/定义宏拼写差异不另计方法。下表页号均链接实际逐项签名及头行号证据；同号checklist保持未勾。

| inventory | 定义ID与头声明对应范围/类别 | 数量 |
|---|---|---|
| [001](methods-b07-001.md) | F080-M001–M012；h:54–61、76–84、172–195、503–511、538–546；Create至SetCanPause | 12 |
| [002](methods-b07-002.md) | F080-M013–M032；h:86–170、283–286、513–521、533–536；SetDownloadProgress至NewPresenter | 20 |
| [003](methods-b07-003.md) | F080-M033–M035；h:197–213；GetSurfaceRenderer、NeedUIFrameUpdate、Shutdown | 3 |
| [004](methods-b07-004.md) | F080-M036–M037；h:220–232；HrFindInterface、Run | 2 |
| [005](methods-b07-005.md) | F080-M038–M047；h:241–254、268–281、296–314；构造、析构、Init、OCX及转换入口 | 10 |
| [006](methods-b07-006.md) | F080-M048–M058；h:339–342、359–362、382–390、412–420、449–467、489–492；action及stop出发arc | 11 |
| [007](methods-b07-007.md) | F080-M059–M071；h:392–410、423–447、469–487；pause/play出发arc及scrub | 13 |
| [008](methods-b07-008.md) | F080-M072–M081；h:320–333、344–357、369–372、498–501、523–531；能力、属性、URL、seek | 10 |
| [009](methods-b07-009.md) | F080-M082–M098；h:288–289、364–367、374–377、548–572、596–600、750–755、763–794；主类7、节点1、栈7、尾部回返2 | 17 |
| [010](methods-b07-010.md) | F081-M001–M015；h:49、52、746；两个owner的CLEAR分配宏各6及主类COM宏3 | 15 |

001–009共98显式类外定义（主类90、嵌套8），010新增15头宏本地定义；不是重复登记声明。宏原文位置、实际展开签名及本地body见010；共用宏模板不合并不同owner，COM QueryInterface不与派生HrFindInterface合并。

## B08交叉引用与仅声明待证

F082既有核读记录1–98含四inline：ActionState版IsStatePartOfSet、EvrStateToIsEvrClockRunning、SecondsToTicks、AddItem。h:67–71、574–594、602–606及816只交叉引用；四项归B08，不计入B07的113。

| 仅声明项 | F081定位 | 处置 |
|---|---|---|
| CWmpStateEngine复制构造 | 259–266中的复制声明 | DeclarationOnly；全树定义/使用证据Unknown，不计known |
| CWmpStateEngine复制赋值 | 259–266中的赋值声明 | DeclarationOnly；全树定义/使用证据Unknown，不计known |
| WMPPlayState版IsStatePartOfSet | 588–594 | DeclarationOnly；不得与B08 ActionState重载合并，定义闭包Unknown |
| SetPauseTimeOnPresenter | 291–294 | DeclarationOnly；001–009无对应已登记定义，其他定义/使用证据Unknown，不断言不存在 |

## 本轮有限四项支持处置（覆盖上表待搜状态）

[四项独立支持review](../../reviews/m01-av/M01-B07-declaration-support.md)已写后全文回读。工作区根有限递归名称/const引用搜索完成：复制构造与赋值仅命中H260/265，结合H256–258禁止复制赋值意图分类；WMP重载仅声明，F082同名ActionState定义归B08且不可替代；SetPauseTimeOnPresenter仅H292声明命中。无定义命中保持Unknown，不判不存在/NotImplemented；不新增known/Reviewed。
- [x] 四项声明、意图及跨组归属分类完成（有限搜索证据见review）。
- [ ] 四项定义/使用/配置/支持闭包已证。
- [ ] B07 Stage2验收（113已知定义已静态Reviewed，不是父组验收）。

本轮起点M01 Reviewed515/known515、B07 Reviewed113/known113；下方402/0和Create续接为历史目录快照，不再作为当前状态。B08本轮展开及计数以review索引最新节为准。

## 未关闭支持与门禁

S001：010仅落本地宏定义；WPFAllocClear/WPFFree、MtExtern/MtDefine/Mt、SDK STDMETHOD ABI配置、CMILCOMBase/Internal*、List/ListNodeT、继承/模板/隐式成员底层支持闭包仍Unknown。
S002：DBG_CODE/DBG/DBG_ANALYSIS、TRACEF/IFC/RRETURN、WPP/tmh、生成/配置/实例及双架构闭包仍Unknown。自由函数/局部类型/闭包的全局排除未证，不写零，不伪称全局完整。
C001：候选仅queue-b三个文件级入口；精确方法映射、合同及CandidateOnly反向闭包NeedsEvidence，未审候选，缺证不判NotImplemented。

当前M01 known515 / Reviewed402 / known未审113；B07 known113 / Reviewed0 / NotReviewed113。完整B07/M01/全局分母Unknown；MethodInventoryIncomplete / SupportClosureUnknown，非全组Ready。Confirmed新增0、NotImplemented新增0；x86/x64/托管NotRun。

唯一下一首行为M01-F080-M001 Create单方法：定义cpp:46–80，头声明h:54–61，见001；本轮不领取、不审、不勾。目录创建完成不代表审查完成，后续支持待证项不因转入单方法队列而关闭。

- [ ] B07 Stage2父组（支持及候选闭包Unknown）
- [ ] M01 Stage2（完整分母Unknown）

Stage3GlobalLocked：全部13模块第二阶段完成且另获授权前禁止修复。仅文档收尾，无运行、构建测试、委派、终端脚本或源码修改。
