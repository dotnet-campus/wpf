# M08-S2-H38 · 常量色源基类

<a id="h38-constant-color-source-review"></a>

[H38 组](checklist-002.md#h38-task) · [物理键 H38a/b](../../inventory/m08-device/files-001.md#L59) · [主账](index.md#h38-constant-color-source-local)。本批只核 `CHwConstantColorSource`：下列键用物理文件键和完整定义起行定位；适用普通源分支，无类内条件定义。`cpp`／`h` 分别为 [HwConstantColorSource.cpp][cpp]／[HwConstantColorSource.h][header]。共同状态：`SourceLocated / Reviewed`（原生有限静态）；映射按各行及候选段，finding 为合同验收 `NeedsEvidence`，未建问题单。x86 Managed／x64 Managed／x86 Native／x64 Native 均 `NotRun`。

## H38a · 类外定义

- [x] **H38a:46** · `CHwConstantColorSource::CHwConstantColorSource(CD3DDeviceLevel1 *pDevice)` · cpp46–53／h42–44。保存借用的设备指针，不增引用；纹理色源置空，再走本类重用初始化；不取纹理、不读颜色。候选构造保存颜色及回调而非原生设备，映射 `NeedsEvidence`。
- [x] **H38a:65** · `CHwConstantColorSource::~CHwConstantColorSource()` · cpp65–68／h46。用 `ReleaseInterfaceNoNULL` 归还持有的纹理色源引用，空时无动作；不归还设备，也不负责释放池持有的引用。候选 `Dispose` 仅作映射线索，寿命待证。
- [x] **H38a:80** · `CHwColorSource::TypeFlags CHwConstantColorSource::GetSourceType() const` · cpp80–84／h52–53。总有 `Constant`，当前纹理色源非空才附加 `Texture`；不查询实现化是否成功。候选建记录时固定两位，映射 `NeedsEvidence`。
- [x] **H38a:97** · `bool CHwConstantColorSource::IsOpaque() const` · cpp97–106／h55–56。虚调用取当前 scRGB；只比较 `a >= 1.0f`，不钳制、不按 sRGB 量化判定（NaN 比较为假）。所查候选类和记录无对应谓词，`Unmapped`；下一证据应从实际不透明度消费者反查。
- [x] **H38a:119** · `HRESULT CHwConstantColorSource::SendVertexMapping(CHwVertexBuffer::Builder *pVertexBuilder, MilVertexFormatAttribute mvfaLocation)` · cpp119–167／h58–61。断言位置非 `None` 且不含 XYZ／Normal。UV8 掩码命中：先虚取颜色，首次向设备池取引用，复用时 `SetColor`（使实现化失效），再原样转发 builder（可空）和位置。获取失败不调用映射；后续映射失败不回滚已取引用或改色。非 UV：断言 builder 非空，先释放并清空纹理色源，再将 `this` 与位置交给常量映射，失败不恢复旧纹理。`IFC/RRETURN` 交接失败，非 UV 空 builder 无本地 HRESULT 防护。两套候选映射入口均留 `NeedsEvidence`。
- [x] **H38a:181** · `HRESULT CHwConstantColorSource::Realize()` · cpp181–193／h63–64。空纹理返回 `S_OK`；有纹理才委派并原样返回结果，不在本类重新取色或清理。候选 `Realize`：`CandidateMapped`。
- [x] **H38a:210** · `HRESULT CHwConstantColorSource::SendDeviceStates(DWORD dwStage, DWORD dwSampler)` · cpp210–230／h66–69。采样器为 `INVALID_PIPELINE_SAMPLER`（`hwpipeline.h:208`，`DWORD` 比较为全一）时不做事、返回 `S_OK`；否则断言纹理色源存在，再原样转发 stage／sampler 和返回值。候选有对应分支，但缺纹理时显式失败，映射 `NeedsEvidence`。
- [x] **H38a:241** · `HRESULT CHwConstantColorSource::SendShaderData(CHwPipelineShader *pHwShader)` · cpp241–269／h76–78。句柄无效时成功且不读颜色、不调用 shader；否则虚取 scRGB，先转 sRGB（转换边钳制 alpha 并转换 RGB），再预乘，把本地颜色的四浮点交 `SetFloat4`，经 `IFC/RRETURN` 交接失败；不改句柄、不直接提交设备状态。候选有 `Vector4` 转发，数值和提交绑定 `NeedsEvidence`。

## H38b · 类内定义

- [x] **H38b:71** · `void CHwConstantColorSource::ResetForPipelineReuse()` · h71–74。只把颜色句柄设为 `MILSP_INVALID_HANDLE`（`wgx_render_types.h:73`，`0xffffffff`），不释放纹理或重置设备。候选清 nullable 句柄：`CandidateMapped`。
- [x] **H38b:80** · `void CHwConstantColorSource::SetColorShaderHandle(MILSPHandle hShaderColorHandle)` · h80–87。断言当前句柄尚无效后按值写入；不验证新值，也不提交。候选重复设置抛异常且 sentinel 表示不同，映射 `NeedsEvidence`。
- [x] **H38b:103** · `MILSPHandle CHwConstantColorSource::GetShaderParameterHandle() const` · h103–106。原样读回，可返回无效哨兵。候选只见私有句柄在提交内读取，不是同合同 getter，`Unmapped`；下一证据从句柄读取消费者反查。

## 直接边及待证

- `hwsurfrtdata.h:98–107` 将取纹理转给池；[H66](methods-h66-solid-color-texture-source-pool.md)已记录成功回传额外引用、扩池失败不写出参；[H65](methods-h65-solid-color-texture-source.md)已记录 `SetColor` 及纹理实现／绑定边；[H75](methods-h75-mapping-finalization.md)已记录原生常量映射同步抄取 scRGB 值、后续生成 Diffuse 才打包。这些引用不重审、不计入 H38。`pixelformatutils.cpp:558–574` 和 `HwShaderPipeline.cpp:245–267` 仅为转换、四浮点形状、DBG 参数检查及继续转发的直接边。类内无锁、回调注册或设备寿命担保；外层作用域、参数布局／上传 ABI、有效宏配置仍待证。
- 候选实读 [Direct3D9Pipeline.cs][candidate] 44–301（色源定义及两套映射分支）及 `Direct3D9PipelineExecution.cs:233–255`（按 flags 实现化派发）。构造／Dispose／flags：62–108；实现／设备／shader／重置：110–154；映射和打包：156–301。候选固定 `Constant | Texture`，而原生 flags 随纹理存在变化；句柄用 nullable（有效性由 `HasValue` 决定），有句柄但无 shader 或 setter 时返回 InvalidCall。两套 UV 入口只接受 `Uv1`：句柄版可通过工厂首次创建，typed builder 版非空 builder 时要求已有纹理；二者均未见复用时重设颜色。两套非 UV 入口打包颜色，不像原生立即释放旧纹理，且空 builder 成功。只记录源码差异，不由此推定已到达这些分支或判为缺实现。
- 生产侧仅定位 `GeneratedHardwareRectangle.cs:80–89` 把未注入纹理工厂／shader setter 的白色色源交给 `ProductionDrawBitmap`。尚不能证明对应 C4 生产分支。后续须串起实际 builder、纹理池／工厂、shader setter 和句柄消费者，按映射顺序对照 UV→非 UV 时 flags／释放、取纹理或映射失败后的状态、原生哨兵及浮点转换／上传；再单独验收所有权、配置和 x86/x64 契约。本轮不执行验证。

## 排除及未审索引

基类普通显式定义范围 cpp46–269、h38–116，无余键。h99–101 `GetColor(MilColorF &) const` 为纯虚声明，配对声明、字段、继承、隐式成员、SAL／诊断及直接调用边不另计；cpp22 聚合包含留物理 owner。

<a id="h38-milcolorf-color-source-review"></a>

## 派生类 `CHwConstantMilColorFColorSource`：四个普通显式定义

本批仅此类，范围 [cpp274–345][cpp]／[h118–163][header]，无类内条件定义、无普通显式余键。共同状态为 `SourceLocated / Reviewed`（有限静态）；候选合同及验收 `NeedsEvidence`，未建问题单，四格 `NotRun`。

- [x] **H38a:287** · `static __checkReturn HRESULT CHwConstantMilColorFColorSource::Create(CD3DDeviceLevel1 *, const MilColorF &, CHwConstantMilColorFColorSource ** const)` · cpp287–308／h133–137。出参存储必须有效，代码仅断言外层指针，直接覆盖 `*ppHwColorSource`，不读取或释放旧值。若类内标量 `new` 按空返回合同失败，先写空，`IFCOOM` 进入失败清理，报告 `E_OUTOFMEMORY`，不调用 `AddRef`；`ReleaseInterface` 对此空值无动作。成功时只调用一次 `AddRef`，带一个引用返回 `S_OK`。无本地重试或异常转换；不把空返回合同当作实际编译器配置已证。
- [x] **H38a:321** · `CHwConstantMilColorFColorSource::CHwConstantMilColorFColorSource(CD3DDeviceLevel1 *, const MilColorF &)` · cpp321–327／h154–157。私有双参构造先用设备初始化基类，再把输入颜色值赋给 `m_color`；不保存输入引用，不做转换、钳制或预乘；构造本身不建立首引用。
- [x] **H38a:339** · `void CHwConstantMilColorFColorSource::GetColor(MilColorF &) const` · cpp339–345／h139–141。把当前 `m_color` 复制到可写出参，不暴露成员地址、不转码，也不检查颜色已初始化。`wgx_core_types.w:246–266` 的原生别名为 `D3DCOLORVALUE`；只证源码值复制，不判 ABI 或特殊浮点位型合同。
- [x] **H38b:145** · `CHwConstantMilColorFColorSource::CHwConstantMilColorFColorSource(CD3DDeviceLevel1 *)` · h145–148。受保护单参构造只初始化基类，未初始化 h161 的 `m_color`，不能把它当成默认零色；在读取前须由派生路径写入。仅核直接边：`HwSolidBrush.cpp:25–45` 调用此构造，`SetColor` 写入该字段；不重审 H64，也不由此推定所有读取均在写入之后。

### 专属分配、计量与直接边（不计普通方法）

- **分配实例：** h152 私有 `DECLARE_METERHEAP_ALLOC(ProcessHeap, Mt(CHwConstantMilColorFColorSource))` 无自身条件分支；`MemUtils.h:221–227` 同一实例有六个运算符：标量／数组 `new`（222–223）走 `WPFAlloc`，标量／数组 `delete`（224–225）走 `WPFFree`，placement `new`（226）原样返回 `pv`、不清零，配对 placement `delete`（227）走 `WPFFree`。工厂只调用标量 `new`；其余为支持证据，不推定调用。`MemUtils.h:45–50,128–132,241–244`／`MemUtils.inl:22–47,72–98` 显示进程堆上的分配／释放转发：定义 `PERFMETER` 时分配转交 `(mt, cbSize)`，否则只交 `cbSize`；均非 `WPFAllocClear`。
- **计量条件：** h22 `MtExtern`／cpp25 `MtDefine` 与 h152 同标签。`AvalonDebugP.h:192,214–235` 在 `#ifdef PERFMETER` 下声明及注册 `g_mtCHwConstantMilColorFColorSource`，父标签为 `MILRender`（注册字符串 `mtMILRender`），描述原文 `CHwConstantMILColorColorSource`；未定义时声明、定义为空，`Mt` 取零值。`MemUtils.h:247–278`：`DBG == 1` 或 `RETAILDEBUGLIB == 1` 用 `DbgEx*`；否则若定义 `PERFMETER` 用 `DbgExMt*`，三者均不启用时分配／释放钩子为空操作或直接传值。`MemUtils.cxx:153–221,294–306` 显示底层进程堆分配（计量分支可返回空，预处理大小变零也返回空）和非空释放。以上是源码条件，不宣布任何目标的有效宏、注册结果、编译器空返回约定或实际计量行为。
- **引用及错误交接：** `HwColorSource.h:50`／`RefCountBase.cpp:21–52` 证继承计数初值零、`AddRef` 交锁递增及末引用 `delete this`；`instrumentationapi.h:479–488,897` 与 `UtilMisc.h:67` 证空值失败和空清理。基类仍只借用设备、持有自身取得的纹理引用；不扩为设备寿命或外层调用顺序保证。
- **停止点：** 本批只做原生；基类已登记的托管常量色源只作线索，不能证明本子类工厂、首引用、延迟写色或计量等价。C4 生产绑定、有效编译条件和候选／验收仍待证。两个 Alpha 派生类的定义与支持不进入本批；唯一后继见[串行登记](../../reviews/m01-av/index.md#m08-serial-after-h38-milcolorf-color-source)。

<a id="h38-constant-alpha-color-source-review"></a>

## 派生类 `CHwConstantAlphaColorSource`：白色 Alpha 与 shader 提交

本批仅此类：[cpp349–442][cpp]／[h165–222][header]。七个普通显式定义均为 `SourceLocated / Reviewed`（有限静态），普通显式余键 `∅`；无本类工厂、分配宏或条件定义，不计配对声明、字段、继承、隐式成员或直接边。候选合同及验收 `NeedsEvidence`，未建问题单，四格 `NotRun`。

- [x] **H38a:366** · `CHwConstantAlphaColorSource::CHwConstantAlphaColorSource(CD3DDeviceLevel1 *, FLOAT)` · cpp366–373／h210–213。受保护构造先初始化设备基类，再原样保存 Alpha、将独立 shader 句柄设为 `MILSP_INVALID_HANDLE`；不钳制、不提交、不建立首引用。
- [x] **H38a:385** · `CHwConstantAlphaColorSource::~CHwConstantAlphaColorSource()` · cpp385–387／h215。受保护虚析构自有体为空，基类析构照常执行；不把空体解释为没有基类资源清理。
- [x] **H38a:399** · `void CHwConstantAlphaColorSource::GetColor(MilColorF &) const` · cpp398–407／h181–183。RGB 各写 `1.0f`，A 写当前 `m_alpha`；即使 Alpha 为零也不把 RGB 清零，不预乘、不钳制。
- [x] **H38a:420** · `HRESULT CHwConstantAlphaColorSource::SendShaderData(CHwPipelineShader *)` · cpp419–442／h204–206。句柄无效直接返回 `S_OK`，不解引用 shader，不读取颜色。有效时虚调 `GetColor`，以栈上 `MilColorF` 的浮点视图调用一次 `SetFloat4`，经 `IFC`／`RRETURN` 交回状态；没有本地空指针检查、失败重试或句柄清除，也不调用基类的颜色提交。虚调不保证所有派生接收者都给出白色。
- [x] **H38b:185** · `float CHwConstantAlphaColorSource::GetAlpha() const` · h185–188。直接读当前 `m_alpha`，不调用虚 `GetColor`，不换算、不校验。
- [x] **H38b:190** · `void CHwConstantAlphaColorSource::SetShaderAlphaHandle(MILSPHandle)` · h190–197。仅断言旧句柄无效后写入传值，不验证新值或立即提交；不把断言当作所有有效配置中的拒绝重设逻辑。
- [x] **H38b:199** · `void CHwConstantAlphaColorSource::ResetForPipelineReuse()` · h199–202。仅重置自身 Alpha 句柄，不调用基类重置，不改 Alpha、基类颜色句柄或纹理状态。

**直接支持与停止点。** `wgx_render_types.h:73` 为无效句柄，`wgx_core_types.w:246–266` 给出 `MilColorF` 别名；`HwShaderPipeline.cpp:245–267` 仅证四浮点入口、`DBG` 类型检查及转发，未证明上传 ABI。`HwShaderBuilder.cpp:610–638` 显示两种 Alpha 混合 shader 函数择一，成功加项后取一个像素常量句柄并写入本类接口；仅为直接生产者边，不证明目标配置、完整生产绑定或运行行为。基类托管映射不是本类验收；有效配置、复用顺序、候选等价仍待证。`CHwConstantAlphaScalableColorSource` 未并入本批；见[唯一接续](../../reviews/m01-av/index.md#m08-serial-after-h38-constant-alpha-color-source)。

<a id="h38-constant-alpha-scalable-color-source-review"></a>

## 派生类 `CHwConstantAlphaScalableColorSource`：原色持有、合成与提交

本批仅此类：[cpp445–634][cpp]／[h226–306][header]。键沿用完整定义起行（含单列返回类型）。七个普通显式定义为 `SourceLocated / Reviewed`（有限静态），本类普通显式余键 `∅`；不重计配对声明、字段、继承／隐式成员、分配／计量宏或直接边。候选未作本类逐键映射，合同及验收 `NeedsEvidence`；未建问题单，四格 `NotRun`。

- [x] **H38a:463** · `static __checkReturn HRESULT CHwConstantAlphaScalableColorSource::Create(CD3DDeviceLevel1 *, FLOAT, CHwConstantColorSource *, CBufferDispenser *, CHwConstantAlphaScalableColorSource ** const)` · cpp463–485／h249–255。以传入 dispenser 作 placement 参数，直接覆盖有效出参槽，不读、不释放旧值，无本地空槽检查。若分配按源码合同返回空，先写空，再由 `IFCOOM` 报 `E_OUTOFMEMORY`，失败清理对空值无动作；成功只对新对象调用一次 `AddRef`，带一个引用返回 `S_OK`。无本地重试或异常转换。
- [x] **H38a:497** · `CHwConstantAlphaScalableColorSource::CHwConstantAlphaScalableColorSource(CD3DDeviceLevel1 *, FLOAT, CHwConstantColorSource *)` · cpp497–512／h293–297。先构造 Alpha 基类（设备借用、Alpha 原值），保存可空原色指针，调用继承的 `ResetForPipelineReuse` 只清自身 Alpha 句柄，然后仅对非空原色取一个引用。没有读取或复制原色值，也不重置原色句柄或建立自身首引用。
- [x] **H38a:524** · `CHwConstantAlphaScalableColorSource::~CHwConstantAlphaScalableColorSource()` · cpp524–527／h299。对非空原色归还一个引用，不清字段；随后运行基类析构。释放原色与归还本对象分配块是两条边，不由析构体直接释放 dispenser。
- [x] **H38a:540** · `void CHwConstantAlphaScalableColorSource::GetColor(MilColorF &) const` · cpp540–554／h257–259。有原色则每次虚调其 `GetColor` 写出参，仅将 `color.a` 乘当前 `m_alpha`，RGB 保持原色写入值；无原色则限定调用 Alpha 基类，写白色 RGB 和当前 Alpha。两支都不钳制、不预乘、不修改原色。
- [x] **H38a:566** · `void CHwConstantAlphaScalableColorSource::AlphaScale(FLOAT)` · cpp566–572／h283–285。就地乘当前 `m_alpha`，多次调用累积，不替换成最后一次倍率；不校验或钳制输入，不调用原色，不主动刷新纹理、映射或 shader。
- [x] **H38a:583** · `HRESULT CHwConstantAlphaScalableColorSource::SendShaderData(CHwPipelineShader *)` · cpp583–630／h287–289。有原色时只断言自身 Alpha 句柄无效，然后取原色的基类颜色句柄；无原色取自身 Alpha 句柄。所选句柄无效则 `S_OK`，不取色、不解引用 shader，也不回退到另一句柄。有效时取当前合成 scRGB，转 sRGB（含 Alpha 钳制），再预乘，向所选句柄提交一次 `SetFloat4`，通过 `IFC/RRETURN` 交回状态；不调用原色或 Alpha 基类的提交，不改句柄，无本地空 shader 检查或重试。无原色时提交的也不是 Alpha 基类未经转换的白色四元组。
- [x] **H38b:271** · `bool CHwConstantAlphaScalableColorSource::IsAlphaScalable() const` · h271。恒为 `true`，不依赖原色、Alpha、纹理或句柄；只报告能力，不执行缩放。

### 分配／计量实例及直接边（不计普通方法）

- **宏实例：** h245–247 的 `DECLARE_BUFFERDISPENSER_NEW/DELETE` 对应 `BufferDispenser.h:197–236` 六个运算符。标量／数组 `new` 传 `cb`、本类对齐及计量标签给 `Allocate`，dispenser 默认参数为空；普通及带 dispenser 的标量／数组 `delete` 都走 `CBufferDispenser::Free`，不使用 delete 的 dispenser 形参。工厂只调用带 dispenser 的标量分配；其余只登记支持，不推定被调用。`HwColorSource.h:50`／`RefCountBase.cpp:21–52` 为零初值、加引用及末引用 `delete this` 的直接边；`instrumentationapi.h:479–488,897`／`UtilMisc.h:67` 为失败及空清理边。
- **分配与释放：** `BufferDispenser.cpp:61–128,138–255,265–382` 调整对齐并计入块头，大小溢出判定失败保持空；有效尺寸优先使用有足够空间的 dispenser，否则走进程堆并保留来源标记，堆分配失败亦返回空。`BufferDispenser.h:140–145` 对空释放无动作；非空按块头回原缓冲区或堆，缓冲区按在用计数归零才整体恢复，堆分支去标记后释放基址。空 dispenser 的堆回退只是源码所写的约定，不把空 `this` 调用或 `new` 返回空当作已验证的编译器行为。
- **计量／寿命：** h23 `MtExtern`／cpp27 `MtDefine` 与 h245–246 同标签，父 `MILRender`、描述 `CHwConstantAlphaScalableColorSource`。`AvalonDebugP.h:192,214–235` 的 `PERFMETER` 条件同前；分配器在 `PERFMETER` 下保存计量信息、缓冲区增减配对并在堆分支成对调整开销（`BufferDispenser.cpp:168–172,233–239,310,375–379`）；`DBG` 下记录有归属的堆块计数并核对释放（`BufferDispenser.h:41–63,97–103`／`BufferDispenser.cpp:240–249,352–373`）。这些是源码条件，不证明目标宏、计量运行值或 scratch 寿命。
- **直接生产边：** `hwpipeline.h:365–375` 的 `m_dbScratch` 包含本类尺寸预算；`hwpipelinebuilder.cpp:382–405,642–678,1570–1597` 分别见无原色的效果入口、有原色的管线项替换及无原色的固定功能加项。替换路径在工厂成功后转移新引用、归还旧项引用并重置新对象 Alpha 句柄；原色仍由新对象持有。`HwShaderBuilder.cpp:549–594` 的 Diffuse 路径创建无原色实例，当前加项不请求常量句柄。上述只作直接边，不判目标路径必达。`pixelformatutils.cpp:558–574`、`HwShaderPipeline.cpp:245–267` 为转色和四浮点转发边，不证明上传 ABI。

### H38 普通显式差集（有限静态）

对照 cpp／h 文件边界、四个类的逐签名原证据与本节：H38a `{46,65,80,97,119,181,210,241,287,321,339,366,385,399,420,463,497,524,540,566,583}`（21），H38b `{71,80,103,145,185,190,199,271}`（8）。四类分桶 `11+4+7+7=29`，普通显式定义与已审键的差集**可判为 `∅`**。h99–101 纯虚声明、其余配对声明、隐式成员与分配／计量支持不是普通显式余键。正式方法分母仍 `Unknown / MethodInventoryIncomplete`；有效配置、C4 生产绑定、scratch／引用时序、候选等价与正式验收仍 `NeedsEvidence`。前三类行为不重审；组及正式门不关闭。

<a id="constant-pipeline-static-closure"></a>

### H38／H51 本地整组对账

- H38：上表四类 21/8 个既审体不重计。b245–247 的 [dispenser 宏](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/common/BufferDispenser.h#L197-L235)给该可缩放色源提供单体/数组分配（传尺寸、类型对齐、计量标识给 dispenser）和四个释放形态（均转 `Free`）；计为源码支持，不据宏选择证明实际对象、scratch 寿命或堆回退。纯虚与配对声明不加键。
- H51：复用[三类正文对账](checklist-002.md#h51-shader-class-review)及其执行、固定功能和提交分账，17/3 个既审体；a 文件末 857，b 文件末 488。头文件 `HwPipelineItem`、静态混合描述接线、未用状态哨兵及 scratch 尺寸预算属于数据/支持，未额外实现常量上传；H38 的分配体与 H63 的包装均不迁入。基类、固定功能和 shader 变体按原方法保留，不因共享调用重计。

两原组四文件的源码差集归零；49 个普通旧键不重复结转。有效配置与绑定、候选、运行和验收留证；正式门不动。

[cpp]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwConstantColorSource.cpp
[header]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwConstantColorSource.h
[candidate]: ../../../Code/WpfGfxShape/Core/Direct3D9Pipeline.cs#L44-L301
