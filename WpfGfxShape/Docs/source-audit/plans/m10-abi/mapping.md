# M10 候选exports / ABI实际入口

[索引](index.md) · [队列](queue-001.md) · [依赖](dependencies.md)
C=`WpfGfxShape/Code/WpfGfxShape/`，下列候选路径相对C；不是原文件分母。
实际枚举Abi目录44文件及生产根；在Abi按UnmanagedCallersOnly、EntryPoint、StructLayout内容定位。
搜索有逐文件命中行数/行文本截断，仅取已显示入口；不是完整导出、签名或布局清单。
全部NeedsEvidence / NotReviewed / GateClosed；方法Unknown，x86/x64=NotRun。

| 键 | 实际候选入口 | 定位合同及未决 |
|---|---|---|
| K0 | Abi/ComIdentityExports.cs:8–17 | MilVersionCheck、MILAddRef/Release/QueryInterface属性命中；GUID、vtable与寿命待核 |
| K1 | Abi/BitmapRenderTargetExports.cs:62/78/163/202/391；同目录.Drawing.cs、.Internal.cs、.Layers.cs | factory及位图目标入口；后三文件为目录确认邻近合同，完整接口和失败路径未核 |
| K2 | Abi/BitmapSourceExports.cs:9；Abi/ColorContextExports.cs:10/17/24；Abi/DoubleBufferedBitmapExports.cs:33/73/83/86；Abi/ManagedStreamExports.cs:64/111 | WIC、位图、双缓冲和流；codec factory类映射Unknown |
| K3 | Abi/NativeBitmapBrushLayout.cs:7/21/30/37；Abi/NativeResourceBrushRealization.cs:12/68–116；Abi/NativeImmediateSolidRealization.cs:10/21/205–237；Abi/MilEffectList.cs:160–237 | 布局与std/thiscall属性实际命中，不证明原brush/shader/light/mesh类完整对应 |
| K4 | Abi/ProjectedBoundsExports.cs:9；Abi/GeometryExports.cs:10–247；Abi/TileMappingExports.cs:10；Abi/PixelBufferExports.cs:9 | 3D投影、几何、tile及copy边界；原几何方法owner仍M02/M04，光照/mesh完整对应未定位 |
| K5 | Abi/SystemPolicyExports.cs:11–34；Abi/PerformanceInstrumentation.cs:13；Abi/PartitionManagerExports.cs:58/84/90 | 系统策略、资源、perf及partition入口；DllMain/加载锁/卸载的候选合同未定位 |
| K6 | Abi/UceChannelExports.cs:40–463；Abi/UceChannelExports.Notifications.cs:9–52；Abi/HwndBindingExports.cs:26–51 | channel/通知/锁/HWND导出；原UCE实现归M02，不移到M10 |
| K7 | Abi/MediaExports.cs:11–79；Abi/EventProxyExports.cs:37；Abi/RetailPlayerExports.cs:9/12；Abi/InteropDeviceBitmapExports.cs:195/395/408/440；Abi/GlyphOutlineExports.cs:34/68 | .def的媒体、事件、player、interop、glyph邻近入口，原方法分别留原owner |
| K8 | 未定位MediaControl四个导出或独立控制共享区对等入口 | 生产根递归精确搜索MediaControl_Attach/CanAttach/Release/GetDataPtr无命中；只证明这四串未命中，不证明缺实现 |
| K9 | WpfGfxShape.csproj、NativeMethods.txt（根目录确认）；Abi/NativeAotAbiProbe.cs:20–21；Abi/RuntimeHeapDiagnostic.cs:17 | 项目/生成引用待核；两个WpfGfxShape_*入口为CandidateOnly线索，不进入原方法分母、也不是运行证据 |

## 原始入口证据及使用限制

- 全文读取R/core/dll/wpfgfx.def:1–141及core/control/dll/milctrl.def:1–14；后者列四个MediaControl导出。
- include/exports.cs:1–50为托管前端说明；include/wgx_exports.cs:1–45实际见MILRenderTargetBitmapGetBitmap/Clear的DllImport；control/dll/exports.cs:1–60为Graphics Control Debug Lib前端/结构开头。仅局部结构读取，不声称全文核读。
- GraphicsInclude.nativeproj:1–39全文确认两份SchemaFile、gencode.pl输入及.h/.cs输出/Copy引用；只读XML，未执行任何Target。
- 正式批次需从.def→项目条件→原声明/定义→托管导入/消费者→候选EntryPoint/完整签名逐项建矩阵。名字一致不证明ABI或行为等价。
- 无独立PCH/项目/控制/生成器对应时保持NeedsEvidence，不将托管默认机制当替代证据；完整生成输出转M12引用，不重复归组。
- 候选共享入口仅指搜索起点；无方法页、不升级CandidateMapped、Equivalent、Passed或NotImplemented。
