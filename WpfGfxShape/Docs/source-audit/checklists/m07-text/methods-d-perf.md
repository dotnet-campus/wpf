# M07 / D-perf · 诊断计量证据账

<a id="d-perf-local"></a>

[组任务](checklist-001.md#d-perf-task) · [模块权威账](index.md#next-d-perf) · [物理清单 F010/F011](../../inventory/m07-text/files-001.md#L24) · [原队列](../../plans/m07-text/queue-001.md#L18) · [候选 C3](../../plans/m07-text/mapping.md#L13)。本页兼签名清单、静态 review 与待证账；本批只审条件化导出、正常统计更新和作用域采样。勾选不表示候选等价或运行通过。

## 编译条件及直接消费边

- 核读原 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/glyph/` 下 F010 `perf.cpp:1–38`、F011 `perf.h:1–200`。F010:23 → `precomp.h:22` → `glyph.h:28` → F011；`glyph.vcxproj:3–31,33–35,42–60` 声明原生静态库、Win32/x64/arm64 的 Debug/Release、PCH 以及 F010 编译项。只作本批包含及项目支持引用，不领取 A 组。
- F011:35 的本地 `#define ENABLE_SIMPLE_PERF` 已注释；在原 `WpfGfx` 与 `eng` 可见文本中未找到生效定义，继承、命令行或其他外部配置未证。两文件均按宏是否定义分支，不按宏值分支；不据本地默认推定实际产物。启用分支的 F011:165–168 使用 MSVC 风格 x86 内联汇编 `rdtsc`，不是头部注释所称 QueryPerformance API；源码没有架构替代，不推定 x64/arm64 可用或任何平台已构建。
- F011:190–196 两宏的启用展开分别声明累加器和作用域对象；禁用展开为空，不求值计量实参。原 `core/sw/swlib/bilinearspan.cpp:48,645–657` 给出文件作用域累加器及以 `m_uiCount` 为项目数的作用域消费点；只引用，不转移 owner。原 `core/uce/apifunc.cpp:18` 仅定位到 `DumpInstrumentationData` 的外部声明；本次同词范围内未找到另一个显式调用，不据此断定不会调用。

## 独立签名与本批 review

此前未见本组方法键，按物理定义顺序编号。F010 两个分支为同一签名的互斥定义体，各留一框；外部声明去重。F011 方法均仅在宏已定义时存在。

<a id="f010-perf"></a>

### F010：条件导出

- [x] F010:M001 `void DumpInstrumentationData()` · 25–26，宏未定义：保留函数定义，进入后无操作；本体不创建累加器、不输出。
- [x] F010:M002 `void DumpInstrumentationData()` · 28–35，宏已定义：转发至 F010:30 的静态 `CPerfAcc::m_dumper.Dump()`，无返回状态；实际顺序与文件副作用留 P2。

<a id="f011-perf"></a>

### F011：计量与作用域

- [x] F011:M001 `CPerfAcc::CPerfAcc(char const* pTitle)` · 78–91；[初始化与登记](d-perf-acc-review.md#d-perf-acc)。
- [x] F011:M002 `void CPerfAcc::Update(UINT uItemsCount, UINT64 u64Ticks)` · 92–109：正常调用取正项目数、数值可表示且串行更新时，累加项目和 64 位 tick 总量，更新每次 tick、项目数和每次整数 tick/项的极值，再计一次调用。极值用转为 `UINT` 后的 tick；每次整数 tick/项和汇总 tick/总项目数是不同统计量。没有本地锁或项目数校验；调用约束及跨线程归并未证（P3）。
- [x] F011:M003 `CPerfAcc::CDumper::CDumper()` · 115–118；[清空链头](d-perf-dumper-review.md#d-perf-dumper)。
- [x] F011:M004 `void CPerfAcc::CDumper::Add(CPerfAcc* pAcc)` · 119–123；[非拥有头插](d-perf-dumper-review.md#d-perf-dumper)。
- [x] F011:M005 `CPerfAcc::CDumper::~CDumper()` · 124；[析构委托输出](d-perf-dumper-review.md#d-perf-dumper)。
- [x] F011:M006 `void CPerfAcc::CDumper::Dump()` · 127–138；[覆盖式文件输出及失败路径](d-perf-dumper-review.md#d-perf-dumper)。
- [x] F011:M007 `void CPerfAcc::Dump(FILE* pFile)` · 145–162；[单节点输出](d-perf-acc-review.md#d-perf-acc)。
- [x] F011:M008 `__forceinline static UINT64 ReadTicksCounter()` · 165–168；[计数源及本地定义覆盖](d-perf-counter-review.md#d-perf-counter)。
- [x] F011:M009 `CPerfMeasure::CPerfMeasure(CPerfAcc& acc, UINT uItemsCount)` · 173–177：借用累加器，按值记录项目数和起始读数；不复制、不接管累加器。本批只认正常作用域内的借用。
- [x] F011:M010 `CPerfMeasure::~CPerfMeasure()` · 178–182：作用域对象正常销毁时取结束读数，以无符号差及保存的项目数更新同一累加器；不是墙钟时长，也不保证异常终止时有记录。累加器须活过本次调用（P2/P3）。

F010:30 是静态对象定义，F011:141 是其声明；宏展开的对象和 F011:39 的常量宏不是方法定义，使用点不重复计；不计隐式生成的成员。本地显式定义无未审差集；正式支持及验收仍待证。累计见[模块权威账](index.md#next-d-perf)。

## 待证（唯一 owner：M07 D-perf）

- **P1 · 有效配置及候选映射 / NeedsEvidence。** 候选根 `WpfGfxShape/Code/WpfGfxShape` 定向检索 `ENABLE_SIMPLE_PERF|SIMPLE_PERF_SAMPLES_NUM|DumpInstrumentationData|CPerfAcc|CPerfMeasure|ColorSource_Image_ScanOp|perfDump\.txt` 未命中。仅确认原侧宏消费、作用域更新和转发边；未定位候选调用边，不判缺实现或等价。后续按 A 组有效定义、平台及正常诊断输出合同核对异名或外部入口。
- **P2 · 静态对象与输出资源寿命 / NeedsEvidence。** 转发、析构输出及文件生命周期的直接定位在 F010:30–34、F011:113–141；可见输出体在打开成功后遍历登记链，并在同一体关闭文件。首批仅作支持定位；[后续 CDumper 整类本地审查](d-perf-dumper-review.md#d-perf-dumper)已交付。验收仍需核实跨翻译单元注册、显式输出与静态析构的先后，以及遍历时登记对象仍存活的条件。不认定会生成文件、只输出一次或关停时一定输出。
- **P3 · 计数口径与消费约束 / NeedsEvidence。** 后续静态回连正常消费的正项目数、计数位宽、计时来源与串行化合同；明确每次统计与整体平均的口径。现有源码不证明实际线程调度、计数稳定性或耗时单位换算。

本地盘点和有限审查不勾组父框、子门或模块及全局正式门。四格 NotRun，Stage3GlobalLocked。
