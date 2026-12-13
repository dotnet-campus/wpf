# M07 S-storage：F008 计量及活实例计数支持

<a id="s-storage-meter"></a>

[原组](checklist-001.md#s-storage-task) · [构析和分配本体](methods-s-storage.md#cglyphrunstorage) · [物理账](../../inventory/m07-text/files-001.md#L22)。本批不重审构析、分配或硬件缓存方法；仅核两条非方法支持链。

- **分配跟踪。** `core/glyph/glyphruncore.cpp:22–24,120–125`：F008 包含 `precomp.h`，以 `MtDefine(CGlyphRunStorage, CGlyphRunResource, "CGlyphRunStorage")` 声明标签生产点，`WPFAllocClear` 经 `Mt(CGlyphRunStorage)` 消费；父标签在 `core/resources/glyphrunslave.cpp:18`。`shared/inc/AvalonDebugP.h:192,214–235`：`PERFMETER` 已定义时宏展开为全局数据，初始化调用 `DbgExMtRegister`，`Mt` 读该标签；未定义时不生成该标签，`Mt` 展开为 `(#x,0)`。两支均没有 F008 新方法键；不推项目实际宏、静态初始化顺序、分配记录或产物绑定。[PCH/配置](support-a-build-pch.md#acceptance-pending)留原 owner。
- **活实例计数。** F008:26 定义零初值 `volatile LONG`，F009:26 声明，F009:50 构造时 `InterlockedIncrement`，F008:37 析构时 `InterlockedDecrement`；不取决于上述 metering 分支，也不是成功初始化或缓存条目数。原 `WpfGfx` 同词检索另定位 `core/hw/d3dglyphbank.cpp:32,274–284`：新建 tank 时已有 tank 或数值严格大于 20 则选最大高度，否则选 `RoundToPow2(uHeight)`；重用 tank 不走该判断。只回链 M08 消费，不推读数同步、跨线程快照或运行性能。
- **候选与余项。** `WpfGfxShape/Code/WpfGfxShape` 实查 `g_uiCMILGlyphRunCount|GLYPHRUNCOUNT_THRESHOLD|MtDefine|GlyphBank|GlyphAtlas`，命中托管 glyph bank 与调用处；实读 `Core/Direct3D9GlyphModel.cs:121–177`，所见为字典 `_entries.Count`、容量及按 stamp 淘汰，不是原活实例计数/分配标签的已证替代。未排除其他外部遥测或异名路径。由 S-storage 保留支持待证：用有效宏/绑定和实际目标入口核标签及寿命计数；由原缓存 owner 核尺寸策略，不在本批启动运行。

F008 两个非方法职责已展开；定义与 Reviewed 净增 0。有效配置、产物与运行均未证；F009 声明缺口 L3 未改，正式门不动。
