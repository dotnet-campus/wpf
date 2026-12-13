# HD03 设备日志：独立静态证据

<a id="hd03-methods"></a>

[物理账](files-delta-001.md) · [审查入口](../../checklists/m08-device/delta-001.md#hd03)。实读 `core/hw/d3dlog.cpp` 1–114、`core/hw/d3dlog.h` 1–87 至 EOF。键前缀 `M08-HDF`；全表 `SourceLocated / Reviewed / Unmapped`，均在 `#if DBG`，无非 DBG 替代体。

| 键 | 限定签名／物理行 | 静态合同 |
|---|---|---|
| 005-M001 | `void CD3DLog::Dump()` 40–54 | 标签未启用或文件打开失败即返回；成功才推进文件名第 9 下标字符。文本写头、当前指针之前的各帧、尾，然后关文件；不含当前未结帧。实际名从 `d3dlog0.txt` 起，不是注释所称 XAML。 |
| 005-M002 | `void CD3DLog::DumpHead()` 56–91 | 写固定标题；按字段名分行，每列每行至多 9 字符并补空格，直至全部列耗尽。 |
| 005-M003 | `void CD3DLog::DumpTail()` 93–96 | 写分隔线。 |
| 005-M004 | `void CD3DLog::DumpRow(const D3DLogFrame*)` 99–109 | 按字段序写左对齐十进制整数并换行。 |
| 006-M001 | `CD3DLog::CD3DLog()` 71 | 指当前到缓冲首项；正文不单独清计数。 |
| 006-M002 | `CD3DLog::~CD3DLog()` 72 | 调用 Dump，仍受标签运行时判断。 |
| 006-M003 | `void CD3DLog::OnPresent()` 73 | 指针只在未达末项时前移；容量固定，不绕回。 |

## 条件、宏、数据与归属

实现 26–112、头 33–85 包围全部正文；头 21–27 切换 `D3DLOG_ENABLED` 1/0 与 `IF_D3DLOG` 标签判断／空展开。头 29–31 的增量、赋值、加值经后者操作当前帧，非 DBG 无操作。头 39–54 定义 15 项 X-macro 单一顺序，头 60–62 展开枚举、实现 35–36 展开列名；两处为数据展开，不是方法体。实现 28 文件名、32–38 列名数组，头 37 容量 100、65/74/76–78 字段均不计方法；实现 30 与头 35 配对标签（声明处默认 FALSE 是宏实参，不推断运行设置）。头 79–82 四声明回配四实现；无显式模板实例。

实现 24 PCH、项目 69、`hw.h` 30 只证静态纳入。`d3ddevice.cpp:3232` 以 `IF_D3DLOG` 调用 `OnPresent`，`d3dglyphpainter.cpp:165–176` 以 `D3DLOG_ENABLED` 保留诊断分支；只作原 H02/H06 消费边，不重复计键，不证明有效宏或实际输出。

## 候选与差集

候选源码按 `D3DLOG|d3dlog0|RecordFrameMetrics|Direct3D9FrameMetrics` 检索；相关命中 `Code/WpfGfxShape/Core/Direct3D9Device.cs:26,4149–4160` 的 `ConsumeFrameMetrics()` 将顶点/图元计数交给可选回调后清零，不是 DBG 标签、15 字段和文本落盘的同一合同。七键仍无确立映射；不把有限检索当作未实现证明。

组内显式体位及规范键各 7（4 实现＋3 头，全部 DBG），双向显式差集为空；非 DBG 源支路零方法体不是生产配置结论。有效条件、绑定、候选映射及验收待证；四格 `NotRun`，`Stage3=GlobalLocked`。
