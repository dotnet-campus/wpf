# D03-P01 DLL 资源与版本

Owner `M10-S2-D03` · [领取](d02-p01-dll-sources.md#next) · [物理键](../../inventory/m10-abi/files-001.md#L43) · [原队列](../../plans/m10-abi/queue-001.md#L30) · [原账](checklist-002.md#d03-task) · [权威账](index.md#d03-local) · [动态](../../reviews/m01-av/index.md#m10-d03-p01-next)。

实读 `core/dll/milcore.rc:1–9` 至 EOF，只有注释及两个包含（:6 `NativeVersion.rc`、:8 `wpf-etw.rc`）；无本地方法定义、显式架构/配置分支或版本字段。`wpfgfx.vcxproj:48–50,72–74` 配置共享 Tracing 资源搜索路径并声明 `ResourceCompile` 消费 `milcore.rc`，不证明有效资源已写入 DLL。

共享 `Tracing/resources/wpf-etw.rc:1–3` 声明语言 `0x9,0x1`、消息表 `MSG00001.bin` 和 `WEVT_TEMPLATE` 数据 `wpf-etwTEMP.BIN`，两路径已定位，只核存在性。`Tracing/EventTraceCodeGen.cmd:36–45` 文本将这三项列为原生生成输出并声明 manifest 到 `mc.exe` 的生产边，本次未执行、不验证输出。工作区按名查不到 `NativeVersion.rc`；`src/Microsoft.DotNet.Wpf` 的文本命中为各 RC 消费者，无可确认版本生产边。资源模板与生成件只作共享引用，不扩 owner 或计方法。

D03 保留版本源/字段、条件求值、实际资源编译输入和原/候选 DLL 资源对照待证；下一动作是追版本输入及有效资源路径，再核产物版本与 ETW 资源，不能将未定位判为缺资源。交付 1 个支持文件键，方法 +0／+0；`PendingExpansion`，正式分母和门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D04-P01：依[队列](../../plans/m10-abi/queue-001.md#L31)合核 `precomp.cpp` 与 `precomp.hpp` 的 PCH 生产、包含/宏、消费者和定义可见性；不扩审包含目标的方法。
