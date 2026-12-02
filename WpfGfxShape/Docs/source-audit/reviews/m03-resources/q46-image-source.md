# M03/I/Q46 · ImageSource

[物理 F088](../../inventory/m03-resources/files-002.md#L25) · [队列](../../plans/m03-resources/queue-002.md#L17) · [组任务](../../checklists/m03-resources/checklist-003.md#q46-expansion)。全读 `imagesource.h:1–68`。

- [x] F088:M001 `virtual bool CMilImageSource::CanDrawToIntermediate()`（23）：默认 true，表示能力而非本次分配/绘制已成功；Q44 在无位图时读取。
- [x] F088:M002 `virtual HRESULT CMilImageSource::GetBitmapSource(__deref_out_ecount_opt(1) IWGXBitmapSource **ppIWGXBitmapSource)`（43–49）：有效输出槽必需，写 NULL 并返回 S_OK，不创建或转移引用；成功空与失败不同。
- [x] F088:M003 `virtual bool CMilImageSource::IsDynamicBitmap()`（53–56）：默认 false；派生可改刷新合同，不能据此推断每种源的寿命。
- [x] F088:M004 `__override virtual bool CMilImageSource::IsOfType(MIL_RESOURCE_TYPE type) const`（58–61）：只匹配 TYPE_IMAGESOURCE。
- [x] F088:M005 `CMilImageSource::CMilImageSource()`（65）：空本体，无本地状态初始化，基类不重计。
- [x] F088:M006 `virtual CMilImageSource::~CMilImageSource()`（66）：空本体，虚销毁合同不代表本类释放派生位图。

S01/F088：抽象类无计量宏；`HasContent`、`Draw`、`GetBounds`、`GetResolution` 四项纯虚只列声明。原 WpfGfx 搜类限定名和 `CanDrawToIntermediate`，命中派生类型判定与 Q44 调用，无其他基类本体或 Q51 回挂。复用 Q28 已定位的 `GeneratedDrawingImageResource.cs:27–51`、`GeneratedImageContentBounds.cs:121–143` 作派生分流候选，不是通用基类等价证据。沿 Q06/Q28/Q44 核成功空图、静/动态刷新与中间面回退；实际绑定待证。

6 个内联定义、1 个支持片；整类显式本体完成，正式门未勾，四格 NotRun，Stage3GlobalLocked。
