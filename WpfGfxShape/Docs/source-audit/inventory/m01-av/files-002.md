# M01 物理文件清单 002

[前页](files-001.md)。路径前缀S、分类/纳入规则及owner同前页。revision/hash=Unknown。
本页41个唯一行；两页44+41=85，文件InventoryComplete，类型/方法InventoryIncomplete。
NE=NeedsEvidence，H=Handwritten，D=Data（仅文档用途，内容未解析，不冒称无嵌入代码）。P=Pending。

| fileId | 原始物理路径（S+） | owner | 分类 | 纳入理由/证据 | 方法枚举 | 方法页 |
|---|---|---|---|---|---|---|
| M01-F045 | playerstate.cpp | M01 | NE | 待分类/状态B | P | 待建 |
| M01-F046 | playerstate.h | M01 | NE | 待分类/状态B | P | 待建 |
| M01-F047 | playerstate.inl | M01 | NE | 待分类/状态B | P | 待建 |
| M01-F048 | precomp.cpp | M01 | H | 已读1–6，只有include；辅助F | C：本地定义0 | 本页说明 |
| M01-F049 | precomp.hpp | M01 | H | 已读1–114，include/宏/声明；辅助F | P：宏/外部声明待账 | 待建 |
| M01-F050 | PresenterWrapper.cpp | M01 | NE | C04已读1–307；分类仍待证 | C：本地13定义 | [types-c04](types-c04.md)、[001](methods-c04-001.md)/[002](methods-c04-002.md) |
| M01-F051 | PresenterWrapper.h | M01 | NE | C04已读1–97；分类仍待证 | C：13声明去重、独立体0 | [types-c04](types-c04.md) |
| M01-F052 | refdiagram.vsd | M01 | D | F13实际路径/扩展.vsd已核，仅支持数据分类；现有非ClCompile记录未重审 | Opaque / NeedsEvidence，嵌入/可执行性Unknown，不造方法0 | [支持review](../../reviews/m01-av/M01-F13-support.md)、[子框](../../checklists/m01-av/support-f13.md) |
| M01-F053 | samplequeue.cpp | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F054 | SampleQueue.h | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F055 | SampleQueue.inl | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F056 | samplescheduler.cpp | M01 | NE | 待分类/呈现C | P | 待建 |
| M01-F057 | SampleScheduler.h | M01 | NE | 待分类/呈现C | P | 待建 |
| M01-F058 | SharedState.cpp | M01 | NE | 待分类/状态B | P | 待建 |
| M01-F059 | SharedState.h | M01 | NE | 待分类/状态B | P | 待建 |
| M01-F060 | StateThread.cpp | M01 | NE | 待分类/通知D | P | 待建 |
| M01-F061 | StateThread.h | M01 | NE | 待分类/通知D | P | 待建 |
| M01-F062 | swmediabuffer.cpp | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F063 | swmediabuffer.h | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F064 | UniqueList.cpp | M01 | NE | 待分类/辅助F | P | 待建 |
| M01-F065 | UniqueList.h | M01 | NE | 待分类/辅助F | P | 待建 |
| M01-F066 | UniqueList.inl | M01 | NE | 待分类/辅助F | P | 待建 |
| M01-F067 | UpdateState.cpp | M01 | NE | 待分类/状态B | P | 待建 |
| M01-F068 | UpdateState.h | M01 | NE | 待分类/状态B | P | 待建 |
| M01-F069 | util.cpp | M01 | NE | 待分类/辅助F | P | 待建 |
| M01-F070 | util.h | M01 | NE | 待分类/辅助F | P | 待建 |
| M01-F071 | util.inl | M01 | NE | 待分类/辅助F | P | 待建 |
| M01-F072 | Wmp11ClientSite.cpp | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F073 | Wmp11ClientSite.h | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F074 | WmpClientSite.cpp | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F075 | WmpClientSite.h | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F076 | WmpEventHandler.cpp | M01 | NE | 待分类/通知D | P | 待建 |
| M01-F077 | WmpEventHandler.h | M01 | NE | 待分类/通知D | P | 待建 |
| M01-F078 | WmpPlayer.cpp | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F079 | WmpPlayer.h | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F080 | wmpstateengine.cpp | M01 | NE | 待分类/状态B | P | 待建 |
| M01-F081 | WmpStateEngine.h | M01 | NE | 待分类/状态B | P | 待建 |
| M01-F082 | WmpStateEngine.inl | M01 | NE | 待分类/状态B | P | 待建 |
| M01-F083 | WmpStateEngineProxy.cpp | M01 | NE | 待分类/状态B | P | 待建 |
| M01-F084 | WmpStateEngineProxy.h | M01 | NE | 待分类/状态B | P | 待建 |
| M01-F085 | WmpStateEngineProxy.inl | M01 | NE | 待分类/状态B | P | 待建 |

## 对账

权威物理数量为唯一fileId F001–F085；不以项目Include或扩展名代替物理路径计数。
当前分类：H=10（F003/F010–013/F019–020/F033/F048–049），B=3（F004/F005/F028），D=1（F052），NE=71，合计85。eventproxy已读证据见[methods-002](methods-002.md)；宏生成仍Unknown。
NE分类待核；不宣称任何Generated/ThirdParty已排除。
项目Include中的WmpStateEngine.cpp等大小写与磁盘不一致，使用本表实际大小写，不新增虚构物理行。
