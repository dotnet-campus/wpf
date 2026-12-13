# M08 H41／B／C4 普通设备位图色源：同步与释放

<a id="h41-device-bitmap-sync-review"></a>

[组任务](checklist-002.md#h41-task) · [权威账](index.md#h41-device-bitmap-sync-local) · [H41a／H41b](../../inventory/m08-device/files-001.md#L65-L66) · [队列](../../plans/m08-device/queue-001.md#L41)

只核 `CHwDeviceBitmapColorSource` 的表面更新、同步与相应资源释放；以下签名省略注解，物理键取定义的方法名行，范围含返回类型（如有）。H41b 的配对声明不另计。勾选仅表示原生有限静态 Reviewed。

- [x] **H41a:297** `~CHwDeviceBitmapColorSource()` — [cpp297–301][dtor]；h118。派生析构释放缓存的 `m_pSysMemTexture`；未在此关闭共享句柄，也未在此显式释放基类纹理。h182–186 将可空句柄与系统内存纹理分别记录；构造和初始化仅作为成员来源定位，不计键。
- [x] **H41a:588** `HRESULT UpdateSurface(UINT cDirtyRects, const CMilRectU *prgDirtyRects, IDirect3DSurface9 *pISrcSurface)` — [cpp587–612][update]；h100–104。正数脏矩形数是断言；进入目标设备作用域后按 `m_hSharedHandle` 是否非空选共享或软件分支。分支失败经 HRESULT 出口返回，不改试另一分支；入口不接管传入表面。
- [x] **H41a:625** `HRESULT Flush(IDirect3DDevice9 *pID3DDevice, IDirect3DSurface9 *pID3DSurface, const D3DSURFACE_DESC &desc)` — [cpp624–677][flush]；h146–150。以源描述的格式和每轴不超过 16 的尺寸在传入设备创建可锁定的临时目标，复制后只读锁定首像素矩形，请求刷新，不消费返回的像素指针。清理以临时表面非空为条件尝试解锁（非以锁成功标志），忽略解锁 HRESULT，再释放临时表面并返回主 HRESULT。
- [x] **H41a:692** `HRESULT UpdateSurfaceSharedHandle(UINT cDirtyRects, const CMilRectU *prgDirtyRects, IDirect3DSurface9 *pISrcSurface)` — [cpp691–750][shared]；h152–156。取源表面所属设备，用持有纹理的第零级描述和级数及共享句柄在该设备打开目的纹理，取第零级表面。逐脏矩形用相同的源／目的矩形复制，全部成功后才对源设备上的共享表面调用 `Flush`；不在目标设备侧替代刷新。单一出口按表面、纹理、源设备次序释放临时引用，传播主 HRESULT；不撤销已提交的矩形复制。
- [x] **H41a:764** `HRESULT UpdateSurfaceSoftware(UINT cDirtyRects, const CMilRectU *prgDirtyRects, IDirect3DSurface9 *pISrcSurface)` — [cpp763–831][software]；h158–162。仅缓存为空时按源描述建立系统内存纹理；整面写锁禁自动脏标，逐矩形读回并手工标脏，成功解锁后才上传至显存纹理。失败出口在锁标志仍真时尝试解锁且不覆盖主 HRESULT（显式解锁失败也保留标志）；不释放缓存，不承诺撤销此前的写入或脏标记。缓存由上述派生析构释放。

## 边界与计键

- [H01 色源关联与释放](methods-h01.md#h01-source-lifetime)和[有效区域与更新跟踪](methods-h01.md#h01-valid-area)归位图包；[H39 目的纹理内容与失效](methods-h39-destination-texture.md#h39-destination-texture-review)是另一资源职责。复用已有所有权／有效性区分，不把关联、逻辑有效位、同步请求或 HRESULT 当成同一件事；两组无新增计键。
- 本包 **H41a 5 键 `{297, 588, 625, 692, 764}`，H41b 0 键**。共享分支调用 `Flush`，调用点不另计；声明、宏、基类和直接设备／读回调用不重计。创建与初始化、实现化、区域与适配器查询、像素读回入口和传输表面查询不在本包，不代表完成 H41 全组盘点。
- 可见文本不证明实际设备作用域／配置、硬件刷新完成、缓存与设备失效时序、生产绑定、托管等价或验收；仍 `NeedsEvidence`，不判缺实现。四格 `NotRun`，`Stage3=GlobalLocked`。不做漏洞分析或利用。

<a id="h41-static-closure"></a>

## H41 创建、边界与读回：本地签名收口

复用上文 5 个同步/释放键；补核下列定义名行（签名按原文件配对），不把底层设备操作计入。

| 新增定义 | 本地合同 |
| --- | --- |
| a39 `CreateForTexture`、a75 `CreateWithSharedHandle` | 分别传现有包装/空句柄槽与空包装/可写句柄槽，原样传播 `CreateInternal` 返回；现有纹理的同设备检查仅 DBG。 |
| a107 `CreateCommon` | 写请求格式、读位图尺寸，固定一级自然布局及双 Clamp；复制请求区域，按区域尺寸判断是否子矩形。借现有纹理描述/级数，否则算描述并标渲染目标；超设备最大尺寸失败，不回滚之前输出。 |
| a206 `CreateInternal` | 先构建描述，再分配以空位图源初始化的只读色源，取首引用，调用 `Init`；成功才发布，失败保留出参并归还局部对象。双输入互斥仅断言。 |
| a275 `CHwDeviceBitmapColorSource`、a316 `Init` | 构造转发基类，句柄与系统纹理初空。Init 先读/检位图尺寸，已有纹理另增持，否则创建不可淘汰纹理，成功且给句柄槽才记值；最后设置缓存上下文。 |
| a377 `Realize`、a844 `GetValidTransferSurfaceNoRef` | 分别恒成功与恒空；不执行同步，不把两者推至 H27 的派生实现。 |
| a395 `GetPointerToValidSourceRects`、a439 `IsAdapter`、a459 `UpdateValidBounds` | 按位图来源态选择设备位图或基类的借用矩形出口；适配器比较实际保存的 LUID；更新以同一个矩形覆盖缓存与请求边界，包含性仅断言。 |
| a492 `CopyPixels` | 进入设备，单剪裁先折入有效矩形，其余传下游；有效区域与请求相交才读回。拒绝非整字节像素，检查步幅偏移计算，取第零层包装，减预滤波源起点后向偏移后的目标地址读回。容量参数/断言是分析支持；共同出口归还面，失败不回滚写入。 |
| b71 `DoesContain` | 只查询预滤波矩形包含，不查询缓存像素有效性、资源寿命或设备。 |

至 a851/b190，普通定义合计 a17/b1（既审 5＋本批 13）；`GetRealizationDesc` 保持仅声明，不判缺实现，宏、计量及字段不另立键。静态本地差集为空；不改变正式配置、候选和运行门。

[dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdevicebitmapcolorsource.cpp#L297-L301
[update]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdevicebitmapcolorsource.cpp#L587-L612
[flush]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdevicebitmapcolorsource.cpp#L624-L677
[shared]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdevicebitmapcolorsource.cpp#L691-L750
[software]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdevicebitmapcolorsource.cpp#L763-L831
