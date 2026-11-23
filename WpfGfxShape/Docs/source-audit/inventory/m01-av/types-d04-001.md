# D04 类型、声明与支持边界

[方法清单](methods-d04-001.md) · [独立框](../../checklists/m01-av/methods-d04.md) · [组队列](../../plans/m01-av/queue-d.md)

S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；C=`WpfGfxShape/Code/WpfGfxShape/`。本页为新短分页，不占用methods-004/types-004历史或未来编号。

## 全文件实读与去重

- F037：S+core/av/mediaeventproxy.cpp，1–425完整实读；分段1–148、139–279、273–365、361–425，截断重叠已补。12显式定义，无独立自由函数/模板/匿名可执行闭包。
- F038：S+core/av/mediaeventproxy.h，1–166完整实读；134–166补尾。2具名类型：CMediaEventProxy（26–165）；private嵌套EventItem（65–140），继承CStateThreadItem和CMILCOMBase。12配对声明不重计定义。
- F038:69展开DECLARE_METERHEAP_CLEAR的6算符；72展开DECLARE_COM_BASE的3 COM方法，共9宏inline。宏本体实读S+shared/util/UtilLib/MemUtils.h:221–245及common/shared/milcom.h:24–57。基类继承定义由原owner计数，不再复制进D04。
- 已知有限分母：21定义（12显式+9宏inline），另4仅声明，不混为25定义。配置/生成/包含闭包Unknown，不能称全模块完整分母。

## 仅声明（四项支持处置已交付，不计定义Reviewed）

逐项原位置、定义搜索边界及候选性质见[独立支持review](../../reviews/m01-av/d04-declaration-support.md)。四项均SourceLocated(declaration) / SupportDispositionDelivered；mapping仍NeedsEvidence，definition-review不适用；下表原NeedsEvidence不表示缺实现。

| 键 | 完整签名 | source | 映射/处置 |
|---|---|---|---|
| D04-D001 | CMediaEventProxy::EventItem::EventItem(__in const EventItem &) | F038:125–127 | private禁复制声明；无本组定义，NeedsEvidence；候选托管引用不是复制构造映射 |
| D04-D002 | EventItem & CMediaEventProxy::EventItem::operator=(__in const EventItem &) | F038:129–132 | private禁赋值声明；NeedsEvidence，不推NotImplemented |
| D04-D003 | CMediaEventProxy::CMediaEventProxy(__in const CMediaEventProxy &) | F038:150–152 | private禁复制声明；NeedsEvidence |
| D04-D004 | CMediaEventProxy & CMediaEventProxy::operator=(__in const CMediaEventProxy &) | F038:154–157 | private禁赋值声明；NeedsEvidence |

## 支持、配置未知及CandidateOnly（不填零方法）

- D04-S001：F037:21–25的precomp.hpp、mediaeventproxy.tmh、两MtDefine及F038:24 MtExtern；包含/生成/WPP/Mt适用分支及生成可执行数量Unknown，NeedsEvidence。非方法支持不据Mt名字直接造方法。
- D04-S002：宏包装中的PERFMETER/DBG、SAL、STDMETHOD/STDMETHODIMP调用约定、size_t/x86/x64、异常/new配置未知；六算符为已见宏本体，不虚构其他配置分母。MemUtils与milcom来源为跨owner证据，不再计新物理文件。
- D04-S003：F038:142–145 maximumEventPacketSize=4096，159–164字段/guard typedef；数据/锁/包结构producer-consumer在F037:182–184、295–369；AVEventData布局和真实调用接入未完整闭包，NeedsEvidence。
- D04-S004：候选C+Core/Av/MediaEventProxy.cs:1–173实读；额外Invalidate、Completion/计数/结果/线程属性、Create、Enqueue、Dispose拆分、BuildPacket、EventItem.Dispose为CandidateOnly或合并候选入口，不新增原methodId；不因无同名判缺实现。MediaInstance/IndependentMediaIdentity宿主链尚待逐方法必要取证。
- D04-S005：映射/问题验收及双向对账待完成；D03-S001–S005/父门继续未勾。全13模块阶段二完成前第三阶段GlobalLocked。

x86/x64/托管=NotRun；无运行、源码修改或修复。Known不是全局分母；976组/1356文件只表示文件任务覆盖。
