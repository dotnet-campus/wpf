# D05-P01 DLL 导出定义首窗

Owner `M10-S2-D05` · [领取](d04-p01-dll-pch.md#next) · [物理键](../../inventory/m10-abi/files-001.md#L46) · [原队列](../../plans/m10-abi/queue-001.md#L32) · [原账](checklist-002.md#d05-task) · [权威账](index.md#d05-local) · [动态](../../reviews/m01-av/index.md#m10-d05-p01-next)。仅静态盘点 `core/dll/wpfgfx.def:1–80`；未达 EOF。

`LIBRARY DLL_NAME` 在 :6，`:8 EXPORTS` 起。按物理行登记 **59 条出口声明**：:10–12 引用/查询（3）、:14 工厂（1）、:16–19 工厂/资源（4）、:21–22 位图目标（2）、:24–45 媒体及事件代理（22）、:47–50 双缓冲（4）、:52–53 流（2）、:55 系统参数（1）、:57 版本（1）、:59–72 合成/连接/通道（14）、:74–75 Player（2）、:77–78 Utility（2）、:80 SyncFlush（1）。窗内无显式 `#if`、alias、ordinal 或 DATA 标记；:80 单行声明已闭合，后续出口表从 :81 另计。本窗无方法定义，不将出口名当作方法键或实际导出。

限深生产/消费边：`wpfgfx.vcxproj:40,52,155–160` 声明目标名、`.def` 输入及链接消费 `wpfgfx.i`；`GenerateModuleDefinitionFile.targets:4–11,38–53` 声明两步预处理路径与 `DLL_NAME` 取目标名。该窗未证明有效预处理输出、原定义 owner 绑定或任何候选导出；这些归 D05 后续，须逐族回链原签名并区分候选源码声明与 PE 实际出口。

方法 +0／+0；D05 仍 `PendingExpansion`，正式分母和门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D05-P02：核 `wpfgfx.def:81–EOF` 的声明、分支与非方法标记，做全文件物理声明对账并回读生成目标余段，仍不扩审原定义 owner 或认证候选出口。
