# R08/F11 有限既有文档对账：F069–F070

[队列](../../plans/m01-av/queue-f.md#L18)与[物理库存](../../inventory/m01-av/files-002.md#L33-L34)正反对应 F069 `util.cpp`、F070 `util.h`。物理 NE/P/待建为旧登记。[完整目录与声明/宏支持](../../inventory/m01-av/methods-f11.md)、[唯一库存](../../inventory/m01-av/methods-f11-001.md)、[真实框](../../checklists/m01-av/methods-f11.md)及九份报告核得五自由函数、四类内成员；owner 均 M01-F069，无登记的本地显式条件分支，不代表实际配置已闭合。

| methodId 后缀 / 报告 | 完整签名 | 定义/声明 | 候选证据边界 |
|---|---|---|---|
| [M001](M01-F11-M001.md) | `HRESULT GetLastErrorAsFailHR(void)` | cpp37–51 / h32–35 | LastError/等待失败局部，不证成功兜底 |
| [M002](M01-F11-M002.md) | `DWORD Win32StatusFromHR(__in HRESULT hr)` | cpp63–83 / h37–40 | Create/LastError 等错误路径，不证反向转换 |
| [M003](M01-F11-M003.md) | `HRESULT CopyHeapString(__in_opt PCWSTR stringIn, __deref_out PWSTR *pStringOut)` | cpp96–135 / h49–53 | 元数据字符串与清理，不证输出槽替换 |
| [M004](M01-F11-M004.md) | `MediaDeviceConsumer::MediaDeviceConsumer()` | cpp143–144，类内 | SystemMediaSource 构造/引用 helper，不证设备槽初态 |
| [M005](M01-F11-M005.md) | `MediaDeviceConsumer::~MediaDeviceConsumer()` | cpp146–149，类内 | Release/Create 清理，不证 consumer 析构 |
| [M006](M01-F11-M006.md) | `STDMETHOD_(void, MediaDeviceConsumer::SetIDirect3DDevice9)(__in IDirect3DDevice9 *pIDirect3DDevice9)` | cpp151–156，类内 | AddRef/Release 不证字段替换 |
| [M007](M01-F11-M007.md) | `void MediaDeviceConsumer::GetIDirect3DDevice9(__deref_out IDirect3DDevice9 **ppIDirect3DDevice9)` | cpp158–164，类内 | QueryDirect3D9/引用 helper 不证输出引用寿命 |
| [M008](M01-F11-M008.md) | `void GetUnderlyingDevice(__in CD3DDeviceLevel1 *pCD3DDeviceLevel1, __deref_out IDirect3DDevice9 **ppIDirect3DDevice9)` | cpp168–179 / h55–59 | QueryDirect3D9 不是设备包装桥接 |
| [M009](M01-F11-M009.md) | `HRESULT ConvertSampleToMediaBuffer(__in IMFSample *pIMFSample, __out CMFMediaBuffer **ppCMFMediaBuffer)` | cpp181–201 / h63–67 | ReadCore/回调局部，不证索引 0 与接口输出合同 |

九库存行、九专属报告和九真实 Reviewed[x] 双向差集均空，仅限既有文档。F070 九声明：表中五条归 F069；IsSupportedWmpReturn、SysAllocStringCheck、FormatFromMediaType、SmartRelease 四体归 F071/F12，不因 h94 包含重计。前置声明、COUNTOF 条件宏、IFCN 语句宏、PCH/WPP/外部共享宏均为支持；M006 保留 SDK 宏式签名但体只计一次。旧报告批次末尾的未领取状态不覆盖真实框。

最小待证：共享宏/SDK/SAL/WPP 与实际配置、错误/字符串/设备引用和样本输出消费者合同、原→候选及候选→原闭包。正式父门不动，完整分母 Unknown / MethodInventoryIncomplete，四格 NotRun，Stage3GlobalLocked；新增 known/Reviewed/Confirmed/NotImplemented 均 0。下一组 F12/F071。
