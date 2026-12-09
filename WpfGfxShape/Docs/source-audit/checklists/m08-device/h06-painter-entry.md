# H06：Paint 入口准备、字形资源、变换与失败接口

有限静态证据；owner M08/H06。原生前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`；a/b = `core/hw/d3dglyphpainter.cpp` / `.h`（[物理账](../../inventory/m08-device/files-001.md#L24-L25)）。以下仅核普通路径；引用的其他 owner 定义不重计。

## Paint 本体：入口片已取证，本片不单独结转

- **粗裁剪与借用交接（a:43–86）。** 初值 `S_OK`，保存借用设备，取已实现画刷的不透明度和设备逻辑裁剪；边界按 Device 空间 XYWH 粗判相交，不相交直接经 `Cleanup` 成功跳过，不取 bank 暂存内存。相交后将 H05 bank 内嵌暂存、glyph resource、context 交给基类 `Init` 保存；基类组合字形比例、原点和 WorldToDevice，重置 alpha 借用，退化变换或无可用 realization 返回 `false`（`core/glyph/baseglyphpainter.cpp:35–77,109–167`）。`Paint` 将 `false` 当作无绘制的成功，不把可见性布尔值当 HRESULT。
- **设备 glyph run 到几何分流（a:88–97,219–221）。** `ValidateGlyphRun` 成功才进 `ValidateGeometry`；后者先调 `PrepareTransforms`（几何已有效也调用），只在几何无效时取 alpha，且仅非空才建几何（`core/hw/d3dglyphrun.cpp:152–169`）。基类由缩放分解 GW/WR，按行列式设置 ClearType 禁用标志，对 WR 平移只应用 snapping 的 Y，再求 RW；当前函数体未显式产生失败 HRESULT（`core/glyph/baseglyphpainter.cpp:184–228`）。两个 `IFC` 失败均直达 `Cleanup` 返回原状态，不进入空几何判定；成功但空则直接跳过，不进 a:99 之后的绘制准备。
- **调用方失败接口（仅直边）。** `core/hw/hwsurfrt.cpp:2065–2102` 的 painter 栈作用域先退出，随后才对 `WGXERR_DEVICECANNOTRENDERTEXT` / `E_NOTIMPL` 尝试软件回退，最后执行 `IgnoreNoRenderHRESULTs`。无绘制的 `S_OK` 不是回退请求；不把其他失败一概归为回退，也不把 `Paint` 的返回值与目标最终返回值合并。

## 普通字形资源（完整定义，4 项）

- H06a `HRESULT CD3DGlyphRunPainter::ValidateGlyphRun()`（275–298；b:111 声明）：先取设备缓存索引，再在 realization 对应索引取 run；索引或取槽失败直接返回，取槽可因补空槽扩容失败。空槽分配 `CD3DGlyphRun`，分配失败经 `IFCOOM` 返回；成功将指针交 realization 保存，未在该分支标持久。命中已有 run 时借用并 `SetPersistent()`，不重新分配。槽保存不增引用，realization 析构删除槽内 run（`core/resources/glyphrunslave.cpp:1565–1574,1590–1612,1630–1640`）；不据此承诺失效或设备切换时借用仍有效。
- H06a `HRESULT CD3DGlyphRunPainter::EnsureAlphaMap()`（396–407；b:89 声明）：已有非空 alpha 指针直接返回 `S_OK`，否则断言 run 并调用 `MakeAlphaMap`，也返回 `S_OK`，不另造失败 HRESULT。基类从 realization 借用数组及大小，复制 filtered bounds 到 run，空矩形标空（`core/glyph/baseglyphpainter.h:106–109`、`.cpp:243–256`、`core/resources/glyphrunslave.h:390–400`）；不生成或上传设备 alpha 纹理。几何路径以及 `core/hw/d3dglyphrun.cpp:62–108` 上传路径只是消费边。
- H06b `CD3DGlyphBank* CD3DGlyphRunPainter::GetBank() const`（93）：从已设置的设备取 bank 借用，不判空、不转移所有权；`core/hw/d3dglyphrun.cpp:74–95,203–204` 分别用于分配/上传与几何尺寸限制。
- H06b `CD3DGlyphRun* CD3DGlyphRunPainter::GetGlyphRun() const`（94）：返回已验证阶段保存的 run 指针，不判空、不增引用；`core/hw/d3dglyphrun.cpp:69` 为消费边，不延长 realization 槽寿命。

## 变换与设备接口（完整定义，2 项）

- H06a `bool CD3DGlyphRunPainter::IsSubglyphClippedOut(MilPointAndSizeL const* prcClip) const`（237–263；b:110 声明）：将工作空间四角经 WR 变换，只有四点严格落在同一条 clip 边外才返回 `true`；接触边界或不能排除相交时返回 `false`，不是精确相交测试，不改状态且无 HRESULT。a:151–161 先设置工作空间边界，仅 `IsBig()` 分支使用这一预裁剪；这是局部直接边，不结转循环。
- H06b `CD3DDeviceLevel1* CD3DGlyphRunPainter::GetDevice() const`（92）：返回 `Paint` a:53 保存的裸设备指针，不判空、不增引用或检查有效性；b:97 明示非 AddRef，不推断初始化前可用。

## 结转边界与待证

- 新增且互斥：H06a `{238,275,396}`，H06b `{92,93,94}`；与已记 H06a `{24,29}` 无交集。六定义无局部条件编译包围，`MIL_FORCEINLINE` 修饰不另立键；在审计账按定义名/文件名未定位既有独立 methodId，不新造。配对声明、基类已审方法（[M07 T-painter](../m07-text/methods-t-painter.md)）、realization 槽、H05 bank、目标层失败处理以及调用方不重计。
- **后续分片：** [a:99–145 混合／画刷／绘制状态](h06-painter-brush.md)及 [a:151–221 子字形资源循环、提交与清理](h06-painter-loop.md)已回链。a:219–221 在本片只作入口返回边；整定义键 a:44 只在循环收尾批结转，模板实例或支持项不计。
- **候选与反证边界（owner M08/H06，未运行）：** 在 `WpfGfxShape/Code` 定位 `CreateRealization|ReleasePainter|GlyphPainterMemory|CreateHardwareRenderer`。`Direct3D9SurfaceRenderTarget.cs:3263–3305` 可见 bank key / realization 委托、失败截断和 `using`；:3308–3340 的生产入口以委托创建 renderer，创建失败可能释放出参，成功才 `Paint`；:3487–3510 有两类 HRESULT 回退及归一化。未证明绑定后的粗裁剪、共享暂存借用、每设备槽与持久晋级、WR/RW/snapping、空几何或 HRESULT/释放顺序等价，不据检索判缺实现。待实际配置、x86/x64 ABI 与所有权映射取证；观察裁剪外/边界、退化或无 realization、设备槽命中/未命中及扩容或分配失败、空 alpha 几何、两类回退与其他失败区分。未执行验证，不新增确认问题。
