# M08 H70 普通 3D 软件回退

<a id="h70-3d-software-fallback-review"></a>

承接[唯一串行入口](../../reviews/m01-av/index.md#m08-h70-3d-software-fallback-next)；[H70／R／C7 队列](../../plans/m08-device/queue-001.md#L70) · [组清单](checklist-003.md#h70-task) · [物理归属 H70a/H70b](../../inventory/m08-device/files-002.md#L64-L65) · [局部权威账](index.md#h70-3d-software-fallback-local)。整类普通显式定义为一个职责包：选择软件设备 → 建立和传输表面 → 同次失败归还 → 收尾。核读 cpp:1–714、h:1–140；签名省略 SAL，分析参数另注明。下列复选框只表示原生静态交付；定义按 fileId＋定义行去重。

### 选择、尺寸和资源寿命

- [x] H70a:33 · [`CHw3DSoftwareSurface(CD3DDeviceLevel1*, MilPixelFormat::Enum, D3DFORMAT, DisplayId, bool)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.cpp#L33-L54)，h:37–43。转交设备、格式及显示标识给基类，固定复制模式；渲染启用、脏位为假，包装位图为空；像素大小只在断言中对照目标格式。候选 `C:34–67` 接收委托并直接初始化尺寸及界限，不据此认定基类设备引用等价。
- [x] H70a:64 · [`~CHw3DSoftwareSurface()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.cpp#L64-L69)，h:45。先释放包装位图，再调用清理。候选 `C:12–368` 未见同体析构；外层释放委托不是已证的所有权替代。
- [x] H70a:80 · [`HRESULT Create(MilPixelFormat::Enum, DisplayId, UINT, UINT, CHw3DSoftwareSurface** const)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.cpp#L79-L144)，h:26–32。先清输出，取软件设备；只对 BGR32/PBGRA32 选择复制，其余用 PBGRA32 中间表面走混合；先检查设备格式，再创建、AddRef、Resize，成功才交接。清理归还未移交对象、临时设备和管理器引用。候选 `C:77–118` 有软件设备/格式检查和发布顺序；实际工厂委托与原生引用交接未证，复制模式还取决于委托怎样使用传入的中间格式。
- [x] H70a:681 · [`HRESULT Resize(UINT, UINT)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.cpp#L680-L709)，h:92–95。任一维为零只禁用，不覆写待用尺寸；非零登记新尺寸并启用，不立即创建表面；返回 `S_OK`。候选 `C:120–131` 为对应的 `void` 状态登记。
- [x] H70a:427 · [`HRESULT EnsureSurface()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.cpp#L426-L479)，h:113。尺寸变化时在设备作用域释放旧表面；缺表面才创建可锁且不多重采样的目标。创建成功后更新实际尺寸，再调用基类 Init；Init 失败原样回传，本体未撤回前述更新。候选 `C:146–157` 先调注入的保证表面委托，成功后按尺寸变化更新本地界限；未证明委托内的重建与归还。
- [x] H70a:490 · [`void CleanupFreedResources()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.cpp#L489-L498)，h:97。有设备才进入设备作用域并请求清理；候选 `C:181–190` 有相应空设备分支和作用域守卫。

### 表面传输与同次收尾

- [x] H70a:156 · [`HRESULT BeginSw3D(void*, [UINT], UINT, CMILSurfaceRect const&, bool, FLOAT*)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.cpp#L155-L298)，h:63–70；`[UINT]` 为 `DBG_ANALYSIS_PARAM_COMMA`。已在 3D 则拒绝，Ensure 失败直接退回；成功后保存旧界限、相交，非空才锁表面。复制路径按两侧步幅预拷贝，否则清透明；解锁后有 Z 指针才调基类 Begin，要求无多重采样。进入相交后的失败路径恢复界限；成功（含空交集）置 3D、清脏。候选 `C:133–179,241–276` 对应，并另做缓冲验证；其验证 HRESULT 不是原生诊断断言的等价声明。
- [x] H70a:359 · [`STDMETHODIMP DrawMesh3D(CContextState*, BrushContext*, CMILMesh3D*, CMILShader*, IMILEffectList*)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.cpp#L358-L392)，h:80–86。空界限不委派；否则转基类，调用成功才记脏，并不证明实际落像素。候选 `C:192–212` 对应，但另有显式非 3D 拒绝；基类对应合同留 H68。
- [x] H70a:309 · [`HRESULT EndSw3D(CSpanSink*, void*, [UINT], UINT, CSoftwareRasterizer*)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.cpp#L308-L347)，h:72–78。先快照 3D 界限，再交基类 End；基类失败不合成，成功且有脏位才用快照回写。候选 `C:214–239` 有相同门控；退出时用 `finally` 恢复自身 3D 标志和界限，不把该实现等同于原生基类清理。
- [x] H70a:511 · [`HRESULT CompositeWithSwRenderTarget(CMILSurfaceRect const&, CSpanSink*, void*, [UINT], UINT, CSoftwareRasterizer*)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.cpp#L510-L651)，h:119–126。锁住保存的矩形；复制路径按行写回；混合路径复用持有的位图包装器，在本次锁内用其借用像素，按 1:1 最近邻、位置平移和矩形裁剪调用软件光栅。锁成功后的 HRESULT 路径统一解锁；[次错误宏](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/instrumentationapi.h#L73-L79)保留已有失败，仅在原结果成功时采用解锁失败。候选 `C:278–316` 有复制、混合委托及失败优先规则；两个成功码的取舍不同，具体混合消费者和借用寿命未证。

### 有效性与接口边界

- [x] H70a:410 · [`bool IsValid() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.cpp#L409-L416)，h:105。断言渲染启用和表面有效；普通返回恒真，不是运行时失效探测。候选仅见 `C:75` 启用属性，非同一合同。
- [x] H70a:662 · [`STDMETHODIMP HrFindInterface(REFIID, void**)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsw3dfallback.cpp#L661-L671)，h:54–57。诊断后返回 `E_NOINTERFACE`，本体不写出参；不代外层 QI 推导出参约定。`C:12–368` 未见 COM 查询对应体，不据此判缺实现。

### 直接边、支持与待证

- 原生消费者：[软件目标 Begin](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/sw/swlib/swsurfrt.cpp#L407-L502)先锁软件目标，再按需创建回退；创建时 `D3DERR_NOTAVAILABLE`／`D3DERR_NOTFOUND` 由外层在清理后转成功，其他失败不套用该规则。[软件目标 End](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/sw/swlib/swsurfrt.cpp#L526-L562)传入目标缓冲和光栅器，退出清理调用解锁。H68 基类边（Begin3DInternal／End3D／DrawMesh3D）、H02 设备边、资源管理与软件目标均为回链，不并批。
- 候选 `C` = [`Direct3D9Software3DSurface.cs`](../../../../Code/WpfGfxShape/Core/Direct3D9Software3DSurface.cs)。在 `Code` 搜索原名及 `BeginSw3D`／`EndSw3D`／`RGBRast`／`CompositeWithSwRenderTarget`／`GetSWDevice`，并在 `Code/.../Core` 反查类型和创建名。[软件目标消费 708–818](../../../../Code/WpfGfxShape/Core/Direct3D9SoftwareRenderTargetSurface.cs#L708-L818)实见委托创建和 Begin/Draw/End 调用；[GDI 工厂](../../../../Code/WpfGfxShape/Core/Direct3D9SoftwareGdiPresenter.cs#L382-L393)注入空对象＋`NotAvailableHResult`，[图像工厂](../../../../Code/WpfGfxShape/Core/Direct3D9SoftwareImageRenderer.cs#L123-L134)注入空对象＋`NotImplementedHResult`。这些是两个已见接线，不是 H70 全路径缺实现的判定；候选独有助手不计原生键。
- H70b 无普通显式定义；h:53 的 [`DECLARE_COM_BASE`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/milcom.h#L53-L57)确有 `AddRef`、`Release`、`QueryInterface` 三个转发体，列为宏支持，不按普通显式键计；h:18、36 计量/分配宏、配对声明、继承及隐式成员另留。cpp:19–23 的包含、计量与常量和两处 `DBG_ANALYSIS` 条件检查（cpp:229–233、547–549）不是新方法。`hw.h:100` 和 `hw.vcxproj:120` 只证明文本接线。
- 已定位普通显式差集为空；正式 `mapping/finding=NeedsEvidence`，无新增 `Confirmed` 或 `NotImplemented`。owner M08/H70：有效宏／ABI、软件设备和回调接线、资源与锁寿命、混合输出及错误合同留原组；影响接口出参、格式选择和交接判定。后续若独立授权，先核有效接线和回调/引用实现，不从本次派生运行任务。H70 与三个子门、R、M08、全局门不勾；正式分母 `Unknown / MethodInventoryIncomplete`，四格 `NotRun`，`Stage3=GlobalLocked`。
