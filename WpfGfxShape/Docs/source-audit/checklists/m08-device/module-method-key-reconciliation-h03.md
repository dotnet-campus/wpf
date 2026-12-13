# M08 H 批三：纹理包装、布局、几何流与位图缓存

沿用[批一口径](module-method-key-reconciliation-h01.md)。原 fileId 来自 [C14](../coverage-008-m08.md)，D 取独立全件/余体索引，R 取逐签名条目和具名静态支持。仅核定义身份，不重审旧合同。

| D 原件及范围 | R 逆查投影 | 源键 |
|---|---|---:|
| [H17/H18/H20 独立全件](static-group-h17-h18-h20-textures.md) | H17a{28,41,63,103,158,174,193,255,307}、b{31,42,50,52,59,76} 回[纹理签名](methods-h17-texture.md)；裸面 `GetID3DSurfaceLevel` 与包装 `GetD3DSurfaceLevel` 各一键。H18a{30,72,87,122}、b39 回[表面包装签名](methods-h18-texture-surface.md)；H20a{30,84,132,144,158}、b53 回[显存包装签名](methods-h20-vidmem-texture.md)。两个 b 的 `GetPerfMeterTag() const` 分属各自类而非条件替代；H20 两个 Create 明确按入参重载，引用转发宏和继承不计。 | 15＋5＋6 |
| [H19/H21 全件](static-group-h04-h19-h21-vertex-bounds.md) | H19 三套 DUV2/DUV6/XYZNDSUV4 的 7/13/12 签分别回[旧表](methods-h19-vertex-layout-fvf.md)，DUV8 的 b309–316 读体、318–325 写体回整组末表，按类和 UV 槽定位，静态 Format 和计数宏不算方法。H21:38/46/60 回[构造／泛型 setter／const getter](methods-h21-delay-computed-bounds.md)，`DBG_ANALYSIS` 在体内，`RealizationSampling` 消费类型不复制正文。 | 48＋3 |
| [H26 独立全件与条件余体](methods-h26-geometry-renderer.md#h26-static-closure) | a30/b12 回[容量、资源、锁、复制签名分账](checklist-001.md#h26-task)及[renderer](methods-h26-geometry-renderer.md)：原 28 与 renderer 14 在各自定义锚点去重。b163/238 实见两个 `PERFMETER` 同名体，分别归顶点缓冲／索引缓冲，不合键。a1466/1467 实见 `CHw3DGeometryRenderer<DWORD>`／`<vector3>` 实例接线，不新增函数正文；a34–55 traits 特化只有枚举常量，不与有正文的特化混同。 | 44 |
| [H29 a1412/b340 全件](methods-h29-bitmap-cache.md#h29-static-closure) | a 的 11 原选择、插入、缓存寿命键回[旧证](methods-h29-bitmap-cache.md)，a{192,238,338,486,622,651,832,874,924,1046} 回末包十体；b95 `IsValid()`、b170 `CleanCache()` 为普通正文、b156 `GetPerfMeterTag() const` 为 `PERFMETER` 正文，各回旧证；声明、b79 引用转发和 H27/H41 创建实现不重计。 | 24 |

**7 组／12 文件／145 个源键**。在所列 D/R 投影内双向差集为空，旧 Reviewed 不变；生产配置、实例绑定、正式验收及 [H 基线外 21 路径](../../inventory/reconciliation/m08-h-physical-baseline-delta.md)均不在本批。
