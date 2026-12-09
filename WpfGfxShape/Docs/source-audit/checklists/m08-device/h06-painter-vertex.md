# H06：四种顶点填充与纹理准备

有限静态证据；owner M08/H06（T／C3）。a/b = `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphpainter.cpp`／`.h`（[物理账](../../inventory/m08-device/files-001.md#L24-L25)）。只审 `TDrawRectangle` 消费的同类模板参数合同（a:544–676）；以下七个 `Set`／`SetTextures` 是类内显式普通方法定义，不是模板实例。按填充和准备拆为三、四定义两个子批，同一次结转。

## 顶点填充（3 定义）

`VertexFillData`（b:35–60）连接工作空间 W、渲染空间 R、遮罩纹理空间。`Paint` 按子字形填 WR、遮罩 UV 的比例及平移，借用 tank 纹理，并把渲染 X 的蓝偏移经 RW 及遮罩比例转为 `(ds,dt)`（a:186–208）；纹理画刷的 R→画刷 UV 矩阵来自已实现的颜色源（a:371–385）。前批 `TDrawRectangle` 用同一份数据填四角，之后才准备纹理（a:511–542）；这些只作输入及消费直边。

| H06a 完整定义（签名行键） | 所写合同 |
|---|---|
| `void CVertM1::Set(float, float, const VertexFillData*)`（a:552–563，**553**） | DUV2；用 WR 仿射变换写渲染 XY，直接从 W 经 `kxWT/kyWT` 和 `dxWT/dyWT` 得遮罩 UV0，调用 `SetXYUV0`；不写 UV1。 |
| `void CVertBM::Set(float, float, const VertexFillData*)`（a:597–614，**598**） | DUV2；同样先得渲染 XY，取 R→画刷 UV 的仿射结果写 UV0；仍从 W 算遮罩 UV1，调用 `SetXYUV1`。 |
| `void CVertM3::Set(float, float, const VertexFillData*)`（a:640–661，**641**） | DUV6；同样写渲染 XY，遮罩中央采样写 UV1（绿），减 `(ds,dt)` 写 UV0（红），加 `(ds,dt)` 写 UV2（蓝），调用 `SetXYUV2`；不写 UV3–UV5。 |

`CVertM1_CT`（a:576–589）继承 `CVertM1::Set` 和 DUV2 `buffer`，无第四个填充本体。三个底层写入助手均写 `Z=0.5f`、`Diffuse=0xff000000`，不是从 `pData->color` 取 diffuse（`d3dvertex.h:131–151,259–272`）；布局助手、缓冲/FVF（`d3ddevice.h:617–632`）均按原物理归属仅作直边，不从源码别名推断实际 ABI。

## 纹理准备（4 定义）

| H06a 完整定义（签名行键） | 顺序与状态 |
|---|---|
| `static HRESULT CVertM1::SetTextures(CD3DDeviceLevel1*, const VertexFillData*)`（a:565–573，**566**） | 在槽 0 设置遮罩，再禁用槽 0 纹理变换。 |
| `static HRESULT CVertM1_CT::SetTextures(CD3DDeviceLevel1*, const VertexFillData*)`（a:579–588，**580**） | 隐藏基类静态同名方法，不调用它；先送 `SetClearTypeOffsets(ds,dt)`，再设槽 0 遮罩并禁用其变换。偏移直边写像素着色器常量寄存器 1 的 `(ds,dt,0,0)`（`d3drenderstate.cpp:1332–1349`），并非在顶点写三组 UV。 |
| `static HRESULT CVertBM::SetTextures(CD3DDeviceLevel1*, const VertexFillData*)`（a:616–631，**617**） | 管线外发送状态前先复位画刷色源，再调用虚 `SendDeviceStates(0,0)`（stage/sampler 均为 0）；成功后绑定槽 1 遮罩、禁用槽 1 变换。不是直接在此绑定槽 0 遮罩，也不假定所有派生色源选同一实现。基类复位仅清变换句柄和硬件变换标志（`HwTexturedColorSource.h:71–86`）。 |
| `static HRESULT CVertM3::SetTextures(CD3DDeviceLevel1*, const VertexFillData*)`（a:663–675，**664**） | 依次对槽 0、1、2 各绑定同一遮罩并禁用对应变换；每槽的禁用先于下一槽绑定。 |

四个准备本体均以 `IFC` 返回首个失败调用交出的 HRESULT，跳过后续步骤；`Cleanup` 只返回，不回滚已写状态、不在本体加还引用。设备绑定/禁用包装可先经 `HandleDIE` 归一（`d3ddevice.cpp:3729–3763`），不推断原生 HRESULT 原样贯通。准备失败时不调用扇形策略；既有 `Paint` 按持久性收尾并传播失败（a:210–221、a:531–542；[收尾](h06-painter-loop.md)）。

## 去重、待证与尾部交接

- 净增仅 H06a `{553,566,580,598,617,641,664}`，H06b 无新增；未定位既有独立 methodId，不新造。四类本体不在局部条件编译内。a:681–687 的 `#ifndef _PREFIX_` 只管五个成员指针初始化：灰度实色 M1、灰度纹理 BM、非 PS2.0 实色 ClearType M3、纹理 ClearType BM、PS2.0 实色 ClearType M1_CT（见[既有绑定表](h06-painter-draw.md)）。BM 两条绑定共用同一组方法；继承、别名、声明、隐式成员/实例及跨组直接边均不计，`Paint`、扇形模板及 H05 不重计。
- owner M08/H06，未运行：限定 `WpfGfxShape/Code` 检索 `CVertM1|CVertBM|CVertM3|SetXYUV[012]|SetClearTypeOffsets|DisableTextureTransform|ResetForPipelineReuse|PaintRealization`，可见字形绘制委托边（`Direct3D9GlyphModel.cs:280`、`Direct3D9SurfaceRenderTarget.cs:3301`）及通用设备/色源助手（`Direct3D9Device.cs:3745`、`Direct3D9BitmapColorSourceDeviceState.cs:278–285`），未证其与本链生产绑定。候选非缺实现结论；有效配置、x86/x64 布局与步长、偏移/槽位、HRESULT 及所有权等价仍待证，不新增确认问题。
- 验收应区分 W/R 变换、BM 的画刷与遮罩 UV、M3 顶点偏移与 M1_CT 常量偏移；对照各阶段失败时，后续槽/提交是否跳过、先前状态是否保留及上游引用清理。H06 保持 `PendingExpansion`，四格 `NotRun`，完整分母及正式门不动，`Stage3=GlobalLocked`。
- **尾部定位（只登记）：** a:676 后只余 a:678–687 的 PREfix 注记／条件初始化，至 a:691 无后续显式方法；b:117–125 是模板声明、别名及成员声明。该批后由[尾部支持对账](h05-h06-local-reconciliation.md#h06-tail-support)回链五个声明—初始化—使用点，记录 `_PREFIX_`、`D3DLOG_ENABLED`、项目项与聚合头入口的待证，不重审既审方法、不增方法键。
