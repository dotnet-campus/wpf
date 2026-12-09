# H06：矩形绘制派发与单／三遍扇形策略

有限静态证据；owner M08/H06。a/b = `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphpainter.cpp`／`.h`（[物理账](../../inventory/m08-device/files-001.md#L24-L25)）；下列同目录的设备实现仅作直接边。

## 已证：普通字形提交同链

- **H06a `template<class TVertex, class TRender> HRESULT CD3DGlyphRunPainter::TDrawRectangle()`**（a:510–542，名行键 **511**；b:117 仅声明）。以 `TVertex::buffer` 选择 `StartPrimitive` 重载；字形所用 DUV2／DUV6 设备缓冲由重载清空并设置对应 FVF（`d3ddevice.h:617–632`）。取四个顶点后依次填 `(minX,minY)`、`(maxX,minY)`、`(maxX,maxY)`、`(minX,maxY)`，均传同一个 `m_data`。先执行 `TVertex::SetTextures`，再以同一设备、缓冲、顶点起址、`sizeof(TVertex)`、颜色和蓝偏移调用策略。`StartPrimitive`、取顶点、设纹理和策略的失败均由 `IFC` 短路到 `Cleanup` 返回；本体不做额外恢复或释放。顶点辅助方法只记录调用边，不在这里验证其内部坐标和纹理合同。
- **H06a `template<class TVertexBuffer> static HRESULT CRenderFan1Pass::Draw(CD3DDeviceLevel1*, TVertexBuffer*, char*, int, DWORD, float)`**（a:422–433，名行键 **423**）。直接返回一次 `EndPrimitiveFan(pBuffer)` 的结果；不使用顶点地址、步长、颜色或蓝偏移，也不自行切换通道。`EndPrimitiveFan` 转发 `FlushBufferFan`，顶点数大于二时提交 `D3DPT_TRIANGLEFAN`，不清除缓冲中的顶点；四顶点对应两三角形（`d3ddevice.h:642–645`、`d3ddevice.cpp:3830–3868`）。
- **H06a `template<class TVertexBuffer> static HRESULT CRenderFan3Pass::Draw(CD3DDeviceLevel1*, TVertexBuffer*, char*, int, DWORD, float)`**（a:452–506，名行键 **453**）。同一缓冲依次绿、红、蓝，每遍先设对应通道再提交。绿用原 X；红对四个顶点按步长定位并把首个浮点分量加 `blueOffset`；蓝在红遍结果上减 `2*blueOffset`，不是另取一组顶点。本体不使用 `color`，不在结束时复原顶点 X。通道设置直接边同时设置各自写掩码与像素着色器常量寄存器 0（`d3drenderstate.cpp:1953–2022`）。
- 三遍策略中任一设通道或提交失败均跳过余下步骤，但与成功路径一样尝试 `RestoreColorChannels`。该直接边把写掩码设回 `ALL`，不恢复原有任意掩码、着色器常量或顶点；`MIL_THR_SECONDARY` 在主路径已失败时保留主 HRESULT，仅在主路径成功而恢复失败时返回恢复失败（`d3drenderstate.cpp:2033–2043`、`shared/util/UtilLib/instrumentationapi.h:73–79`）。回到既审 `Paint` 后，再按持久性处置 alpha map 并决定是否继续循环（a:210–221；[收尾](h06-painter-loop.md)）。已提交的遍次不由本策略回滚。

## 已证：五项源码绑定，不另计方法

`Paint` 先按推荐模式与目标支持共同决定 ClearType；实色 alpha 为零则跳过。以下是 a:99–145 的选择与 a:681–687 的绑定对照。后者的 `#ifndef _PREFIX_` 仅包围五个静态成员指针初始化，不包围前三个模板定义；b:118–124 的类型别名和声明、绑定及隐式实例不另造键，不能据此证明实际使用的编译配置。

| `Paint` 分支 | `TDrawRectangle` 绑定 | 源码位置（选择／绑定） |
|---|---|---|
| 实色灰度 | `CVertM1`／`CRenderFan1Pass` | a:129–130／682 |
| 纹理灰度 | `CVertBM`／`CRenderFan1Pass` | a:142–143／683 |
| 实色 ClearType，非 PS2.0 路径 | `CVertM3`／`CRenderFan1Pass` | a:121–125／684 |
| 纹理 ClearType | `CVertBM`／`CRenderFan3Pass` | a:137–138／685 |
| 实色 ClearType，PS2.0 路径 | `CVertM1_CT`／`CRenderFan1Pass` | a:121–125／686 |

## 计数与未证边界

- 只纳入 H06a 三个完整模板定义 `{423,453,511}`，不重计 `Paint`、跨组直接边或 H05；H06b 无新增。未定位既有独立 methodId，不新造。
- 在 `WpfGfxShape/Code` 检索 `PaintRealization`、`TDrawRectangle`、`CRenderFan[13]Pass`、`RestoreColorChannels`、`D3DPT_TRIANGLEFAN`，本批只定位候选委托输入及转发：`Direct3D9SurfaceRenderTarget.cs:3297–3305` 与 `Direct3D9GlyphModel.cs:248–260,275–282`。没有由此证明生产委托选择、四角与 FVF／步长的 x86/x64 ABI、写掩码／偏移／恢复或 HRESULT 与所有权等价；不据名称缺失判缺实现，不新增确认问题。
- 有效配置（含 `_PREFIX_` 与设备能力）、生产绑定和运行验收均待证。验收应区分五类分支选择、实际单／三遍顺序及像素结果，区分纹理准备失败未派发、三遍中途失败仍尝试恢复、以及仅恢复失败的返回与上游清理。四格仍 `NotRun`；正式门、分母与 `Stage3` 不动。
- 下一完整职责仅登记：四种 `CVert*` 的顶点填充／纹理准备合同（a:544–676），包含继承边和跨组直接边去重；不在本批展开或计数。
