# M03/I/Q06 位图源签名与支持

[任务](checklist-001.md#q06-expansion) · [队列](../../plans/m03-resources/queue-001.md#L16) · [物理登记](../../inventory/m03-resources/files-001.md#L22) · [组账](../../reviews/m03-resources/q06-bitmap-resource.md)。全读 F011 `bitmapres.cpp:1–162`、F012 `bitmapres.h:1–122`。按物理定义顺序登记；以下方法全部属 `CMilSlaveBitmap`。本地无条件定义；F012:34 是 **ALLOC 而非 CLEAR**，六个 protected 包装来自 `MemUtils.h:221–227`，计量只改变实参，不重计宏定义。

- [x] <a id="q06-b01"></a>B01 · F012:M007 · `override virtual bool CMilSlaveBitmap::HasContent() const` · F012:42–45。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b01)
- [x] B01 · F012:M008 · `override virtual bool CMilSlaveBitmap::IsOfType(MIL_RESOURCE_TYPE type) const` · F012:57–60。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b01)
- [x] <a id="q06-b02"></a>B02 · F011:M005 · `CMilSlaveBitmap::CMilSlaveBitmap(__in_ecount(1) CComposition*)` · F011:143–146，F012:36 protected。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b02)
- [x] <a id="q06-b03"></a>B03 · F011:M006 · `CMilSlaveBitmap::~CMilSlaveBitmap()` · F011:156–159，F012:38 protected virtual；独占。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b03)
- [x] <a id="q06-b04"></a>B04 · F011:M002 · `HRESULT CMilSlaveBitmap::ProcessSource(__in_ecount(1) CMilSlaveHandleTable*, __in_ecount(1) const MILCMD_BITMAP_SOURCE* pBmp)` · F011:59–81，F012:105–108；独占。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b04)
- [x] <a id="q06-b05"></a>B05 · F011:M003 · `HRESULT CMilSlaveBitmap::ProcessInvalidate(__in_ecount(1) CMilSlaveHandleTable*, __in_ecount(1) const MILCMD_BITMAP_INVALIDATE* pData)` · F011:83–107，F012:110–113；独占。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b05)
- [x] <a id="q06-b06"></a>B06 · F012:M010 · `__out_ecount_opt(1) IWGXBitmap* CMilSlaveBitmap::GetBitmap()` · F012:80–87。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b06)
- [x] B06 · F012:M011 · `override HRESULT CMilSlaveBitmap::GetBitmapSource(__deref_out_ecount_opt(1) IWGXBitmapSource** ppIWGXBitmapSource)` · F012:89–96。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b06)
- [x] <a id="q06-b07"></a>B07 · F011:M004 · `HRESULT CMilSlaveBitmap::GetBounds(__in_ecount_opt(1) CContentBounder* pBounder, __out_ecount(1) CMilRectF* prcBounds)` · F011:109–128，F012:52–55 virtual override；独占。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b07)
- [x] <a id="q06-b08"></a>B08 · F012:M009 · `override virtual HRESULT CMilSlaveBitmap::GetResolution(__out_ecount(1) double* dDpiX, __out_ecount(1) double* dDpiY) const` · F012:62–77。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b08)
- [x] <a id="q06-b09"></a>B09 · F011:M001 · `HRESULT CMilSlaveBitmap::Draw(__in_ecount(1) CDrawingContext* pDC, MilBitmapWrapMode::Enum wrapMode)` · F011:31–41，F012:47–50 virtual override；独占。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b09)
- [x] <a id="q06-b10"></a>B10 · F012:M001 · `__allocator inline __bcount(cb) void* __cdecl CMilSlaveBitmap::operator new(size_t cb)` · F012:34 → `MemUtils.h:222`。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b10)
- [x] B10 · F012:M002 · `__allocator inline __bcount(cb) void* __cdecl CMilSlaveBitmap::operator new[](size_t cb)` · F012:34 → `MemUtils.h:223`。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b10)
- [x] <a id="q06-b11"></a>B11 · F012:M003 · `inline void __cdecl CMilSlaveBitmap::operator delete(void* pv)` · F012:34 → `MemUtils.h:224`。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b11)
- [x] B11 · F012:M004 · `inline void __cdecl CMilSlaveBitmap::operator delete[](void* pv)` · F012:34 → `MemUtils.h:225`。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b11)
- [x] <a id="q06-b12"></a>B12 · F012:M005 · `inline __bcount(cb) void* __cdecl CMilSlaveBitmap::operator new(size_t cb, __bcount(cb) void* pv)` · F012:34 → `MemUtils.h:226`；独占。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b12)
- [x] <a id="q06-b13"></a>B13 · F012:M006 · `inline void __cdecl CMilSlaveBitmap::operator delete(void* pv, void*)` · F012:34 → `MemUtils.h:227`；独占。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b13)

- [x] <a id="q06-s01"></a>S01 · F011:1–30,42–58,82,108,129–142,147–155,160–162 · PCH、注释及计量初始化；无额外方法，独占。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-s01)
- [x] <a id="q06-s02"></a>S02 · F012:1–33,35–41,46–56,61,78–79,88,97–122 · 声明、包含及位图字段；无额外定义。[证据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-s02)

声明与配对 cpp 定义不重复；无本地自由函数、模板、匿名/嵌套定义。基类、WIC 包装、传输、绘制、辅助函数、Q46 仅交叉引用。C6 `GeneratedBitmapSourceResource`、句柄表与消费入口是候选，不入原分母。

<a id="q06-open-evidence"></a>

## 验收待证（owner M03/I/Q06）

- [ ] B01 空源、类型及候选消费；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b01)。
- [ ] B02 空源初始化、构造实际绑定及 ABI；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b02)。
- [ ] B03 最终释放、活动租约与 ABI；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b03)。
- [ ] B04 源替换、传输引用与通知；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b04)。
- [ ] B05 脏矩形下游、失败通知和 ABI；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b05)。
- [ ] B06 空源输出、交付引用与换源寿命；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b06)。
- [ ] B07 尺寸、像素单位与实际构图；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b07)。
- [ ] B08 DPI 转发、失败及实际消费；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b08)。
- [ ] B09 绘制、采样与设备消费；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b09)。
- [ ] B10 分配、OOM 和实际 ABI；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b10)。
- [ ] B11 选中释放、归堆及数组调整；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b11)。
- [ ] B12 定位调用及缓冲归属；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b12)。
- [ ] B13 匹配释放和堆源；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-b13)。
- [ ] S01 计量配置、链接与归账；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-s01)。
- [ ] S02 有效包含、位图字段及接口绑定；[判据](../../reviews/m03-resources/q06-bitmap-resource.md#q06-s02)。
- [x] <a id="q06-reconciliation"></a>[组末局部双向对账](../../reviews/m03-resources/q06-bitmap-resource.md#q06-reconciliation)（不替代正式门）。
