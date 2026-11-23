# R08/F12 有限既有文档对账：F071

[队列](../../plans/m01-av/queue-f.md#L19)与[物理库存](../../inventory/m01-av/files-002.md#L35)正反对应 F071 `util.inl`，物理 NE/P/待建为旧登记。[目录](../../inventory/m01-av/methods-f12.md)、[签名库存](../../inventory/m01-av/methods-f12-001.md)与[真实框](../../checklists/m01-av/methods-f12.md)核得三显式 inline 和一模板，均 owner M01-F071；按物理定义排序，不按 F070 声明顺序重排。

| methodId 后缀 / 报告 | 完整签名 | 定义/声明 | 候选证据边界 |
|---|---|---|---|
| [M001](M01-F12-M001.md) | `inline HRESULT IsSupportedWmpReturn(__in HRESULT hr)` | inl24–39 / h26–30 | Create/Open 的 HRESULT 局部，不证 WMP 特殊值转换 |
| [M002](M01-F12-M002.md) | `inline HRESULT SysAllocStringCheck(__in PCWSTR pszString, __out BSTR *pbstrString)` | inl41–58 / h42–47 | Open/Create 不证 BSTR 输出及所有权 |
| [M003](M01-F12-M003.md) | `template<class T> void SmartRelease(T **ppInstance)` | inl60–71 / h79–83 | Release/Create 不证释放后写回调用者槽 |
| [M004](M01-F12-M004.md) | `inline D3DFORMAT FormatFromMediaType(__in IMFVideoMediaType *pIVideoMediaType)` | inl73–80 / h69–73 | ValidateRgbType/RefreshFormat 不证 Data1→D3DFORMAT 对应 |

四库存行、四独立报告、四 Reviewed[x] 键、签名及范围正反一致，双向差集均空，仅限既有文档。四条 F070 声明、h94 包含点、F11 引用、模板实例、SDK/宏支持不另造键；无报告登记的本地显式条件分支，不推全配置验收。

最小待证：SDK/SAL 与实际配置、WMP 常量、BSTR 及释放者合同、模板实例、格式指针寿命与枚举、原→候选及候选→原闭包。正式父门不动，完整分母 Unknown / MethodInventoryIncomplete，四格 NotRun，Stage3GlobalLocked；新增 known/Reviewed/Confirmed/NotImplemented 均 0。下一组 F13/F052，仅物理身份与支持分类，Opaque 不填方法 0。
