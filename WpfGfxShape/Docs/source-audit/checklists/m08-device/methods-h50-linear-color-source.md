# M08 H50 普通线性渐变色源

<a id="h50-linear-color-source-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-h50-linear-color-source-next)续接 [H50a／H50b](../../inventory/m08-device/files-002.md#L25-L26)（[B／C4](../../plans/m08-device/queue-001.md#L50)）。一个类级职责：`CHwLinearGradientColorSource` 从画刷借用与采样设置，到系统内存颜色、显存实现化、设备绑定与常量交接。各框只表示 `SourceLocated / Reviewed`（原生有限静态）；采用原文件键与定义行定位，不另造正式 methodId。

## H50a · 显式定义（右侧 h 行为 H50b 配对声明）

- [x] [`HRESULT Create(CD3DDeviceLevel1 *, CHwLinearGradientColorSource **)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L25-L43) · h28–31。直接写分配结果，分配失败出参为空并上返；成功 `AddRef` 一次交付。
- [x] [`CHwLinearGradientColorSource(CD3DDeviceLevel1 *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L52-L61) · h39–41。设备交基类；期望／实现宽度初值均为 `UINT_MAX` 哨兵，画刷借用为空，颜色待更新。
- [x] [`~CHwLinearGradientColorSource()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L70-L72) · h42。空体，不归还借入画刷；成员和基类按析构顺序清理。
- [x] [`HRESULT SetBrushAndContext(CMILBrushGradient *, const CBaseMatrix *, const CContextState *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L83-L230) · h46–50。先记无引用画刷，取三端点、渐变类型和环绕方式，传入矩阵计算归一化 `[0,1]` 纹理映射；失败直接返回，不撤回借用、不进入后续设置。成功取 span 的 texel 数（上限是断言），按 `World→Sample × Sample→Texture` 得世界映射；Device 源取采样空间矩阵，BaseSampling 源取世界矩阵。3×2 的 U 取 `_11/_21/_41`，普通线性 V 三项为零，径向共用分支保留 `_12/_22/_42`。重置纹理变换句柄，`DBG` 仅补空间标记；线性滤波，U 为 Flip／Tile `Wrap`、Extend `Clamp`，V 固定 `Clamp`。
- [x] [`HRESULT FillGradientTexture(const CGradientColorData &, MilGradientWrapMode::Enum, MilColorInterpolationMode::Enum, BOOL)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L240-L287) · h80–85。宽度范围是断言；重建并锁系统内存表面，锁成功才以 `width × A8R8G8B8` 格式字节数检查行距，不足返回 `WGXERR_INSUFFICIENTBUFFER`。把颜色、位置、数量、渐变类型、环绕、插值、span 和已实现宽度交给生成器。锁成功后的退出统一解锁，解锁为次级状态，不覆盖主 `hr`。
- [x] [`bool IsOpaque() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L298-L323) · h67–68。借用颜色数组，任一 `alpha < 1.0f` 则返回 false（不视为完全不透明）；空遍历保留 true。不做 sRGB 量化等价判断。
- [x] [`void InvalidateRealization()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L333-L337) · h52。只标颜色待更新；函数体不立即释放硬件资源。
- [x] [`HRESULT Realize()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L348-L434) · h70–71。宽度变化时先重置已有实现参数；未配置则按精确期望宽度、1 texel 高、`A8R8G8B8`、单级配置并记宽度（条件非二次幂能力参数仅 DBG）。颜色脏或系统表面失效时先填色，成功才清脏并标记本次需上传；填色失败跳过上传。仅本次填色成功或无有效显存纹理时上传，上返失败；本层不因上传失败重置颜色脏位，也不推定下次必重试。
- [x] [`HRESULT SendDeviceStates(DWORD, DWORD)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L444-L465) · h73–76。已实现化是断言前提；基类先发阶段及采样器状态，成功才借显存纹理指针按 sampler 绑定。首错上返，不撤销先前提交，不在本层增持。

## H50b · 同职责内联定义

- [x] [`const CMILBrushGradient *GetGradientBrushNoRef() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientColorSource.h#L54) · 返回现存借用，不增持，也不检查非空。
- [x] [`const CMILMatrix *GetWorld2DToTexture() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientColorSource.h#L56) · 断言已设置画刷，借出成员矩阵地址，不复制、不转让寿命。
- [x] [`UINT GetTexelCount() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientColorSource.h#L58) · 同一断言，返回期望宽度，不是显存实现成功凭据。
- [x] [`FLOAT GetGradientSpanEnd() const`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwLinearGradientColorSource.h#L61) · 同一断言，按值交出纹理空间跨度末端；本层不再归一化。

## 直接边与停止点 · 不计键

- **引用与上传：** [H49 既审画刷交接](methods-h49-linear-brush.md#h49-linear-brush-review)复用，不重新登记。H49 持有色源引用，H50 只借底层渐变画刷，色源存活不等于延长画刷寿命。[局部上传边](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L276-L341)借系统表面、建或复用显存纹理、更新第 0 级并归还临时表面引用；只取调用合同，不判定设备重置或上传重试行为。
- **采样与常量：** [基类设备状态](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L301-L354)先发滤波、U/V 和纹理坐标索引。H50 [上下文重置](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L162-L169)将纹理变换句柄置无效；[builder](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L743-L774)仅在需变换的片段写入句柄，[继承发送](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwtexturedcolorsource.cpp#L409-L427)仅在句柄有效时发送 3×2 矩阵并上返失败；H50 不自有常量发送定义。[H55 消费](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwRadialGradientColorSource.cpp#L168-L208)借上述状态构造径向输入，径向常量分流与发送留 H55。
- **范围／待证：** 核过 cpp 1–469、头文件 1–114；类末无剩余自有普通显式定义。配对声明、计量／分配宏、继承与隐式成员不计，`DBG` 语句不是新增定义。[C4 候选登记](../../plans/m08-device/mapping.md#L15)仅提供位图／缓存等邻近入口，未独立定位渐变；本批不判定候选存在、缺失或等价。下一取证从生产管线对照候选的实现化、采样器绑定和矩阵常量调用链；有效配置、C4 生产绑定、候选映射、设备寿命及验收仍 `NeedsEvidence`。正式分母保留 `Unknown / MethodInventoryIncomplete`。
