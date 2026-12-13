# M07 D-perf：计数源与本地定义覆盖

<a id="d-perf-counter"></a>

[定义账](methods-d-perf.md#f011-perf) · [原组](checklist-001.md#d-perf-task) · [物理账](../../inventory/m07-text/files-001.md#L24-L25)。实读原 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/glyph/perf.h:164–198`，仅交付自由函数 **F011:M008 `__forceinline static UINT64 ReadTicksCounter()`**（165–168）。仅宏已定义时存在，函数为翻译单元内静态定义，只有 `__asm rdtsc;`，没有 C++ `return`、架构保护、替代分支、串行指令或错误通道。源码意图取处理器时间戳计数，不是墙钟或 QueryPerformanceCounter；64 位值是否按目标 ABI 返回、频率和跨核可比性不从源码推定。原侧直接消费为 F011:M009/M010 的起止采样，结束减开始后交 `Update`，不重复计方法。宏禁用时采样宏为空，不求值。

候选根 `WpfGfxShape/Code/WpfGfxShape` 实查 `ReadTicksCounter|__rdtsc|QueryPerformanceCounter` 无匹配；不排除其他时钟或外部入口，和前批诊断链搜索一起限定候选未定位的证据。P1（有效宏、平台、候选）与 P3（实际返回 ABI、计数口径及线程约束）留 D-perf 原 owner：取得目标项目定义、工具链与调用配置，再核生成的采样边/未来验证读数与顺序；P2 留原账。未构建也未采样。

**本地静态定义覆盖门：** 原组仅 F010/F011；F010 一个签名的两个互斥定义体已审、外部声明去重；F011 十个显式定义均已审，宏展开对象和隐式成员不增加定义键。F010/F011 本地定义审查差集为空；本批静态 Reviewed +1、定义体 +0。P1–P3、支持与正式组验收仍待证；不据局部闭合推定 M07 完整分母或正式验收。四格 NotRun，Stage3GlobalLocked。
