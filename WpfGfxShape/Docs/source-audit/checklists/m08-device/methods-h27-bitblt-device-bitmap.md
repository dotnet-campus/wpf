# M08 H27／B／C4 普通 BitBlt 设备位图色源：复制与资源释放

<a id="h27-bitblt-device-bitmap-review"></a>

[H27 组任务](checklist-001.md#L209) · [H27a／H27b](../../inventory/m08-device/files-001.md#L45-L46) · [队列](../../plans/m08-device/queue-001.md#L30) · [权威账](index.md#h27-bitblt-device-bitmap-local)

实读 H27a 1–321、H27b 1–57，整类 `CHwBitBltDeviceBitmapColorSource`。签名省略注解；键取 cpp 方法名行，范围含返回类型（如有）。勾选仅为原生有限静态 Reviewed。

- [x] **H27a:41** `CHwBitBltDeviceBitmapColorSource(CD3DDeviceLevel1 *pDevice, IWGXBitmap *pBitmap, MilPixelFormat::Enum fmt, const D3DSURFACE_DESC &d3dsd, UINT uLevels)` — [cpp41–51][ctor]；h44–50。向基类转交参数，本类传输表面初值为空。
- [x] **H27a:60** `~CHwBitBltDeviceBitmapColorSource()` — [cpp60–63][dtor]；h18。派生析构释放成员 `m_pTransferSurface`；不把单次复制的 DC 或目的层引用归到这里释放。
- [x] **H27a:80** `HRESULT Realize()` — [cpp79–128][realize]；h35–36。已有有效实现时不复制；否则查询脏区和新 token，查询返回假时以整个位图单矩形替代。主色源及其有效传输面均可空，按无引用接口借用；有面才调用 `UpdateSurface`，成功后才提交缓存 token 与边界。缺面时跳过且保持脏态，复制失败不提交；`Cleanup` 释放的局部 `pISrcSurface` 在体内始终为空，不是借入的表面。
- [x] **H27a:141** `static HRESULT Create(CD3DDeviceLevel1 *pDevice, IWGXBitmap *pBitmap, MilPixelFormat::Enum fmt, const CMilRectU &rcBoundsRequired, bool fIsDependent, CHwDeviceBitmapColorSource **ppHwBitBltDBCS)` — [cpp140–209][create]；h20–27。用无外部纹理的 `CreateCommon` 取描述；依赖模式向构造传位图，独立模式传空（注释所述不主动实现化、走推送更新），两者的 `Init` 仍接收原位图且不传共享句柄。建立临时对象引用，检查目标格式，再创建同尺寸及格式、无多重采样的可锁定传输渲染目标。全成功才写出参并转交引用；失败释放局部对象，未见失败时清写调用方出参。
- [x] **H27a:233** `HRESULT UpdateSurface(UINT cDirtyRects, const CMilRectU *prgDirtyRects, IDirect3DSurface9 *pISrcSurface)` — [cpp232–303][update]；h29–33。进入目标设备作用域后借用源表面，分别取得源及传输面 DC；第一遍逐脏矩形同坐标 `BitBlt(SRCCOPY)`。两 DC 正常释放后才取显存纹理第零级引用，第二遍用同一源／目的矩形 `StretchRect(D3DTEXF_NONE)`。出口对仍非空的 DC 尝试释放（显式释放失败也保留句柄以重试），忽略清理 HRESULT，释放目的层引用并返回主 HRESULT。不接管源表面，不回滚已完成的复制。
- [x] **H27a:316** `CD3DSurface *GetValidTransferSurfaceNoRef()` — [cpp315–319][transfer]；h38。仅在 `IsValid()` 为真时返回成员指针，不增加引用；无效返回空。不是脏区实现有效性判断，也不是设备失效的主动处理。

## 去重与待证

- **H27a 6 键 `{41, 60, 80, 141, 233, 316}`；H27b 0 个独立定义键。** 头文件六处配对声明、h54 成员、h12／h42 与 cpp32 计量及分配支持、cpp30 PCH 均不增方法；未求值宏配置。依赖／独立以及失败出口均不是新签名。
- 只回链复用 [H01 色源关联与释放](methods-h01.md#h01-source-lifetime)及[有效区域与更新跟踪](methods-h01.md#h01-valid-area)、[H39 目的纹理内容与失效](methods-h39-destination-texture.md#h39-destination-texture-review)、[H41 基类同步与释放](methods-h41-device-bitmap-sync.md#h41-device-bitmap-sync-review)。`CreateCommon`、`Init`、设备／GDI 调用、缓存及消费者不展开、不重计。H39 不是本传输面的所有者；H41 五个既审键不算作此 override。
- 文本不证明实际适配器／驱动支持、设备失效时序、生产绑定、托管等价或运行验收；这些仍 `NeedsEvidence`，不判缺实现。组及正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。不分析漏洞利用。

<a id="h27-static-closure"></a>

**整组复核。** a1–321 的定义名集合恰为上表六项，b1–57 只有配对声明、单个传输面成员与计量分配支持；构造/析构、实例工厂、脏区复制与传输面借用本地合同均已覆盖。没有独立条件定义或未审尾体。H29 工厂的成员引用与 H27 创建出口的一份引用分开记；DC 和目的面清理只归当次复制，不将基类有效区域或调度挪入。既有六键不重计，配置、生产绑定及实际设备行为继续待证，正式门不动。

[ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitBltDeviceBitmapColorSource.cpp#L41-L51
[dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitBltDeviceBitmapColorSource.cpp#L60-L63
[realize]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitBltDeviceBitmapColorSource.cpp#L79-L128
[create]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitBltDeviceBitmapColorSource.cpp#L140-L209
[update]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitBltDeviceBitmapColorSource.cpp#L232-L303
[transfer]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBitBltDeviceBitmapColorSource.cpp#L315-L319