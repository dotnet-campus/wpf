# M08 H69 普通共享资源取用与显式差集

<a id="h69-ordinary-remainder-review"></a>

承接[唯一串行入口](../../reviews/m01-av/index.md#h69-destination-texture-next)，仅核 H69 自有入口的普通分流、输出和归还。下列各键为 `SourceLocated / Reviewed`（原生有限静态）；签名省略 SAL。跨组资源实现只回链。

## 目标纹理与轻量取用

- [H69a:712 `GetHwDestinationTexture(CHwSurfaceRenderTarget *, CMILSurfaceRect const &, CMILSurfaceRect const *, UINT, CHwDestinationTexture **)`][dest]：先查询目标格式；PBGRA32bpp 走 PBGRA 池，否则走 BGR 池（仅断言为 BGR32bpp，不另返回格式错误）。取得包装后原样传入目标、目标矩形、子矩形指针和数量调用 `SetContents`。查询、所选池取用或填充失败均不写调用方槽；已取得的局部引用由共同出口 `Release`，并不保证立即销毁。成功才写输出并清局部，不额外增引用。复用 [H40 获取／归还](methods-h40-destination-texture-pool.md#h40-destination-texture-pool-review)和 [H68 输出边](checklist-003.md#h68-bitmap-output-review)，不重计池或填充定义；包装取到不代表填充成功。
- [H69a:772 `GetScratchHwBoxColorSource(MILMatrix3x2 const *, CHwBoxColorSource **)`][box]：未缓存时按设备创建，失败不写调用方槽；复用时 `DBG` 才检查多引用。每次成功先更新同一个对象的上下文，再写输出并 `AddRef`；共享对象保留自己的持有份额，不保证每次返回独立对象。
- [H69a:815 `GetScratchDrawBitmapBrushNoAddRef(CMILBrushBitmap **)`][bitmap]：首次惰性创建，失败直接返回且输出未写；复用只有 `DBG` 多引用断言。成功返回共享成员的借用指针，不 `AddRef`，也不在此重设画刷内容。[H68 `DrawBitmap`](checklist-003.md#h68-2d-state-review)仅作消费边。
- [H69a:259 `GetHwShaderCache(CHwShaderCache **)`][cache]：空槽才以设备创建缓存；创建失败在写调用方槽之前退出，成功输出成员并 `AddRef`。不解释缓存内部搜索、编译或失效；[H60 既有证据](methods-h60-cache-key.md)不重计。
- [H69a:848 `GetSoftwareFallback(CHwSoftwareFallback **, HRESULT)`][fallback]：入场先将输出置空；首用分配并初始化，初始化失败删除半成品并清成员，允许后续再尝试。成功或复用时输出成员借用指针；不转移共享对象的删除责任。ETW 启用时按原始原因记录显存不足或一般意外回退，跳过 `E_NOTIMPL` 和 `WGXERR_DEVICECANNOTRENDERTEXT`；原因参数不代替本次返回 HRESULT。软件绘制仍留 H82。
- [H69b:98 `GetSolidColorTexture(MilColorF const &, CHwSolidColorTextureSource **)`][solid]：原样转发色值、输出槽与池的 HRESULT，不自行清槽、增减引用或推进游标。[H66 取用与复位](methods-h66-solid-color-texture-source-pool.md#h66-solid-color-texture-source-pool-review)不重计。
- [H69b:145 `GetScratchFillShape()`][fill]、[H69b:152 `GetScratchSnapShape()`][snap]、[H69b:159 `GetScratchWidenShape()`][widen]：分别返回本对象三个不同 `CShape` 成员的可变借用地址；不构造副本、不清空，也不交出所有权。
- [H69b:169 `GetScratchPoints()`][points]、[H69b:175 `GetScratchTypes()`][types]：分别返回点数组和类型数组成员的可变借用地址；不清元素、不扩容，不延长成员寿命。

## 同组普通资源选择的剩余入口

- [H69a:291 `GetCachedBrush(CMILBrush *, CHwBrushContext const &, CHwBrush **)`][cached-brush]：先清输出；既非线性渐变也非径向渐变、无缓存索引或槽空时无命中。取资源错误传播；已有引用的画刷重新应用上下文失败时尝试清槽（不以清槽错误覆盖原错），并释放取到的引用；成功转交该引用，不额外增引用。
- [H69a:388 `DeriveHWBrush(CMILBrush *, CHwBrushContext const &, CHwBrush **)`][brush]：先清输出，缓存成功且非空才短路；无命中或缓存错误均继续调用画刷池，前一缓存 HRESULT 不作为返回值。返回池的结果，成功非空／失败为空是此处断言，不是额外修复输出的逻辑。
- [H69a:446 `DeriveHWTexturedColorSource(CMILBrush *, CHwBrushContext const &, CHwTexturedColorSource **)`][textured]：先清输出；纯色取池中的纹理色源并转交所得引用，线性／径向渐变先取画刷再请求其纹理色源，位图分支直接委托位图色源派生；其余类型返回 `E_NOTIMPL`。渐变临时画刷在共同出口归还；不推定各下游错误均具有相同的输出合同。
- [H69a:579 `DeriveHWShader(CMILShader *, CHwBrushContext const &, CHwShader **)`][shader]：先清输出并复位纯色色源池游标；就漫反射、镜面反射和自发光取实化器，取画刷时请求将空画刷化为透明画刷，取得借用的效果列表，再派生硬件画刷并分流至对应工厂，成功后才写着色器输出。共同出口释放实化器；不在此另行释放硬件画刷，工厂接收／失败归还沿用 [H43 证据](index.md#h43-derived-factories-local)。`NO_DEFAULT` 分支不记为显式 HRESULT 拒绝；不打开材质、绘制或着色器发射链。

## 差集与保留项

H69a 的 16 个普通类外显式定义中，[生命周期旧账](methods-h69-shared-resources.md#h69-shared-resources-review)六键和[包装交接](methods-pipeline-shader-ownership.md#pipeline-shader-ownership-review)一键不重计，本包九键；H69b 的八个类内显式定义中旧账两键，本包六键。已定位普通显式差集为空。其余头文件声明与类外定义配对，不记定义；隐式成员、`DBG`／ETW 条件支撑、底层工厂、调用边不另计。普通定义扫完不等于正式方法／支持分母闭合。

局部权威账见 [H69 一次结转](index.md#h69-ordinary-remainder-local)。候选 C7 映射、有效配置、生产绑定、设备失效／重建与共享成员实际消费时序继续 `NeedsEvidence`；不判等价或缺实现。正式分母 `Unknown / MethodInventoryIncomplete`，运行四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="shared-transfer-static-closure"></a>

## H69／H74 整组静态对账

- **H69（a16/b8）**：沿上文的物理定义集合反查。a781–783、823–825 只在复用已有盒色源/位图画刷时断言不存在多重引用，不作运行时拒绝。a848–895 的 [ETW 直边](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L848-L895)在实例可用后分类记录：显存不足独立记，`E_NOTIMPL`/`WGXERR_DEVICECANNOTRENDERTEXT` 不记，其他原因记意外回退；分类不改变选路、HRESULT 或输出借用合同。无额外条件体；头内临时对象访问、池/基类和声明按原证，不重计。
- **H74（a3/b0）**：复用[至文件末的对账](methods-h74-texture-transfer.md#h74-d3d-failure-review)：三条配对声明，诊断尺寸/容量与签名参数属既有两个正文内的条件支持，错误分类体无条件。缓存建立不复制像素；读回的中间面和输出内存借用以及 HRESULT 分类只归 H74，H77 不随批闭合。

两原组四文件本地差集为空；27 个已审键不重计，不外推生产、有效宏、候选和验收。

[dest]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L712-L760
[box]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L772-L802
[bitmap]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L815-L836
[cache]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L259-L278
[fallback]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L848-L895
[solid]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.h#L98-L107
[fill]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.h#L145-L148
[snap]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.h#L152-L155
[widen]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.h#L159-L162
[points]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.h#L169-L172
[types]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.h#L175-L178
[cached-brush]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L291-L371
[brush]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L388-L434
[textured]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L446-L543
[shader]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L579-L699
