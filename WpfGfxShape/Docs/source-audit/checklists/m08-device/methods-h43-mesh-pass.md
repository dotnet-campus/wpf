# M08 H43：三维网格材质逐遍准备与收尾

<a id="h43-mesh-pass-review"></a>

[组框](checklist-002.md#h43-task) · [原文件键](../../inventory/m08-device/files-002.md#L12) · [H43／S／C6](../../plans/m08-device/queue-001.md#L43)。仅审 `core/hw/hwffshaders.cpp`（a）与 `hwffshaders.h`（b）上与 H58 直接相接的有界职责；行号为签名定位键，不是新 methodId。

| H43a 定义键／签名 | H43b 声明行 | 原生静态 Reviewed：普通图形行为 |
|---|---:|---|
| a:149 `HRESULT CHwFFShader::Finish()` | 75 | 共用收尾只返回 `S_OK`；不清管线、不恢复深度写入、不释放画刷或效果。 |
| a:210 `HRESULT CHwDiffuseShader::SetupPassVirtual(IGeometryGenerator*, CHwPipeline*, UINT)` | 110 | 以 `SourceOver` 初始化传入的管线，原样转交生成器、画刷、效果列表与效果上下文，返回初始化结果。 |
| a:235 `HRESULT CHwDiffuseShader::Begin(CHwSurfaceRenderTarget*, const CMilRectL&, bool)` | 116 | 深度缓冲启用才写 `D3DRS_ZWRITEENABLE=1`；设备调用失败向上传递。 |
| a:265 `CHwShader::LightingValues CHwDiffuseShader::GetRequiredLightingValues() const` | 122 | 返回 `LV_Diffuse`。 |
| a:326 `HRESULT CHwSpecularShader::SetupPassVirtual(IGeometryGenerator*, CHwPipeline*, UINT)` | 157 | 以 `SourceAdd` 交接同组输入；不在这里替换顶点颜色。源码注释解释高光值借用 diffuse 顶点色通路。 |
| a:359 `HRESULT CHwSpecularShader::Begin(CHwSurfaceRenderTarget*, const CMilRectL&, bool)` | 163 | 深度缓冲启用才写 `D3DRS_ZWRITEENABLE=0`；设备调用失败向上传递。 |
| a:389 `CHwShader::LightingValues CHwSpecularShader::GetRequiredLightingValues() const` | 169 | 返回 `LV_Specular`。 |
| a:450 `HRESULT CHwEmissiveShader::SetupPassVirtual(IGeometryGenerator*, CHwPipeline*, UINT)` | 204 | 以 `SourceAdd` 交接同组输入并返回初始化结果；不在此生成光照流。 |
| a:475 `HRESULT CHwEmissiveShader::Begin(CHwSurfaceRenderTarget*, const CMilRectL&, bool)` | 210 | 深度缓冲启用才写 `D3DRS_ZWRITEENABLE=0`；设备调用失败向上传递。 |
| a:505 `CHwShader::LightingValues CHwEmissiveShader::GetRequiredLightingValues() const` | 216 | 返回 `LV_Emissive`，不是返回颜色值；无颜色流及默认材质色处理归 H58。 |

**交接与去重。** 三种 Begin 均不使用目标与矩形；无深度缓冲时都不写状态。三种 Setup 都不读遍号、不提交几何；b:62–64 的成员作为输入转交，本批不审取得、持有或销毁职责。[H58](methods-h58-mesh-shader.md#h58-mesh-shader-review) 已承接 Begin → 选路 → 每遍 Setup／Execute／Render → Finish，逐遍管线昂贵资源释放不在 H43 Finish；[H26](methods-h26-geometry-renderer.md#h26-renderer-review) 的几何写入与提交也不重计。仅 10 个 H43a 定义；H43b 仅配对声明作证，头内构造及宏不计；不打开 builder 内部。

**候选静态对照。** `Core/Direct3D9FixedFunctionMeshShader.cs` 357–366 选择同种混合及照明枚举，413–422 对照深度写入门控；293–327、368–390 分别把遍输入送入固定功能／可编程初始化回调，且固定功能调用显式传 `zBufferEnabled: false`，此接法由共用 Begin 写状态。424–440 将画刷操作及条件效果处理包装为遍输入，不据此认定与原生管线实参、全部效果处理等价。390 的 Finish 回调只返回成功，391–398 的独立释放回调不当作 Finish。生产绑定、实际设备状态与资源交接、候选等价和验收待证；不增加 `Confirmed`／`NotImplemented`。

[权威账](index.md#h43-mesh-pass-local) · [串行续接](../../reviews/m01-av/index.md#m08-h43-mesh-pass-next)。

<a id="h43-ff-lifetime-review"></a>

## `CHwFFShader` 共用材质资源生命周期

| H43a 定义键／签名 | H43b 声明行 | 原生静态 Reviewed：普通生命周期行为 |
|---|---:|---|
| a:42 `CHwFFShader::CHwFFShader(CD3DDeviceLevel1*)`（a:42–51） | 49–51 | 设备指针转交 `CHwShader`；其构造只记录指针（`hwshader.cpp:35–42`）。本层将遍数置 1，画刷、效果列表、效果上下文指针都置空；实际遍记录由 `Init` 加入。 |
| a:62 `CHwFFShader::~CHwFFShader()`（a:62–66） | 53 | 依次对非空画刷和效果列表调用 `Release`，不清写成员；不释放借用的效果上下文。这是对象销毁，非 a:149 的逐遍收尾。 |
| a:78 `HRESULT CHwFFShader::Init(CHwBrush*, IMILEffectList*, const CHwBrushContext&)`（a:77–111） | 55–59 | 断言画刷槽为空；先添加唯一遍记录 `{TRUE, TRUE}`，添加失败即返回，三个成员不被接收。成功后接收既有画刷引用、不 `AddRef`；可选效果列表非空时 `AddRef`；只借用 `&oEffectContext`，上下文必须存活至最后使用。成员见 b:62–64。 |

**工厂与引用边（不计键）。** a:164–198／280–314／404–438（b:93–107／140–154／187–201）的三个派生工厂皆先清输出，分配后 `AddRef` 再调用共用 `Init`；成功把对象引用移交输出并清局部，失败归还仍持有的局部对象引用。头内构造只向基类转交设备，引用宏（b:99／146／193）转发至 `CMILRefCountBase`（`RefCountBase.h:48–59,74–76`）；对象从零引用开始，最后一次 `Release` 删除对象（`RefCountBase.cpp:21–51`）。`UtilMisc.h:68,71` 分别证实效果持有与非空释放的语义。

**取得与归还（不计键）。** `hwsurfrtdata.cpp:388–433,579–699`：从 realizer 无引用读取效果，经 `DeriveHWBrush` 取得硬件画刷并传给对应工厂，成功转交 shader；共用退出处释放 realizer。工厂失败时，`Init` 尚未接收画刷；该调用点的共用退出只见 realizer 释放，不据此宣称画刷在所有失败分支均已归还。`hwsurfrt.cpp:672,748–777,800–815`：绘制入口将返回对象保存在局部，用栈上上下文完成派生和同步绘制，统一 `Cleanup` 释放 shader；记录的是绘制期间的借用与退出释放，不把栈上下文说成 shader 持有，也不要求析构读取它。

**候选静态对照。** `Core/Direct3D9FixedFunctionMeshShader.cs:235–279,337–410,424–440` 可见画刷交接、非零效果句柄增引、独立释放回调（先画刷后效果）及已增引的内存不足清理；`Core/Direct3D9SurfaceRenderTarget.cs:380–384,435–444` 的上下文是值类型，释放由 `Dispose` 触发，而非原生栈地址借用和最后一次 `Release`。仅作静态对照；生产绑定、实际寿命和失败归还、候选等价及验收仍待证。

**去重。** 本批仅 a:42／62／78；声明、内联派生构造、派生工厂、引用宏、外组调用边及既有十键均不增账。不打开 builder。[局部结转](index.md#h43-ff-lifetime-local) · [串行续接](../../reviews/m01-av/index.md#m08-h43-ff-lifetime-next)。

<a id="h43-derived-factories-review"></a>

## 漫反射、高光、自发光：普通派生构造与工厂

| 材质 | H43b 私有内联构造定义 | H43a 工厂定义／H43b 配对声明 |
|---|---|---|
| 漫反射 | b:93 `CHwDiffuseShader(CD3DDeviceLevel1*)`，b:93–96 | a:164 `CHwDiffuseShader::Create`，a:163–198／b:101–107 |
| 高光 | b:140 `CHwSpecularShader(CD3DDeviceLevel1*)`，b:140–143 | a:280 `CHwSpecularShader::Create`，a:279–314／b:148–154 |
| 自发光 | b:187 `CHwEmissiveShader(CD3DDeviceLevel1*)`，b:187–190 | a:404 `CHwEmissiveShader::Create`，a:403–438／b:195–201 |

**同合同，六键原生静态 Reviewed。** 三个构造都只把设备指针传给 `CHwFFShader`，函数体为空。三个 `Create` 都返回 `HRESULT`，接收设备、画刷、可选效果列表、只读效果上下文及对应派生类型的二级出参。先把出参置空，再分配具体派生对象；分配失败走 `IFCOOM`，不进入初始化。分配成功先 `AddRef`，原样转交画刷、效果列表和上下文给共用 `Init`；初始化失败保持空出参，清理只归还仍由局部持有的对象引用并返回失败。成功将该引用移交出参、清空局部，统一清理不再释放它。画刷接收、效果增引与上下文借用回链[共用生命周期](#h43-ff-lifetime-review)；失败分支不把归还派生对象等同于归还画刷。

构造／工厂只新增 a:164／280／404 与 b:93／140／187。工厂头声明、引用／分配宏、跨组调用边和前十三键不重计；生产绑定、候选等价及验收仍待证。

<a id="h43-ordinary-remainder-review"></a>

## 普通显式定义差集

对照 a:1–511 与 b:1–222 的定义，扣除既有十三键与本批六键，唯一余键为 a:123 `HRESULT CHwFFShader::CreateCompatibleVertexBufferBuilder(MilVertexFormat, MilVertexFormatAttribute, CBufferDispenser*, CHwVertexBuffer::Builder**)`（a:122–137／b:67–72）。该重写不使用四个形参、不写 builder 出参、也不创建或调用 builder；仅发出不兼容诊断 `RIP`，随后返回 `E_FAIL`。仅将该显式拒绝体计入原生静态 Reviewed，不打开 builder，也不推断调用方回退。

两文件已定位的普通显式定义差集归零（a 共 17、b 共 3），不是正式方法分母。宏实例／隐式成员、生产调用与实际构建绑定、候选映射和验收未审或待证，依旧留在原账。[本批结转](index.md#h43-derived-factories-local) · [串行续接](../../reviews/m01-av/index.md#m08-h43-derived-factories-next)。
