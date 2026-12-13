# D02-P01 DLL sources 导入与消费

Owner `M10-S2-D02` · [领取](d01-p03-entry-support.md#next) · [物理键](../../inventory/m10-abi/files-001.md#L42) · [原队列](../../plans/m10-abi/queue-001.md#L29) · [原账](checklist-002.md#d02-task) · [权威账](index.md#d02-local) · [动态](../../reviews/m01-av/index.md#m10-d02-p01-next)。

实读 `core/dll/dllsources.inc:1–71` 至 EOF：仅注释、变量赋值与续行，无可执行方法定义。:11 将自身附到 `SOURCES_USED`，不是导入语句。:17–32 声明 SDK/Windows 导入库；:39–45 声明与 DLL 出口相关的本地库；:56–71 声明内部链接输入，含 `hw.res`、`DWrite.lib`。`av.lib` 同时在后两张声明表，仅记重叠，不推断有效链接次数。文件无显式 x86/x64 或 Debug/Release 条件；`$(O)`、`$(WGX_DEBUG_LIB)` 等实值由外部配置提供，EOF 保留续行事实，不推断工具解析结果。

预期消费仅由注释描述（历史 DLL／测试链接）。在 `src` 搜文件名、全工作区搜三变量名只命中自身；所核 `wpfgfx.vcxproj:51–54,94–108,155–162` 独立声明依赖、项目引用和 `.def` 生成目标，并未在这些范围证明消费此 `.inc`。实际导入者、外部变量提供者及有效架构配置均留 D02 `NeedsEvidence`；下一动作是定位历史 sources 父项或有效配置证据，核输入、求值与链接消费者；不能判文件失效或将项目重叠库认作直接导入。

交付 1 个支持文件键，方法 +0／+0，见权威账。D02 保持 `PendingExpansion`，正式分母和门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D03-P01：依[队列](../../plans/m10-abi/queue-001.md#L30)只核 `core/dll/milcore.rc` 全文、资源/版本输入、条件与项目消费，不扩审资源模板 owner。
