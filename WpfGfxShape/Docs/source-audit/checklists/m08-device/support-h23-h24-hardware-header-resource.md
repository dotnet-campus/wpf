# M08 H23／H24 · A／CA：硬件聚合头与资源脚本接线

<a id="h23-h24-hardware-support-review"></a>

[物理归属](../../inventory/m08-device/files-001.md#L40-L42) · [队列](../../plans/m08-device/queue-001.md#L26-L28) · [组清单](checklist-001.md#h23-task) · [局部结转](index.md#h23-h24-hardware-support-local)

H23 `hw.h` 和 H24 `hw.rc` 同属 A／CA、队列直接相邻，原文件全文分别为 L1–110、L1–12。两者不互含，但 [H23:108][hw] 与 [H24:10][rc] 都直接写了 `ShaderAssemblies\Shaders.h`，且 [H25:42–59][proj] 为 C++ 与 RC 都声明 `$(ResourceFileIncludePath)`。因此共记一个轻量静态支持包；H23、H24 仍各占原组及原文件键，不并入 H22、H25 或生成链。

## H23 · 明文包含顺序与消费者

- [H23:17–39][hw] 先置状态表／管理器，随后是资源 → 纹理／表面 → 可锁／显存纹理 → 软件回退；统计、日志在字形 bank 前，顶点在几何前，延迟边界在画刷上下文前。L41–76 是顶点缓冲、着色器与色源、管线构建、画刷、渲染目标数据；例如 `HwColorSource.h`（44）先于 `HwPipeline.h`（60），后者先于 `HwPrimaryColorSource.h`（65）与 `HwBrush.h`（69）。这些是文本先后；`needs` 注释不是实测依赖。L82–83 注释列了 `d3dglyphrun.h`，实际 `d3dglyphrun.h` 在 L88，位于设备头之后、字形绘制器（89）之前，不把注释记成包含边。
- [H23:78–108][hw] 的尾部从 marker、caps、设备、交换链延伸到字形、栅格器、渲染目标、设备管理及互操作，最后是 `HwUtils.h`、`HwShaderEffect.h` 和 `ShaderAssemblies\Shaders.h`。marker 例：`gpumarker.h:23` 给出类定义，`d3ddevice.h:62,1058–1059` 是前置声明／指针队列，`d3ddevice.cpp:6374` 才是有体消费者里的构造表达式；不由顺序推断设备头离开聚合头就必然不能编译。不重计 [H22 或 H02 B31/B32](index.md#h22-gpu-marker-local)。
- WpfGfx 源内按字面 `#include` 查得直接消费者：`core/{api,av,hw,meta,resources,uce}/precomp.hpp` 分别为 L59、43、63、44、61、71，另有 `core/glyph/precomp.h:32`、`core/sw/swlib/precomp.hpp:70`、`core/targets/BaseSurfRT.cpp:469`。本地 [H78 `precomp.hpp`:63][pch] 取 H23，`precomp.cpp:6` 包含 PCH 头；`BaseSurfRT.cpp:464–472` 在显式实例化前直接包含 H23，硬件层类型由 `hw.h:92` 所含 `hwsurfrt.h:23` 给出。实例化属于消费者，子头的类型／方法声明或内联定义留各原归属，不记作 H23 自有定义。H23 全文只有注释与包含指令，无本地类型／函数声明、函数体、条件块或保护指令。

## H24 · 资源声明与实际调用点的区别

- [H24:6–11][rc] 依次包含 `<windows.h>`、`Shaders.h`、`Shaders.rc`、`ShaderAssemblies\Shaders.h`、`ShaderAssemblies\EmbeddedShaders.RC`；本体无独立资源条目、C++ 方法体或本地条件。`Shaders.h`（H80）L23–38 是文字着色器 ID 宏 100–115，`Shaders.rc`（H81）以同名符号声明内联 `RCDATA`（例 L23–31，ID 100）。另一套 `ShaderAssemblies\Shaders.h`（S04）L12–21 定义 900–907；S03 [模板][template] L1–10 用同名 `RCDATA` 指向 `.vsbin/.psbin` 路径（例 `VS_ShaderEffects20`＝900、`PS_BlurH`＝903）。H24:11 写的是包含名，不是模板的仓库路径；模板内容不当作已解析的中间文件。两套同名 `Shaders.h` 不混同。
- 调用点是源码中的可执行表达式，而非运行证明：`d3drenderstate.cpp:1659–1673` 对文字 shader 选择 ID 后调用 `CreatePixelShaderFromResource`（本地 PCH L77 另有 `shaders.h`）；`d3ddevice.cpp:34,6595–6602` 走本地 PCH 并以 `VS_ShaderEffects20` 调用 `CreateVertexShaderFromResource`；`BlurEffect.cpp:16,137–145` 经 `resources/precomp.hpp:61` 可见 H23 所带的效果 ID，在有体代码中用 `PS_BlurH` 调用 `LockResource`。不据这些调用认定具体资源已装载、shader 已创建或执行。H80/H81、S03/S04 与调用者仅取直边样本，不单独结转。

## 共享配置与停止点

[H25:42–59,131–135][proj] 只声明 PCH `Use/Create`、RC 项 `hw.rc`、共同资源包含路径、`hw.res` 链接输入与本地 targets 导入；C++ 另声明项目目录。[H79:11–19,76–84][targets] 声明中间路径、着色器生成任务及模板复制任务；没有执行证据。外部导入、有效包含顺序／宏、PCH/RC 求值、模板产物解析、资源编译／链接／嵌入、运行时 ID 绑定、候选映射及验收均待证。不推实际产物、生成豁免或完整方法分母。只交付一包、保留两归属；H23、H24 局部 known／原生静态 Reviewed 各 0 → 0，正式门不动。

[hw]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.h
[rc]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.rc
[proj]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hw.vcxproj
[pch]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/precomp.hpp
[template]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies/ResourceFileTemplate/EmbeddedShaders.RC
[targets]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/ShaderAssemblies.targets
