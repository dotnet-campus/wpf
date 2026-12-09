# M06 J · 相邻支持组紧凑账

[组页](checklist-001.md) · [队列](../../plans/m06-effects/queue-001.md) · [物理路径](../../inventory/m06-effects/files-001.md) · [模块汇总](index.md#e-list-local)。只记录配置文本和直接消费者；未评估项目。四格 NotRun，Stage3GlobalLocked。

<a id="j-build"></a>
## J-build · F006/F007

- F006 `core/fxjit/Directory.Build.Props:1–4`：搜索起点是本目录的父一级，先导入向上命中的 `Directory.Build.props`，再导入同目录 `fxjit.props`，无本地 Condition。只记录求值表达式，不宣称具体命中或 Linux 大小写可移植。
- F007 `core/fxjit/fxjit.props:1–7`：保留旧 `ClCompile.AdditionalIncludeDirectories` 后追加 `$(WpfGraphicsDir)Core\FxJit\public` 与 `compiler`。声明 `InitialTargets=D3DXUsageWarning`，本文件不定义该目标（`Graphics.props:123` 是原树文本定位）。未见本地条件、C++ 方法、任务脚本或目标体；F006/F007 是零本地源方法的配置支持片，不计类。

**J-BUILD-NE01（M06，验收待证）**：原树仅检索 `WpfGraphicsDir` 与警告目标，C0 不设行为映射；传给下游编译的最终根、导入顺序、覆盖和实际 include 命中仍待按 Win32/x64 配置取证。不得以 props 文本替代实际生效证据。正式组门保持未勾。

<a id="j-collector-build"></a>
## J-collector-build · F009/F027

- F009 `Collector/Collector.vcxproj:1–82`：Debug/Release × Win32/x64/arm64；产物声明为无 CLR 静态库 `FXJITCollector`。:33–35,81 导入 VC/WPF props 和 VC targets，:42–56 设置默认 `precomp.h` Use、`precomp.cpp` Create，保留上游 include、追加项目目录与 C4467 抑制。:58–79 显式列普通翻译单元（如 Branch、两个 f32 值类和 P_f32x4）；不从同目录文件存在推断纳入，例如 P_f32x1.cpp 未见于此显式清单。
- F027 `Collector/makefile:1–6`：注释指向 `.\sources`，仅有 `!INCLUDE $(NTMAKEENV)\makefile.def` 指令。未见本地编译清单或命令体，不能认为与 vcxproj 同源集。两份文件均为零本地源方法的配置支持，不计类。

**J-COLLECTOR-BUILD-NE01（M06，验收待证）**：C0 配置项不配行为实现。需按平台绑定实际导入、预处理定义、完整 ClCompile 集合与静态库消费者；旧入口的环境和来源未证。正式门不勾。

<a id="j-collector-pch"></a>
## J-collector-pch · F029/F030

- F029 `Collector/precomp.cpp:1–16` 唯一指令是 :14 引入本地 `precomp.h`，对应 F009:52–55 的 PCH Create；其余编译项默认 Use（:42–46）。
- F030 `Collector/precomp.h:1–33` 依次聚合 Windows/SAL、Public 类型及平台、SIMD，再引入 Compiler 侧头（:23–32）。`types.h` 与 F083 物理名 `Types.h` 有大小写差异，不能从文本担保跨环境解析。两份均读至 EOF，无本地方法、可执行宏、显式条件；传递定义不计入本组。

**J-COLLECTOR-PCH-NE01（M06，验收待证）**：证据仅限 F009/F029/F030 与 Public 清单，C0 无行为映射。实际 PCH 生产/消费、解析目标与平台条件待取证；不展开 Compiler 行为，不勾正式门。

<a id="j-typedefs-width"></a>
## J-typedefs · F082 · B01 指针宽度与包含来源（部分盘点）

范围：`Public/typedefs.h:1–100,519–581`；包含者搜索限 `core/fxjit`，命中 `PixelShader/windowsshim.h:23–26`，其在包含前设置 `__INC_XCPUNKNWN__`；未盘点受该宏影响的定义。头部有 `_WINDEF_`、`BASETYPES` 等条件，不能据头名认定各平台走同一分支。:520–528 仅在 `_UINT_PTR_DEFINED` 未设时按 `_WIN64` 选择 `UINT_PTR`；:530–571 的其他指针别名也分支。仅登记类型与转换合同，不评估生成代码。

- [ ] `__inline void *UlongToPtr(const unsigned long ul)` · F082:540–548，仅 `_WIN64`；先转换为 `ULONG_PTR`，源码注释明确零扩展。
- [ ] `__inline unsigned long PtrToUlong(const void *p)` · F082:550–557，仅 `_WIN64`；经过 `ULONG_PTR` 转回 `unsigned long`，不是保留指针全宽的持久标识合同。
- [ ] `#define PtrToUlong(p)` · F082:569，非 `_WIN64` 变体；转 `ULONG_PTR` 后转 `ULONG`。
- [ ] `#define UlongToPtr(ul)` · F082:570，非 `_WIN64` 变体；先转 `unsigned long`，再经 `ULONG_PTR` 转 `VOID*`。

**J-TYPEDEFS-NE01（M06，待证）**：以上是有位置的盘点，不是完整文件审查或候选映射；函数与同名条件宏分别保留分支，不作无条件重复定义。C0 无直接行为候选。转换符号仍为支持定位，实际选中分支及消费者待证；上列框与正式门不勾。

<a id="j-typedefs-graphics"></a>
### B02 · 图形数据与编译支持

- [x] `__inline BOOL IsRectEmpty(LPCRECT pRect)` · F082:847–850，`_WINDEF_` 保护内。对有效 RECT，任一轴边界相等或倒置即空；正宽正高非空。仅审正常坐标范围。`core/fxjit` 精确名称搜索仅命中此定义，未证本地调用者或候选等价。
- [x] `#define MAKEFOURCC(ch0,ch1,ch2,ch3)` · F082:981–985，仅未预定义时。四个单字节依次放入 DWORD 从低到高四个字节；:1023–1031、1058 的 YUV/压缩格式常量是本头直接消费者。仅记录格式编号合同，不证明像素解码或外部 ABI。

F082 剩余区段已补读至 :1379。:251–337 的整数联合、矩形/点/尺寸为布局支持（`POINTS` 的 `_MAC` 字段顺序不同），:987–1094 的 `D3DFORMAT`/`D3DPOOL` 为枚举；:1352–1369 的 `IUnknown` 仅声明且已定位的 `windowsshim.h` 包含边预设守卫。通用内存、算术、系统诊断等宏和 HRESULT 辅助项不计入本轮图形行为 Reviewed；本组不作全定义闭包。**J-TYPEDEFS-NE01** 继续保留：实际 shim 选中分支、布局/编号与平台 SDK 的对应及未审项仍待证。有限范围已交付，正式门不勾。

<a id="j-types"></a>
## J-types · F083

`Public/Types.h:1–101` 全读。:16–95 由 `_BASETSD_H_` 控制本地替代定义，含显式 8/16/32/64 位整数，`BOOL` 为 32 位、`WCHAR` 为无符号短整型；:33–41 的 `INT_PTR`/`UINT_PTR`/`size_t` 随 `_WIN64` 切换，不能从 F082 的独立 shim 断言两头共用。:97–99 的 `__STDCALL` 自有守卫，不在 `_BASETSD_H_` 内。包含来源见 F030:18、F081:14。

本文件没有本地函数体或类体，不是零可执行宏：:49 `UNREFERENCED_PARAMETER(x)` 是表达式替换；:71–77 `FAILED(hr)` / `SUCCEEDED(hr)` 按 HRESULT 符号分流；:79–93 `RRETURN(hr)`、`IFC(x)`、`IFCOOM(x)`、`ReleaseInterface(p)` 是受同名宏守卫的调用点语句，依次承担返回、失败跳转、空值置 OOM 并跳转、非空 Release 后清指针。仅作静态支持登记，不计独立函数审查或展开调用点行为。

**J-TYPES-NE01（M06，验收待证）**：C0 无行为映射；平台 SDK 守卫、真实生效宽度、宏的优先定义来源仍待绑定，正式门未勾。

<a id="j-sal"></a>
## J-sal · F080

`Public/salextra.h:1–302` 全读；F030:15–16 先包含 `sal.h` 再包含本头。本头 :15 引入 `codeanalysis/sourceannotations.h`；:17–173 仅在非 MIDL、启用 `_PREFAST_`、`_MSC_VER >= 1000` 时为缺省名称补范围、元素/字节计数、空值性和 RPC 注解；:175–298 为普通分支的空注解回退，各自有同名守卫。不把注解或空替换当运行方法或验证；未见本地类型方法、函数体或运行语句。

**J-SAL-NE01（M06，验收待证）**：直接包含边已证，C0 不配运行行为；实际由 SDK 还是此头提供最终注解、静态分析宏配置及普通编译预处理结果未证。正式门不勾。

<a id="j-warp"></a>
## J-warp · F085

`Public/warpplatform.h:1–193` 全读。:15–34 为编译警告、`C_ASSERT` 的类型声明展开、`NO_DEFAULT` 分析提示及宽文件名宏；:37–73 的诊断宏按 `DBG` 切换，本地调试实现仅在条件不成立时调用 `AssertMessage`，普通回退为空，`WarpError`/`WarpAssert` 是包装。:74–84 的计数器是结构与 extern 声明；:86–171 的 `WarpPlatform` 没有本地方法体，不展开平台实作。

- [x] `WarpPlatformAutoLock::WarpPlatformAutoLock(WarpPlatform::LockHandle h)` · F085:179–182。保存传入的既有锁句柄并调用 `AcquireLock(h)`，不创建锁、不返回状态。
- [x] `WarpPlatformAutoLock::~WarpPlatformAutoLock()` · F085:184–187。作用域退出对所存句柄调用 `ReleaseLock`，不销毁锁；这里只核配对，不证明平台锁实现。

**J-WARP-NE01（M06，验收待证）**：直接包含边见 Collector/Compiler/PixelShader/Platform 各 `precomp.h`。`core/fxjit` 对 `WarpPlatformAutoLock` 的精确查找只命中类及构析定义，无法确定外部使用或等价；C0 不配实现。先确认包含与 `DBG` 的实际绑定、并寻找有效锁句柄的普通消费者。未展开生成或执行路径；正式门不勾。
