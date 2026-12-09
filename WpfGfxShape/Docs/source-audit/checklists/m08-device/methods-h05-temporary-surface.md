# H05／T／C3：`CD3DGlyphBankTemporarySurface` 普通表面生命周期

<a id="h05-temporary-surface-review"></a>

[H05 组任务](checklist-001.md#m08-h05-temporary-surface) · [物理归属](../../inventory/m08-device/files-001.md#L22-L23) · [局部权威账](index.md#h05-temporary-surface-local)。只读本类定义与相邻边界；a/b 为 `core/hw/d3dglyphbank.cpp`／`.h`。下列为原生有限静态 `SourceLocated / Reviewed`，以定义起始行去重，签名省略 SAL 和外围类名。

| 本地定义键 | 声明／定义 | 表面、尺寸或参考计数合同 |
| --- | --- | --- |
| a:893 `CD3DGlyphBankTemporarySurface(IDirect3DSurface9*, UINT, UINT, IMILPoolManager*)` | b:43–48；[a:893–907][ctor] | 保存表面与传入尺寸；两指针非空仅由断言提示，不是发布态检查。对表面独立 `AddRef`，再将管理器及 `uWidth * uHeight` 交给 `CD3DResource::Init`；这是资源计量输入，不是实测字节数或表面大小验证。本层不创建表面、不返回 HRESULT。 |
| a:918 `~CD3DGlyphBankTemporarySurface()` | b:50；[a:918–921][dtor] | 直接复用本类的底层释放回调；包装析构和管理器失效不一定发生在同一时刻。 |
| a:932 `void ReleaseD3DResources()` | b:63；[a:932–935][release] | 将表面成员槽经 `const_cast` 传给 `ReleaseInterface`；按[既有助手合同](checklist-001.md#h03-shutdown-handoff)，源码请求对非空槽 `Release` 后清空、空槽不动作。只记录源码释放路径，不把对 `const` 槽的写入当作已验证的跨配置清槽或二次释放保证；也不推断底层 COM 对象同步销毁。 |
| b:52 `UINT GetWidth() const` | [b:52–54][access] | 按值返回缓存宽度，不查询表面，不验证有效性。 |
| b:53 `UINT GetHeight() const` | [b:52–54][access] | 按值返回缓存高度，不查询表面，不验证有效性。 |
| b:54 `IDirect3DSurface9* GetSurfaceNoAddref() const` | [b:52–54][access] | 直接借出成员指针，不 `AddRef`、不检查有效性，不延长表面寿命。 |
| b:56 `bool IsExpensive() const` | [b:56–60][expensive] | 仅比较缓存高度 `> 32`；等于 32 不命中，宽度、有效性与实际占用不参与。 |

**直接边只回链。** [bank 上传](checklist-001.md#h05-glyph-bank-upload-review)已记录系统内存池 level 0 表面的创建、局部引用归还、缓存包装持有及成功裸借用；应区分局部 COM 引用、包装取得的表面引用和 bank 持有的包装引用。[帧末回收](checklist-001.md#h05-glyph-bank-frame-cleanup-review)已记录超阈值时的 `DestroyAndRelease`、缓存清槽和管理器失效先于最终包装删除的可能性。两批及已审 bank／tank、H06、基类与助手均不复读或重计。

**同组普通余量。** 按[原差集](h05-h06-local-reconciliation.md#h05-h06-difference)逐键销减，本类新增 a `{893,918,932}`、b `{52,53,54,56}`，不重计 b:43–50、63 的配对声明。bank 和 tank 的普通键已结转。已定位的 H05 普通显式余键现在为空；剩余已定位有体项为 b `{66,146}` 的两条 `PERFMETER` 条件定义（分别属于本类和 tank）。计量标签、分配宏、字段、继承／隐式成员与有效配置归支持或待证，不作新普通定义，也不声称正式方法／支持盘点完成。

**待证（M08/H05）。** 保留生产绑定、有效诊断配置、设备串行化与失效时借用寿命、双架构 ABI／清槽行为、托管 HRESULT／所有权及验收。未来验收区分缓存命中、重建失败、阈值等号和超过阈值、管理器先失效后析构与直接析构；本轮未运行，不判候选等价、缺实现或确认问题。

[ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphbank.cpp#L893-L907
[dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphbank.cpp#L918-L921
[release]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphbank.cpp#L932-L935
[access]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphbank.h#L52-L54
[expensive]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/d3dglyphbank.h#L56-L60
