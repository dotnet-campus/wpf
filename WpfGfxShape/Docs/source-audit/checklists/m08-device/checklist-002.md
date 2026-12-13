# M08 组页002

[模块索引](index.md) · [规则](../rules.md) · [原queue](../../plans/m08-device/queue-001.md) · [路径001](../../inventory/m08-device/files-001.md) · [路径002](../../inventory/m08-device/files-002.md) · [上一页](checklist-001.md) · [下一页](checklist-003.md)

21组/38文件；全部 PendingExpansion，方法 Unknown / MethodInventoryIncomplete，NotReviewed。三个子门依次要求完整签名/定义行/条件/原methodId及共享去重、逐签名每批1–5方法（复杂方法独占）及支持/生成合同和映射缺口处置、方法/review/问题/待证/父项与唯一续接同步回读。零方法须读取及producer/consumer证据；无法解析保持NeedsEvidence；Unmapped不得跳审或凭同名缺失判缺实现。不预造空review。

[原基线方法键反查结转](index.md#m08-method-keys-local)不改本页旧签名合同或正式勾项。

- [ ] <a id="h30-task"></a>M08-S2-H30 — H30a/H30b；[queue H30](../../plans/m08-device/queue-001.md)；PendingExpansion。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。

<a id="h30-texture-size-bounds-review"></a>

**H30 第一片：纹理实现尺寸与最小采样区域（有限静态）**

H30a 为 `hwbitmapcolorsource.cpp`，H30b 为 `HwBitmapColorSource.h`。下列签名均属 `CHwBitmapColorSource`，省略 SAL 与参数名；键为 H30a 定义符号起始行。四个定义均为普通分支，逐键 `Reviewed`（仅原生静态）。

| 定义键 | 真实签名 | 定义／配对声明 | 逐键证据 |
| --- | --- | --- | --- |
| H30a:568 | `bool ComputeMinimumRealizationBounds(IWGXBitmapSource *, CDelayComputedBounds<CoordinateSpace::RealizationSampling> const &, CacheContextParameters const &, CMilRectU &)` | cpp567–601／h282–287 | `GetSize` 失败返回 `false`，不写输出；成功后取缓存插值与寻址模式，以原图全幅初始化输出，再返回另一重载的结果。 |
| H30a:619 | `bool ComputeMinimumRealizationBounds(CDelayComputedBounds<CoordinateSpace::RealizationSampling> const &, InternalRealizationParameters const &, CMilRectU &)` | cpp618–924／h513–517 | 断言输入为非空、零起点的全幅矩形，不用于 mip；`GetBounds` 失败返回 `false` 且保留输入。成功时按预滤宽高比分轴缩放采样界，最近点用 1.0、其余用 1.5 做饱和取整，得到半开 texel 区间。`Extend` 钳住边缘并保留至少一个边缘 texel；其他模式只在区间完整落入基准跨度时收紧；非递增区间保留该轴全跨度。 |
| H30a:935 | `void InitializeSubRectParameters(RealizationParameters &)` | cpp934–944／h519–521 | 清除仅含子矩形标志，以当前实现宽高重置 `rcSourceContained` 为零起点全幅矩形；不重新计算尺寸。 |
| H30a:955 | `HRESULT ComputeRealizationSize(UINT, UINT, CDelayComputedBounds<CoordinateSpace::RealizationSampling> const &, const CMultiOutSpaceMatrix<CoordinateSpace::RealizationSampling> *, MilBitmapWrapMode::Enum, BOOL, REAL, BOOL, RealizationParameters &)` | cpp954–1151／h532–542 | mip 路径按轴选设备上限、2 的幂或原尺寸，并标记最小区域已算；非 mip 路径选预滤或原尺寸。先初始化全幅，超限才尝试最小区域；若区域可用且入限则标记子矩形，否则可回退且启用预滤时返回 `E_NOTIMPL`，其余情形按轴将仍超限的范围缩到设备上限，保留另一轴的子区域判定。 |

仅计 H30a `{568, 619, 935, 955}`；H30b 仅配对声明，H29 缓存调用边只回链，不重计。`ComputeRealizationParameters` 及其布局协作、上传与释放不在本片。组和三个子门不变；[主账](index.md#h30-texture-size-bounds-local) · [动态入口](../../reviews/m01-av/index.md#m08-serial-after-h30-texture-size-bounds)。

<a id="h30-realization-parameters-layout-review"></a>

**H30 第二片：纹理实现参数组装与 U/V 布局判定（有限静态）**

定义键沿用第一片规则：H30a 的 `CHwBitmapColorSource` 定义符号起始行；H30b 只配对声明。下表省略 SAL 与参数名，各键均为普通分支、`Reviewed`（仅原生静态）。

| 定义键 | 真实签名 | 定义／配对声明 | 逐键证据 |
| --- | --- | --- | --- |
| H30a:1161 | `HRESULT ComputeRealizationParameters(CD3DDeviceLevel1 const *, IWGXBitmapSource *, CDelayComputedBounds<CoordinateSpace::RealizationSampling> const &, const CMultiOutSpaceMatrix<CoordinateSpace::RealizationSampling> *, MilPixelFormat::Enum, MilBitmapWrapMode::Enum, MilBitmapInterpolationMode::Enum, BOOL, REAL, BOOL, RealizationParameters &)` | cpp1160–1440／h553–565 | 先写入 wrap／插值与最小区域未计算标志，按插值选 `TMML_All` 或 `TMML_One`；全级 mip 的非软件设备与自动／StretchRect 生成能力是断言前提。读取源格式，按源格式、目标格式及 Border 强制 alpha 查询设备支持；再读原图尺寸，将设备上限和预滤参数交给第一片的尺寸方法，按 `rcSourceContained` 宽高初始化自然布局，由 wrap 映射提供初始 U/V 寻址。布局和失败分支见表后。 |
| H30a:1547 | `HRESULT AdjustLayoutForConditionalNonPowerOfTwo(DimensionLayout &, UINT)` | cpp1546–1599／h576–579 | WRAP/MIRROR 有两个额外 texel 的空间时加长，分别选边缘平铺／镜像布局并将寻址改为 CLAMP；无空间返回 `E_NOTIMPL`，不改该轴。CLAMP 保持自然布局；BORDER／默认不修改。 |
| H30a:1630 | `HRESULT ReconcileLayouts(RealizationParameters &, UINT, UINT)` | cpp1629–1656／h581–585 | 仅在一轴自然、另一轴非自然时调用单轴调整，并传入自然轴对应的设备上限；断言非自然轴为边缘平铺／镜像布局。自然轴本已 CLAMP 时可继续为自然布局；调整失败原样返回。 |

- 初始寻址（`hwtexturedcolorsource.cpp` 438–480，跨组仅旁证）：按 U/V 顺序，Extend=CLAMP/CLAMP，FlipX=MIRROR/WRAP，FlipY=WRAP/MIRROR，FlipXY=MIRROR/MIRROR，Tile=WRAP/WRAP，Border=BORDER/BORDER。
- mip 分支仅将非 2 的幂轴向上取整并标为 `FirstOnlyTexelLayout`，断言该情形未启用预滤。非 mip 且设备有 `D3DPTEXTURECAPS_POW2` 时逐轴判断：非 2 的幂且包含跨度不等于实现尺寸时只将该轴改为 CLAMP；跨度相同则先做条件布局调整。禁止回退且调整成功但产生非自然布局时，将实现尺寸取整到 2 的幂、恢复原寻址及自然布局，并更新对应包含矩形端点；之后协调两轴。未进入这两条分支时保留初始布局。
- 源格式／尺寸读取、尺寸计算及布局调整失败经 `IFC` 返回；设备支持格式查询失败才在允许回退时转换为 `E_NOTIMPL`，否则保留原错误。单轴调整失败发生在禁止回退的取整分支之前，不会被该分支补救。此处只返回状态，不执行软件渲染；失败不保证输出结构保持原样。`DBG` 的 `GetD3DSDRequired`／`GetMinimalTextureDesc` 只作断言边界（代码检查 `SUCCEEDED`，不当作发布分支的创建验证）。调用边 cpp494–535 仅在参数计算成功后进入 H29 缓存及 `SetBitmapAndContext`，不另计定义。

仅新增 H30a `{1161, 1547, 1630}`；[第一片四键](#h30-texture-size-bounds-review)、H29 缓存、跨组寻址映射和下游参数消费均不重计。上传与释放未领取；组和三个子门不变。[主账](index.md#h30-realization-parameters-layout-local) · [动态入口](../../reviews/m01-av/index.md#m08-serial-after-h30-realization-parameters-layout)。

<a id="h30-color-source-creation-review"></a>

**H30 第三片：普通色源创建与所需表面描述（有限静态）**

定义键沿用 H30a 的 `CHwBitmapColorSource` 定义符号起始行。下列参数名和 SAL 省略；两键均是普通分支，勾选仅表示原生静态 `Reviewed`，H30b 只配对声明。

- [x] **H30a:1451** · `VOID GetD3DSDRequired(const CD3DDeviceLevel1 *, const CHwBitmapColorSource::CacheParameters &, D3DSURFACE_DESC *, UINT *)` · cpp1450–1479／h405–410。写出 `Format`（转换 `fmtTexture`）、`Type=TEXTURE`、`Pool=DEFAULT`、无多采样且质量为 0，宽高取 U/V 的布局长度（不是源图宽高）；`Usage` 与层数由 `DetermineUsageAndLevels` 写入。直接边 `d3dtexture.cpp:306–350`：单级为 `0/1`；全级自动生成用 `AUTOGENMIPMAP/0`（0 是传给创建接口的请求值）；否则用 `RENDERTARGET/(Log2(max(U,V))+1)`。全级的 2 次幂和非自动分支的 StretchRect 能力是断言前提，不是失败返回。`pixelformatutils.cpp:312–349` 的未映射格式返回 `D3DFMT_UNKNOWN`，本方法没有 HRESULT 或回退分支。
- [x] **H30a:1667** · `HRESULT Create(CD3DDeviceLevel1 *, IWGXBitmap *, const CHwBitmapColorSource::CacheParameters &, bool, CHwBitmapColorSource **)` · cpp1666–1729／h289–295。先取描述和层数；布尔参数为真时仅为 `Usage` 追加 `RENDERTARGET`，为假不清除 mip 路径已有的标志。`AssertMinimalTextureDesc` 只在 `DBG` 下检查描述副本，要求 `GetMinimalTextureDesc` 返回 `S_OK`；非 `DBG` 为空操作（cpp4260–4292／h656–671），不修改实际描述，也不是生产 HRESULT 校验。普通分配成功后向调用方交付一次 `AddRef` 的对象引用并返回 `S_OK`；空分配结果已写入输出，`IFCOOM` 转到 `Cleanup` 返回 `E_OUTOFMEMORY`，不执行 `AddRef`（`instrumentationapi.h:479–488,897`）。位图参数可空，输出槽是调用方提供的必需参数；本入口未取得位图引用。

- **最小交接边（不计键）：** H29 `HwBitmapCache.cpp:164–172` 的无缓存分支传 `false`；`730–746` 的缓存未命中分支在有可复用源且设备可从纹理 StretchRect 或该源是渲染目标时传 `true`，`IFC` 失败跳到清理，不尝试插入新色源。构造边 cpp1739–1768 只核实格式、描述、层数保存为常量成员（h733–741），初始显存纹理为空；实际纹理申请由下游 `CreateTexture` 消费这两个描述参数（cpp2610–2617），本片不审分配细节、上传或释放。[尺寸四键](#h30-texture-size-bounds-review)和[布局三键](#h30-realization-parameters-layout-review)仅回链。
- **待证：** 在 `WpfGfxShape/Code` 按 `CHwBitmapColorSource`、`GetD3DSDRequired`、`D3DSURFACE_DESC` 查找无直接命中；托管映射仍 `NeedsEvidence`，不能据此判为缺实现。后续取证需从缓存调用方到纹理分配消费者按行为核对格式、尺寸、Usage/层数、分配失败及引用交接，并核实有效配置和设备绑定；静态描述不证明实际设备接受、纹理内容或正式验收。

仅计 H30a `{1451, 1667}`；构造、诊断、跨组与下游边均不重计。组和三个子门不变。[主账](index.md#h30-color-source-creation-local) · [动态入口](../../reviews/m01-av/index.md#m08-serial-after-h30-color-source-creation)。

<a id="h30-bitmap-context-transform-review"></a>

**H30 第四片：普通位图上下文绑定与采样变换（有限静态）**

同一次绑定的三个入口合为一批。键为 `CHwBitmapColorSource` 在 H30a 的定义符号起始行；签名省略 SAL 与参数名。下列勾选仅为普通路径的原生静态 `Reviewed`；H30b 只配对声明。

- [x] **H30a:2128** · `void SetBitmapAndContextCacheParameters(IWGXBitmapSource *, const CacheParameters &)` · cpp2127–2184／h417–420。借用源指针，不 `AddRef`；不更换 `m_pBitmap`。写入预滤宽高、包含矩形、U/V 布局与寻址（`hwtexturedcolorsource.cpp:230–240` 仅保存状态）。格式一致性及已有描述的最小性为调试检查，不重建描述、不返回 HRESULT；`DBG` 另记借用源身份，对首次变化要求旧身份为空、未关联 `m_pBitmap` 且缓存区域为空。
- [x] **H30a:2220** · `HRESULT SetBitmapAndContext(IWGXBitmapSource *, CDelayComputedBounds<CoordinateSpace::RealizationSampling> const &, const BitmapToXSpaceTransform *, const RealizationParameters &, CHwBitmapColorSource *)` · cpp2219–2318／h479–485。先绑定缓存参数，所需区域初始为包含矩形。只有最小区域未算、关联位图为 `DeviceBitmap` 且无可复用候选或存在异适配器贡献时才尝试收紧；不传播区域计算的 `bool`，取界失败保留初始区域。随后交接可复用列表、保存原图宽高、设置滤波，再求逆。滤波选择最近点、三线性、设备支持的各向异性，或线性（Linear/Cubic；`hwtexturedcolorsource.cpp:190–218`），此处不下发采样状态。求逆失败原样返回，不回滚前述写入或列表交接；直接调用方 cpp529–551 跳过输出引用交付，并释放其局部引用，不等于撤销缓存对象状态。
- [x] **H30a:1882** · `HRESULT CalcTextureTransform(const BitmapToXSpaceTransform *)` · cpp1881–2068／h453–455。U/V 独立取归一化尺度：自然或 FirstOnly 用所需纹理尺寸，平铺边或镜像边用包含矩形对应跨度（不含两侧边 texel；边偏置留给顶点映射）。以包含矩形左上角做平移，再乘按原图／预滤宽高比分别缩放两行、保留输入平移的 Bitmap→X 仿射矩阵，求逆得到 X→UV。`matrix3x2.h:53–69` 在行列式为零或倒数非有限时先返回 `false`，不写旧 UV；本方法返回 `WGXERR_NONINVERTIBLEMATRIX`，不重置着色器句柄、不执行 `DBG` 空间标记。成功才重置为 `MILSP_INVALID_HANDLE`（`HwTexturedColorSource.h:166–169`）并在 `DBG` 标记空间。纹理尺寸与布局的对应关系是断言，不是 HRESULT 分支。

- **候选与待证：** `Direct3D9BitmapColorSourceRealizationState.cs:77–148,205–250` 可对照借用句柄、布局、区域和绑定顺序；候选对零句柄及格式不符抛异常，不能与原侧断言等同。`Direct3D9BitmapColorSourceDeviceState.cs:76–130` 对照逐轴尺度、左上角偏移、矩阵乘积和求逆；候选使用 `Matrix3x2.Invert`，逆失败时清空局部输出而状态保留旧 UV。已读候选状态代码在求逆成功后才写插值枚举，原侧求逆前已选滤波。取证判据：以旧滤波与新请求不同、UV 已设置的普通状态触发奇异变换，分别核对返回、旧 UV、滤波及外层是否发布对象；另按自然、FirstOnly、边平铺/镜像及非单位预滤比核对坐标，并核实非有限倒数边界和着色器句柄生命周期。`Direct3D9BitmapColorSourceTextureRealization.cs:102–125` 仅证明一条候选调用边，未证明生产绑定、有效配置、端到端可观察差异或正式验收，均留 `NeedsEvidence`。

仅计 H30a `{1882, 2128, 2220}`；[最小区域](#h30-texture-size-bounds-review)、[布局](#h30-realization-parameters-layout-review)、[所需描述](#h30-color-source-creation-review)和可复用源、调用方、矩阵及滤波直接边仅旁证；未审列表算法、纹理分配、上传或纹理释放。组和三个子门不变。[主账](index.md#h30-bitmap-context-transform-local) · [动态入口](../../reviews/m01-av/index.md#m08-serial-after-h30-bitmap-context-transform)。

<a id="h30-reusable-realization-sources-review"></a>

**H30 第五片：普通可复用实现源的筛选、列表交接与释放（有限静态）**

四键均为 `CHwBitmapColorSource` 的普通定义，键取 H30a 定义符号起始行；签名省略 SAL 与参数名，H30b 仅配对声明。以下 `Reviewed` 仅指原生静态交付。

- [x] **H30a:2332** · `bool DoPrefilterDimensionsMatch(UINT, UINT) const` · cpp2331–2339／h488–491。预滤宽、高分别严格相等才返回 `true`；任一不同即不匹配，不改状态。候选在 `CanReuse` 内联比较两轴（见下）。
- [x] **H30a:2358** · `void CheckAndSetReusableSource(CHwBitmapColorSource *)` · cpp2358–2504／h493–495。候选非空是参数合同；候选下一链为空、候选位图与目标相同或为空是断言。接纳前要求候选纹理有效、目标为渲染目标、设备支持从纹理 StretchRect 或候选为渲染目标、预滤宽高相同、双方**所需**实现区域相交。通过这些门后，无关联位图的候选直接接纳；有位图且缓存唯一令牌相同则跳过；令牌不同才查询候选脏区，查询失败或仅一块脏区覆盖目标原图全幅则跳过，查询成功且为零块、多块或单块不覆盖全幅则接纳。接纳时把旧头引用移入候选下一链、设候选为新头并 `AddRef`；不接纳时仍可在目标无缓存系统内存表面、候选有表面时共享：复制位指针和表面并对表面 `AddRef`，不把候选挂入链。无 HRESULT，不执行纹理复制。
- [x] **H30a:2518** · `void CheckAndSetReusableSources(CHwBitmapColorSource *)` · cpp2517–2547／h497–499。可空输入；先给非空输入头加一临时引用，再用 `ReleaseInterface` 释放并清空旧头（不是逐节点显式断链）。逐项接管下一链引用并清空当前节点的下一链，筛选后释放当前遍历引用，再前进；接纳节点以头插重建，故相对输入次序反转。空输入仅清旧头；拒绝单个候选不终止遍历。
- [x] **H30a:2561** · `void ReleaseRealizationSources()` · cpp2560–2580／h501–502。转移头引用到局部并先清空成员，逐节点接管下一引用、先断开再 `Release` 当前项；空链不做事。只释放本次可复用列表的引用，不直接清除对象的纹理或系统内存表面缓存。

- **原侧直边（不重计）：** cpp353–364 的已有源分支和 [绑定](#h30-bitmap-context-transform-review) cpp2302 都在求逆前交接；cpp3120–3141 的脏区桥以候选缓存令牌起查，筛选不提交新令牌；候选有效性看显存纹理（cpp4018–4022），渲染目标标志取所需描述（h381–384）。`UtilMisc.h:67` 的 `ReleaseInterface` 先释放头再清空；析构仅直接释放持有的头引用（cpp1778–1785）；`Realize` 的共同退出在返回 `hr` 前调用逐节点释放（cpp4126–4132），这里只核释放边。
- **候选及待证（归 H30）：** `Direct3D9BitmapReusableRealizationSources.cs:73–169,171–223` 对应两轴筛选、头插、系统内存表面回退和断链释放。`SetSources` 保活输入头，`Consume` 则接管 `Detach()` 的引用；两者替换旧链都显式逐节点清理，并在筛选抛出时通过 `finally` 释放当前遍历引用和剩余输入链。候选将位图身份不符作为拒绝，不只是断言。`Direct3D9BitmapColorSourceRegistry.cs:115–182` 接上目标状态快照与候选状态解析；注册表先取脏区再筛选，完整脏区用**候选**原图的矩形精确相等判断，不等同原侧对**目标**原图的覆盖判定。共享表面回调见 `Direct3D9BitmapSystemMemorySurfaceSource.cs:41–55`。留 `NeedsEvidence`：核实生产调用与目标快照相对绑定的时序、脏区表示是否保证排除两种判据的差异，以及候选/旧链节点仍有外部引用时的断链时机。后续正式取证对照两项以上候选（混合接纳/拒绝）、空列表、同令牌/脏区取不到/单块全幅边界、系统内存表面回退和普通失败退出，核对接纳顺序、脏区查询、引用及表面状态；有效配置、端到端托管等价与验收未证。

仅计 H30a `{2332, 2358, 2518, 2561}`；H30b 声明、H29 缓存生产边及其余直边不重计。组和三个子门不变。[主账](index.md#h30-reusable-realization-sources-local) · [动态入口](../../reviews/m01-av/index.md#m08-serial-after-h30-bitmap-context-transform)。

<a id="h30-color-source-lifetime-texture-allocation-review"></a>

**H30 第六片：普通色源构析与显存纹理分配（有限静态）**

三键均为 `CHwBitmapColorSource` 的普通定义，键取 H30a 定义符号起始行；签名省略 SAL 与参数名，H30b 只配对声明。`Reviewed` 仅指原生静态交付。

- [x] **H30a:1739** · `CHwBitmapColorSource(CD3DDeviceLevel1 *, IWGXBitmap *, MilPixelFormat::Enum, const D3DSURFACE_DESC &, UINT)` · cpp1739–1768／h301–307。向基类传设备，保存可空位图指针（不加引用）、纹理格式、所需表面描述副本和级数；显存纹理、当前位图源、引用位指针、系统内存表面和可复用源链头均置空，缓存令牌置 0，所需与缓存区域均置空。此时不申请纹理、不绑定采样布局；`DBG` 中另存初始位图源供断言，不另计。
- [x] **H30a:1778** · `~CHwBitmapColorSource()` · cpp1778–1785／h308。依次释放非空显存纹理、缓存系统内存表面、可复用源链头的引用；不释放借用位图或位图源，不单独释放像素位指针。只直接释放链头引用，不等同于已审的[逐节点断链](#h30-reusable-realization-sources-review)。
- [x] **H30a:2591** · `HRESULT CreateTexture(bool, HANDLE * const)` · cpp2590–2621／h412–415。断言当前纹理为空，描述为已知格式、非零尺寸的默认池纹理，无多重采样，usage 只允许自动 mipmap 与渲染目标位及其组合；这些不是本方法新增的运行时错误分支。转交描述、级数、可淘汰标记、设备、成员输出和可空共享句柄，返回下游 HRESULT；本体不发布额外状态，不清缓存区域、不填充纹理，临时资源由下游清理。

- **原侧直边（不重计）：** [创建与描述](#h30-color-source-creation-review)中，`Create` 在构造成功后给输出对象加引用（cpp1713–1728），尚不分配纹理。`d3dvidmemonlytexture.cpp:30–71,84–123` 先取得设备纹理，再初始化资源包装，按标记设为可淘汰后才将包装写入成员输出；公共清理释放临时设备纹理引用或未交出的包装引用。这里只确认包装输出，不推断失败时共享句柄回滚。`Realize` 仅核 cpp4056–4060、4081–4091 的调用边：释放并清空失效纹理，缺纹理时用 `true, NULL` 申请，成功后才清空缓存区域并标记需要完整实现；不展开调度、复制、填充或上传。
- **候选及待证（归 H30）：** `Direct3D9BitmapColorSourceRealizationState.cs:18–53` 对照位图、格式及默认缓存状态；`Direct3D9BitmapColorSourceTextureRealization.cs:61–125,158–185,200–210` 的候选工厂先申请纹理，再建状态并绑定，成功才交出实现对象。申请返回负 HRESULT 时释放返回的纹理（若有）和可复用上下文；进入后续组装后，未交出的资源由 `finally` 释放；成功对象释放顺序为系统内存表面、纹理、可复用上下文，与原侧前两项顺序不同。`Direct3D9Device.cs:4353–4373` 转交描述与级数，成功且有对象时按标记设为可淘汰；此重载没有共享句柄参数，不据此评价设备位图路径。留 `NeedsEvidence`：生产绑定与有效配置、首分配及失效重分配相对对象发布的时序、设备申请或包装初始化失败时的返回与引用余额、表面与纹理解离顺序是否可观察，以及正式托管等价与验收。

只计 H30a `{1739, 1778, 2591}`；前五片 16 键、H30b 声明、候选与直接支持边均不重计。组及三个子门不变。[主账](index.md#h30-color-source-lifetime-texture-allocation-local) · [动态入口](../../reviews/m01-av/index.md#m08-serial-after-h30-color-source-lifetime-texture-allocation)。

<a id="h30-texture-fill-transformed-source-review"></a>

**H30 第七片：普通纹理填充与变换源（有限静态）**

同一职责的两个入口：把普通位图适配为填充所需的源，再调度该源的纹理填充并提交完成状态。键取 H30a 定义符号起始行；H30b 只配对声明。`Reviewed` 仅指原生静态交付。

- [x] **H30a:2694** · `HRESULT CHwBitmapColorSource::FillTexture()` · cpp2693–2848／h595。先包装 WGX 源供 WIC 使用；只有存在原位图且不是设备位图才初始允许直接位图路径。尺寸不同先用 WIC Fant 缩放；读取缩放后或原源格式，检查所需 D3D 格式与纹理格式的映射，再按需做 WIC 格式转换；缩放或转换均取消直接位图资格。源尺寸与预滤尺寸的一致性是断言，所需纹理宽高容不下预滤区域则运行时返回 `WGXERR_INTERNALERROR`。最后把有效源包装回 WGX，连同资格标记交给 `FillTextureWithTransformedSource`；成功或失败均清理两端包装、工厂、缩放器及转换器的本地引用，借用别名不另释放。
- [x] **H30a:2860** · `HRESULT CHwBitmapColorSource::FillTextureWithTransformedSource(IWGXBitmapSource *, BOOL)` · cpp2859–3111／h597–600。输入约定是已满足纹理格式及所需预滤。当前内容仍新鲜时尝试按相邻区段扩展所需区域，然后用所需区域裁剪缓存区域；即使无重叠也读取脏区和最新令牌。无有效脏区列表、无重叠或首个预滤脏区覆盖缓存时用整个所需区域更新，否则附加所需区域减缓存区域所得的缺口。先让可复用源消费待更新区域，仍有剩余才准备系统内存表面并上传；有初始更新区域且之前步骤成功才调用 mipmap 更新（即使区域全由复用覆盖）。无更新区域也可提交；成功路径在末尾写入最新令牌和完整所需区域。失败不执行末尾提交，但不回滚前置区域调整或已完成的局部操作；清理先释放本地表面引用，再释放位图锁。

- **原侧直边（不重计）：** `Realize` 在实现无效且源不是 `NoSource`（或无 `m_pBitmap`）时调用普通入口（cpp4093–4119）；`UpdateFromReusableSource` 在有重叠、准备首个表面且源实现无效时以同一已变换源及标记进入第二个入口（cpp3534–3555）。脏区计算、复用复制、系统内存准备、上传及 mipmap 实现只作为调用边，不审其方法体。
- **候选及待证（归 H30）：** 源适配合同：`Direct3D9BitmapColorSourceTextureRealization.cs:127–156` 接收源及位图资格构造准备器，`Direct3D9BitmapColorSourceTextureUpdater.cs:42–68` 取脏区并透传状态中的源；这些边没有证明 WGX/WIC 包装、Fant 后转格式、设备位图及变换后资格失效的生产等价。填充提交合同：`Direct3D9BitmapColorSource.cs:2113–2137,2186–2256` 的准备表面分支先求复用后余区，仅余区非空才准备和推送，按输入区域计数触发 mipmap，成功才调用提交，最后先处置表面再释放锁。留 `NeedsEvidence`：实际生产绑定与有效配置、变换/格式失败与引用余额、全部复用或零更新时的调用及提交时序、失败后局部区域状态、正式托管等价与验收；不将候选局部对应记为 `Confirmed` 或 `NotImplemented`。

仅新增 H30a `{2694, 2860}`；前六片 19 键、H30b 声明及支持/候选边不重计。组与三个子门不变。[主账](index.md#h30-texture-fill-transformed-source-local) · [动态入口](../../reviews/m01-av/index.md#m08-serial-after-h30-texture-fill-transformed-source)。

<a id="h30-dirty-prefilter-preparation-review"></a>

**H30 第八片：脏区、预滤与上传准备（有限静态）**

沿用 H30a 定义符号起始行；下列签名省略 SAL、参数名和不影响函数类型的顶层 `const`。除 2635 为文件内定义的非成员函数外，均属 `CHwBitmapColorSource`。按职责拆为短边、独立上传准备、预滤及其缩放、当前性及有效性；不展开下游复制或上传体。

- [x] **H30a:3121** · `bool GetDirtyRects(MilRectU const **, UINT *, UINT *) const` · cpp3120–3141／h602–606。无条件先把缓存唯一性令牌写入输出（3127–3129）；有位图才连同令牌的输入输出槽向下转交矩形指针和计数，原样返回其布尔结果（3135–3140）。无位图时短路返回 `false`，本体不写矩形指针和计数；不能把 `false` 当作已取得空列表。
- [x] **H30a:3155** · `HRESULT PrepareToPushSourceBitsToVidMem(BOOL, IWGXBitmapLock **, bool *, IDirect3DSurface9 ** DBG_COMMA_PARAM(IWGXBitmapSource *))` · cpp3154–3349／h608–614。先置复制标志为真、锁输出为空；仅在直接位图且 U/V 均为 Natural 或 FirstOnly 时考虑锁位图（3175–3191）。LDDM 直接要求读锁；非 LDDM 仅在查得动态资源并判定为动态时锁定，查询接口失败不作致命错误，但动态性查询、锁或取指针/步长/格式失败走清理（3197–3272）。只有 LDDM 且步长可整除每像素字节数才按 `stride / bppBytes` 和原图高度共享；LDDM 步长不合则释放锁并清指针，非 LDDM 动态位图可保留指针供下游缓存匹配。非共享按所需表面描述取宽高（3278–3315）。表面取得成功才转交锁引用，并以 `!fCanShareBitsWithD3D` 定稿复制标志；清理释放未转交的锁及动态资源接口（3321–3349）。`DBG_COMMA_PARAM` 仅为同一键的条件参数，不另计。
- [x] **H30a:3363** · `UINT ComputePrefilteredDirtyRects(const MilRectU *, UINT, CMilRectU *)` · cpp3362–3432／h616–621。逐个把原始脏矩形拷入当前输出槽，只有对应轴尺寸变化才按 2635 换算端点（3376–3411）；先记录缩放后、裁剪前的尺寸事件，再与缓存区域求交，仅非空才推进输出计数（3414–3431），因此结果是按输入顺序压紧的有效前缀，原列表不改。定义 SAL 为 0–5，头声明为 1–5；本体按计数循环，差异不算新键，也不据此推断外部零输入合同。
- [x] **H30a:2635** · `VOID ScaleIntervalToPrefiltered(UINT &, UINT &, UINT, UINT)` · cpp2634–2683／非成员定义，由 3363 在 cpp3395–3400、3405–3410 直接调用，无 H30b 配对成员声明。按有效原尺寸与非空区间前提（2642–2645），用 64 位中间值分别计算起点向下取整、终点向上取整，再写回 `UINT`（2651–2663、2669–2682）；不把断言当运行时校验。
- [x] **H30a:2082** · `bool IsRealizationCurrent() const` · cpp2081–2097／h468。默认返回真；有位图时才读取位图唯一性令牌，与缓存令牌不等则返回假（2084–2096）。不检查区域或纹理，不提交令牌。
- [x] **H30a:2110** · `bool IsRealizationValid() const` · cpp2109–2115／h440。缓存区域须包含所需区域，而且 2082 须为真；包含失败时 `&&` 短路，不读取位图令牌（2112–2114）。该判断不直接检查显存纹理对象。

[既审填充入口](#h30-texture-fill-transformed-source-review)是脏区、裁剪结果与上传准备的消费边，不重计；候选源透传和准备表面边仍仅作局部对应。位图生产者的令牌／脏区合同、预滤与裁剪的生产绑定、共享资格与锁／表面所有权、失败状态、有效配置及正式托管等价留 `NeedsEvidence`。本片仅结转上述六键；H30b、直接支持及候选边不重计，组及三个子门不变。[主账](index.md#h30-dirty-prefilter-preparation-local) · [动态入口](../../reviews/m01-av/index.md#m08-serial-after-h30-dirty-prefilter-preparation)。

<a id="h30-reuse-upload-realize-review"></a>

**H30 第九片：复用复制、剩余区域上传与实现调度（有限静态）**

沿用 H30a 定义符号起始行；签名省略 SAL、参数名和顶层 `const`，H30b 只配对声明。`Reviewed` 仅指原生静态交付。

- [x] **H30a:3450** · `HRESULT CHwBitmapColorSource::UpdateFromReusableSource(IWGXBitmapSource *, BOOL, CHwBitmapColorSource *, UINT, CMilRectU *, UINT *, CMilRectU **, UINT, PDynCMilRectUArray const *, UINT *)` · cpp3449–3648／h625–636。按复用源有效矩形逐轮处理待更新区域：无交集则保留整块，有交集则保留相减后的至多四块；首个交集才在必要时填充复用源并取得两侧第 0 级表面，分别按各自预滤区域原点换算交集，以 `StretchRect(D3DTEXF_NONE)` 复制。每轮将余区作为下一轮输入、轮转输出缓冲索引，余区为空即停止；没有有效矩形时沿用输入。成功才交出余区计数、指针及下一输出索引；失败不执行这三项写回，不承诺撤销先前复制或缓冲变更，两侧本地表面引用均走清理。无边缘布局是断言，不是新增运行时检查。
- [x] **H30a:3664** · `HRESULT CHwBitmapColorSource::PushTheSourceBitsToVideoMemory(IWGXBitmapSource *, UINT, CMilRectU *, IDirect3DSurface9 *, bool)` · cpp3663–3934／h638–644。复制分支锁系统内存表面并逐区 `CopyPixels`；共享分支不做这次锁定和 CPU 复制。边缘布局有一像素边框；脏区包围盒触到内区边时改为整内区复制，只记录 `UpdateBorders` 调用和调用后扩大到整张纹理，不展开边缘算法。复制路径先解锁再逐区 `UpdateSurface`；目标点扣除实现原点，非共享路径还原地换算源矩形，共享路径保留源坐标。实际提交接口是 `UpdateSurface`，不把邻近注释当作本体中的 `StretchRect` 分支。失败时如仍标记锁定则尝试解锁，释放本地目标表面引用；不回滚已修改的矩形或已完成的上传。
- [x] **H30a:4049** · `HRESULT CHwBitmapColorSource::Realize()` · cpp4048–4132／h363。先释放失效显存纹理；缺纹理时以可淘汰、无共享句柄的参数申请，成功后清空缓存区域并要求重做；已有纹理则查实现有效性。需重做时，无位图或位图不为 `NoSource` 则调用 `FillTexture`；有位图且为 `NoSource` 则不填充，直接提交所需区域并读取令牌。成功路径断言实现有效；成功或失败均经 `ReleaseRealizationSources` 清理本轮复用源。

[既审填充入口](#h30-texture-fill-transformed-source-review)衔接复用后的余区及上传，[既审准备入口](#h30-dirty-prefilter-preparation-review)提供表面和复制标志，均不重计。候选只保留已记录的局部对应；生产绑定与有效配置、复用余区和失败时的部分更新、共享／复制与边缘行为、`NoSource` 提交和清理时序、正式托管等价及验收仍为 `NeedsEvidence`。仅新增 H30a `{3450, 3664, 4049}`，不计声明、调用边或候选；组及三个子门不变。[主账](index.md#h30-reuse-upload-realize-local) · [动态入口](../../reviews/m01-av/index.md#m08-serial-after-h30-reuse-upload-realize)。

<a id="h30-system-memory-surface-borders-review"></a>

**H30 第十片：系统内存更新表面与边缘职责（有限静态）**

- [x] **H30a:3944** · `HRESULT CHwBitmapColorSource::GetSysMemUpdateSurfaceSource(void *, UINT, UINT, bool, IDirect3DSurface9 **)` · cpp3944–4008／h646–652。非空且与缓存位址相同则返回缓存表面并给调用者加引用；尺寸和描述核对是断言／诊断，不是 HRESULT 分支。未命中先断言没有已记录位址，再按所需格式及尺寸申请；仅当允许直接建表面时把位址传给设备。申请成功且当前位址非空就保留表面引用并记录位址，即使未允许直接引用位；空位址不更新缓存。申请失败直接返回且不走缓存写入，不在此处承诺清空调用方输出。
- [x] **H30a:4514** · `void CHwBitmapColorSource::UpdateBorders(const CMilRectU *, UINT, UINT, UINT, BYTE *)` · cpp4513–4645／h587–593。宽高来自所需表面描述，矩形只用于断言整片偏移后的内区，并不裁剪复制；各轴镜像复制到同侧边，环绕复制到对侧边。先复制左右内列（不含角），再复制上下整行，由已写入的左右边补齐四角。像素步长、行跨度与缓冲区大小透传给 `SelfCopyPixels`，本方法不返回 HRESULT；复制辅助体不纳入本片。

**直边（不重计）：** cpp3321–3341 在取得表面成功后转交位图锁（若有），复制标志为共享资格的反值；cpp3792–3831 在复制分支中偏移矩形，需更新边缘时传入已锁表面及整内区，随后把上传矩形扩大为整张纹理并先解锁。以上均回链既审入口而非新增定义。

**候选与待证：** `Direct3D9BitmapSystemMemorySurfaceSource.cs:58–112` 可静态对照命中加引用、透传共享资格和非空位址缓存；候选先置空输出，将两次非空但位址改变作为异常，而原侧使用断言。`Direct3D9BitmapColorSource.cs:1873–1915` 对应两轴边缘映射与先列后整行的顺序；候选将非镜像布局映射为对侧，并在逐行复制中显式检查缓冲范围。仍为 `NeedsEvidence`：生产调用是否满足缓存位址／尺寸及双轴布局前提；分配失败输出与引用交接、共享与独立表面的实际寿命、混合布局角点及边缘刷新、有效配置、托管等价与正式验收。

仅新增 H30a `{3944, 4514}`；配对声明、诊断和其他支持、调用边、候选均不重计。组及三个子门不变。[主账](index.md#h30-system-memory-surface-borders-local) · [动态入口](../../reviews/m01-av/index.md#m08-serial-after-h30-reuse-upload-realize)。

<a id="h30-cache-context-derive-review"></a>

**H30 第十一片：缓存上下文与色源派生（有限静态）**

- [x] **H30a:65** · `CacheContextParameters(bool)` · cpp65–70／h119。仅 `Verify` 调用者选定不初始化成员的构造路径；不写成员，不把它记作默认参数初始化。
- [x] **H30a:81** · `CacheContextParameters(const CD3DDeviceLevel1 *, const CContextState *, CMILBrushBitmap *, MilPixelFormat::Enum)` · cpp81–140／h123。记录画刷借用指针、唯一性计数和寻址模式，以及上下文的预滤、插值和传入的目标格式。预滤已开启时才看媒体控制开关；请求 mip 而设备为软件设备或不支持两种生成途径时改用 Linear。
- [x] **H30a:153** · `CacheContextParameters(MilBitmapInterpolationMode::Enum, bool, MilPixelFormat::Enum, MilBitmapWrapMode::Enum)` · cpp153–166／h130。成员初始化列表直存四个显式参数，画刷指针为空、唯一性计数为零；不重复执行上下文构造的能力判定。
- [x] **H30a:177** · `HRESULT DeriveFromBrushAndContext(CD3DDeviceLevel1 *, CMILBrushBitmap *, const CHwBrushContext &, CHwTexturedColorSource **)` · cpp177–414／h242。取实现界与变换，空纹理源返回 `E_INVALIDARG`；成功识别设备位图时禁用预滤、按需尝试建立缓存及依赖色源，并把 mip 插值降为 Linear。快速复用时更新过滤、复用链与变换，否则走位图派生路径。输出交接后仍调用 `SetMaskClipWorldSpace`，所以不把此调用失败视为自动清空输出；3D 且有源裁剪并未覆盖采样界时才传入遮罩。清理释放未交接的本地引用。
- [x] **H30a:426** · `HRESULT DeriveFromBitmapAndContext(CD3DDeviceLevel1 *, IWGXBitmapSource *, IWGXBitmap *, CHwBitmapCache *, CDelayComputedBounds<CoordinateSpace::RealizationSampling> const &, const CMultiOutSpaceMatrix<CoordinateSpace::RealizationSampling> *, const BitmapToXSpaceTransform *, REAL, BOOL, IMILResourceCache *, CacheContextParameters &, CHwTexturedColorSource **)` · cpp425–552／h258。先清输出；外传缓存加引用，否则尝试检索。之后依次计算实现参数、获取色源、设置位图及上下文，成功才移交色源引用；退出释放本地缓存、候选与未移交的色源。DBG 位图身份核对属于同一定义，不另计。

仅新增上述五个 H30a 定义；H30b 声明和已审缓存／参数／变换消费边不重计。生产绑定、有效配置、缓存命中与遮罩可见行为、引用寿命、托管等价及验收仍 `NeedsEvidence`。[主账](index.md#h30-cache-context-derive-local) · [串行记录](../../reviews/m01-av/index.md#m08-serial-after-h30-cache-context-derive)。

<a id="h30-realization-bounds-status-review"></a>

**H30 第十二片：所需区域与状态查询（有限静态）**

- [x] **H30a:1800** · `bool CheckRequiredRealizationBounds(CDelayComputedBounds<CoordinateSpace::RealizationSampling> &, MilBitmapInterpolationMode::Enum, MilBitmapWrapMode::Enum, RequiredBoundsCheck::Enum)` · cpp1799–1871／h347。`CheckRequired` 且预滤尺寸与所需区域尺寸一致时直接通过；否则从预滤全幅计算最小区域，计算成功后按请求比较所需区域、缓存区域或预滤位图区域。仅 `CheckPossibleAndUpdateRequired` 且包含判定成功才写回所需区域；无法计算或不包含则返回 `false`。
- [x] **H30a:2199** · `HRESULT GetPointerToValidSourceRects(IWGXBitmap *, UINT &, CMilRectU const * &) const` · cpp2198–2209／h422。基类实现不读位图，返回 `S_OK`、计数 1 和所需区域成员的借用指针；不复制，不在这里检查实际纹理或缓存令牌。cpp3488 是既审复用复制的虚调用消费边，不能代替对派生重写的审查。
- [x] **H30a:4019** · `bool IsValid() const` · cpp4018–4022／h354。显存纹理非空才查询该资源的有效性；不同于既审的 `IsRealizationValid`，不查询区域或令牌。
- [x] **H30a:4033** · `bool IsOpaque() const` · cpp4032–4037／h360。只以纹理格式是否带 alpha 通道作判定，不检查像素内容或纹理资源有效性。

仅计四个普通 H30a 定义；声明、缓存／复制消费边及已审有效性键不重计。实际派生分派、借用区域寿命、设备资源及合成路径的生产绑定、有效配置、托管等价与验收仍 `NeedsEvidence`。[主账](index.md#h30-realization-bounds-status-local)。

<a id="h30-reusable-list-producer-review"></a>

**H30 第十三片：复用候选链生产（有限静态）**

- [x] **H30a:4250** · `void CHwBitmapColorSource::AddToReusableRealizationSourceList(CHwBitmapColorSource * &)` · cpp4249–4258／h395–397。先释放本节点原有的后继引用，再将传入链头直接接为后继（不额外 `AddRef` 该链头），把调用方链头替换为 `this`，为新链头增加一个引用。本体不判断候选有效性或去重。`HwBitmapCache.cpp:486–502` 的设备位图路径先查 `IsValid()`；同文件 1247–1252 的缓存匹配路径只在有候选时接链，不能将前一路的预检归于此定义。两处调用及头声明不重计。

局部只确认插链顺序与引用转移；生产调用合同、候选去重及链释放寿命、有效配置、托管等价与验收仍 `NeedsEvidence`。仅计 cpp4250。[主账](index.md#h30-reusable-list-producer-local) · [动态入口](../../reviews/m01-av/index.md#m08-serial-after-h30-reusable-list-producer)。

<a id="h30-remaining-physical-difference"></a>

**H30 原始物理差集快照（定位时未审、未计；现状见[普通尾包](#h30-ordinary-tail-review)）**

按 cpp 限定名索引和头内显式体定位，从已审定义扣除同签名键，不把换行的返回类型与符号所在行视为两个定义。下表是候选差集，不是正式分母，也不按行拆为续接入口。

| 物理范围 | 剩余候选 |
|---|---|
| H30a 普通成员（定位 3 处） | 候选链生产 cpp4250；设备／顶点提交 cpp4143/4172 |
| H30b 普通头内定义（定位 3 处） | h66 `DoesTexelLayoutHaveBorder`、h381 `IsARenderTarget`、h386 `Format`；h89–230、323–345 的类型／枚举与配对声明另作支持，不当作方法键 |
| 条件诊断与同文件非成员支持（另账待分类） | DBG 成员 cpp4269/4302/4329 与非 DBG 对应体 h656–671、687–703；DBG 非成员 cpp4378（cpp32 为声明）；普通非成员 cpp4458 `SelfCopyPixels`。文件级诊断数据及宏落点另作支持，不当作方法键 |

整块核对时先排除配对声明、条件替代体重复计数、隐式成员和既审调用边，再确认普通成员、非成员支持及条件变体的归属；目前不声称索引穷尽宏或全部编译变体。

<a id="h30-ordinary-tail-review"></a>

**H30 第十四片：普通图形路径六个尾键（有限静态）**

以下勾选只表示原生定义 `Reviewed`（有限静态）。设备／顶点提交与复制辅助、头内查询按职责列示，同属一个串行尾包。SAL 与参数名省略。

**提交（两个成员定义）**

- [x] **H30a:4143** · `HRESULT CHwBitmapColorSource::SendDeviceStates(DWORD, DWORD)` · cpp4142–4161／h366–369。实现有效性只用断言；先提交基类状态，失败不绑定纹理，再用 sampler（不是 stage）绑定显存纹理并返回结果。基类 `hwtexturedcolorsource.cpp:301–399` 先设过滤、U/V 寻址、按 U 的 Border 模式写零边色、再设坐标索引与适用的变换标志。候选 `Direct3D9BitmapColorSourceDeviceState.cs:409–488` 同样先提交状态、失败短路、最后按 sampler 绑定；在取到空纹理时显式返回失败。硬件变换候选取 `_devicePointToTextureUv`，原生基类取 `GetBrushCoordToTextureUV()`，两者在实际坐标路由中是否等价待证。
- [x] **H30a:4172** · `HRESULT CHwBitmapColorSource::SendVertexMapping(CHwVertexBuffer::Builder *, MilVertexFormatAttribute)` · cpp4171–4235／h371–374。先调用基类，失败短路；断言两轴的边缘布局资格一致。U 为 Natural 或 FirstOnly 不做 waffling；其他情形解码坐标索引，用所需纹理尺寸设置内缩一 texel 的归一化矩形，并按 U/V 的 Mirror 分别置 FlipX/FlipY，传播 builder 的失败。基类 `hwtexturedcolorsource.cpp:124–159` 对空 builder 只记录硬件变换路径，派生非跳过分支仍调用 builder；不能据可选注解推定这条分支可传空。候选 `Direct3D9BitmapColorSourceDeviceState.cs:306–407` 的类型化 builder 路径先设 UV 映射、成功且启用时才设 waffling，矩形和翻转位可静态对照；句柄回调路径只见 UV 映射，候选的启用判定同时看两轴。混合布局、空 builder 合同与实际路径选择待证。

**边界复制（普通非成员定义）**

- [x] **H30a:4458** · `void SelfCopyPixels(const CMilRectU &, UINT, UINT, UINT, UINT, UINT, BYTE *)` · cpp4457–4500，位于 DBG 块结束之后，无 H30b 配对声明。先用 `UINT` 运算计算源、目标末端偏移；任一末端超过缓冲区时走对应 `RIP` 分支且不进入复制。正常非重叠矩形按列再按行遍历，每像素按 stride/step 寻址并复制 `cbStep` 字节；不返回 HRESULT，也不把断言或预处理诊断视为溢出保护。既审 cpp4514 是调用边。候选 `Direct3D9BitmapColorSource.cs:1873–1915` 对正常非重叠边带产生相同的逐行字节布局，但用 checked 算术逐行检查并抛异常，不能推出越界时等价或承诺失败前没有写入；有效诊断宏绑定、尺寸/跨度前提与生产调用待证。

**头内查询（三个成员定义）**

- [x] **H30b:66** · `static bool CHwBitmapColorSource::DoesTexelLayoutHaveBorder(TexelLayout)` · h66–76。仅 EdgeWrapped、EdgeMirrored 为真，其余（含 default）为假；候选 `Direct3D9BitmapColorSource.cs:1917–1918` 同一判定。既审 `HwBitmapCache.cpp:719–720,1091–1094` 使用此判定筛除带边布局，不重计。
- [x] **H30b:381** · `bool CHwBitmapColorSource::IsARenderTarget() const` · h381–384。只查所需描述的 `D3DUSAGE_RENDERTARGET` 位，不查询实际纹理。候选 `Direct3D9BitmapColorSourceTextureRealization.cs:158–167` 保存 `createAsRenderTarget`，`Direct3D9BitmapColorSourceRealizer.cs:139–145` 读取实现标志，未实现时为 false、已释放时抛异常；不能据此证明所有生命周期阶段与原生的所需描述位一致。
- [x] **H30b:386** · `MilPixelFormat::Enum CHwBitmapColorSource::Format() const` · h386–389。原样返回构造时保存的 `m_fmtTexture`（cpp1748／h733，保留包括预乘类型在内的 MIL 格式），不查询 D3D 资源描述。候选 `Direct3D9BitmapColorSourceTextureRealization.cs:102–105,127–129` 区分传给实现状态的 `properties.TextureFormat` 与传给系统内存表面源的 D3D 描述格式；这是表示层对应，不是生产 getter 或映射等价证明。

仅计 H30a `{4143, 4172, 4458}`、H30b `{66, 381, 386}`；普通非成员 cpp4458 计一次，配对声明、已有 cpp4250、调用边与候选不重计。原快照中的**普通尾键差集为 ∅**；DBG/非 DBG 对应体、诊断非成员、宏及有效配置仍 `NeedsEvidence`，不声称完整正式分母。生产路径绑定、异常/失败合同、托管等价及验收仍待证。组及三个子门不动。[主账](index.md#h30-ordinary-tail-local) · [串行记录](../../reviews/m01-av/index.md#m08-serial-after-h30-ordinary-tail)。

- [ ] <a id="h31-task"></a>M08-S2-H31 — H31a/H31b；[queue H31](../../plans/m08-device/queue-001.md#L34)；PendingExpansion。[普通整类证据](#h31-ordinary-box-review)；组及下列正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。

<a id="h31-ordinary-box-review"></a>

**H31 普通盒形色源：从裁剪参数到透明边框纹理与管线绑定（有限静态）**

下列勾选仅为原生定义的有限静态 `Reviewed`。两个物理文件读至末尾（cpp279／h109）；范围为 `CHwBoxColorSource` 全部普通显式定义，按所在文件归属。

**创建与参数（H31a/H31b）**

- [x] **H31a:26** · `CHwBoxColorSource(CD3DDeviceLevel1 *)` · cpp26–39／h42–44。转交设备给纹理色源基类，设置最近邻与 U/V Clamp；请求 alpha 为 1，已实现 alpha 初值为 -2。
- [x] **H31a:49** · `~CHwBoxColorSource()` · cpp49–51／h46。显式体为空；按成员／基类析构收尾，显存管理器的释放不在 H31 重计。
- [x] **H31a:62** · `static HRESULT Create(CD3DDeviceLevel1 *, CHwBoxColorSource ** const)` · cpp61–87／h34–37。先清输出，分配成功才 AddRef 并交付；分配失败经公共出口清理并返回 HRESULT。
- [x] **H31a:194** · `void SetContext(const MILMatrix3x2 *)` · cpp193–217／h94–96。复制源裁剪矩阵，六个分量乘 0.5，两平移分量再加 0.25，将单位方形映射到中央 `[0.25, 0.75]²`；DBG 标记后重置请求 alpha，不直接重填纹理。
- [x] **H31b:53** · `bool IsOpaque() const` · h53–57。恒为 false，中央块不改变透明边框合同。
- [x] **H31b:69** · `bool IsAlphaScalable() const` · h69。恒为 true。
- [x] **H31b:92** · `void ResetAlphaScaleFactor()` · h92。只将请求 alpha 置 1，不改已实现值。
- [x] **H31a:100** · `void AlphaScale(FLOAT)` · cpp100–105／h79–81。乘入请求 alpha，不直接提交设备状态或纹理。

**填充、实现与提交（H31a）**

- [x] **H31a:228** · `HRESULT FillTexture()` · cpp227–277／h99。重建并锁定系统内存表面；成功锁定后按 16 个连续 DWORD 写入。`SmallRound(alpha × 255)` 得到相同 A/R/G/B 通道值，中央索引 5、6、9、10 写此色，外围写零；alpha 范围由断言标记。仅成功锁定后解锁，解锁走 `MIL_THR_SECONDARY`，与主 HRESULT 分开记录。
- [x] **H31a:147** · `HRESULT Realize()` · cpp146–182／h84–85。无有效显存纹理时标记旧实现无效（请求 alpha 减 1），缺实现参数时设 A8R8G8B8、4×4、单级。请求值与已实现值不同时，先填充再上传；任一步失败均短路，只有两步成功才提交新已实现值。
- [x] **H31a:117** · `HRESULT SendDeviceStates(DWORD, DWORD)` · cpp116–136／h87–90。断言请求与已实现 alpha 一致，先沿 H71 基类提交 stage/sampler 与纹理坐标索引 0，成功才按 **sampler** 绑定 H76 借出的显存纹理；传播 HRESULT，不把断言当作运行时检查。

**支持、映射与批界。** 配对声明 8 条、`MtDefine`／`MtExtern`、分配宏、字段、隐式成员和 DBG 参数／标记不拆键；H31a `{26,49,62,100,117,147,194,228}`、H31b `{53,69,92}`，普通显式余键 ∅。原生直接边仅作回链：`hwsurfrtdata.cpp:772–802` 缓存对象并每次设上下文后交付引用；H71 `hwtexturedcolorsource.cpp:537–562` 仅在源裁剪需遮罩时请求该对象；`HwBitmapBrush.cpp:151–177`、`HwTexturedColorSourceBrush.cpp:79–105` 设主纹理后取遮罩、重置 alpha 并提交 `Mul_AlphaMask`。调用及 H71／H76 既有定义不重计。托管 `Direct3D9BitmapColorSource.cs:1333–1337` 只提供 3D 源裁剪遮罩的候选边；未定位同一 4×4 像素、量化、重实现和 sampler 提交合同的完整托管链，不提升映射状态。实际表面布局、宏／诊断有效配置、生产绑定和验收仍 `NeedsEvidence`，正式分母仍 `Unknown / MethodInventoryIncomplete`。

**H32 合批判定。** `HwBrush.h`（至 h66）虽轻量且同为 B／C4，但声明独立的画刷基类 `CHwBrush`，关注设备借用与派生画刷边界；H31 直接基类为 `CHwTexturedColorSource`（H71），不走 H32 基类合同。不合批，各 owner 保留。见 [M08 主账](index.md#h31-ordinary-box-local)和[唯一串行续接](../../reviews/m01-av/index.md#m08-serial-after-h31-ordinary-box)。

<a id="h31-static-closure"></a>

**H31 整组复核。** 复用上文 a1–279/b1–109 全文件及 8/3 定义键。a212–214 仅 `DBG` 时为既有矩阵标记 `XSpaceIsIrrelevant`，随后普通路径仍重置 alpha；不增加方法或改变普通采样。b40 分配宏、配对声明、计量标签及 `CHwVidMemTextureManager` 成员各留支持，外部管理器实现不计回本组。中央四 texel、有效 alpha 提交及首错传播已覆盖；实际 pitch、配置、候选及设备状态留证。本地差集为零，旧键不重计，正式门不动。

- [ ] <a id="h32-task"></a>M08-S2-H32 — H32；[queue H32](../../plans/m08-device/queue-001.md#L35)；PendingExpansion。[普通整类证据](#h32-ordinary-brush-base-review)；组及下列正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。

<a id="h32-ordinary-brush-base-review"></a>

**H32 普通画刷基类：设备借用与派生职责（有限静态）**

[H32 物理键](../../inventory/m08-device/files-001.md#L55)为单头文件。[`HwBrush.h` h1–66](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBrush.h#L1-L66)已读至末尾；`CHwBrush` 全类仅下列一个普通显式定义，勾选仅表示原生有限静态 `Reviewed`。

- [x] **H32:38** · [`CHwBrush(__in_ecount(1) CD3DDeviceLevel1 *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBrush.h#L38-L44) · h38–44。受保护的类内构造从参数初始化 `CD3DDeviceLevel1 * const m_pDevice`（h61），本体仅 `Assert(pDevice)`；不解引用设备、不 `AddRef`、不创建资源或修改设备状态。断言不是已证的发布配置输入校验。

**支持与差集。** h32–35 继承 `IMILRefCount`、`IHwPrimaryColorSource`，本类没有显式引用计数、管线提交或析构体；h46–61 的字段和注释说明设备只借用，以免设备缓存画刷时形成引用环。仅在外部上下文保证设备仍有效时使用；注释明确清理阶段不能默认沿用绘制期保证。普通显式键 `{38}`，差集 `∅`；继承接口、隐式成员、字段、SAL 与断言支持、调用边不另计。

**派生及持有边。** `HwBrushPool.h:42–59,68–89` 将设备传给基类，但池化画刷的缓存引用转发与摘链由派生层处理；`HwTexturedColorSourceBrush.cpp:24–41,50–55` 同样转发设备，但析构体为空，`AddRef` 是诊断路径，不可用池化合同代替。`hwsurfrt.cpp:39–49,1151–1159,1214–1218` 给出渲染目标持设备引用、绘制使用上下文断言和从设备派生画刷的局部实证，不外推到所有调用或清理顺序。派生类与消费者均留原 owner，不重计。

**映射及待证。** C4 邻近候选 `Direct3D9BitmapBrush.cs:12–49` 是 sealed 类型，以委托组合 `Direct3D9PrimaryColorSource`，该构造不接收设备指针；只能作职责回链，未证明相同设备借用、派生寿命和生产绑定，不判等价或缺实现。有效配置、生产绑定、跨派生与清理的寿命保证、托管等价及验收仍 `NeedsEvidence`；正式分母仍 `Unknown / MethodInventoryIncomplete`。

<a id="h32-static-closure"></a>

**H32 整组复核。** 对本组 [`HwBrush.h` 1–66](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwBrush.h#L1-L66) 重读至末；原账 `{38}` 是唯一正文，不多勾也不缺键。头无显式条件、分配宏或本地虚方法定义；引用及 `SendOperations` 来自接口，隐式析构不作为新签名。成员 const 只固定指针值，不延长借用设备寿命。复用上文派生与持有边即足以闭合本地静态责任，候选、配置及清理绑定继续留证。既有一键不重计，正式门不动。

- [ ] <a id="h36-task"></a>M08-S2-H36 — H36a/H36b；[queue H36](../../plans/m08-device/queue-001.md#L36)；PendingExpansion。[普通整类证据](#h36-ordinary-component-review)；组及下列正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。

<a id="h36-ordinary-component-review"></a>

**H36 普通预计算顶点分量色源（有限静态）**

[物理键 H36a/H36b](../../inventory/m08-device/files-001.md#L56-L57)：[`HwColorComponentColorSource.cpp` cpp1–77](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwColorComponentColorSource.cpp#L1-L77) 与 [`HwColorComponentColorSource.h` h1–172](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwColorComponentColorSource.h#L1-L172) 均读至末尾。`CHwColorComponentSource` 为一个整类工作包；下列勾选仅表示原生有限静态 `Reviewed`。

**创建与分量标识**

- [x] **H36a:35** · `HRESULT Create(VertexComponent, CHwColorComponentSource ** const)` · cpp34–57／h45–48。分配后经 `IFCOOM` 处理空指针，成功才 `AddRef`、写入分量并发布输出引用；发布后清空局部指针，清理仅释放未移交指针。失败路径不写输出；本体不校验分量值。
- [x] **H36a:69** · `CHwColorComponentSource()` · cpp69–74／h158。先将分量置为哨兵 `Total`，再调用空的复用重置；工厂成功发布前会换成调用方指定值。
- [x] **H36b:52** · `VertexComponent GetComponentLocation() const` · h52–55。直接返回已存分量，不推导顶点属性。
- [x] **H36b:67** · `TypeFlags GetSourceType() const` · h67–70。固定返回 `PrecomputedComponent`，与 `Diffuse`／`Specular` 无关。
- [x] **H36b:82** · `bool IsOpaque() const` · h82–85。固定返回 `false`，不采样或检查逐顶点 alpha。
- [x] **H36b:160** · `void SetComponentLocation(VertexComponent)` · h160–165。私有方法只赋值到 `m_eSourceLocation`，不验证范围，也不改管线或设备。

**管线入口**

- [x] **H36b:98** · `HRESULT SendVertexMapping(CHwVertexBuffer::Builder *, MilVertexFormatAttribute)` · h98–107。两个参数均标为未使用；不写顶点构建器，返回 `S_OK`。
- [x] **H36b:120** · `HRESULT Realize()` · h120–123。直接返回 `S_OK`，不创建或上传资源。
- [x] **H36b:136** · `HRESULT SendDeviceStates(DWORD, DWORD)` · h136–142。不消费 stage／sampler，不提交设备状态，返回 `S_OK`。
- [x] **H36b:144** · `void ResetForPipelineReuse()` · h144–146。空体，不重置已存分量，也没有缓存映射写入。
- [x] **H36b:148** · `HRESULT SendShaderData(CHwPipelineShader *)` · h148–153。不解引用着色器或写入常量，返回 `S_OK`。

**支持与差集。** H36a `{35,69}`、H36b `{52,67,82,98,120,136,144,148,160}`，普通显式余键 `∅`。h45–48／158 各配对一体；h38–43 枚举、h168 字段、cpp21 聚合包含、cpp23／h22 内存计量、h156 分配宏、SAL 与诊断支持、隐式成员均不拆键。H37 基类的引用计数继承、默认行为和虚合同留原 owner，不计入 H36。

**直接消费边（不计键）。** `hwsurfrtdata.cpp:130–159,554–566` 顺序创建 `Diffuse`／`Specular` 并保存引用，取用按枚举索引并 `AddRef`，合法分量仅由断言标记；`hwrasterizer.cpp:763–785` 将 `Diffuse` 送入 AA 构建入口并在清理时释放本地引用。`hwpipelinebuilder.cpp:849–881,1689–1731` 的 AA 入口断言 `Diffuse`，必要时追加混合；固定功能按分量选 `HBA_Diffuse`／`HBA_Specular` 与对应顶点属性。`HwShaderBuilder.cpp:891–915` 的此条着色器边固定用 `MILVFAttrDiffuse`、无 sampler，按乘法模式选函数，不把固定功能的 `Specular` 分支外推至此。`hwpipeline.cpp:242–273` 遇 `PrecomputedComponent` 跳过资源实现；这与本体空操作相符，不代表没有管线级提交。

**映射与待证。** `Direct3D9PipelineExecution.cs:233–250` 同样按 `PrecomputedComponent` 跳过资源实现，仅支持这一派发边的候选对照；`Direct3D9Pipeline.cs:1417–1440` 的同名 Diffuse 着色器函数出现在常量色源路径，不能替代 H36 整类。托管分量标识、构建与引用交接、空操作合同的闭环、宏与有效配置、生产绑定和正式验收仍 `NeedsEvidence`；不判等价或缺实现，正式分母仍 `Unknown / MethodInventoryIncomplete`。见 [M08 主账](index.md#h36-ordinary-component-local)。

- [ ] <a id="h37-task"></a>M08-S2-H37 — H37；[queue H37](../../plans/m08-device/queue-001.md#L37)；PendingExpansion。[普通整类证据](#h37-color-source-contract-review)；组及三个正式子门不动。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。

<a id="h37-color-source-contract-review"></a>

**H37 普通基础色源合同（有限静态）**

[物理键 H37](../../inventory/m08-device/files-001.md#L58) · [`HwColorSource.h` h1–199](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwColorSource.h#L1-L199) 读至文件末。`CHwColorSource` 整类一包，以下仅勾选原生静态 `Reviewed`：

- [x] **H37:100** · `virtual bool IsAlphaScalable() const` · h90–100（体在 h100）。默认恒为 `false`，不读色值、设备或引用状态；不推导为所有派生色源均不支持缩放。
- [x] **H37:115** · `virtual void AlphaScale(FLOAT)` · h102–121（体 h118–121）。仅标记参数未用并返回，不修改、不验证 alpha，也不报告错误；h110–111 要求仅在能力查询为真时调用，默认空体不表示支持缩放。

**声明、支持及差集。** h54–62 的 `Constant`／`Texture`／`PrecomputedComponent`／`Programmatic` 为 `1/2/4/8`，由 `TMILFlagsEnum` 承载。七个 `PURE` 声明：类型／不透明度（h74–88）、顶点映射（h134–137，builder 可空）、资源实现（h150–151）、设备提交（h164–167，stage／sampler 由调用方给出）、复用重置（h180）、着色器常量提交（h193–195）。`hw.h:44` 聚合包含；前置声明、SAL、`PURE`／未用参数支持、隐式成员均不增键。自有普通显式集合 `{100,115}`，余键 `∅`。

**所有权与直接边（不计键）。** h50 公开继承 `CMILRefCountBase`；`RefCountBase.h:20–31,48–63`／`RefCountBase.cpp:21–52` 表明它经非 `IUnknown` 的 `IMILRefCount` 提供引用计数，构造置零，原子增减，减至零执行 `delete this`，基类析构为虚；H37 不重定义计数方法。固定功能／着色器建项分别在 `hwpipelinebuilder.cpp:1337–1338`／`HwShaderBuilder.cpp:1283–1285` 加引用及复用重置，`hwpipeline.cpp:151–156` 释放项引用；映射、实现、提交边见 `hwpipelinebuilder.cpp:778,791` 与 `hwpipeline.cpp:261,518,709–714`。`hwpipelinebuilder.cpp:575–608` 跳过单位缩放，再按已记录的可缩放项及最早可用位置选择调用；固定功能／着色器 alpha mask 各查询 `IsAlphaScalable`（`hwpipelinebuilder.cpp:1641`／`HwShaderBuilder.cpp:686`）。H36／H38／H48／H71 的继承边及 H38b:271 的能力覆盖只作边界依据，不复审已审子类，不增 H37 定义。

**候选及待证。** `Direct3D9Pipeline.cs:6–42,1723–1747` 有同值 flags、色源委托记录与委托非空后调用的候选；`Direct3D9PipelineExecution.cs:233–250` 有按 flags 实现资源的派发候选。空委托不是原生可调用空体，逆序查委托也不证明原生项位置约束或引用寿命等价。有效宏／配置、C4 生产绑定、所有权与行为等价及正式验收留 `NeedsEvidence`；正式分母仍 `Unknown / MethodInventoryIncomplete`。见 [M08 主账](index.md#h37-color-source-contract-local)。

- [ ] <a id="h38-task"></a>M08-S2-H38 — H38a/H38b；[queue H38](../../plans/m08-device/queue-001.md#L38)；PendingExpansion。[常量色源基类逐签名证据](methods-h38-constant-color-source.md#h38-constant-color-source-review) · [MilColorF 四键原证据](methods-h38-constant-color-source.md#h38-milcolorf-color-source-review) · [ConstantAlpha 七键证据](methods-h38-constant-color-source.md#h38-constant-alpha-color-source-review) · [Scalable 七键及四类差集](methods-h38-constant-color-source.md#h38-constant-alpha-scalable-color-source-review) · [权威累计局部结转及待证](index.md#h38-constant-alpha-scalable-color-source-local) · [唯一入口](../../reviews/m01-av/index.md#m08-serial-after-h38-constant-alpha-color-source)。局部 known／原生静态 Reviewed 各 29，普通显式余键 `∅`；正式分母 `Unknown / MethodInventoryIncomplete`，配置／ABI／绑定／候选及验收仍待证；组及三个子门未勾。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h39-task"></a>M08-S2-H39 — H39a/H39b；[queue H39](../../plans/m08-device/queue-001.md#L39)；PendingExpansion。[普通目的纹理内容职责](../../reviews/m01-av/index.md#m08-serial-after-h40-destination-texture-pool)仅登记，未启动、未计数。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h40-task"></a>M08-S2-H40 — H40a/H40b；[queue H40](../../plans/m08-device/queue-001.md#L40)；PendingExpansion。[普通目的纹理池逐签名证据](methods-h40-destination-texture-pool.md#h40-destination-texture-pool-review) · [权威局部结转及待证](index.md#h40-destination-texture-pool-local)。普通显式定义无余键；组及三个子门不变。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h41-task"></a>M08-S2-H41 — H41a/H41b；[queue H41](../../plans/m08-device/queue-001.md#L41)；PendingExpansion。[同步与释放证据](methods-h41-device-bitmap-sync.md#h41-device-bitmap-sync-review) · [权威局部结转及待证](index.md#h41-device-bitmap-sync-local)。仅 5 个定义，组及三个子门不变。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h42-task"></a>M08-S2-H42 — H42a/H42b；[queue H42](../../plans/m08-device/queue-001.md#L42)；PendingExpansion。[窗口目标生命周期证据](methods-h42-display-target-create.md) · [失效状态证据](methods-h42-invalidation.md) · [普通绘制派发证据](methods-h42-draw-dispatch.md) · [清屏与 3D 交接证据](methods-h42-clear-3d.md) · [帧时序与推进证据](methods-h42-frame-timing.md) · [权威局部结转及待证](index.md#h42-frame-timing-local)。组及三个子门不变。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
  - <a id="h42-present-caller"></a>呈现调用方有限片 · [共用判据与结转](index.md#m08-shared-context-pilot)。位置均相对 `WpfGfx/core/hw`。
    - [x] `STDMETHODIMP CHwDisplayRenderTarget::Present(const RECT *pRect)` — owner H42a `hwdisplayrt.cpp:359–502`；H42b:142–144 仅配对声明。设备作用域内，禁用时返回缓存状态；`ShouldPresent` 决定是否提交及本次矩形／脏区，不提交则直接清理；需要提交但无交换链时返回 `E_FAIL`。提交用同一矩形作源和目标，仅 COPY 保留脏区。清理总是尝试清空无效矩形，不改写原结果；失败禁用渲染，仅显示状态失效写入缓存；返回契约列 `S_PRESENT_OCCLUDED`。
    - [x] `HRESULT CHwDisplayRenderTarget::PresentInternal(CMILSurfaceRect const *prcSource, CMILSurfaceRect const *prcDest, RGNDATA const *pDirtyRegion) const` — owner H42a `hwdisplayrt.cpp:536–576`；H42b:201–205 仅配对声明。COPY 原样传矩形和脏区，其他交换方式三者传空；两支使用同一成员交换链、窗口上下文与标志，不接管其所有权。设备调用失败走原 HRESULT 清理返回；允许 `S_PRESENT_OCCLUDED`。两处 H02 调用只回链 [B29](checklist-001.md#h02-b29)。
    - [ ] 未审／待证：`ShouldPresent`、失效矩形助手与外层 HWND 传递只取调用边；条件步进分支、重置、类余项和头文件余项仍待审；普通等待与推进另见[帧时序证据](methods-h42-frame-timing.md)。实际配置、路由选择及运行中的遮挡／失败状态未核，不由静态结果推断。
  - <a id="h42-display-target-create-review"></a>窗口目标创建、初始化与失败清理 · [完整证据与差集](methods-h42-display-target-create.md) · [局部结转](index.md#h42-display-target-create-local)。
    - [x] H42a:41 `HRESULT CHwDisplayRenderTarget::Create(HWND, MilWindowLayerType::Enum, CDisplay const *, D3DDEVTYPE, MilRTInitialization::Flags, CHwDisplayRenderTarget **)` · a:40–140／b:38–45。取设备并检查格式；加引用后虚调初始化；失败释放目标并清槽，始终归还临时设备引用及管理器租期。
    - [x] H42a:153 `HRESULT CHwDisplayRenderTarget::Init(HWND, CDisplay const *, D3DDEVTYPE, MilRTInitialization::Flags)` · a:152–174／b:58–63。写呈现上下文和标志，不借 DC 或创建链；窗口子类零尺寸交接只作边证。
    - [x] H42a:184 `CHwDisplayRenderTarget::CHwDisplayRenderTarget(CD3DDeviceLevel1 *, D3DPRESENT_PARAMETERS const &, UINT, DisplayId)` · a:184–219／b:49–54。初始化目标状态、空链与计数，设备引用由表面基类持有。
    - [x] H42a:228 `CHwDisplayRenderTarget::~CHwDisplayRenderTarget()` · a:228–247／b:56。释放成员链，清步进自指并减计数；表面和设备留基类析构。
    - 仅本批四键结转；上方两条 Present 维持历史底账。H46、H02、H03、基类、配对声明和宏不增账；未审差集及映射待证见证据。
  - <a id="h42-invalidation-review"></a>窗口目标失效登记、清空与可用性判定 · [完整证据与差集](methods-h42-invalidation.md) · [局部结转](index.md#h42-invalidation-local)。
    - [x] H42a:513 `HRESULT CHwDisplayRenderTarget::InvalidateRect(CMILSurfaceRect const *)` · a:512–526／b:152–154。禁用时不登记且返回 `S_OK`；启用时转交基类，保留失败结果。
    - [x] H42b:156 `STDMETHOD(ClearInvalidatedRects)()` · b:156–160 内联定义。不检查渲染开关，直接返回基类清空结果；两步清区成功后基类才复位标志。
    - [x] H42a:589 `bool CHwDisplayRenderTarget::IsValid() const` · a:588–593／b:184。链非空断言在前，随后按渲染开关短路，启用时查询链有效性；不改失效状态。
    - 仅新增这三键；六个历史键只回链。调用边不增账；`ShouldPresent`、外层路径和实际配置不在本批覆盖内。
  - <a id="h42-draw-dispatch-review"></a>六个普通绘制入口派发 · [共用证据](methods-h42-draw-dispatch.md#h42-draw-common) · [逐键实证](methods-h42-draw-dispatch.md#h42-draw-keys) · [局部结转](index.md#h42-draw-dispatch-local)。
    - [x] H42a:1079 `STDMETHODIMP CHwDisplayRenderTarget::DrawBitmap(CContextState *, IWGXBitmapSource *, IMILEffectList *)` · a:1078–1102／b:78–82。基类验目标后才取画刷。
    - [x] H42a:1112 `STDMETHODIMP CHwDisplayRenderTarget::DrawMesh3D(CContextState *, BrushContext *, CMILMesh3D *, CMILShader *, IMILEffectList *)` · a:1111–1139／b:84–90。基类断言会话；空边界或禁用 3D 可提前退出。
    - [x] H42a:1149 `STDMETHODIMP CHwDisplayRenderTarget::DrawPath(CContextState *, BrushContext *, IShapeData *, CPlainPen *, CBrushRealizer *, CBrushRealizer *)` · a:1148–1178／b:92–99。基类取 `WorldToDevice` 交内部路径助手。
    - [x] H42a:1188 `STDMETHODIMP CHwDisplayRenderTarget::DrawInfinitePath(CContextState *, BrushContext *, CBrushRealizer *)` · a:1187–1211／b:101–105。基类按当前目标边界造形，不经 H42 `DrawPath`。
    - [x] H42a:1222 `STDMETHODIMP CHwDisplayRenderTarget::DrawGlyphs(DrawGlyphsParameters &)` · a:1221–1239／b:107–109。原引用转交，目标有效性／文字能力选择留基类。
    - [x] H42a:1250 `STDMETHODIMP CHwDisplayRenderTarget::DrawVideo(CContextState *, IAVSurfaceRenderer *, IWGXBitmapSource *, IMILEffectList *)` · a:1249–1274／b:111–116。原参交基类；本层没有直绘后备缓冲分支。
    - 六键共享禁用短路和基类非失败后才标记的顺序；标记仅 `DBG` 有效，不等于绘制或呈现。既审九键、配对声明及外组调用边不增账。
  - <a id="h42-clear-3d-review"></a>普通清屏与 3D 会话交接 · [同次实证](methods-h42-clear-3d.md) · [局部结转](index.md#h42-clear-3d-local)。
    - [x] H42a:277 `STDMETHODIMP CHwDisplayRenderTarget::Clear(const MilColorF *, const CAliasedClip *)` · a:276–295／b:122–125。禁用不转交；启用且基类非失败才走 DBG 标记，不等于实际清颜色。
    - [x] H42a:306 `STDMETHODIMP CHwDisplayRenderTarget::Begin3D(MilRectF const &, MilAntiAliasMode::Enum, bool, FLOAT)` · a:305–324／b:127–132。启用直接交接；基类拒绝嵌套，准备失败恢复边界，非失败即使空边界也进入会话。
    - [x] H42a:334 `STDMETHODIMP CHwDisplayRenderTarget::End3D()` · a:333–348／b:134–135。禁用不退出；启用时基类活动会话即使复制失败仍清会话位并恢复边界。
    - 仅三处 H42a 定义入账；配对声明、继承、诊断及已有设备边只回链。
  - <a id="h42-frame-timing-review"></a>窗口目标帧时序与推进 · [同批证据](methods-h42-frame-timing.md) · [局部结转](index.md#h42-frame-timing-local)。
    - [x] H42a:1284 `STDMETHODIMP CHwDisplayRenderTarget::WaitForVBlank()` · a:1283–1304／b:162。显示状态非负且有设备才在设备作用域等待索引 0；否则返回无硬件，不切换目标。
    - [x] H42a:1314 `STDMETHODIMP_(VOID) CHwDisplayRenderTarget::AdvanceFrame(UINT uFrameNumber)` · a:1313–1324／b:164–166。同一门控，原样送帧号，否则不操作；无本地等待或回滚。
    - 只计 H42a 两定义；头文件配对声明、调度路径及 [H02 B30](checklist-001.md#h02-b30)／[B33](checklist-001.md#h02-b33) 不增账。
- [ ] <a id="h43-task"></a>M08-S2-H43 — H43a/H43b；[queue H43](../../plans/m08-device/queue-001.md#L43)；`PendingExpansion / MethodInventoryIncomplete`。[网格材质逐遍准备与收尾简表](methods-h43-mesh-pass.md#h43-mesh-pass-review) · [共用材质生命周期三键](methods-h43-mesh-pass.md#h43-ff-lifetime-review) · [派生构造／工厂六键](methods-h43-mesh-pass.md#h43-derived-factories-review) · [普通显式余键](methods-h43-mesh-pass.md#h43-ordinary-remainder-review) · [权威账](index.md#h43-derived-factories-local)。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h44-task"></a>M08-S2-H44 — H44；[queue H44](../../plans/m08-device/queue-001.md#L44)；`PendingExpansion / MethodInventoryIncomplete`。
  - [x] [有限数据支持包](support-h44-graphics-card-table.md#h44-graphics-card-table-review)：两枚举与直接匹配同批；本组零普通显式定义，跨组消费者不重计。[局部权威账](index.md#h44-graphics-card-table-local)。
  - [ ] C9 正式映射、有效配置、生产绑定及验收待证。[唯一串行后继（仅登记）](../../reviews/m01-av/index.md#m08-h22-gpu-marker-next)。
- [ ] <a id="h45-task"></a>M08-S2-H45 — H45a/H45b；[queue H45](../../plans/m08-device/queue-001.md#L45)；`PendingExpansion / MethodInventoryIncomplete`。
  - [x] [限定静态交付](methods-h45-fragments.md#h45-fragments-review)：片段描述与借用 5 键、阶段参数与常量 3 键、图形组合及索引表（数据佐证，不增方法键）；[局部权威账](index.md#h45-fragments-local)。
  - [ ] 正式支持/配置、绑定、C6 映射及验收待证；着色器发射、字节码/机器码、漏洞利用排除，不将局部余键归零提升为整组已审。
- [ ] <a id="h46-task"></a>M08-S2-H46 — H46a/H46b；[queue H46](../../plans/m08-device/queue-001.md#L46)；`PendingExpansion / MethodInventoryIncomplete`。[换代与失败清理证据](methods-h46-resize.md#h46-resize-review) · [权威账](index.md#h46-resize-local)。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
  - <a id="h46-resize-review"></a>窗口调整尺寸及交换链换代（同一职责）：
    - [x] H46a:211 `STDMETHODIMP CHwHWNDRenderTarget::Resize(UINT, UINT)` · a:210–231／b:90–93。设备作用域内先作内容失效诊断标记，再原样转交尺寸并返回助手结果。
    - [x] H46a:247 `HRESULT CHwHWNDRenderTarget::UpdateFlippingChain(UINT, UINT)` · a:246–355／b:105。先归还旧面、按条件归还中间面、再归还旧链；零尺寸禁用，非零重建。建链、取面失败进入禁用分支，清脏区失败绕过该分支且不回滚新资源。
    - 两键维持原结转；H42/H15/H02 及声明不重计。[整类有限收尾](#h46-hwnd-handoff-review)只回链本批两键。
  - <a id="h46-hwnd-handoff-review"></a>构造、初始化与整类有限收尾 · [独立证据](methods-h46-hwnd-handoff.md) · [权威账](index.md#h46-hwnd-handoff-local)：
    - [x] H46a:45 `CHwHWNDRenderTarget::CHwHWNDRenderTarget(CD3DDeviceLevel1 *, D3DPRESENT_PARAMETERS const &, UINT, DisplayId, MilWindowLayerType::Enum)` · a:45–55／b:60–66。先构造显示基类，再保存层类型。
    - [x] H46a:69 `HRESULT CHwHWNDRenderTarget::Init(HWND, CDisplay const *, D3DDEVTYPE, MilRTInitialization::Flags)` · a:68–129／b:97–102。显示目标初始化 → 零尺寸换代 → 基目标初始化 → 10 位格式判定；失败交工厂归还。
    - [x] H46a:142 `void CHwHWNDRenderTarget::SetPosition(POINT)` · a:141–145／b:73。只把位置存入 MILDC。
    - [x] H46a:159 `void CHwHWNDRenderTarget::UpdatePresentProperties(MilTransparency::Flags, BYTE, COLORREF)` · a:158–166／b:75–79。转交呈现属性，显示参数为 `NULL`。
    - [x] H46a:179 `STDMETHODIMP CHwHWNDRenderTarget::Present(const RECT *)` · a:178–189／b:81–83。转发到 H42 并传播 HRESULT。
    - [x] H46a:192 `STDMETHODIMP CHwHWNDRenderTarget::ScrollBlt(const RECT *, const RECT *)` · a:191–198／b:85–88。固定返回 `E_NOTIMPL`，不读写矩形、不复制。
    - 新增 6，累计 H46a 8、H46b 0；普通显式差集为空。友元工厂、分配宏与隐式析构不加键，正式子门及映射仍待证；[唯一后继](../../reviews/m01-av/index.md#m08-h47-startup-next)仅登记。
- [ ] M08-S2-H47 — H47a/H47b；[queue H47](../../plans/m08-device/queue-001.md#L47)；PendingExpansion / MethodInventoryIncomplete。[硬件启动交接](#h47-startup-review)／[硬件关停交接](#h47-shutdown-handoff)；[模块权威账](index.md#h47-startup-local)。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
  - <a id="h47-shutdown-handoff"></a>**硬件关停交接 · 调用侧**（[接收侧与共享判据](checklist-001.md#h03-shutdown-handoff) · [模块主账](index.md#m08-shutdown-handoff-next)）：
    - [x] H47a `void HwShutdown()`（`hwinit.cpp:54–58`）— 静态 Reviewed 1；无参数、无局部分支、无 HRESULT 或出参，直接调用 `CD3DDeviceManager::Delete()` 一次并返回；管理器持有的引用由接收侧处理，不由此包装层释放。
    - 原生调用边：`core/common/milcoredllentry.cpp:137–151` 的 `DLL_PROCESS_DETACH` 分支在 ETW 注销之后、`SwShutdown`／`Shutdown`／`AvDllShutdown` 之前调用；只取调用顺序，不外推其他关停职责。H47b `hwinit.h:24` 只是配对声明，计 0；本关停包不含启动，启动另见下方。
  - <a id="h47-startup-review"></a>**硬件启动交接 · 调用侧**（[独立证据](methods-h47-startup.md) · [H03 接收侧](checklist-001.md#h03-manager-initialization) · [权威账](index.md#h47-startup-local)）：
    - [x] H47a:35 `HRESULT HwStartup()`（a:34–43／b:22）— `Startup`、`SwStartup` 通过后到达；无入参或出参，仅调一次既有管理器 `Create`，保留其 HRESULT，不作本地回滚。失败跳过 attach 后续工作，经 `SUCCEEDED(hr)` 转为 `FALSE`。
    - 本批只增此键；H03 `Create`／`Init`、既审 `HwShutdown`、配对声明及直接边不重计。H47a 两键、H47b 零键；普通显式差集为空，正式子门仍待证。
- [ ] <a id="h48-task"></a>M08-S2-H48 — H48a/H48b；[queue H48](../../plans/m08-device/queue-001.md#L48)；`PendingExpansion / MethodInventoryIncomplete`。[普通照明色源逐签名证据](methods-h48-lighting-source.md#h48-lighting-source-review)已回读，[模块主账](index.md#h48-lighting-source-local)一次结转；仅覆盖显式定义，支持／映射及验收仍待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h49-task"></a>M08-S2-H49 — H49a/H49b；[queue H49](../../plans/m08-device/queue-001.md#L49)；`PendingExpansion / MethodInventoryIncomplete`。[普通线性渐变画刷逐签名证据](methods-h49-linear-brush.md#h49-linear-brush-review)已回读，[模块主账](index.md#h49-linear-brush-local)一次结转；仅覆盖显式定义，支持／映射及验收仍待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h50-task"></a>M08-S2-H50 — H50a/H50b；[queue H50](../../plans/m08-device/queue-001.md#L50)；`PendingExpansion / MethodInventoryIncomplete`。[普通线性渐变色源逐签名证据](methods-h50-linear-color-source.md#h50-linear-color-source-review)已落盘，[模块主账](index.md#h50-linear-color-source-local)一次结转；支持／映射及验收仍待证。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
- [ ] <a id="h51-task"></a>M08-S2-H51 — H51a/H51b；[queue H51](../../plans/m08-device/queue-001.md#L51)；`PendingExpansion / MethodInventoryIncomplete`。
  - [ ] 完整方法/支持盘点并拆有限批。
  - [ ] 逐签名有限只读审查及支持/映射处置。
  - [ ] 证据、状态、父项、唯一续接同步并回读。
  - <a id="h51-pipeline-execute-review"></a>普通硬件管线执行、几何提交与清理 · [逐键证据](methods-h51-pipeline-execute.md#h51-pipeline-execute-review) · [权威账](index.md#h51-pipeline-execute-local)：
    - [x] H51a:85 `HRESULT CHwPipeline::Execute()` — 重放先送状态再绘制；重建按空填充与外部补形分路，成功 flush 后删除 builder，失败只返回。
    - [x] H51a:291 `HRESULT CHwPipeline::RealizeColorSourcesAndSendState(const CHwVertexBuffer *)` — 先实现色源，成功才派发状态。
    - [x] H51a:837 `HRESULT CHwShaderPipeline::Execute()` — 2D 交基类执行，非 2D 只发状态及实现色源，不提交几何。
    - [x] H51a:151 `void CHwPipeline::ReleaseExpensiveResources()` — 归还色源、删除 builder；借用指针仅清空。
    - [x] H51a:58 `CHwPipeline::~CHwPipeline()` — 最终归还剩余色源引用并删除 builder，不处置借用对象。
    - H51a 新增 5／H51b 0；跨组边不重计，组子门与映射仍待证。
  - <a id="h51-pipeline-device-state-review"></a>普通色源实现与设备状态提交 · [逐键证据](methods-h51-pipeline-device-state.md#h51-pipeline-device-state-review) · [权威账](index.md#h51-pipeline-device-state-local)：
    - [x] H51a:243 `HRESULT CHwPipeline::RealizeColorSources()` — 按条目实现两类纹理色源；首个失败停止。
    - [x] H51a:414 `HRESULT CHwFFPipeline::SendDeviceStates(const CHwVertexBuffer *)` — 逐条送状态，再禁用首个未用阶段、送顶点格式及渲染状态。
    - [x] H51a:452 `HRESULT CHwFFPipeline::SendRenderStates()` — 混合 → 清 PS → 清 VS，失败不回滚。
    - [x] H51a:476 `HRESULT CHwFFPipeline::SendFFStageState(HwPipelineItem &)` — 先送适用的阶段操作，再送非空色源；空表项返回 `E_NOTIMPL`。
    - [x] H51a:695 `HRESULT CHwShaderPipeline::SendDeviceStates(const CHwVertexBuffer *)` — 色源状态与数据 → 仅 2D 送顶点格式 → 混合 → 包装绑定。
    - H51a 新增 5／H51b 0；该批结转至局部 known／原生静态 Reviewed 各 10，组子门与映射仍待证。

<a id="h51-ff-handoff-review"></a>

**H51 固定功能整类与构建器交接（普通显式定义差集）** · [权威账](index.md#h51-ff-handoff-local) · [串行入口](../../reviews/m01-av/index.md#m08-h51-ff-initialize-next)。

| 新证定义 | 普通图形静态合同 |
| --- | --- |
| H51a:35 [`CHwPipeline::CHwPipeline(CD3DDeviceLevel1 *)`][h51-base-ctor] | 保存设备指针，不增持；混合描述、顶点构建器、几何生成器、顶点缓冲均从空开始，首个未用阶段从 0 开始。 |
| H51a:186 [`void CHwPipeline::SetupCompositionMode(MilCompositingMode::Enum)`][h51-compose] | 按模式保存静态混合描述的地址，区分预乘与非预乘；此处不提交设备状态。未识别值走 `NO_DEFAULT`，本体不提供替代模式或 HRESULT。 |
| H51b:345 [`HRESULT CHwPipeline::AddPipelineItem(HwPipelineItem **)`][h51-add-item] | 原样转发数组 `AddMultiple(1, ppItem)` 的结果，不在此填条目字段或增持色源；[既有转发旁证](methods-h59-texture-source.md)不另计。 |
| H51b:397 [`CHwFFPipeline::CHwFFPipeline(CD3DDeviceLevel1 *)`][h51-ff-ctor] | 只把设备交给基类，空类体，不创建构建器或提交状态。 |
| H51a:539 [`HRESULT CHwFFPipeline::InitializeForRendering(MilCompositingMode::Enum, IGeometryGenerator *, IHwPrimaryColorSource *, const IMILEffectList *, const CHwBrushContext *, const CMILSurfaceRect *, bool)`][h51-ff-init] | 栈上固定功能组装器先 `Setup`，成功后 `SetupVertexBuilder(&m_pVBB)`；有外部矩形才转交矩形和 `fNeedInside`，最后借用生成器到 `m_pGG`。两个 HRESULT 任一失败均直接返回，不执行后续步骤或回滚组装；本体不绘制。 |

[H52 组装][h51-ff-setup]按[主色源 → 可选效果 → 几何修饰 → 照明 → 裁剪][h51-operations]，成功才[终结混合并记录首个未用阶段][h51-blend-finalize]。[H52 顶点交接][h51-vbb-setup]用[输入和生成掩码选择构建器][h51-vbb-choice]；固定功能给非空色源传 `mvfaSourceLocation`，预生成顶点仅把映射回调的构建器参数置空，实际构建器仍终结映射。创建、映射或终结失败后删除构建器并清输出，不清上游条目。[H75 映射终结](methods-h75-mapping-finalization.md#h75-mapping-finalization-review)和[外部边界](methods-h75-outside-scan-closeout.md)只回链。候选[生产初始化器][h51-candidate]也先建构建器、送映射并终结，再设可选外部边界和交接几何；候选失败处置还释放其拥有的色源并调用清理回调，不等同于原生 H51 初始化出口。固定功能组装到候选的生产绑定与逐槽、所有权映射仍 `NeedsEvidence`。

固定功能类自有普通显式差集清零：三条[状态提交](#h51-pipeline-device-state-review)及[基类执行／清理](#h51-pipeline-execute-review)不重复登记；基类普通显式定义也已覆盖。该批留下的五个着色器管线定义见[下表](#h51-shader-class-review)。配对声明、隐式成员、枚举／静态表与跨组边不计入方法差集；正式支持盘点及各门仍未闭。

[h51-base-ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L35-L45
[h51-compose]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L186-L230
[h51-add-item]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.h#L345-L350
[h51-ff-ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.h#L397-L401
[h51-ff-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L538-L583
[h51-ff-setup]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L893-L941
[h51-operations]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L172-L205
[h51-blend-finalize]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1175-L1238
[h51-vbb-choice]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L514-L541
[h51-vbb-setup]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L751-L811
[h51-candidate]: ../../../Code/WpfGfxShape/Core/Direct3D9ProductionPipeline.cs#L105-L200

<a id="h51-shader-class-review"></a>

**H51 着色器管线整类（普通显式定义差集）** · [权威账](index.md#h51-shader-class-local) · [串行入口](../../reviews/m01-av/index.md#m08-h51-shader-class-next)。

| 新证定义 | 普通图形静态合同 |
| --- | --- |
| H51b:441 [`CHwShaderPipeline::CHwShaderPipeline(bool, CD3DDeviceLevel1 *)`][h51-shader-class] | 将设备交给[基类][h51-base-ctor]借用，保存 `m_f2D`，包装槽置空；不创建包装或提交设备状态。 |
| H51a:595 [`CHwShaderPipeline::~CHwShaderPipeline()`][h51-shader-dtor] | `ReleaseInterfaceNoNULL` 归还非空成员持有的包装引用；不以归还代替设备解绑，基类清理沿用既证。 |
| H51a:611 [`HRESULT CHwShaderPipeline::InitializeForRendering(MilCompositingMode::Enum, IGeometryGenerator *, IHwPrimaryColorSource *, const IMILEffectList *, const CHwBrushContext *, const CMILSurfaceRect *, bool)`][h51-shader-init] | 断言能力满足，不以此作 HRESULT 分流。栈上 builder 先按 `m_f2D` 与输入 `Setup`，仅 2D 调 `SetupVertexBuilder(&m_pVBB)`；非空外部矩形单独触发边界设置，不另按 2D 分流或检查 builder 槽。随后借用 `m_pGG`，断言包装槽为空，直接向该槽取得包装；任一 HRESULT 失败停止，不在本体撤回前序交接或绘制。 |
| H51a:748 [`HRESULT CHwShaderPipeline::ReInitialize(MilCompositingMode::Enum, IHwPrimaryColorSource *, const IMILEffectList *, const CHwBrushContext *, const CMILSurfaceRect *, bool)`][h51-shader-reinit] | 用原 `m_pGG` 重新 `Setup`；是否选择顶点构建器取决于 `!m_pVB`，不是 `m_f2D`。非空外部矩形独立交给当前构建器，无额外槽检查。前置 HRESULT 失败时尚未释放旧包装，不等于前序组装已回滚；到交换阶段先释放并清槽，再向成员取得新包装，取得失败则槽为空、不恢复旧引用。仅返回 HRESULT，不绘制或回退。 |
| H51a:809 [`bool CHwShaderPipeline::CanRunWithDevice(const CD3DDeviceLevel1 *)`][h51-shader-capability] | 读取传入设备的 VS 与 PS 版本；任一低于各自 2.0 即 `false`，两者均至少 2.0 才 `true`。只判版本，不证明实际设备绑定、配置可用或渲染成功。 |

[头文件整类][h51-shader-class]其余两个显式定义 `Execute`、`SendDeviceStates` 分别回链[执行／清理](#h51-pipeline-execute-review)和[状态提交](#h51-pipeline-device-state-review)；[包装取得、绑定与归还](methods-pipeline-shader-consumer.md#pipeline-shader-consumer-review)仅回链。着色器管线类七个自有普通显式定义全对齐；基类、固定功能类维持前批结论。配对声明、隐式成员及跨组边不重计；不展开生成机制或推断运行状态。H51 正式分母和各门不因局部差集归零而变更。

[h51-shader-class]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.h#L435-L486
[h51-shader-dtor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L595-L598
[h51-shader-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L610-L683
[h51-shader-reinit]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L747-L797
[h51-shader-capability]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipeline.cpp#L808-L826

<a id="h52-task"></a>

- [ ] M08-S2-H52 — H52a/H52b；[queue H52](../../plans/m08-device/queue-001.md#L52)；PendingExpansion。
  - [x] 第一有界职责：固定功能构建入口、初始化与派发（5 键，见下）。
  - [x] 第二有界职责：共有裁剪与效果的私有处理入口（4 键，见下）。
  - [x] 第三有界职责：[顶点格式选择、构建器和映射交接](#h52-vertex-builder-mapping-review)（7 键）。
  - [x] 第四有界职责：[AA 覆盖率与混合位置协调](#h52-aa-blend-review)（8 键）。
  - [x] 第五有界职责：[固定功能阶段与资源](#h52-ff-stage-resource-review)（13 键）。
  - [x] 第六有界职责：[混合与收尾](#h52-builder-remainder)（6 键）；完整方法／支持盘点及映射仍待完成。
  - [ ] 整组证据、状态及父项闭合。

<a id="h52-builder-entry-review"></a>

#### H52 第一有界职责：固定功能构建入口、初始化与派发

仅本表定义计局部 known／原生静态 Reviewed；H52b 的配对声明不重计。[H51 固定功能调用边](#h51-ff-handoff-review)仅回链，不充当 H52 定义证据。

| 定义键与签名（省略 SAL） | 普通图形静态合同 |
| --- | --- |
| H52a:98 [`CHwPipelineBuilder::CHwPipelineBuilder(CHwPipeline * const, HwPipeline::Type)`][h52-base-ctor] · h116–119 | 保存管线指针和类型，断言指针非空；采样器、阶段、Alpha 可乘位置及复用项置对应无效标记，输入／生成顶点属性置空，AA 标志关，Alpha 操作初始为 `HBO_Nop`。 |
| H52a:134 [`void CHwPipelineBuilder::InitializePipelineMembers(MilCompositingMode::Enum, IGeometryGenerator const *)`][h52-init] · h121–124 | 断言初始游标／项状态；两种非预乘合成模式用 `HBO_MultiplyAlphaOnly`，其余用 `HBO_Multiply`。向几何生成器取已有顶点属性，从 `XYZ / Diffuse / Specular / UV4` 掩码排除已有属性，得到可用集合。 |
| H52a:172 [`HRESULT CHwPipelineBuilder::SendPipelineOperations(IHwPrimaryColorSource *, const IMILEffectList *, const CHwBrushContext *, IGeometryGenerator *)`][h52-dispatch] · h126–131 | 顺序为主色源、非空效果列表、几何修饰、照明、裁剪；各 HRESULT 失败即短路并返回，本体不撤销先前操作。各被调逻辑只记边。 |
| H52a:893 [`CHwFFPipelineBuilder::CHwFFPipelineBuilder(CHwFFPipeline *)`][h52-ff-ctor] · h331–333 | 以同一管线及 `FixedFunction` 类型构造基类，再保存固定功能类型指针；本体不添加管线项。 |
| H52a:914 [`HRESULT CHwFFPipelineBuilder::Setup(MilCompositingMode::Enum, IGeometryGenerator *, IHwPrimaryColorSource *, const IMILEffectList *, const CHwBrushContext *)`][h52-setup] · h335–341 | 先初始化再派发；派发失败直接返回，不进入 `FinalizeBlendOperations`，本体也无回滚。派发成功才以同一合成模式调用收尾；收尾内部不在本批。 |

[h52-base-ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L98-L121
[h52-init]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L134-L160
[h52-dispatch]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L172-L205
[h52-ff-ctor]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L893-L902
[h52-setup]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L914-L942

<a id="h52-builder-effects-review"></a>

#### H52 第二有界职责：共有裁剪与效果的私有处理入口

仅以下四个自有定义计局部 known／原生静态 Reviewed；H52b 配对声明、上批派发及色源、混合操作直接边不另计。

| 定义键与签名（省略 SAL） | 普通图形静态合同 |
| --- | --- |
| H52a:270 [`HRESULT CHwPipelineBuilder::ProcessClip()`][h52-clip] · h111–112 | 直接返回 `S_OK`，本体不设置裁剪操作或资源；不能据此判定整条渲染路径不裁剪。 |
| H52a:304 [`HRESULT CHwPipelineBuilder::ProcessEffectList(const IMILEffectList *, const CHwBrushContext *)`][h52-effect-list] · h91–94 | 按列表索引顺序读取 CLSID、参数尺寸和资源数，只派发 Alpha Scale 和 Alpha Mask；其他 CLSID 返回 `WGXERR_UNSUPPORTED_OPERATION`。取值或处理失败即停止，本体不撤销已处理项。 |
| H52a:357 [`HRESULT CHwPipelineBuilder::ProcessAlphaScaleEffect(const IMILEffectList *, UINT, UINT, UINT)`][h52-alpha-scale] · h96–101 | 要求参数尺寸等于 `sizeof(AlphaScaleParams)` 且无资源；取参后拒绝小于 0 或大于 1 的比例。以该比例和管线暂存区创建常量 Alpha 色源，交给 `Mul_ConstAlpha`；统一清理释放本地色源引用，返回沿途 HRESULT。 |
| H52a:419 [`HRESULT CHwPipelineBuilder::ProcessAlphaMaskEffect(const CHwBrushContext *, const IMILEffectList *, UINT, UINT, UINT)`][h52-alpha-mask] · h103–109 | 要求参数尺寸等于 `sizeof(AlphaMaskParams)` 且恰一资源；取参及资源并查询 `IWGXBitmapSource`，由效果上下文和遮罩矩阵取得实现化边界与变换。以线性插值、`Extend`、上下文格式和预筛选／回退选项派生位图色源，再交给 `Mul_AlphaMask`。统一清理释放本地资源、位图及色源引用，返回沿途 HRESULT。 |

[h52-clip]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L269-L277
[h52-effect-list]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L303-L344
[h52-alpha-scale]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L356-L406
[h52-alpha-mask]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L418-L501

<a id="h52-vertex-builder-mapping-review"></a>

#### H52 第三有界职责：顶点格式选择、构建器和映射交接

只计下列自有定义（H52a 两键、H52b 五键）；配对声明不重计。既有初始化与 H51 调用只回链；H75 构建器及各色源的映射实现仅记调用边。AA 位置在此仅作为构建选择的入参，不展开覆盖率与混合位置协调。

| 职责 | 定义键与签名（省略 SAL） | 普通图形静态合同 |
| --- | --- | --- |
| 格式属性账 | H52b:241 [`MilVertexFormat CHwPipelineBuilder::GetAvailableForGeneration() const`][h52-vb-available] | 返回尚可分配的属性掩码 `m_mvfAvailable`。 |
| 格式属性账 | H52b:246 [`MilVertexFormat CHwPipelineBuilder::GetGeneratedComponents() const`][h52-vb-generated] | 返回已选作生成目标的属性掩码 `m_mvfGenerated`，不表示顶点已经写出。 |
| 格式属性账 | H52b:251 [`MilVertexFormat CHwPipelineBuilder::GetAvailableForReference() const`][h52-vb-reference] | 返回几何输入已有的属性掩码 `m_mvfIn`，不并入生成项。 |
| 格式属性账 | H52b:271 [`void CHwPipelineBuilder::GenerateVertexAttribute(MilVertexFormatAttribute)`][h52-vb-reserve] | 断言请求与可分配掩码有交集，将请求位并入生成掩码并从可分配掩码清除；本体不生成顶点数据。 |
| 构建器选择 | H52a:514 [`HRESULT CHwPipelineBuilder::ChooseVertexBuilder(CHwVertexBuffer::Builder **)`][h52-vb-choose] · h133–135 | 断言输入与生成掩码不相交；用输入掩码及其与生成掩码的并集分别作为输入／输出格式。仅在 AA 已启用时传 `HWPIPELINE_ANTIALIAS_LOCATION`，否则传 `MILVFAttrNone`；管线、设备及暂存区一并交给 `Builder::Create`，返回其 HRESULT，不在本体决定具体构建器类型。 |
| 映射交接 | H52b:256 [`bool CHwPipelineBuilder::VerticesArePreGenerated() const`][h52-vb-pregenerated] | 当前以几何输入是否已有 `MILVFAttrUV1` 判定预生成，而非查看生成掩码；源码注记该判据也关联当前硬件纹理坐标变换。 |
| 映射交接 | H52a:751 [`HRESULT CHwPipelineBuilder::SetupVertexBuilder(CHwVertexBuffer::Builder **)`][h52-vb-setup] · h43–45 | 先选择构建器；预生成只让传给色源的局部构建器指针为空，保留输出构建器。固定功能按项顺序对非空色源传 `mvfaSourceLocation`；着色器路径只对非空且纹理坐标属性非 `MILVFAttrNone` 的项传 `mvfaTextureCoordinates`。映射成功后由实际输出构建器 `FinalizeMappings`；沿途 HRESULT 失败即短路，失败清理删除输出构建器并置空。 |

[h52-vb-available]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L241-L244
[h52-vb-generated]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L246-L249
[h52-vb-reference]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L251-L254
[h52-vb-reserve]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L271-L279
[h52-vb-choose]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L513-L541
[h52-vb-pregenerated]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L256-L268
[h52-vb-setup]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L750-L811

<a id="h52-aa-blend-review"></a>

#### H52 第四有界职责：AA 覆盖率与混合位置协调

定点核验以下八个自有定义；只计局部 known／原生静态 Reviewed。配对声明、既有构建与映射、管线项加入和虚派发的直接边不重计；不据此判定运行结果或着色器实现。

| 定义键与签名（省略 SAL） | 普通图形静态合同 |
| --- | --- |
| H52a:698 [`HRESULT CHwPipelineBuilder::CheckForBlendAlreadyPresentAtAALocation(bool *)`][h52-aa-check] | 输出先置 `false`；复用项早于 Alpha 可乘下界时，有已登记项则返回 `WGXERR_NOTIMPLEMENTED`，无已登记项则置 `true` 请求另加阶段；不早于下界则断言生成属性包含 Diffuse。错误分支不改变方法级 `NotImplemented` 账。 |
| H52a:823 [`HRESULT CHwPipelineBuilder::Mul_BlendColors(CHwColorComponentSource *)`][h52-aa-blend] | 断言输入可引用 Diffuse、AA 复用项早于 Alpha 可乘下界；转交 `Mul_BlendColorsInternal` 并传播 HRESULT。 |
| H52a:850 [`HRESULT CHwPipelineBuilder::Set_AAColorSource(CHwColorComponentSource *)`][h52-aa-source] | 断言色源位于 Diffuse；先检查复用，只有要求另加阶段时才调用内部混合。任一步失败即返回；成功后才将 `m_fAntiAliasUsed` 置 `true`，不在本体生成覆盖率数据。 |
| H52a:1690 [`HRESULT CHwFFPipelineBuilder::Mul_BlendColorsInternal(CHwColorComponentSource *)`][h52-aa-ff-blend] | 将 Diffuse／Specular 分别映射到对应混合参数与顶点属性；其余进入 `NO_DEFAULT`。以当前 Alpha 倍乘操作、所选参数及 `HBA_Current` 交给 `AddFFPipelineItem`，传播 HRESULT。 |
| H52b:175 [`void CHwPipelineBuilder::SetLastItemAsEarliestAvailableForAlphaMultiply()`][h52-aa-set-earliest] | 断言项数非零且大于旧下界，以项数减一更新 Alpha 可乘下界。 |
| H52b:186 [`INT CHwPipelineBuilder::GetEarliestItemAvailableForAlphaMultiply() const`][h52-aa-get-earliest] | 断言范围后返回已存 Alpha 可乘下界。 |
| H52b:222 [`INT CHwPipelineBuilder::GetAAPiggybackItem() const`][h52-aa-get-piggyback] | 断言范围后返回已存 AA 复用项索引，允许无效项哨兵。 |
| H52b:230 [`void CHwPipelineBuilder::SetLastItemAsAAPiggyback()`][h52-aa-set-piggyback] | 断言此前未登记复用项且项数非零，以项数减一登记 AA 复用项。 |

[h52-aa-check]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L697-L738
[h52-aa-blend]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L822-L838
[h52-aa-source]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L849-L881
[h52-aa-ff-blend]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1689-L1731
[h52-aa-set-earliest]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L175-L184
[h52-aa-get-earliest]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L186-L192
[h52-aa-get-piggyback]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L222-L228
[h52-aa-set-piggyback]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L230-L239

<a id="h52-ff-stage-resource-review"></a>

#### H52 第五有界职责：固定功能阶段与资源

仅下列 13 个自有定义计局部 known／原生静态 Reviewed。配对声明、既有入口及 AA／顶点辅助、[H51 条目分配](#h51-add-item)和[条目引用归还](methods-h51-pipeline-execute.md#同次清理与引用)均不重计。色源方法只记直接边，不把管线项配置当作设备已提交或纹理已实现化。

| 定义键与签名（省略 SAL） | 普通图形静态合同 |
| --- | --- |
| H52b:137 [`INT CHwPipelineBuilder::ReserveCurrentTextureSampler()`][h52-sampler-reserve] | 先递增采样器游标，再返回新索引；不分配设备资源。 |
| H52b:142 [`INT CHwPipelineBuilder::GetNumReservedSamplers() const`][h52-sampler-count] | 断言游标范围后返回游标加一；不改变采样器账。 |
| H52b:151 [`INT CHwPipelineBuilder::ReserveCurrentStage()`][h52-stage-reserve] | 断言下一阶段索引范围，递增阶段游标并返回新索引。 |
| H52b:159 [`void CHwPipelineBuilder::DecrementNumStages()`][h52-stage-decrement] | 断言当前有有效阶段后减一；本体不删项、不改采样器游标，也不释放引用。 |
| H52b:166 [`INT CHwPipelineBuilder::GetNumReservedStages() const`][h52-stage-count] | 断言范围后返回阶段游标加一；不扫描或更改项数组。 |
| H52a:221 [`HRESULT CHwPipelineBuilder::Set_BumpMap(CHwTexturedColorSource *)`][h52-bump-map] · h63–65 | 断言色源类型不是 `Constant`，随后返回 `E_NOTIMPL`，不加入凹凸贴图项也不持有色源。 |
| H52a:247 [`HRESULT CHwPipelineBuilder::Mul_AlphaMask(CHwTexturedColorSource *)`][h52-base-mask] · h67–69 | 基类体返回 `E_NOTIMPL`，不改条目或引用；与表内同签名的固定功能覆盖定义分开计。 |
| H52a:1250 [`HRESULT CHwFFPipelineBuilder::AddFFPipelineItem(HwBlendOp, HwBlendArg, HwBlendArg, MilVertexFormatAttribute, CHwColorSource *)`][h52-ff-add-item] · h379–385 | 断言选择源时第二参数为 `HBA_None`、纹理不作第二参数；追加项失败则原样返回，尚未预留阶段或采样器。成功后每项预留一个阶段，仅第一参数为纹理时预留采样器，否则写 `UINT_MAX`。写入操作及参数；按[操作属性表][h52-blend-op-properties]更新 Alpha 可乘下界，非空色源占用 AA 顶点位置时登记复用，属性可生成才登记生成。最后写入位置及色源；非空时先 `AddRef` 再 `ResetForPipelineReuse`，条目引用由 H51 归还。 |
| H52a:1357 [`HRESULT CHwFFPipelineBuilder::Set_Constant(CHwConstantColorSource *)`][h52-ff-constant] · h343–345 | 断言常量色源及空项／阶段／采样器账；优先选择可生成的 `Diffuse`，否则断言已有可引用的 `UV1` 并走纹理参数。以 `HBO_SelectSource` 和 `HBA_None` 作为第二参数加入首项，传播 HRESULT；本体不额外持有色源。 |
| H52a:1434 [`HRESULT CHwFFPipelineBuilder::Set_Texture(CHwTexturedColorSource *)`][h52-ff-texture] · h347–349 | 断言色源类型不是 `Constant` 且构建账初始为空；以 `HBO_SelectSource`、`HBA_Texture`／`HBA_None` 和 `UV1` 加入首项并传播 HRESULT。实际选择不是 `HBO_SelectSourceColorIgnoreAlpha`。 |
| H52a:1490 [`HRESULT CHwFFPipelineBuilder::Set_RadialGradient(CHwRadialGradientColorSource *)`][h52-ff-radial] · h351–353 | 固定功能入口返回 `E_NOTIMPL`，不加入管线项、不持有色源；不外推其他路径的支持状态。 |
| H52a:1611 [`HRESULT CHwFFPipelineBuilder::Mul_AlphaMask(CHwTexturedColorSource *)`][h52-ff-mask] · h359–361 | 断言已有条目和可乘下界；将 `HBO_Multiply` 改为 `HBO_MultiplyByAlpha`，保留 `HBO_MultiplyAlphaOnly`。预生成顶点用 `UV1`，否则用 `UV2`，以纹理／Current 加入遮罩项；成功且遮罩可缩放 Alpha 才登记最后一项，失败直接返回。该登记只记调用边。 |
| H52a:1661 [`HRESULT CHwFFPipelineBuilder::Add_Lighting(CHwLightingColorSource *)`][h52-ff-lighting] · h363–365 | 用当前 Alpha 倍乘操作、`HBA_Diffuse`／`HBA_Current` 和 `Diffuse` 加入照明色源，传播 HRESULT；本体不提交设备状态。 |

[h52-sampler-reserve]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L137-L140
[h52-sampler-count]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L142-L148
[h52-stage-reserve]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L151-L157
[h52-stage-decrement]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L159-L164
[h52-stage-count]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L166-L172
[h52-bump-map]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L220-L234
[h52-base-mask]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L246-L257
[h52-blend-op-properties]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L35-L75
[h52-ff-add-item]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1249-L1344
[h52-ff-constant]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1356-L1418
[h52-ff-texture]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1433-L1478
[h52-ff-radial]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1489-L1495
[h52-ff-mask]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1610-L1649
[h52-ff-lighting]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1660-L1677

原生入口的 `E_NOTIMPL` 返回值不是候选 `NotImplemented` 的证据。本批仅核普通图形状态与所有权；未核生产绑定、候选映射、设备执行或运行结果。

<a id="h52-builder-remainder"></a>

#### H52 第六有界职责：混合与收尾

仅以下六个自有定义计局部 known／原生静态 Reviewed；配对声明和被调边不重计。

| 定义键与签名（省略 SAL） | 普通图形静态合同 |
| --- | --- |
| H52a:554 [`bool CHwPipelineBuilder::TryToMultiplyConstantAlphaToExistingStage(const CHwConstantAlphaColorSource *)`][h52-alpha-reuse] · h281–283 | Alpha 为 1 直接视为已处理；否则在许可起点以内有条目时，先用达到该起点的已记可缩放项调用 `AlphaScale`，否则从末项向起点寻找常量色源。包装创建成功才替换条目引用、释放旧引用、重置映射并登记位置；清理释放未转交的临时引用。仅 `hr == S_OK` 且找到阶段才返回 `true`，创建失败在此边折为 `false`。 |
| H52a:955 [`void CHwFFPipelineBuilder::FinalizeBlendOperations(MilCompositingMode::Enum)`][h52-blend-finalize] · h375–377 | 单阶段分支只作断言；多阶段找到首个非纹理项时，将其操作数与首项源合并至首项（保留忽略 Alpha 的语义），把被折叠项置 `HBO_Nop` 并下调阶段号及计数。按需生成 Diffuse（忽略纹理 Alpha 的路径依赖默认白）及 Z，记录首个未用阶段。仅 `SourceOver`、无 AA、单阶段且首项为不透明的 `SelectSource` 或 `SelectSourceColorIgnoreAlpha` 时改用 `SourceCopy`，再交给 `SetupCompositionMode`；本体不返回 HRESULT。 |
| H52a:1513 [`HRESULT CHwFFPipelineBuilder::Mul_ConstAlpha(CHwConstantAlphaColorSource *)`][h52-ff-const-alpha] · h355–357 | 复用返回 `true` 即成功退出，否则依次尝试可生成 Diffuse、可引用 UV1、可生成 Specular；以新可缩放色源和 `HBA_Current` 追加当前 Alpha 混合操作，追加成功才登记末项。无合适字段返回 `E_NOTIMPL`；创建／追加失败走 HRESULT 清理路径，释放本地引用；不把复用内部 HRESULT 原样外传。 |
| H52b:195 [`void CHwPipelineBuilder::SetLastItemAsAlphaScalable()`][h52-alpha-last-item] | 读取当前条目数，断言非空后将 `count - 1` 写入 `m_iLastAlphaScalableItem`；不新增条目。 |
| H52b:203 [`void CHwPipelineBuilder::SetLastAlphaScalableStage(INT)`][h52-alpha-set-stage] | 断言参数大于无效哨兵且不超过 `INT_MAX`，直接写入可缩放**条目索引**；不改阶段计数。 |
| H52b:213 [`INT CHwPipelineBuilder::GetLastAlphaScalableItem() const`][h52-alpha-get-item] | 断言范围包含无效哨兵，原样返回记录的索引，无状态变更。 |

[h52-alpha-reuse]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L553-L684
[h52-blend-finalize]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L954-L1238
[h52-ff-const-alpha]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwpipelinebuilder.cpp#L1512-L1598
[h52-alpha-last-item]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L195-L201
[h52-alpha-set-stage]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L203-L211
[h52-alpha-get-item]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwPipelineBuilder.h#L213-L219

43 个已定位候选的局部差集清零，不是正式分母。原生 `E_NOTIMPL` 不计为候选 `NotImplemented`；未核生产绑定、候选映射或运行验收。见[局部结转](index.md#h52-blend-finalize-local)及[唯一串行入口](../../reviews/m01-av/index.md#m08-h52-ordinary-builder-next)；H52 正式状态不变。

- [ ] <a id="h53-task"></a>M08-S2-H53 — H53；[queue H53](../../plans/m08-device/queue-001.md#L53)；`PendingExpansion / MethodInventoryIncomplete`。
  - [x] [有限静态证据](methods-h53-primary-color-source.md#h53-primary-color-source-review)：整接口 1 条纯虚声明，0 个自有显式定义；直接消费只回链，[权威账](index.md#h53-primary-color-source-local)零增量结转。
  - [ ] 正式支持、配置、生产绑定、C4 映射及验收待证。
