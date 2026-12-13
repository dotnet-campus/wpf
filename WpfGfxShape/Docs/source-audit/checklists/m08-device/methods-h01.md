# M08 / H01 · 设备位图证据账

[组任务](checklist-001.md#h01-task) · [模块权威账](index.md#h01-local) · [物理文件](../../inventory/m08-device/files-001.md#L14) · [原队列 H01](../../plans/m08-device/queue-001.md#L12) · [候选 C1](../../plans/m08-device/mapping.md#L12) · [串行索引](../../reviews/m01-av/index.md#stage2-evidence-blocker)。本页兼方法、review 与待证账；勾选只表示原签名有限静态审查。

<a id="h01-source-lifetime"></a>
## B01：色源关联与资源释放

- **物理边界与去重。** H01 仅 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/` 下 H01a `bitmapofdevicebitmaps.cpp`、H01b `BitmapOfDeviceBitmaps.h`。H01b:22 是 `CHwDeviceBitmapColorSource` 前置声明；定义体为 `CDeviceBitmap : public CWGXBitmap`（26–228）及其 `DeviceBitmapInfo`（106–209）。`hw.h:102` 与 `hw.vcxproj:61` 仅为包含/编译项边；项目拼写不另计文件。H01a:23–26、H01b:24,39 是 PCH/计量/分配宏支持，不按普通方法计；宏展开与实际项目绑定待证（L2）。未见原方法键，按各文件显式定义的物理顺序留号；H01b 配对声明不重计，内联析构与 `Destruct()` 是两个不同签名，前者转发。仅本片完成逐签名取证，留号不表示全组盘点门已完成。
- **共享合同。** 本片各定义在文件可见文本中无局部 `#if`；断言和分配/计量宏的配置语义不外推。正常设备状态下位图持有一个信息块，信息块持有色源引用，句柄只是记录值（所见释放路径不关闭它）；借用不延寿。失效通过设备色源 `IsValid()` 判断，本片不核该实现、设备重置时序或调用方序列化。原调用边：`hwtexturert.cpp:450,482` 创建后关联；`InteropDeviceBitmap.cpp:797` 亦关联；`HwBitBltDeviceBitmapColorSource.cpp:104` 取无引用借用。仅定位调用，不扩审其他组。
- **候选共享合同（K1，邻近而非映射）。** 限 `WpfGfxShape/Code/WpfGfxShape/Core` 查 `CDeviceBitmap|DeviceBitmapInfo|SetDeviceBitmapColorSource|GetDeviceColorSourceNoRef|CleanupInvalidSource` 完整词无命中；以 `DeviceBitmap|SharedHandle|ResourceManager` 补查。实读 `Core/Direct3D9InteropColorSource.cs:16–24,42–81,175–182`：`Matches` 核设备非空、前缓冲身份及共享句柄；`TryCreate` 以 HRESULT 风格整数及 `out` 交付色源，失败走 `finally` 释放未交付候选；`Dispose` 释放其 COM 资源。仓库候选树定位并核 `Abi/InteropDeviceBitmapExports.cs:334–362`：持 `state.Gate` 时按前缓冲状态选择创建路径，并另有当前性检查。此为互操作色源创建/释放边，不是原位图工厂、同一借用规则或逐签名映射；其锁不证明原端锁合同。各行 K1 均保持 `mapping=NeedsEvidence`（L1），不判等价或缺实现。

### 逐签名（原本体静态 Reviewed）

- [x] H01a:M001 `HRESULT CDeviceBitmap::Create(UINT uWidth, UINT uHeight, MilPixelFormat::Enum pixelFormat, CDeviceBitmap*& pBitmapOut)`（38–63；H01b:30–35）：尺寸超过 `SURFACE_RECT_MAX` 返回 `E_INVALIDARG`，分配失败走 `IFCOOM`；失败出参为空，成功 `AddRef` 后移交。像素格式不在工厂中另行校验。K1 的 `out` 交付对象是色源，不是该位图。
- [x] H01a:M002 `CDeviceBitmap::CDeviceBitmap(UINT uWidth, UINT uHeight, MilPixelFormat::Enum pixelFormat)`（75–93；H01b:41–45）：构造基类，记录尺寸/格式；像素格式断言，像素缓冲、步幅/计数与信息块初始为空或零。不关联设备源。K1 构造器保留的是设备引用与表面描述。
- [x] H01a:M003 `CDeviceBitmap::~CDeviceBitmap()`（105–115；H01b:47 为 `virtual`）：先释放像素缓冲；有信息块则显式 `Destruct` 后归还堆内存，不经嵌套析构函数调用。K1 `Dispose` 的对象及释放集合不同。
- [x] H01a:M005 `HRESULT CDeviceBitmap::SetDeviceBitmapColorSource(HANDLE hShared, CHwDeviceBitmapColorSource* pbcs)`（199–232；H01b:72–75）：先清失效源，随后就地释放并重建已有信息块，或分配新块（失败返回分配错误，不关联）；`Construct` 记录新源并持有引用。调用边上保留的入参引用需覆盖旧关联清理；K1 创建新资源不证明同样的替换语义。
- [x] H01a:M011 `CHwDeviceBitmapColorSource* CDeviceBitmap::GetDeviceColorSourceNoRef()`（438–444；H01b:100 为 `__out_opt`）：先清失效，在关联仍存在时返回不 `AddRef` 的借用，否则空；不把借用跨替换/失效清理/销毁保存。K1 的当前性检查不交付这种借用。
- [x] H01a:M014 `void CDeviceBitmap::CleanupInvalidSource()`（670–684；H01b:104）：无块或色源仍有效则保留；失效时释放块内资源、归还块并置空，不在此重新建源。K1 仅证明候选当前性与释放入口各自存在。
- [x] H01a:M015 `void CDeviceBitmap::DeviceBitmapInfo::Construct(HANDLE hShared, CHwDeviceBitmapColorSource* pbcs)`（707–727；H01b:114–117）：断言源有效，记录句柄和指针，清空区域/脏区及已复制区状态，置 stale 为假，最后 `AddRef`。K1 持有设备引用，不是该信息块的初始化配对。
- [x] H01a:M016 `void CDeviceBitmap::DeviceBitmapInfo::Destruct()`（739–748；H01b:119）：释放色源引用，存在 `HRGN` 才 `DeleteObject`，归还区域数据；不关闭共享句柄。K1 的 COM 资源清单不同。
- [x] H01b:M002 `CDeviceBitmap::DeviceBitmapInfo::~DeviceBitmapInfo()`（108–112，类内定义）：只转发到 M016；B01 所见外层手工释放路径直接调 M016，不把这两条路径相加。K1 的 `IDisposable` 不证明原析构调用形态。

### 待证（唯一 owner：M08/H01）

- **L1 候选映射及正常设备寿命。** K1 是有边界的候选取证。尚未确认原位图创建、色源替换及借用/失效各合同在候选中的实际归属，也未证原调用者序列化。影响：不能宣称同等所有权、清理时点或可跨设备使用。后续沿 `hwtexturert`、`HwBitBltDeviceBitmapColorSource` 调用边与候选位图状态/资源注册表逐签名核配对，确认每条正常持有、借用、失效后释放边；不得把 K1 同名片段当等价。
- **L2 配置与接口绑定。** 可见 C++ 声明/实现配对、内联归属及项目项，只证明源码接口；实际预处理宏、虚调用布局、目标 ABI 与设备配置未证。后续先核 PCH/项目继承及目标声明的正常配置，再单列所需正式取证；无运行结果。

<a id="h01-valid-area-next"></a>
<a id="h01-valid-area"></a>
## B02：有效区域与更新跟踪

B01 已落盘；在读取 B02 方法体前补齐 B01 证据账、组页、模块账、物理清单及串行索引的写后回读。B02 只核正常渲染更新、区域状态及借用寿命。H01b:152–208 记载的包含关系是有效区**外接矩形** ⊇ 已复制矩形 ⊇ 脏矩形；复杂有效区可有空隙。stale 允许保守为真。位图级脏列表与信息块的 `m_rcDirty` 不同，不从本批推定同步何时清除 stale。

### B02a：外层入口（5 个显式签名）

- [x] H01a:M006 `void CDeviceBitmap::AddUpdateRect(const CMilRectU &rcUpdate)`（249–310；H01b:77–79）：有信息块才先调用位图级 `AddDirtyRect`，再合入有效区；无块不处理，不在此清失效源。脏列表错误不返回，基类失败清列表以保守整图更新（`common/scanop/bitmap.cpp:182–197`）；区域错误停止余下步骤、不向调用者返回，已发生的跟踪变化不回滚。退出时由外层删除临时 `HRGN`。
- [x] H01a:M007 `bool CDeviceBitmap::ContainsValidArea(CMilRectU const &rcArea) const`（322–336；H01b:81–82）：有块时委托 M018；名字虽为 Contains，实际是与有效内容相交，不要求全覆盖。不清失效源。
- [x] H01a:M008 `bool CDeviceBitmap::HasContributorFromDifferentAdapter(LUID luidAdapter)`（349–366；H01b:84–86）：先清失效源，仅有块、有效区边界非空且源适配器不同才真；比较使用设备 LUID（`hwdevicebitmapcolorsource.cpp:438–446`）。
- [x] H01a:M009 `bool CDeviceBitmap::HasValidDeviceBitmap()`（382–395；H01b:88）：先清失效源，再以有块且有效区边界非空判真；本体无独立受限内容谓词，不由注释推导额外过滤。
- [x] H01a:M010 `HRESULT CDeviceBitmap::GetPointerToValidRectsForSurface(UINT &cValidRects, CMilRectU const * &rgValidContents)`（408–426；H01b:90–93）：断言块存在且边界非空，不自行清失效源；传播 M020 的状态，成功才使用输出，不转移所有权。

### B02b：信息块区域维护（5 个显式签名）

- [x] H01a:M017 `HRESULT CDeviceBitmap::DeviceBitmapInfo::AddValidRect(CMilRectU const &rcValid, HRGN &hrgnNewValid, bool &fContained)`（765–900；H01b:121–125）：将更新与已复制范围的交集并入脏矩形，先置 stale；简单包含可不建 GDI 区域，否则通过 `RGN_OR` 合并，更新外接边界，结果退化为单矩形即删除内部区域句柄。复杂分支先丢弃旧区域数据；调用者负责临时区域句柄。未走「旧矩形已包含」捷径且成功到尾部时向色源发布边界（`hwdevicebitmapcolorsource.cpp:458–467`）；`fContained=false` 不证明覆盖真的扩大。862–870 的 GDI 边界核对仅 `DBG_ANALYSIS`。
- [x] H01a:M018 `bool CDeviceBitmap::DeviceBitmapInfo::DoesIntersectValid(CMilRectU const &rc) const`（913–926；H01b:127–129）：先测外接矩形，复杂时再以 `RectInRegion` 测实际区域，排除只落在空隙的矩形。
- [x] H01a:M019 `HRESULT CDeviceBitmap::DeviceBitmapInfo::EnsureRgnData()`（940–957；H01b:134–135）：要求已有 `HRGN`，仅数据为空才调用 `HrgnToRgnData` 延迟物化，传播错误；成功路径做 M022 一致性检查。转换辅助项不计本地方法。
- [x] H01a:M020 `HRESULT CDeviceBitmap::DeviceBitmapInfo::GetPointerToValidRects(UINT &cValidRects, CMilRectU const * &rgValidRects)`（970–994；H01b:137–140）：复杂区借用 `RGNDATA.Buffer` 并取 `nCount`；物化失败不交付新输出。简单区借用 `m_rcValid`，返回 1 项。更新可释放复杂区缓存或改写简单矩形；替换、失效清理及销毁会终止原块寿命，不跨这些边界保存借用。
- [x] H01a:M022 `void CDeviceBitmap::DeviceBitmapInfo::AssertRgnBoundsMatch() const`（1027–1040；H01b:131–132）：定义始终可见；仅 `DBG_ANALYSIS` 且缓存存在时核 `rdh.rcBound` 与外接边界，其他配置无该检查，不更改状态。

### 直接边与待证（唯一 owner：M08/H01）

- **原直接边，仅定位不扩审。** `hwtexturert.cpp:487–506` 报告渲染后表面范围，`InteropDeviceBitmap.cpp:899–906` 将用户脏矩形逐项交给 M006；`HwBitmapCache.cpp:254–266` 将相交查询用于候选选择，`hwdevicebitmapcolorsource.cpp:398–424` 取借用列表。另定位 `hwbitmapcolorsource.cpp:2283` 的跨适配器查询及 `BrushIntermediateCache.cpp:101,245` 的设备位图可用性检查。
- **K2／L3 候选范围与缺口。** 在 `WpfGfxShape/Code/WpfGfxShape` 按 B02 十个原方法名和 `AddDirtyRect|DirtyRects|DirtyRegion|ValidRects` 搜索；已实读 `Abi/InteropDeviceBitmapExports.cs:408–438`，`AddDirty` 持 `state.Gate` 登记用户脏矩形并可合成外接矩形，是上游脏列表，不证明本地有效覆盖、双层脏跟踪或区域缓存寿命。`Core/Direct3D9BitmapColorSourceChooser.cs:69–78` 消费 `containsValidArea` 委托；`Core/Direct3D9BitmapReusableRealizationContextFactory.cs:197–217` 消费跨适配器谓词，均未证明提供方语义。B02 十项保持 `mapping=NeedsEvidence`，不判等价或缺实现。后续从委托注入点和脏列表消费者找实际状态提供方，核对相交、边界发布及借用有效期；未证实际 `DBG_ANALYSIS` 配置，仍归 L2。B01 的 L1/L2 不变。

<a id="h01-lock-next"></a>
<a id="h01-lock"></a>
## B03：Lock／系统内存准备与同步

- [x] H01a:M004 `STDMETHODIMP CDeviceBitmap::Lock(const WICRect *prcLock, DWORD dwFlags, IWGXBitmapLock **ppILock)`（131–185；H01b:53–57）：只接受恰为 `Read`，否则返回 `WGXERR_UNSUPPORTED_OPERATION`。`HrCheckPixelRect` 对空指针用整图，显式矩形须非空且完全在图内（不是裁好后接受）；校验后按需准备缓冲，再同步请求区，最后才把该子区的像素起点、步幅和可用字节交给 `HrLock`。前序失败不调用 `HrLock`，本体不保证失败时清空输出。基类在成功时才交付锁对象；锁借用位图像素但持有位图引用，解锁释放引用，不自行释放借用像素（`common/scanop/bitmap.h:224`、`bitmap.cpp:674–794,1180–1183,1217–1257,1354–1375`）。基类读锁在准备和回读之后取得，不能据此推定前两步已被序列化。
- [x] H01a:M012 `HRESULT CDeviceBitmap::PrepareSysMemBufferAsSourcePixels()`（457–508；H01b:215–216）：以无缓冲为断言前置，拒绝非整字节像素格式；用有检查的乘法求紧密步幅和总字节数。传播运算或分配错误；分配成功后清零，以便未取回的区域有初值，不在此读设备。存在信息块才清已复制区及同步用脏区，并按有效边界是否非空设 stale；不清位图级脏列表。
- [x] H01a:M013 `HRESULT CDeviceBitmap::EnsureUpdatedSysMemBuffer(CMilRectU const &rc)`（523–654；H01b:218–220）：要求缓冲已存在，先清失效色源。只在仍有块、stale 且请求与有效边界相交时考虑复制；交集超出已复制范围则按交集更新，否则再按脏区收窄。复杂有效区借用当前区域数据作复制裁剪，避免覆盖不属本色源的内容。区域物化或 `CopyPixels`（`hwdevicebitmapcolorsource.cpp:492`）失败不提交后续跟踪状态，无像素回滚保证。复制成功后，单个剩余脏矩形予以保留；否则清脏，剩余不能以单矩形表达或复制范围改变时以本次复制范围替换已复制范围。仅在清脏分支且复制矩形覆盖有效边界时清 stale。无块或无需复制时直接成功，不承诺清除先前缓存像素。`DBG_ANALYSIS_PARAM_COMMA` 只影响传参形态，实际配置仍归 L2。

### 同类普通虚入口（基类本体）

- [x] H01b:M001 `override STDMETHODIMP_(SourceState::Enum) SourceState() const`（64–67，内联定义）：无条件返回 `SourceState::DeviceBitmap`，只标识种类，不检查色源当前性、不读改状态或改变持有关系。`hwbitmapcolorsource.cpp:238–244` 据此关闭预滤波；不把类型辨识等同于像素有效。
- [x] H01a:M021 `bool CDeviceBitmap::TryCreateDependentDeviceColorSource(const LUID &luidNewDevice, CHwBitmapCache *pNewCache)`（1008–1014；H01b:95–98 为 `virtual`）：普通基类恒为 `false`，不用参数，不创建资源、不修改缓存、不接管引用。`hwbitmapcolorsource.cpp:251–270` 在取得新缓存后尝试该调用，不使用布尔返回值；`InteropDeviceBitmap.h:49–52` 的派生覆盖只定位，不纳入本签名或本批。

### K3／L4 候选证据及待证（唯一 owner：M08/H01）

- 限候选树 `WpfGfxShape/Code/WpfGfxShape` 查系统内存辅助项名、虚入口名及 `LockRect|Readback`，再核直接邻近边。`Core/Direct3D9BitmapColorSource.cs:1500–1537` 通过位图接口转发锁并按 HRESULT 交付，不是已证设备位图锁实现；`Core/Direct3D9Surface.cs:396–466` 有回读、只读锁、裁剪复制及临时表面释放，不证明同一持久缓冲、有效区／脏区同步或锁借用期。`Core/Direct3D9BitmapColorSource.cs:1263–1285` 消费设备位图判别及依赖源委托，`Abi/WicBitmapAdapter.cs:198` 返回 0，不能对应设备位图分类；`Abi/InteropDeviceBitmapExports.cs:334–351` 是互操作源创建入口，不对应普通基类恒否。候选旁证不加本地方法数。
- 五项 `mapping=NeedsEvidence`。需从正常位图实例的接口提供方与缓存注册边核实锁输出、缓存所有权、脏区提交、失效与序列化，以及设备位图分类和普通基类默认分派；实际构建／ABI 配置留 L2。不判等价、通过或缺实现；L1–L3 不变。

<a id="h01-class-remainder"></a>
### 类余项（本地显式定义口径）

- `CDeviceBitmap` 静态 Reviewed 16 项（H01a 15、H01b 1），`DeviceBitmapInfo` 8 项（H01a 7、H01b 1）；两类无已知未审本体。B03 新增 5 项，累计 **24**（H01a 22、H01b 2）；配对声明、继承／派生实现与跨组辅助边不重计。此数不代替全组方法分母，也不关闭支持和映射待证。H02 未领取／未启动。

<a id="h01-static-closure"></a>

### 整组静态复核

H01 原物理范围仅设备位图及其 `DeviceBitmapInfo`，不是 `d3dresource.cpp/.h` 的通用资源管理器；依据上三批的 24 个手写体和原全文件清册统合关联/释放、有效区/更新、系统像素准备/锁。源边界 a1043、b231；两处 `DBG_ANALYSIS` 均在既审定义体内：a862–870 中 `GetRgnBox` 成功才断言缓存边界相等，a1031–1039 的 `AssertRgnBoundsMatch` 在区域数据非空时核 `rcBound`；非分析配置后者保留同一空体，不复制键。PCH、计量与堆分配宏只标接线，不新增本地定义。条件支持与 24 个旧键均已覆盖，组级静态出差；设备时序、有效 ABI 和正式验收保留待证。
