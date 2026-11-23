# M01 B07 巨大状态机展开与审查队列

唯一串行，仅文档收尾；本轮不领取行为审查。F080/F081归B07，F082归B08。当前已知目录001–010已落盘；[头声明对账](../../inventory/m01-av/b07-header-closure.md)、[类型页](../../inventory/m01-av/types-b07.md)。目录创建完成不代表审查完成，也不是全支持闭包Ready。

## 已交付目录

| 队列片段 | 定位与稳定ID（F080前缀省略） | 目录状态 |
|---|---|---|
| E001 | cpp:46–518；M001–M012 | 001，12定义 |
| E002 | cpp:520–1150；M013–M032 | 002，20定义 |
| E003 | cpp:1164–1249；M033–M035 | 003，3定义 |
| E004 | cpp:1255–1290；M036–M037 | 004，2定义 |
| E005-01 | cpp:1295–2125；M038–M047 | 005，10定义 |
| E005-02 | cpp:2138–2819；M048–M058 | 006，11定义 |
| E005-03 | cpp:2830–3418；M059–M071 | 007，13定义 |
| E005-04 | cpp:3431–4117；M072–M081 | 008，10定义 |
| E005-05/E009–E011 | cpp:4129–4648及EOF4650；M082–M098 | 009，主类7、节点1、栈7、尾部回返2，共17定义 |
| E006–E008/E012 | 前序h:1–817核读记录逐声明关联001–010 | [有限头声明与配对去重短账](../../reviews/m01-av/reconciliation-r03-b07-e006-e008-e012.md)已交付并全文回读；不增加定义键，不验收E012/支持闭包 |
| S001本地宏定义 | h:49、52、746；F081-M001–M015 | 010新增15；inventory与checklist均已全文回读，底层支持仍Unknown |

001–009共98显式类外定义（主类90、嵌套8），010新增15；所有source/candidate框NotReviewed，声明不重复计数。短页按实际完整定义、10–20签名上限及自然子区分页；新增文档逐文件写后立即全文分段回读。

## 待证支持（不自动关闭）

- S001：CLEAR/COM本地展开已登记；WPFAllocClear/WPFFree、Mt宏、SDK/ABI、基类Internal*、模板/继承/隐式成员底层支持Unknown。
- S002：[有限既有文档分类短账](../../reviews/m01-av/reconciliation-r03-b07-s002.md)已交付并全文回读，覆盖键+0。DBG/DBG_CODE/DBG_ANALYSIS、WPP/tmh、TRACEF/IFC/RRETURN、配置/生成/实例及架构闭包仍Unknown；全局自由函数/局部类型/闭包未证零，S002和E012支持验收不勾。
- D001：复制构造、复制赋值h:259–266、WMPPlayState版IsStatePartOfSet h:588–594、SetPauseTimeOnPresenter h:291–294四项仅声明待证；不计known，不判无实现。
- X001：AddItem、ActionState版IsStatePartOfSet、EvrStateToIsEvrClockRunning、SecondsToTicks四inline归F082/B08；h引用不复制计数。
- C001：queue-b三个候选文件级入口；精确方法映射/合同及CandidateOnly反向闭包NeedsEvidence，未审候选，缺证不是NotImplemented。

## 历史目录快照：M01-F080-M001 Create（不调度）

当前唯一入口见[动态索引](../../reviews/m01-av/index.md)。

见[inventory 001](../../inventory/m01-av/methods-b07-001.md)及[checklist 001](../../checklists/m01-av/methods-b07-001.md)：static HRESULT CWmpStateEngine::Create(MediaInstance*, bool, SharedState*, CWmpStateEngine**)，完整SAL见inventory；cpp:46–80，h:54–61。后续仅此单方法静态取证，不授权整组、不将未知支持闭包当完成；本轮不领取，不开展行为审查。复杂方法独占，后续其余方法按1–5拆分；支持待证项随证据继续记录。

当前M01 known515 / Reviewed402 / known未审113；B07 known113 / Reviewed0 / NotReviewed113。010从known500增加15，Reviewed增量0；Confirmed新增0、NotImplemented新增0。完整B07/M01/全局分母Unknown；MethodInventoryIncomplete / SupportClosureUnknown，非全组Ready。

- [ ] B07 Stage2父组（支持及候选闭包Unknown）
- [ ] M01 Stage2（完整分母Unknown）

x86/x64/托管NotRun。Stage3GlobalLocked：全部13模块二阶段完成且另获授权前禁止修复。无运行、构建测试、委派、终端脚本、源码修改或artifacts整理。
