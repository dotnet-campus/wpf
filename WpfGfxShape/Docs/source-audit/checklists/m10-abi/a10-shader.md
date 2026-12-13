# A10 着色器有限证据账

Owner `M10-S2-A10` · [原队列](../../plans/m10-abi/queue-001.md#L21) · [物理清单](../../inventory/m10-abi/files-001.md#L31-L32) · [签名账](checklist-001.md#a10-task) · [权威账](index.md#a10-local)。源码前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/`；A10a=`api_shader.cpp`，A10b=`api_shader.h`。

<a id="p01"></a>
## P01 源／头首窗：仅盘点

[领取](a09-renderstate.md#p08-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p01-next)。实读 A10a 和 A10b 各 :1–80。

| 键（定义范围） | 原签名 |
|---|---|
| A10a:31（31–37） | `CMILShaderBrush::CMILShaderBrush(__in_ecount_opt(1) CMILFactory *pFactory)` |
| A10a:48（48–51） | `CMILShaderBrush::~CMILShaderBrush()` |
| A10b:57（57–61） | `CMILShader::CMILShader(__in_ecount_opt(1) CMILFactory *pFactory)`，受保护类内定义。 |
| A10b:63 | `virtual CMILShader::~CMILShader()`，受保护类内定义。 |

A10a:60–80 的 `STDMETHODIMP CMILShaderBrush::GetSurfaceSource(__deref_out_ecount(1) CBrushRealizer **ppSurfaceSource)` 定义跨窗，配 A10b:78–80，待闭合再计一次。A10b:42–54 的四个纯虚入口仅作声明线索；:76 计量堆宏另列支持线索；源 :14/16–19 和头 :14/25–32/70 的包含、计量、pragma、枚举不是显式方法。四行 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；+4／+0，未查候选、有效宏或生产配置，不迁移 A09 原待证。

<a id="p01-next"></a>
唯一后继 A10-P02：仅盘点 A10a/A10b 各 :81–160，闭合 :61 并承接新的跨窗定义；不做方法静态审查。

<a id="p02"></a>
## P02 源／头续窗：仅盘点

[领取](#p01-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p02-next)。实读 A10a/A10b 各 :81–160。

| 键（定义范围） | 原签名 | 声明 |
|---|---|---|
| A10a:61（60–83） | `STDMETHODIMP CMILShaderBrush::GetSurfaceSource(__deref_out_ecount(1) CBrushRealizer **ppSurfaceSource)` | A10b:78–80（P01） |
| A10a:96（95–99） | `void CMILShaderBrush::FreeBrushRealizations()` | A10b:82 |
| A10a:109（108–126） | `STDMETHODIMP CMILShaderBrush::SetSurfaceSource(__in_ecount_opt(1) CBrushRealizer *pSurfaceSource)` | A10b:99–101 |
| A10a:137（136–157） | `HRESULT CMILShaderBrush::EnsureBrushRealizations(UINT uRealizationCacheIndex, DisplayId realizationDestination, __inout_ecount_opt(1) BrushContext *pBrushContext, __in_ecount(1) const CContextState *pContextState, __inout_ecount(1) CIntermediateRTCreator *pRTCreator)` | A10b:83–89 |
| A10b:136（136–139） | `ShaderTypes CMILShaderDiffuse::GetType() const override` | 类内定义 |
| A10b:143 | `STDMETHODIMP_(CMILShader *) CMILShaderDiffuse::GetClass() override` | 类内定义 |

A10a:159–160 仅注释开头，无跨窗定义；A10b:158–160 是 `CMILShaderSpecular::Create` 的跨窗声明，不入定义数。A10b:90/118–122/128 仅声明；:93–97 回连 P01 的 A10a:31/48；:110/126/132/150 分别留计量或 COM 宏线索，不视为显式定义。六行 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；+6／+0。未查映射、有效宏或生产配置。

<a id="p02-next"></a>
唯一后继 A10-P03：仅盘点 A10a/A10b 各 :161–240（遇 EOF 即止），承接 :158 跨窗声明；不做方法静态审查。

<a id="p03"></a>
## P03 源第三窗／头尾窗：仅盘点

[领取](#p02-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p03-next)。实读 A10a:161–240、A10b:161–239（EOF）。

| 键（定义范围） | 原签名 | 声明 |
|---|---|---|
| A10a:172（171–175） | `void CMILShaderBrush::RestoreMetaIntermediates()` | A10b:90 |
| A10a:188（188–193） | `CMILShaderDiffuse::CMILShaderDiffuse(__in_ecount_opt(1) CMILFactory *pFactory)` | A10b:128 |
| A10a:203（202–232） | `HRESULT CMILShaderDiffuse::Create(__in_ecount_opt(1) CMILFactory *pFactory, __in_ecount_opt(1) CBrushRealizer *pSurfaceBrush, __deref_out_ecount(1) CMILShaderDiffuse **ppDiffuseShader)` | A10b:118–122 |
| A10b:179（179–182） | `ShaderTypes CMILShaderSpecular::GetType() const override` | 类内定义 |
| A10b:186 | `STDMETHODIMP_(CMILShader *) CMILShaderSpecular::GetClass() override` | 类内定义 |
| A10b:228（228–231） | `ShaderTypes CMILShaderEmissive::GetType() const override` | 类内定义 |
| A10b:235 | `STDMETHODIMP_(CMILShader *) CMILShaderEmissive::GetClass() override` | 类内定义 |

A10b:158–163 的 `CMILShaderSpecular::Create` 已闭合为声明，不计定义；:169–171/188–190/208–212/218–220 也是声明。:167/175/200/216/224 留计量或 COM 宏线索。A10a:238–240 的 `CMILShaderDiffuse::HrFindInterface` 跨窗，待闭合再计。七行 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；+7／+0，未查映射、有效宏或生产配置。

<a id="p03-next"></a>
唯一后继 A10-P04：仅盘点 A10a:241–320，闭合 :239 并承接跨窗项。A10b 已 EOF，不重复盘点。

<a id="p04"></a>
## P04 源第四窗：仅盘点

[领取](#p03-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p04-next)。实读 A10a:241–320。

| 键（定义范围） | 原签名 | 声明线索 |
|---|---|---|
| A10a:239（238–268） | `HRESULT CMILShaderDiffuse::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | A10b:132 `DECLARE_MIL_OBJECT` 支持待核 |
| A10a:281（281–286） | `CMILShaderSpecular::CMILShaderSpecular(__in_ecount_opt(1) CMILFactory *pFactory)` | A10b:169–171 |

A10a:295–320 的 `HRESULT CMILShaderSpecular::Create(__in_ecount_opt(1) CMILFactory *pFactory, __in_ecount_opt(1) CBrushRealizer *pSurfaceBrush, double rSpecularPower, __deref_out_ecount(1) CMILShaderSpecular **ppSpecularShader)` 跨窗，配 A10b:158–163（表头形参名为 `pSurfaceSource`），本包不计。两行 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；+2／+0，未查映射、有效宏或生产配置。

<a id="p04-next"></a>
唯一后继 A10-P05：仅盘点 A10a:321–400，闭合 :296 并承接跨窗项。

<a id="p05"></a>
## P05 源第五窗：仅盘点

[领取](#p04-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p05-next)。实读 A10a:321–400。

| 键（定义范围） | 原签名 | 声明线索 |
|---|---|---|
| A10a:296（295–330） | `HRESULT CMILShaderSpecular::Create(__in_ecount_opt(1) CMILFactory *pFactory, __in_ecount_opt(1) CBrushRealizer *pSurfaceBrush, double rSpecularPower, __deref_out_ecount(1) CMILShaderSpecular **ppSpecularShader)` | A10b:158–163，头中形参名 `pSurfaceSource` |
| A10a:344（343–356） | `HRESULT CMILShaderSpecular::SetSpecularPower(float flSpecularPower)` | A10b:188–190 |
| A10a:363（362–392） | `HRESULT CMILShaderSpecular::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | A10b:175 `DECLARE_MIL_OBJECT` 支持待核 |

A10a:398–400 仅构造注释开头，无跨窗定义。三行 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`；+3／+0，未查映射、有效宏或生产配置。

<a id="p05-next"></a>
唯一后继 A10-P06：仅盘点 A10a:401–490 至 EOF，不做方法静态审查。

<a id="p06"></a>
## P06 源尾窗：仅盘点

[领取](#p05-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p06-next)。实读 A10a:401–490（EOF）。

| 键（定义范围） | 原签名 | 声明线索 |
|---|---|---|
| A10a:405（405–410） | `CMILShaderEmissive::CMILShaderEmissive(__in_ecount_opt(1) CMILFactory *pFactory)` | A10b:218–220 |
| A10a:420（419–449） | `HRESULT CMILShaderEmissive::Create(__in_ecount_opt(1) CMILFactory *pFactory, __in_ecount_opt(1) CBrushRealizer *pSurfaceBrush, __deref_out_ecount(1) CMILShaderEmissive **ppEmissiveShader)` | A10b:208–212，头中形参名 `pSurfaceSource` |
| A10a:456（455–485） | `HRESULT CMILShaderEmissive::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)` | A10b:224 `DECLARE_MIL_OBJECT` 支持待核 |

尾部 :486–490 空白，无跨窗项。三行 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`，+3／+0。P01–P06 共 17 个源定义、8 个头内联；两物理窗均至 EOF，不等于宏／跨域映射已验收或正式分母已知。

<a id="p06-next"></a>
唯一后继 A10-P07：仅静态审查 A10b:57/63 与 A10a:31/48（基类和刷着色器构析）；读直接基类及引用清理支持，不计支持路径为 A10 显式方法。

<a id="p07"></a>
## P07 基类与刷着色器构析：有限静态审查

[领取](#p06-next) · [定位](#p01) · [动态](../../reviews/m01-av/index.md#m10-a10-p07-next)。实读 A10a:20–51、A10b:38–76/92–104，直依赖 `core/api/api_base.h:24–43`、`api_base.cpp:22–33`、`shared/util/UtilLib/UtilMisc.h:67–71`。

| 键 | 有限静态合同 |
|---|---|
| A10b:57 | 受保护构造转发可选 factory 给 `CMILObject`，体空。基类保存传入地址并调用 `CAssertDllInUse::Enter`，所见路径不对 factory 加引用。 |
| A10b:63 | 受保护虚析构体空，仍沿基类析构；`CMILObject` 析构调用 `CAssertDllInUse::Leave`，未对 factory 减引用。 |
| A10a:31 | 转发 factory 后将唯一直接字段 `m_pSurfaceSource` 初始化为 NULL；不获取 realizer，不发布出参。 |
| A10a:48 | 头声明为虚析构。按所见 `ReleaseInterfaceNoNULL`，仅非空时调用一次 `Release`，不清字段；本体无显式锁，未据此断言调用者同步合同。 |

<a id="a10-ne01"></a>
**A10-NE01**：在 `WpfGfxShape/Code/WpfGfxShape/Abi` 查 `CMILShaderBrush|CMILShader|Create(Diffuse|Specular|Emissive)Shader|CBrushRealizer|ShaderHandle`，仅命中 `ImmediateSolidBrushRealizer.cs:5`；实读 :5–29，类为即时绘制，借用固刷并读取色值，不提供这四个对象构析入口，不能据此判全仓缺实现。留 A10 待证：候选绑定、factory 生存期、realizer 引用与实际配置；下一步从创建调用／销毁入口追同一实例的所有权。+0／+4，仅有限静态 Reviewed，映射未验收。

<a id="p07-next"></a>
唯一后继 A10-P08：仅静态审查 A10a:61/109 两个 surface source 访问入口及直接替换／返回宏线索；realization 三入口留后片。

<a id="p08"></a>
## P08 表面源读取与设置：有限静态审查

[领取](#p07-next) · [定位](#p02) · [动态](../../reviews/m01-av/index.md#m10-a10-p08-next)。实读 A10a:60–83/108–126 与 A10b:78–80/92–104。

| 键 | 有限静态合同 |
|---|---|
| A10a:61 | 空出参经 `IFC(E_INVALIDARG)` 走 Cleanup，不写出参；否则写当前字段，非空再 `AddRef`，字段为空则写 NULL 并走成功路径。 |
| A10a:109 | 受保护入口；即使形参标注可选，空值仍走 `E_INVALIDARG`，不替换字段。非空经 `ReplaceInterface` 先释放旧值、再存并 AddRef 新值；本层无自赋值豁免或同步，调用者别名及持有额外引用的契约待证。 |

直接支持：`UtilMisc.h:67–71` 给出替换顺序；`utils.h:286–306` 所见 `API_ENTRY_NOFPU` 在 DBG 走跟踪，另一支为空；`instrumentationapi.h:242–243/694–707` 是返回包装和失败跳转线索，不作有效配置断言。

<a id="a10-ne02"></a>
**A10-NE02**：Abi 根查 `GetSurfaceSource|SetSurfaceSource|SurfaceSource|BrushRealizer`，实读 `NativeBrushRealizerReader.cs:5–19`；其接收已获得的 realizer，间接执行实现并读取 brush/effects，不提供这对带持有语义的字段访问入口。留 A10 待证：实际候选、别名持有及同步、宏绑定；下一步从调用方追替换前后引用与取出的引用归还。+0／+2，映射未验收。

<a id="p08-next"></a>
唯一后继 A10-P09：仅静态审查 A10a:96/137/172 三个 realization 转发与其直接接口依赖，不重计表面访问或外部实现。

<a id="p09"></a>
## P09 刷实现转发：有限静态审查

[领取](#p08-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p09-next)。A10a:95–99/136–157/171–175 配 A10b:82–90。三处都直接解引用当前 `m_pSurfaceSource`，此层不判空、不更换字段或持有引用，不据此推定调用侧已保证前置条件。

| 键 | 有限静态合同 |
|---|---|
| A10a:96 | `void`，转发虚调用 `FreeRealizationResources`；不在着色器层自行释放字段。 |
| A10a:137 | 原样转发 cache index、destination、brush context、context state 与 RT creator；`IFC` 传递失败至 Cleanup，`RRETURN` 包装结果，无二次操作。 |
| A10a:172 | `void`，转发虚调用 `RestoreMetaIntermediates`；源注释限定为绘制后 meta render target 清理，方法本身不验证时序。 |

实读 `core/resources/BrushRealizer.h:78–88`：Ensure 为纯虚，另两项为虚；`BrushRealizer.cpp:395–426` 仅证基类 Free 先恢复再释放已实现刷，Restore 交给 PutBack，不替代具体派发。

<a id="a10-ne03"></a>
**A10-NE03**：此前 Abi 根 `BrushRealizer` 命中 `NativeBrushRealizerReader.cs:5–19`，其消费已取得的 realizer，slot 6 调用硬编码 index=0 与 destination=uint.MaxValue，再取刷和效果；不证明三条着色器包装或相同转发合同。留 A10：实际实例／虚槽绑定、前置非空与清理时序；下一步按调用点和动态类型核对两侧派发。+0／+3，外部支持不计。

<a id="p09-next"></a>
唯一后继 A10-P10：仅静态审查 A10a:188/281/405 三个派生构造和 :344 镜面幂设置，创建和接口查询另包。

<a id="p10"></a>
## P10 派生构造与镜面幂设置：有限静态审查

[领取](#p09-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p10-next)。核 A10a:188–193/281–286/343–356/405–410，配 A10b:128/169–171/188–193/218–220。

| 键 | 有限静态合同 |
|---|---|
| A10a:188 | Diffuse 构造仅显式转发 factory 给 `CMILShaderBrush`；体空，其他基类按 C++ 默认初始化。 |
| A10a:281 | Specular 同样转发 factory；构造无 `m_flSpecularPower` 初始化，不能当作已有默认幂；创建路径另审。 |
| A10a:405 | Emissive 同样只转发 factory；体空，无本层刷绑定。 |
| A10a:344 | 将 `float` 原样写入私有字段，未显式校验范围或有限性；`hr` 初值为 S_OK，之后 `API_CHECK` 和 `RRETURN`，不把诊断包装视为输入验证。 |

<a id="a10-ne04"></a>
**A10-NE04**：Abi 根查 `SpecularPower|CMILShader(Diffuse|Specular|Emissive)` 零命中；WpfGfx 搜 `m_flSpecularPower` 同时出现 `api_lightdata.*`，是不同类字段，不据同名认定共享表示。留 A10：候选映射、有效诊断配置、初始化与消费顺序；下一步核创建并追字段消费边。+0／+4。

<a id="p10-next"></a>
唯一后继 A10-P11：仅静态审查 A10a:203/296/420 三个 Create，核工厂调用与失败清理，不重复计下游 setter。

<a id="p11"></a>
## P11 三个创建入口：有限静态审查

[领取](#p10-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p11-next)。核 A10a:202–232/295–330/419–449。三者都无本层空 `**` 防护，先清有效出参，再 new、`IFCOOM`、对新对象 `AddRef`、设置 realizer；成功转移新对象引用并清局部值，失败清理用 `ReleaseInterfaceNoNULL`。不把注释中的 factory 前置当成已证。

| 键 | 差异／直接调用边（`core/resources/`） |
|---|---|
| A10a:203 | Diffuse，仅绑定刷；`diffusematerial.cpp:97–118` 先取 realizer，传 NULL factory 和有效局部出参。 |
| A10a:296 | Specular，绑定刷后将 `double` 窄化为 `float` 调 :344，再发布；`specularmaterial.cpp:106–128` 另传材质幂。 |
| A10a:420 | Emissive，仅绑定刷；`emissivematerial.cpp:78–99` 同样传 NULL factory。 |

三处已读调用点成功时都把创建引用移入 `ppShader`，Cleanup 释放未移走的 shader 与局部 brush；这只证所见调用边，不覆盖所有生产路径。

<a id="a10-ne05"></a>
**A10-NE05**：WpfGfx 搜 `CMILShader(Diffuse|Specular|Emissive)::Create\(` 命中三定义和上述三个调用；复用 P07 的 Abi 创建词检索，无对应入口证据。留 A10：候选绑定、有效计量分配／失败路径及窄化边界；下一步核有效分支和候选的同输入／同失败输出契约。+0／+3；NE01–04 保留。

<a id="p11-next"></a>
唯一后继 A10-P12：仅三个 `HrFindInterface`（A10a:239/363/456）与共享 COM 直接依赖，不计宏展开为显式方法。

<a id="p12"></a>
## P12 三个接口查找：有限静态审查

[领取](#p11-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p12-next)。核 A10a:238–268/362–392/455–485；三者均先检查出参，NULL 为 `E_INVALIDARG`，未知 IID 为 `E_NOINTERFACE` 且本体不清出参；命中均 `static_cast` 并写出相应接口，不 AddRef。

| 键 | 成功分支 |
|---|---|
| A10a:239 | `IID_IMILShader` 或 `IID_IMILShaderDiffuse`。 |
| A10a:363 | `IID_IMILShader` 或 `IID_IMILShaderSpecular`。 |
| A10a:456 | `IID_IMILShader` 或 `IID_IMILShaderEmissive`。 |

`api_base.h:45–48` 声明与 `milcom.h:53–57` 转发配对；`milcom.cpp:63–102` 的 QI 单独处理 IUnknown，成功对返回接口加引用、失败清有效出参，不与直接查找混同。

<a id="a10-ne06"></a>
**A10-NE06**：Abi 根检索 `IMILShader(Diffuse|Specular|Emissive)?\b` 零命中，不据此判全仓缺实现。留 A10：候选 IID、接口偏移／有效 vtable 与身份；下一步核绑定、实际调用方及跨接口身份，不以源码 cast 推断生产布局。+0／+3。

<a id="p12-next"></a>
唯一后继 A10-P13：仅 A10b:136/179/228 三个类型判别，不并入 GetClass。

<a id="p13"></a>
## P13 三个类型判别：有限静态审查

[领取](#p12-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p13-next)。A10b:42 为 const 纯虚，:25–32 是共享枚举；三处覆写均直接返回常量，没有对象状态、输出参数、引用操作或失败分支。

| 键 | 返回枚举项（源码顺序隐式值） |
|---|---|
| A10b:136 | `ShaderDiffuse`（0） |
| A10b:179 | `ShaderSpecular`（2） |
| A10b:228 | `ShaderEmissive`（1） |

<a id="a10-ne07"></a>
**A10-NE07**：Abi 根查 `ShaderTypes|ShaderDiffuse|ShaderEmissive|ShaderSpecular` 零命中。`SHADERTYPES_FORCE_DWORD = MIL_FORCE_DWORD` 是表示线索，不确认生产枚举 ABI，也不把名称相近的渲染阶段当映射。留 A10：候选类型合同及有效架构表示；下一步查消费边与枚举绑定。+0／+3。

<a id="p13-next"></a>
唯一后继 A10-P14：仅 A10b:143/186/235 三个 GetClass 与直接接口声明，不重计 QI 或 GetType。

<a id="p14"></a>
## P14 三个 GetClass：有限静态审查

[领取](#p13-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p14-next)。`include/wgx_render.h:496–542` 声明 IMILShader 继承 IUnknown、GetClass 返回 `CMILShader *`，三个专用接口继承它且无新增声明项。

| 键 | 返回路径 |
|---|---|
| A10b:143 | Diffuse 的 `this` 转为 `CMILShader *`，继承边见 :112–114。 |
| A10b:186 | Specular 同样转为 `CMILShader *`，继承边见 :152–154。 |
| A10b:235 | Emissive 同样转为 `CMILShader *`，继承边见 :202–204。 |

三体均不调用 AddRef 或 QI，不发布拥有引用；不把接口指针、类指针或它们的地址调整判为同值。

<a id="a10-ne08"></a>
**A10-NE08**：沿用 P12 的 Abi 接口名零命中范围，非全仓缺实现结论。留 A10：候选返回类型、借用对象的有效期、调整及 calling convention；下一步核实际消费边和有效架构 vtable。+0／+3；25 个有限显式键均已有审查证据，正式门不动。

<a id="p14-next"></a>
唯一后继 A10-P15：仅 A10 的计量、分配宏、COM 宏、接口与入口包装支持处置；区分展开线索与显式计数。

<a id="p15"></a>
## P15 共享支持处置与有限双向对账

[领取](#p14-next) · [动态](../../reviews/m01-av/index.md#m10-a10-p15-next)。按[原队列 A10](../../plans/m10-abi/queue-001.md#L21)、[物理清单](../../inventory/m10-abi/files-001.md#L31-L32)、[原签名账](checklist-001.md#a10-task)核对；域 A 两个物理键各一次，均归 `M10-S2-A10`。

| 支持键 | 生产者 → 消费者及有限处置 |
|---|---|
| A10a:14、16–19；A10b:14、70/110/150/200 | PCH 包含及 pragma 为编译支持；四个 `MtDefine` 与四个 `MtExtern` 按类配对，挂 `MILApi`。`shared/inc/AvalonDebugP.h:192/214–235`：`PERFMETER` 支路注册 tag 并声明外部 tag，另一支声明／定义为空、`Mt` 提供零值表达式；供本组分配宏使用，不计方法。 |
| A10b:76/126/167/216 | `shared/util/UtilLib/MemUtils.h:221–227/242–244`：四处使用 `ProcessHeap` 及各自 `Mt`；共享体有 6 个重载，普通及数组走 WPFAlloc／WPFFree，placement new 返回原址、配对 delete 仍调用 WPFFree。是 4×6 个文本展开线索，非 24 个新增已定位方法。 |
| A10b:132/175/224 | `core/api/api_base.h:45–48` → `common/shared/milcom.h:53–57`：每处三个 COM 转发体和一个查找声明；三声明配已计 A10a:239/363/456（[P12](#p12)），9 个转发体只列宏线索，不重复计共享实现。 |
| A10b:25–32、42–54；专用接口 | 枚举供 [P13](#p13) 的覆写使用；四个纯虚入口无体；`include/wgx_render.h:496–542` 为 [P14](#p14) 的接口来源、亦供 [P12](#p12) 区分 IID／接口，声明与继承都不另计。 |
| 返回、失败、诊断和引用 | `UtilMisc.h:67–71` 支持 [P07](#p07)–[P11](#p11) 的释放／替换；`common/shared/utils.h:286–325` 区分 DBG 跟踪与非 DBG、两支 API_CHECK 诊断包装；`instrumentationapi.h:242–243/479–488/694–707` 记录返回包装及空指针／失败跳转线索，不以搜索到定义充当生产绑定。 |

| 定位 → 审查回链 | 原签名键（相同前缀的行号合列） |
|---|---|
| [P01](#p01) → [P07](#p07) | A10a:31/48，A10b:57/63 |
| [P02](#p02) → [P08](#p08)、[P09](#p09)、[P13](#p13)、[P14](#p14) | A10a:61/109、96/137；A10b:136、143 |
| [P03](#p03) → [P09](#p09)、[P10](#p10)、[P11](#p11)、[P13](#p13)、[P14](#p14) | A10a:172、188、203；A10b:179/228、186/235 |
| [P04](#p04) → [P12](#p12)、[P10](#p10) | A10a:239、281 |
| [P05](#p05) → [P11](#p11)、[P10](#p10)、[P12](#p12) | A10a:296、344、363 |
| [P06](#p06) → [P10](#p10)、[P11](#p11)、[P12](#p12) | A10a:405、420、456 |

逐键核对 17 个源定义、8 个头内联，共 25 个签名框；定位→签名／审查、反向差集均为 0，重复键、缺审查回链均为 0。原待证 [NE01](#a10-ne01)、[NE02](#a10-ne02)、[NE03](#a10-ne03)、[NE04](#a10-ne04)、[NE05](#a10-ne05)、[NE06](#a10-ne06)、[NE07](#a10-ne07)、[NE08](#a10-ne08) 留 A10。

<a id="a10-ne09"></a>
**A10-NE09**：支持已按所见定义与消费处分类；有效 PCH／编译宏、SDK/架构下的生成签名与身份、计量堆实际绑定仍未验收。下一取证为静态核项目项、PCH 条件与 x86/x64 的实际配置，再判断展开归属，不从文本数量推正式分母。本包 +0／+0；A10 **25／25**、M10 **288／288**，`PendingExpansion`，正式分母 `Unknown / MethodInventoryIncomplete`、正式门未勾、四格 `NotRun`、`Stage3=GlobalLocked`。

<a id="p15-next"></a>
唯一后继 A11-P01：按[原队列 A11](../../plans/m10-abi/queue-001.md#L22)和[物理键](../../inventory/m10-abi/files-001.md#L33-L34)，仅盘点 `api_utils.cpp`／`api_utils.h` 各 :1–80（遇 EOF 即止）；不转移 A10 待证。
