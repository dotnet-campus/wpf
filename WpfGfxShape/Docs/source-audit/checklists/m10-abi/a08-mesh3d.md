# A08 网格对象有限证据账

Owner `M10-S2-A08` · [原队列](../../plans/m10-abi/queue-001.md#L19) · [物理清单](../../inventory/m10-abi/files-001.md#L27-L28) · [签名账](checklist-001.md#a08-task) · [权威账](index.md#a08-local)。源码前缀 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/api/`；A08a=`api_mesh3d.cpp`，A08b=`api_mesh3d.h`。各批正式状态均以权威账为准。

<a id="p01"></a>
## P01 源／头首窗：仅盘点

[领取](a07-p14-reconciliation.md#next-scope) · [动态](../../reviews/m01-av/index.md#m10-a08-p01-next)。实读 A08a／A08b 各 :1–80。闭合显式定义为零：A08a:37 构造体在位置缓冲分配表达式中截断；体内 :49–52 `DBG` 状态初始化不另计。A08a:16–24 为预编译包含、命名空间和五条 `MtDefine`，A08b:16 为 `MtExtern`。

A08b:22–25 开始 `CMILMesh3D`，继承 `CMILObject`、`IMILMesh3D`；:27–34 构析仅声明；:37–38 两条类内宏记支持待核；:40–76 `Create`、`PrecomputeLighting`、四条 `Copy*From` 为声明，:78–80 `CloneMesh` 声明跨窗。`STDMETHOD` 在此不另造方法键。+0 定位／+0 有限静态 Reviewed；不迁移 A07 原待证。

<a id="p01-next"></a>
唯一后继 A08-P02：仅盘点 A08a:81–240 及 A08b:81–226（EOF），按每个连续窗口记录闭合签名；接起于 A08a:37 的构造体和 A08b:78 的声明，跨批截断定义只在闭合后计入。不得扩到其他文件。

<a id="p02"></a>
## P02 源／头续窗：仅盘点

[领取](#p01-next) · [动态](../../reviews/m01-av/index.md#m10-a08-p02-next)。实读 A08a:81–160、161–240（工具分页不改变窗口），A08b:81–160、161–226（EOF）。闭合定义：

| 键（定义范围） | 原签名（宏保留或注明所示返回型） |
|---|---|
| A08a:37（37–124） | `CMILMesh3D::CMILMesh3D(__in_ecount_opt(1) CMILFactory *pFactory, UINT cVertices, UINT cIndices, __out_ecount(1) HRESULT *result)`；体内 DBG。 |
| A08a:133（133–141） | `CMILMesh3D::~CMILMesh3D()`；头 :34 声明为 virtual。 |
| A08a:151（150–178） | `__checkReturn HRESULT CMILMesh3D::Create(__in_ecount_opt(1) CMILFactory *pFactory, UINT cVertices, UINT cIndices, __deref_out_ecount(1) IMILMesh3D **ppIMesh3D)`；头 :40 为 static 声明。 |
| A08a:189（188–201） | `MIL_FORCEINLINE void CalculateNormal(__in_ecount(1) const vector3 &vec3V0, __in_ecount(1) const vector3 &vec3V1, __in_ecount(1) const vector3 &vec3V2, __out_ecount(1) vector3 *pvec3Normal)`；自由函数独立排批。 |
| A08b:97（97–98） | `STDMETHOD_(UINT, GetNumVertices)(THIS_) const` |
| A08b:100（100–107） | `STDMETHOD_(void, GetPositions)(__deref_outro_bcount(cbSize) const dxlayer::vector3* &buffer, __out_ecount(1) size_t &cbSize) const` |
| A08b:109（109–116） | `STDMETHOD_(void, GetNormals)(__deref_outro_bcount(cbSize) const dxlayer::vector3* &buffer, __out_ecount(1) size_t &cbSize) const` |
| A08b:118（118–125） | `STDMETHOD_(void, GetTextureCoordinates)(__deref_outro_bcount(cbSize) const dxlayer::vector2* &buffer, __out_ecount(1) size_t &cbSize) const` |
| A08b:127（127–134） | `STDMETHOD_(void, GetIndices)(__deref_outro_bcount(cbSize) const UINT* &buffer, __out_ecount(1) size_t &cbSize) const` |
| A08b:136（136–143） | `STDMETHOD_(void, GetDiffuseColors)(__deref_outro_bcount(cbSize) const DWORD* &buffer, __out_ecount(1) size_t &cbSize) const` |
| A08b:145（145–152） | `STDMETHOD_(void, GetSpecularColors)(__deref_outro_bcount(cbSize) const DWORD* &buffer, __out_ecount(1) size_t &cbSize) const` |
| A08b:154（154–168） | `STDMETHOD(SetPosition)(UINT index, __in_ecount(1) const dxlayer::vector3 &position)` |
| A08b:172（172–173） | `UINT GetNumIndices() const` |
| A08b:184（184–187） | `void InvalidateColorCache()` |

A08a:212 `CalculateNormals` 有 DBG 断言且跨窗，暂不计。A08b:78–95 结束 `CloneMesh` 声明并定位两条通知与 `GetBounds` 声明；:175–182、190–192 四条仅声明；:194–223 是成员存储（末两成员仅 DBG）。宏显式体与宏生成支持分开，不推定有效 ABI。+14 定位／+0 有限静态 Reviewed；14 键均 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。

<a id="p02-next"></a>
唯一后继 A08-P03：仅盘点 A08a:241–560，分为四个连续 80 行窗；接 :212 截断体，不补读其他文件。

<a id="p03"></a>
## P03 源中段：仅盘点

[领取](#p02-next) · [动态](../../reviews/m01-av/index.md#m10-a08-p03-next)。实读 A08a:241–560，按登记的连续窗口归属：

| 窗／闭合键 | 原签名及边界 |
|---|---|
| 241–320／A08a:212（211–286） | `void CMILMesh3D::CalculateNormals()`；头 :190 声明，体内 DBG；:296 跨窗。 |
| 321–400／无闭合 | :355–366 `auto canDecomposeMatWorldViewTransform = [&matWorldViewTransform]()->bool` 为嵌套 lambda，带 `dxlayer_exception` 分支；归所属体闭合窗单列，不把 :368 的调用再计。 |
| 401–480／A08a:296（295–456） | `HRESULT CMILMesh3D::PrecomputeLighting(__in_ecount(1) const CMILMatrix *pmatWorldTransform, __in_ecount(1) const CMILMatrix *pmatViewTransform, __in_ecount(1) CMILLightData *pLightData)`；头 :47 声明。 |
| 401–480／A08a:355（355–366） | `CMILMesh3D::PrecomputeLighting` 局部 `canDecomposeMatWorldViewTransform`，`[&matWorldViewTransform]()->bool`，嵌套可执行键，非 COM 槽。 |
| 481–560／A08a:469（468–502） | `HRESULT CMILMesh3D::CopyPositionsFrom(__in_bcount(cbSize) const vector3* pVertexPositions, size_t cbSize)`；头 :54，体内 DBG。 |
| 481–560／A08a:518（517–545） | `HRESULT CMILMesh3D::CopyNormalsFrom(__in_bcount_opt(cbSize) const vector3* pVertexNormals, size_t cbSize)`；头 :60。 |

A08a:560 仅下一定义开头；声明、调用及控制分支不重计。+5 定位／+0 有限静态 Reviewed（4 成员、1 嵌套），均 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。

<a id="p03-next"></a>
唯一后继 A08-P04：仅盘点 A08a:561–959（EOF），按 :561–640、641–720、721–800、801–880、881–959 分窗；接 :560 定义，闭合后一次计入，不读其他文件。

<a id="p04"></a>
## P04 源尾：仅盘点

[领取](#p03-next) · [动态](../../reviews/m01-av/index.md#m10-a08-p04-next)。实读 A08a:561–959（确认 EOF）：

| 闭合窗／键（定义范围） | 原签名及头配对 |
|---|---|
| 561–640／A08a:560（559–598） | `HRESULT CMILMesh3D::CopyTextureCoordinatesFrom(__in_bcount_opt(cbSize) const vector2* pVertexTextureCoordinates, size_t cbSize)`；头 :66。 |
| 641–720／A08a:614（613–653） | `HRESULT CMILMesh3D::CopyTextureCoordinatesFromDoubles(__in_bcount_opt(cbSize) const MilPoint2D *pVertexTextureCoordinates, size_t cbSize)`；头 :179。 |
| 641–720／A08a:665（664–695） | `HRESULT CMILMesh3D::CopyIndicesFrom(__in_bcount(cbSize) const UINT *rgIndices, size_t cbSize)`；头 :72；体内 DBG。 |
| 721–800／A08a:705（704–736） | `HRESULT CMILMesh3D::CloneMesh(__deref_out_ecount(1) IMILMesh3D **ppIMesh3D)`；头 :78。 |
| 721–800／A08a:748（747–762） | `void CMILMesh3D::NotifyPositionChange(BOOL fCalculateNormals)`；头 :83；体内 DBG。 |
| 721–800／A08a:773（772–785） | `void CMILMesh3D::NotifyIndicesChange(BOOL fCalculateNormals)`；头 :88；体内 DBG。 |
| 801–880／A08a:796（795–813） | `HRESULT CMILMesh3D::GetBounds(__out_ecount(1) MilPointAndSize3F *pboxBounds)`；头 :93。 |
| 801–880／A08a:824（823–839） | `HRESULT CMILMesh3D::GetTextureCoordinateBounds(__out_ecount(1) CRectF<CoordinateSpace::BaseSampling> *pTextureCoordinateBounds)`；头 :175，形参名不同。 |
| 881–959／A08a:850（849–931） | `HRESULT CMILMesh3D::CalculateBounds()`；头 :192；异常分支在体内。 |
| 881–959／A08a:938（937–957） | `HRESULT CMILMesh3D::HrFindInterface(__in_ecount(1) REFIID riid, __deref_out void **ppvObject)`；头 :37 宏为待核声明入口。 |

+10 定位／+0 有限静态 Reviewed；均 `SourceLocated / NeedsEvidence(mapping) / NotReviewed / NoneRecorded`。两物理文件的文本窗到 EOF，共定位 19 源键（含自由函数、嵌套体各一）、10 头显式内联。宏展开、有效配置、ABI 和候选不据文本窗结清。后续有限审查按构析与创建、缓冲读取、缓冲写入与克隆、通知与边界、法线/光照、接口、独立自由函数分片，支持单列，最后双向对账；本段不授权并行或其它组。

<a id="p04-next"></a>
唯一后继 A08-P05：构造、析构和创建职责片，仅 A08a:37／133／151；配头 :27–45，按 K4 有界核候选，并仅追该片直接需要的依赖；`CloneMesh` 不并入。

<a id="p05"></a>
## P05 构析与创建

[领取](#p04-next) · [原签名](#p02)。实读 A08a:37–178、A08b:27–45，及原调用 `core/resources/meshgeometry3d.cpp:128–150`（:137 传空 factory，成功后转具体类型并填数据）。

| 键 | 有限静态结论 |
|---|---|
| A08a:37 | 基类接收 factory；先初始化指针/状态（含 DBG 标记），再用 `SizeTMult` 逐个算位置、法线、UV、索引字节数。零顶点/索引跳过对应分配；颜色延迟分配。乘法或分配报错经清理标签写入 `*result`，部分分配由创建者失败路径回收。 |
| A08a:133 | 析构在 `ProcessHeap` 释放六个缓冲；未分配槽由构造初始化为空。空指针释放和堆绑定依赖 `WPFFree` 合同，不在这里断言实际配置。 |
| A08a:151 | 断言输出指针；`new` 后先查空，再查构造结果。成功 `AddRef` 后才写接口并清局部；失败 `delete` 局部，源码未主动清调用方输出。调用约定及 `new` 的有效行为不由宏名推定。 |

<a id="a08-ne01"></a>
**A08-NE01（A08 原归属）**：在实际候选根 `WpfGfxShape/Code/WpfGfxShape/Abi` 有界检索 `CMILMesh3D|IMILMesh3D|CreateMesh|CloneMesh`，无对应命中；补查 `mesh|projected|triangle`，实读 `ProjectedBoundsExports.cs:9–46`（已有盒的投影，不创建对象）、`BitmapRenderTargetExports.Internal.cs:141–142`（绘制槽接收 opaque mesh 后返回 `NotImplemented`，不是创建入口）。未建立等价或缺实现结论。保留工厂/引用寿命、堆和失败输出待证；下一取证是追候选资源创建→对象→释放和生产分配宏，再核双架构合同。三签名静态交付，+0 定位／+3 Reviewed。

<a id="p05-next"></a>
唯一后继 A08-P06：缓冲数目与几何借用视图，仅 A08b:97／100／109／118／127；使用本包有界候选证据并补该片搜索，不审颜色或索引数。

<a id="p06"></a>
## P06 几何借用视图

[领取](#p05-next) · [原签名](#p02)。实读 A08b:97–134，配 A08a:54–69、133–141；消费者 `hw3dgeometrystreambuffer.cpp:1266–1281` 用字节数对顶点/索引数做断言，`hwshader.cpp:135–150` 直接借法线。以下四个出参对仅赋内部 const 指针和字节数，不复制、不转移所有权、不留引用；无状态检查、错误返回或显式同步；空缓冲可原样传出。

| 键 | 独立合同 |
|---|---|
| A08b:97 | `GetNumVertices` 按值返回原顶点计数，空网格可为零，不做有效三角形验证。 |
| A08b:100 | `GetPositions` 输出位置 `vector3` 指针及 `m_cbPositions`，与顶点计数消费者配对。 |
| A08b:109 | `GetNormals` 输出法线 `vector3` 指针及 `m_cbNormals`，不生成或归一化。 |
| A08b:118 | `GetTextureCoordinates` 输出 UV `vector2` 指针及 `m_cbTextureCoordinates`，不计算 UV 边界。 |
| A08b:127 | `GetIndices` 输出 `UINT` 指针及 `m_cbIndices`；无索引路径由消费者区分。 |

<a id="a08-ne02"></a>
**A08-NE02**：在 P05 同一 Abi 根查五个方法名及 `vertexBuffer|indexBuffer` 无命中；[相邻绘制与投影边](#a08-ne01)不证明借用视图。留 A08 待证：视图寿命、尺寸、空缓冲和生产槽；下一步沿候选绘制上游追把手到缓冲绑定并核 ABI。+0／+5。

<a id="p06-next"></a>
唯一后继 A08-P07：A08b:136／145／172／184，颜色视图、索引计数与缓存失效；仅追相关直接边。

<a id="p07"></a>
## P07 颜色视图、索引计数与缓存失效

[领取](#p06-next) · [原签名](#p02)。实读 A08b:136–152、172–187；配 A08a:54–74、316–342、445–450，及 `hwshader.cpp:225–255`、P06 索引消费边。四体无显式错误分支、锁或回调。

| 键 | 独立合同 |
|---|---|
| A08b:136 | 输出内部 diffuse `const DWORD*` 与对应字节数，不复制/加引用或触发生成；构造后可为空。 |
| A08b:145 | 输出内部 specular `const DWORD*` 与对应字节数；着色器按光照模式选择两视图，不互作替代。 |
| A08b:172 | 按值返回 `m_cIndices`，不检查有效索引或改写零计数。 |
| A08b:184 | 仅写 `m_fIsColorCacheValid=false`，不释放颜色、重算边界或光照；两文件内未见把该标志写成 true，不将缓存命中伪作已证。 |

<a id="a08-ne03"></a>
**A08-NE03**：同一 Abi 根查 `GetDiffuseColors|GetSpecularColors|GetNumIndices|InvalidateColorCache|colorCache` 无命中，[绘制槽](#a08-ne01)不能证明颜色数据寿命或失效顺序。保留 A08；后续追预计算→消费→材质变化及候选对应调用链，核视图 ABI 和缓存有效状态。+0／+4。

<a id="p07-next"></a>
唯一后继 A08-P08：位置、法线、索引写入片，仅 A08a:469／518／665 及 A08b:154；法线生成仅记录调用边。

<a id="p08"></a>
## P08 位置、法线与索引写入

[领取](#p07-next) · [原签名](#p02)／[中段](#p03)／[源尾](#p04)。实读 A08a:468–545、664–695，A08b:154–168；配 `meshgeometry3d.cpp:146–180`，上游按裁定数供数据并先归一化调用方的法线。四体皆写对象自有缓冲，无输入所有权转移或显式锁。

| 键 | 独立合同 |
|---|---|
| A08a:469 | 目标字节数为零直接成功；否则仅非空且字节精确匹配才 `memcpy`，失效边界并置 DBG 位置标志；拒绝返回 `E_INVALIDARG`。 |
| A08a:518 | 无输入或短输入先生成法线；若两端指针存在，再按 `min` 字节数覆写（不要求元素对齐，也不归一化输入），返回 `S_OK`；缺失剩余条目的行为取决于生成路径。 |
| A08a:665 | 目标字节数非零时要求非空和精确长度，复制后仅置 DBG 索引标志；长度错误返回 `E_INVALIDARG`；空目标成功。这里不逐项检查索引值。 |
| A08b:154 | 索引小于顶点计数才赋位置并返回 `S_OK`，否则 `E_INVALIDARG`；不自动做边界失效或通知。 |

<a id="a08-ne04"></a>
**A08-NE04**：Abi 根查四个方法名，仅 `MediaExports.cs:37–38` 的同名播放定位；K4 `PixelBufferExports.cs:9–45` 是位/行复制与跨度校验，不是网格写入。保留 A08 的候选写入、索引验证责任、字节对齐与失效顺序待证；后续沿资源输入到候选缓冲写入核触发条件、错误和状态；不把同名或拷贝判作等价/缺失。+0／+4。

<a id="p08-next"></a>
唯一后继 A08-P09：两种 UV 写入及克隆，仅 A08a:560／614／705；其它写入只回链。

<a id="p09"></a>
## P09 UV 写入与克隆

[领取](#p08-next) · [原签名](#p04)。实读 A08a:559–653、704–736，配 A08b:66–81、179–182；原资源装配 `meshgeometry3d.cpp:137–143` 走 double 路径。

| 键 | 独立合同 |
|---|---|
| A08a:560 | 有 UV 存储时，非空输入须精确匹配字节数，否则 `E_INVALIDARG`；空输入整块清零。无存储成功，不转所有权，也不动边界有效位。 |
| A08a:614 | 以整条 `MilPoint2D` 计可读数，忽略余字节和多余条目，逐分量转 `float`，缺项或空输入补零；无存储不写，总体 `S_OK`，无数值范围检查和边界失效。 |
| A08a:705 | 同 factory、顶点及索引数新建，依序复制位置、法线、UV、索引，不复制已算颜色或边界；成功才转出局部引用，失败 Release，未主动写输出。空网格有顶点缓冲断言，索引允许为空；没有显式锁。 |

<a id="a08-ne05"></a>
**A08-NE05**：Abi 根查 `CopyTextureCoordinatesFrom|CloneMesh|uvBuffer` 无命中；K4 `TileMappingExports.cs:10–36` 做画刷矩形映射，不持有或复制网格。留 A08 待证：候选 UV 转换/边界耦合、克隆失败释放与 ABI；后续追候选对象复制及 UV 消费，区分空/短/非有限输入，不认为映射缺失已证。+0／+3。

<a id="p09-next"></a>
唯一后继 A08-P10：通知与边界，仅 A08a:748／773／796／824／850；配声明和 K4 区分本地盒与投影。

<a id="p10"></a>
## P10 通知与边界

[领取](#p09-next) · [原签名](#p04)。实读 A08a:747–931、A08b:83–95、175–177、190–192，及 `core/common/3dutils.cpp:448–475`：先取本地盒和 UV 矩形，再做投影/采样估算。无显式锁、对象所有权转移或回调。

| 键 | 独立合同 |
|---|---|
| A08a:748 | 清共同边界有效位、置 DBG 位置标志，可选重算法线；无 HRESULT 或颜色失效。 |
| A08a:773 | 置 DBG 索引标志、可选重算法线；与位置通知不同，不清边界有效位。 |
| A08a:796 | 无有效缓存时重算；失败传播且不写输出，成功值复制三维盒；输出指针仅断言。 |
| A08a:824 | 共用同一有效位及重算；失败不写输出，成功值复制 BaseSampling UV 矩形，体内无输出指针检查。 |
| A08a:850 | 先清有效位；有顶点计算三维盒，空则赋空盒；dxlayer 异常取具体 HRESULT，提取失败转 `E_FAIL`。三维成功才按 UV 分量 min/max（空 UV 则空矩形）写缓存并置有效；非空 UV 首项依赖构造/计数合同。 |

<a id="a08-ne06"></a>
**A08-NE06**：Abi 根查询上述名称仅返回 `Drawing.cs` 中 `TargetBounds` 文本邻近项；[K4 投影](#a08-ne01)消费已给的盒而不负责网格有效位。A08 留边界缓存、非有限输入、异常和候选槽待证；后续追写入/通知→盒→投影，验证仅改 UV 后下一次查询的预期及错误传播。+0／+5。

<a id="p10-next"></a>
唯一后继 A08-P11：仅 A08a:212／296／355，法线批处理、光照缓存与局部判定；自由函数 :189 仅作直接边，接口不并入。

<a id="p11"></a>
## P11 法线批处理与光照

[领取](#p10-next) · [原签名](#p03)。实读 A08a:188–456，配 A08b:47–52、190；直接依赖 `3dutils.cpp:821–841` 均值/epsilon 判定、`matrix_dx9.hpp:86–98` 与 `matrix_xm.hpp:134–142` 的分解返回值和失效差异。无显式锁；正常路径写对象缓冲，并经传入的 `CMILLightData` 修改光照空间/相机。

| 键 | 独立合同 |
|---|---|
| A08a:212 | 无位置或法线缓冲不写。DBG 断言位置/索引已设；按整三元组遍历。索引路线先清零、累加面法线、再逐顶点归一；非索引路线直接写三点，不补尾项。不做本地索引值校验或退化向量分流。 |
| A08a:296 | 无顶点或两类光照均关则成功不算；缓存无效时按模式延迟分配颜色，溢出/空分配经 HRESULT 路径返回。模型空间路线取逆并缩放灯，另一条用带行列式符号的转置伴随矩阵变换法线；各自按顶点取贡献。逆矩阵的异常不在分解捕获内，本地也未置颜色有效位。 |
| A08a:355 | 引用捕获 world-view，仅以 `dxlayer_exception` 区分 false；丢弃返回的缩放、旋转和平移元组。后续 `vec3Scale` 没有收到这个返回值：源码可证数据未接入，不能据注释认定符合均匀缩放判定。DX9 包装抛分解错误，XMath 包装忽略布尔结果，实际生产后端另证。 |

<a id="a08-ne07"></a>
**A08-NE07**：Abi 根查 `PrecomputeLighting|CalculateNormals|canDecomposeMatWorldViewTransform|LightContribution|normalMatrix` 未命中；[绘制槽](#a08-ne01)不证明谁负责计算。留 A08 待证：退化或非有限法线、有效后端默认构造、奇异矩阵、缓存与候选映射；后续查生产绑定并追资源到贡献，分别核有索引/无索引及分解成败时的可观测输出。+0／+3。

<a id="p11-next"></a>
唯一后继 A08-P12：仅自由函数 A08a:189，核面法线与两条原消费边；不纳入接口或共享分配。

<a id="p12"></a>
## P12 面法线自由函数

[领取](#p11-next) · [完整签名](#p02)。实读 A08a:188–201、242–251、273–282。`A08a:189` 用同一顶点 V0 分别减 V1/V2，依该顺序叉积后归一并写输出；索引分支累加，非索引分支赋三个顶点。无本地空指针、共线/重合或非有限检查；不返回 HRESULT、不保留指针或申请缓冲。DX9/XMath 的 `vector3` 分别有归一与叉积包装（`vector3_dx9.hpp:99/158`、`vector3_xm.hpp:142/200` 定位），共享实现不在 A08 重计。

<a id="a08-ne08"></a>
**A08-NE08**：Abi 根查 `CalculateNormal\b|CrossProduct|Vector3\.Cross|Vector3\.Normalize` 未命中；[K4 投影与绘制边](#a08-ne01)不证明面法线。下一步核生产绑定和零叉积/非有限行为，并在候选几何生成链找决定绕序及退化输出的入口。留 A08 待证，+0／+1。

<a id="p12-next"></a>
唯一后继 A08-P13：仅 A08a:938 接口查询；核 A08b:37 与原基类调用边，按 K0 识别候选边界，不重复 A01。

<a id="p13"></a>
## P13 网格接口查询

[领取](#p12-next) · [原签名](#p04)。实读 A08a:937–957、A08b:37、`api_base.h:45–49`、`milcom.h:53–57`、`milcom.cpp:63–102`。`A08a:938` 仅在 IID 匹配时以 `static_cast<IMILMesh3D*>` 输出调整后的接口指针，否则 `E_NOINTERFACE`，本体不清输出、不 AddRef，输出地址仅断言。共享 `InternalQueryInterface` 另处理空地址/IUnknown、成功 AddRef、失败清空；不把这些行为转记为本体，也不重复共享基类方法。

<a id="a08-ne09"></a>
**A08-NE09**：Abi 根查 `IID_IMILMesh3D|IMILMesh3D|HrFindInterface` 无命中；读 K0 `ComIdentityExports.cs:11–23`，候选检查实例/输出、清输出再透传 vtable 槽 0，AddRef/Release 分走槽 1/2，不能证明网格 IID 身份或对象布局。待追候选对象提供方的 IID 表、this 调整和成功持有/失败输出，核 x86/x64 槽。留 A08 待证，+0／+1。

<a id="p13-next"></a>
唯一后继 A08-P14：两文件共享支持及宏生成边（含接口转发、计量堆、预编译与有效配置）；不扩审宏模板 owner，不重复 P13。

<a id="p14"></a>
## P14 两文件共享支持

[领取](#p13-next)。实读 A08a:16–24、49–52、80–118，A08b:16、22–38、220–224；直接核 `precomp.hpp:45–46`、`api_include.h:64–71`、`api_base.h:45–49`、`milcom.h:53–57`、`MemUtils.h:221–246`、`AvalonDebugP.h:193–235`。

| 原落点 | 支持合同及边界 |
|---|---|
| A08a:16／A08b:22–24 | `precomp.hpp` → `api_include.h` → `api_mesh3d.h` 是文本接线，类同时继承 `CMILObject` 与 `IMILMesh3D`；不证明生产 PCH、槽顺序或 this 调整。 |
| A08a:19–24／A08b:16 | 五个 meter 定义、一个类 meter 外部声明；`PERFMETER` 下定义经 `DbgExMtRegister` 初始化，全关分支定义/外声明为空，`Mt` 给零语义。类 meter 喂对象 `new`，组件 meter 喂缓冲；颜色分配现场 :324/:337 也用 `MMeshIndexData`。全局初始化不是六个方法。 |
| A08b:37 | `DECLARE_MIL_OBJECT` 声明已有 :938，并经 `DECLARE_COM_BASE` 生成三条可执行转发：`ULONG AddRef(void)`、`ULONG Release(void)`、`HRESULT QueryInterface(REFIID, void**)`。只登记展开线索，模板/基类实现仍回原 owner，:938 不重复。 |
| A08b:38 | `DECLARE_METERHEAP_ALLOC(ProcessHeap, Mt(CMILMesh3D))` 可见六个可执行重载：标量/数组 `operator new(size_t)` 和 `operator delete(void*)`，以及 placement `operator new(size_t, void*)`／`operator delete(void*, void*)`。普通/数组分配传预设堆和 meter，普通/数组释放走该堆，placement new 返回给定地址、对应 delete 调 `WPFFree`。这些是类内宏实例线索，不当作已审显式键。 |
| A08a／A08b 的 DBG 限定 | 源的设置/断言与头尾两成员是条件状态，不增加显式方法；有效 DBG、计量堆错误注入开关、生成结果和接口宏调用约定尚未核实。 |

<a id="a08-ne10"></a>
**A08-NE10（留 A08）**：共享模板位置已见，九个类内可执行入口仍需以有效预处理产物核签名、配置、实际绑定及原分母，并单独核 meter 初始化、空分配/释放和 x86/x64 接口。候选 A08 绑定沿 [P05](#a08-ne01)、[P13](#a08-ne09) 留待证；不以通用 COM 导出证明网格生产配置。本包有限支持处置 +0 定位／+0 有限静态 Reviewed，正式支持门未勾。

<a id="p14-next"></a>
唯一后继 A08-P15：对账 P01–P04 有限显式/嵌套键、P05–P13 签名交付、P14 支持和 A08-NE01–NE10；不把宏线索计入有限显式分母。

<a id="p15"></a>
## P15 有限双向对账

[领取](#p14-next) · [原队列](../../plans/m10-abi/queue-001.md#L19) · [物理清单](../../inventory/m10-abi/files-001.md#L27-L28) · [独立签名账](checklist-001.md#a08-task)。逐键从盘点表查签名框及审查，再从审查反查盘点和签名框；表中行号继承列首文件 ID。

| 盘点包 | A08a 行号→审查包 | A08b 行号→审查包 |
|---|---|---|
| [P01](#p01) | 无闭合；:37 到 P02 才登记 | 无闭合；:78 定为声明 |
| [P02](#p02) | 37/133/151→[P05](#p05)，189→[P12](#p12) | 97/100/109/118/127→[P06](#p06)，136/145/172/184→[P07](#p07)，154→[P08](#p08) |
| [P03](#p03) | 212/296/355→[P11](#p11)，469/518→[P08](#p08) | — |
| [P04](#p04) | 560/614/705→[P09](#p09)，665→[P08](#p08)，748/773/796/824/850→[P10](#p10)，938→[P13](#p13) | — |

正向核得源 19（其中一个自由函数、一个嵌套体）与头 10；反向按 P05→P13 分别核得 3、5、4、4、3、5、3、1、1，与同一批 29 个已勾签名一一对应。两向差集、重复键及缺审查链接均为零。跨窗归闭合包，不重计声明、共享模板、调用或宏声明的 :938。

[P14](#p14) 源／头均有支持路径；[A08-NE01](#a08-ne01)、[02](#a08-ne02)、[03](#a08-ne03)、[04](#a08-ne04)、[05](#a08-ne05)、[06](#a08-ne06)、[07](#a08-ne07)、[08](#a08-ne08)、[09](#a08-ne09)、[10](#a08-ne10) 均在 A08 原包与签名/权威账可回查，全部未关闭。九个宏入口线索不在本轮显式键集合；不迁移 A07 或其他 owner 待证。+0／+0，正式分母 `Unknown / MethodInventoryIncomplete`；A08 `PendingExpansion`、正式门未勾、四格 `NotRun`、`Stage3=GlobalLocked`。

<a id="p15-next"></a>
唯一后继 A09-P01（仅登记）：按[原队列](../../plans/m10-abi/queue-001.md#L20)及[物理清单](../../inventory/m10-abi/files-001.md#L29-L30)，仅盘点 A09a=`api_renderstate.cpp`、A09b=`api_renderstate.h` 各 :1–80（不足至 EOF）；显式定义、声明、宏、截断体分列，不审查、不迁移 A08 待证。
