# H06：Paint 子字形资源循环与同链收尾

有限静态证据；owner M08/H06。a/b = `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphpainter.cpp` / `.h`（[物理账](../../inventory/m08-device/files-001.md#L24-L25)）。其余原生定位以 `core/` 为前缀；外部定义只记直接边。

## 子字形资源循环（a:151–199）

- 从 run 链头逐个取下一子字形，链尾结束。以 filtered 矩形四边各向内减半个重叠量，X 再除以三，写入工作空间边界；仅大 run 先做保守预裁剪。被排除的项直接推进，未验证或计入复用、未借纹理也未绘制（a:151–161；`hw/d3dglyphrun.h:73–78,106,119–120`）。
- alpha 设备映射有效需要 tank 非空且有效；非空而无效才算 `WasEvicted()`。无效分支在 `D3DLOG_ENABLED` 下先计重建项与 filtered 面积，按持久与曾被逐出状态另记计数；计数发生在验证前，不表示重建成功。有效分支只调用复用项及面积日志宏，不重新验证（a:163–184；`hw/d3dglyphrun.h:76–77`）。
- `ValidateAlphaMap` 先解绑旧 tank，再保证 CPU alpha，按 run 持久属性向 bank 分配矩形；成功后增加 tank 引用、保存偏移并上传。验证失败由被调方法执行 `FreeAlphaMap`，`Paint` 的 `IFC` 随后退出整个循环，未继续到该项坐标、纹理或提交（`hw/d3dglyphrun.cpp:56–109,122–137`；a:178,219–221）。
- 通过验证或复用后，保存 WR 变换的地址；WT 的 X 比例为纹理宽度倒数乘三，Y 为高度倒数，两轴平移为各自倒数乘对应 tank 偏移。mask 指针直接从 tank 借用，无 `AddRef`；只把含重叠边的 filtered 矩形面积加到本帧有用负载，发生在提交前，不代表成功绘制（a:186–199；`hw/d3dglyphrun.h:69–74`、`hw/d3dglyphbank.h:124–134`）。两路日志宏由 `DBG` 编译门及 `tagD3DLog` 运行时门控制；有用面积更新不受日志门控制（`hw/d3dlog.h:21–31`）。

## 同链末端：坐标、提交与清理（a:201–221）

- 从 glyph run 的混合参数取 `BlueSubpixelOffset`，乘 RW 的 `m_00`、`m_01` 得工作空间位移，再按 WT 两轴比例写 `ds`、`dt`，同时保留原蓝偏移；此处没有按混合模式另分支（a:201–208；`resources/glyphrunslave.h:95–98`）。
- 经已选的成员函数指针提交。`MIL_THR` 将调用结果赋给 `hr`，并不在此处执行 `goto`（`shared/util/UtilLib/instrumentationapi.h:32–44`）。直接边：`TDrawRectangle`（a:511–542）启动图元、取四顶点、填充四角、设纹理后交绘制策略，各 HRESULT 失败短路返回；本批不计模板、策略、实例或条件绑定。
- 提交返回后，非持久 run 无论提交成功或失败都先 `FreeAlphaMap()`：归还矩形，再归还 tank 引用并清 tank 槽；持久项不走此释放。随后才检查 `FAILED(hr)`；失败不推进到下一项，成功继续。`Cleanup` 只返回当前 `hr`，并不补做逐项释放；它与验证失败时被调方法内的清理、以及 painter 析构归还独立颜色源引用是不同路径（a:210–221、29–32；`hw/d3dglyphrun.cpp:103–109,122–137`）。

## 整定义结转与待证

- **H06a `HRESULT CD3DGlyphRunPainter::Paint(DrawGlyphsParameters &, bool, CD3DDeviceLevel1*, MilPixelFormat::Enum)`**（a:43–221，名行键 **44**；b:82–87 仅声明）。[入口](h06-painter-entry.md) a:43–97、[画刷](h06-painter-brush.md) a:99–145、本页 a:151–221 合并覆盖本体，间隔仅空行或注释。局部诊断门不拆成新定义键；未定位既有独立 methodId，不新造。只新增 a `{44}`，外部直接边及既审定义不重计。
- 托管候选（未运行）：`WpfGfxShape/Code` 按 `PaintRealization|ValidateAlphaMap|FreeAlphaMap|BlueSubpixelOffset|AddUsefulArea` 检索，见 `Direct3D9SurfaceRenderTarget.cs:3297–3305,3324–3341` 的绘制委托和 renderer 释放，及 `Direct3D9DisplaySettingsSnapshot.cs:113–127` 的蓝偏移计算。未证明生产绑定后逐子字形裁剪、失效重建、借用寿命、偏移消费、清理顺序或诊断统计等价；不据此判缺实现，不新增确认问题。
- 待实际配置与诊断门、生产绑定、x86/x64 ABI、HRESULT／所有权映射及运行验收。验收应区分大 run 裁剪跳过、有效复用与已逐出重建、验证失败不提交，以及持久／非持久项在提交成功／失败后的资源状态与循环推进。下一片只登记绘制派发定义，不在本批展开。

