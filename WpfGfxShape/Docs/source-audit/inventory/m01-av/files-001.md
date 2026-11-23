# M01 物理文件清单 001

基准revision/hash=Unknown。原始路径前缀 S=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/`；表中路径均拼接S，保留实际大小写。
owner全部M01。递归maxResults=500与非递归maxResults=150两次目录结果一致、无截断、无子目录：精确物理文件分母85。
本页44行；[后页41行](files-002.md)，合计85个唯一fileId，物理InventoryComplete；类型/方法InventoryIncomplete。
分类NE=NeedsEvidence（尚未核文件内容，不凭扩展名认定生成/第三方或排除）；H=Handwritten；B=Build。
纳入规则：H纳入方法扫描，NE保留待分类并扫描，不提前排除；B不进手写方法分母但保留生成/配置合同。
状态P=Pending（方法数量Unknown）；C=枚举完成。子域只是排程标签，不改变物理owner。

| fileId | 原始物理路径（S+） | owner | 分类 | 纳入理由/证据 | 方法枚举 | 方法页 |
|---|---|---|---|---|---|---|
| M01-F001 | activate.cpp | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F002 | activate.h | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F003 | av.h | M01 | H | 已读1–45，聚合include；辅助F | C：本地定义0 | 本页说明 |
| M01-F004 | av.targets | M01 | B | 已读1–29，WPP生成；辅助F | 非方法，生成未知 | 见队列 |
| M01-F005 | av.vcxproj | M01 | B | 已读1–92，静态库；辅助F | 非方法 | 见队列 |
| M01-F006 | avloader.cpp | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F007 | avloader.h | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F008 | avtrace.cpp | M01 | H | F04报告已全文分类1–73，DBG；生成/配置未验收 | 已知2定义Reviewed，生成Unknown | [F04唯一库存](methods-f04.md) |
| M01-F009 | avtrace.h | M01 | H | F04报告已全文分类1–140，WPP输入/宏/声明 | 两声明归F008，宏生成Unknown | [F04唯一库存](methods-f04.md) |
| M01-F010 | ClockWrapper.cpp | M01 | H | 已读1–151，后续未读；呈现C | P | 待建 |
| M01-F011 | ClockWrapper.h | M01 | H | 已读1–162，后续未读；呈现C | P | 待建 |
| M01-F012 | CompositionNotifier.cpp | M01 | H | 已读1–217；通知D | C：8定义 | [001](methods-001.md) |
| M01-F013 | CompositionNotifier.h | M01 | H | 已读1–91；通知D | C：8声明+2仅声明 | [001](methods-001.md) |
| M01-F014 | d3ddevicewrapper.h | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F015 | DummyPlayer.cpp | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F016 | DummyPlayer.h | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F017 | dxvamanagerwrapper.cpp | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F018 | dxvamanagerwrapper.h | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F019 | eventproxy.cpp | M01 | H | 已全文读1–267/通知D | 已知12；WPP未知 | [002](methods-002.md) |
| M01-F020 | eventproxy.h | M01 | H | 已全文读1–107/通知D | 已知宏inline6；声明去重 | [002](methods-002.md) |
| M01-F021 | EvrFilterWrapper.cpp | M01 | NE | 待分类/呈现C | P | 待建 |
| M01-F022 | EvrFilterWrapper.h | M01 | NE | 待分类/呈现C | P | 待建 |
| M01-F023 | evrpresenter.cpp | M01 | NE | 待分类/呈现C | P | 待建 |
| M01-F024 | EvrPresenter.h | M01 | NE | 待分类/呈现C | P | 待建 |
| M01-F025 | EvrPresenter.inl | M01 | NE | 待分类/呈现C | P | 待建 |
| M01-F026 | fakepp.cpp | M01 | NE | 待分类/呈现C | P | 待建 |
| M01-F027 | fakepp.h | M01 | NE | 待分类/呈现C | P | 待建 |
| M01-F028 | frewpp.ini | M01 | B | av.targets指向Release WPP配置；辅助F | 非方法，内容待读 | 见队列 |
| M01-F029 | globals.cpp | M01 | H | 全文1–30，双包含/DECLARE_GLOBALS支持；配置待证 | C：本地显式定义0，外部Unknown | [F05支持库存](support-f05.md) |
| M01-F030 | globals.h | M01 | H | 全文1–48，五常量/声明定义宏支持；来源及配置闭包未验收 | C：本地显式方法0，五数据不计方法 | [F05支持库存](support-f05.md) |
| M01-F031 | hwmediabuffer.cpp | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F032 | hwmediabuffer.h | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F033 | internal.h | M01 | H | 已读1–111，接口/自由函数声明；辅助F | P：声明去重待做 | 待建 |
| M01-F034 | mediabuffer.cpp | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F035 | mediabuffer.h | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F036 | mediabuffer.inl | M01 | NE | 待分类/surfaceE | P | 待建 |
| M01-F037 | mediaeventproxy.cpp | M01 | NE | 待分类/通知D | P | 待建 |
| M01-F038 | mediaeventproxy.h | M01 | NE | 待分类/通知D | P | 待建 |
| M01-F039 | MediaInstance.cpp | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F040 | MediaInstance.h | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F041 | MediaInstance.inl | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F042 | milav.cpp | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F043 | milav.h | M01 | NE | 待分类/入口A | P | 待建 |
| M01-F044 | milav.inl | M01 | NE | 待分类/入口A | P | 待建 |

未核内容不得推断方法数为0。av.h只聚合外部定义，不复制被包含文件分母。
全模块known list为26个已知可执行实体（8+18），不是模块方法分母；详细枚举仍Incomplete。85文件唯一组与未展开范围见[队列](../../plans/m01-av/queue.md)。
