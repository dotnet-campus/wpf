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

[dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdevicebitmapcolorsource.cpp#L297-L301
[update]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdevicebitmapcolorsource.cpp#L587-L612
[flush]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdevicebitmapcolorsource.cpp#L624-L677
[shared]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdevicebitmapcolorsource.cpp#L691-L750
[software]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdevicebitmapcolorsource.cpp#L763-L831
