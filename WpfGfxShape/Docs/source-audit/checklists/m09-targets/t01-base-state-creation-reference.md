# M09／T01：基础状态、创建与引用接缝（有限静态）

[组任务](checklist-001.md#t01-task) · [原队列 B／C0/C1](../../plans/m09-targets/queue-001.md#L12) · [物理键 T01a／T01b](../../inventory/m09-targets/files-001.md#L14-L15)。`a`、`b` 分别为 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/targets/BaseRT.cpp`、`BaseRT.h`；唯一物理 owner 为 M09/T01。

## 基础状态、创建与接口查找

| 定义（定位键为物理 fileId＋定义起行） | 声明／定义 | 原生静态证据 |
|---|---|---|
| `STDMETHODIMP CBaseRenderTarget::HrFindInterface(REFIID riid, void **ppvObject)` | b57–60／a31–51（键 T01a:32） | 两个 IID（`IRenderTargetInternal`、`IMILRenderTarget`）写入同一 `IRenderTargetInternal*` 并返回 `S_OK`；其他 IID 返回 `E_NOINTERFACE`，本层不触写出参、不 `AddRef`，不能当作完整 `QueryInterface`。 |
| `CBaseRenderTarget::CBaseRenderTarget()` | b29／a55–72 | 宽高及边界清零、目标格式 `Undefined`、设备矩阵为单位阵；区域句柄/缓冲为空，三个标记均为 false、缓冲大小为 0。构造体未赋值当前裁剪和 alpha 阈值，不能从这里推断其可用时点。 |
| `CBaseRenderTarget::~CBaseRenderTarget()` | b30（virtual）／a76–82 | 两个区域句柄依序交给 `DeleteObject`，再用 `WPFFree(ProcessHeap, ...)` 归还缓冲；这里仅核初始/部分初始化状态的所有权接缝，不扩审后续区域调度。 |
| `HRESULT CBaseRenderTarget::Init()` | b32／a106–175 | 先以宽高设边界并按 `m_fmtTarget` 查色域；scRGB 用 `FLT_MIN`，另一支断言 sRGB 并取 `Get_Smallest_scRGB_Significant_for_sRGB()`。两个区域分别按空句柄新建、否则重设为空；再经两次 GDI 检查并重分配 160 字节缓冲，成功后才写容量。`Cleanup` 返回 `hr`，未在此回滚，也不把构造期三个标记重置；不能将再次 `Init` 等同于重新构造。 |

## 基础状态读取

| 定义 | 声明／定义 | 原生静态证据 |
|---|---|---|
| `STDMETHODIMP_(VOID) CBaseRenderTarget::GetBounds(MilRectF * const pBounds)` | b38–40／a187–200 | 写 `[0,0,(FLOAT)width,(FLOAT)height]`，不是活动层可修改的 `m_rcBounds`。 |
| `const CMILMatrix * CBaseRenderTarget::GetDeviceTransform() const` | b46–47／a214–218 | 返回成员地址的只读借用视图，不复制矩阵、不转移所有权。注释提及 DPI，但该定义本身不查询、不更新 DPI。 |

## 直接边与托管对照

- 原生软件表面 `core/sw/swlib/swsurfrt.cpp:85–149` 先核格式，从表面分辨率建 DPI 缩放矩阵，再分配中间缓冲、写 `m_fmtTarget`、调用基类 `Init`；失败由调用方进入 `CleanUp(TRUE)`。同文件 2011–2033 的位图接口查找仅在出参存在时继续：位图 IID 本地处理，其他 IID 转给 T01。`core/common/InternalRT.h:44–50` 给出 `IMILRenderTarget` 继承和只读矩阵签名；这些跨组边仅作证，不计入本批，也不证明完整 COM 引用合同。
- 候选根 `WpfGfxShape/Code` 按 `CBaseRenderTarget`、`IRenderTargetInternal`、`GetDeviceTransform`、`Smallest_scRGB_Significant` 定位，再在候选 `Core` 追 `_initializeBaseRenderTarget`、`_deviceTransform` 与 `GetBounds`。`Direct3D9SoftwareRenderTargetSurface.cs:175–190,384–427,1154–1155` 显示软件表面重绑：先清理旧绑定，再构造待提交状态、分配中间缓冲、调用初始化委托及可选 3D 调整；失败清理，成功才发布状态并生成 DPI 矩阵。该构造路径的默认初始化委托只是返回成功，不能证明原生色域阈值、区域句柄或分配行为已有对应；也不据此判其他绑定未实现。
- 候选 `Direct3D9SurfaceRenderTarget.cs:713–723` 返回最大尺寸矩形值和设备矩阵值；软件候选 `Direct3D9SoftwareRenderTargetSurface.cs:223–227` 同样返回 `Matrix3x2` 值。三个访问器均检查已释放状态。尺寸计算有静态相似点；托管矩阵快照与原生成员地址借用并非同一寿命合同。候选限定检索未确认 T01 双 IID、整体引用增减或失败出参对应，不因无同名命中判缺实现。

<a id="t01-needs-evidence"></a>

## 未闭环（唯一 owner：M09/T01）

- [ ] 创建／部分初始化：在实际候选绑定及原生普通表面创建路径核对尺寸、色域阈值、区域重置、分配失败的 HRESULT 与清理责任；尤其区分重绑成功提交、失败和构造初值。
- [ ] 接口／借用：定位完整 `QueryInterface` / 引用计数外层及候选接口或托管所有权接缝；核 x86/x64 虚槽、对象身份、失败出参及矩阵借用期，不把值拷贝视作等价。
- [ ] 输出：核实际层状态下全尺寸边界、设备 DPI 来源和消费时序；不把单个访问器推广为各派生目标的合同。

本批六个定义不在 `DBG` 条件块内，头文件对应声明不重复计数；a25/27 声明宏与 b146 容量常量只记支持定位。条件辅助 `DbgAssertNothingInvalid` 及裁剪／呈现相关执行体不计入本批。完整清单仍待盘点。`SourceLocated`／有限静态 `Reviewed`；`mapping=NeedsEvidence`，未判 `Equivalent`、`Confirmed` 或 `NotImplemented`；四格 `NotRun`，`Stage3=GlobalLocked`。
