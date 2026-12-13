# M08 H60 普通图形缓存：键遍历与树寿命

<a id="h60-cache-key-review"></a>

从[唯一串行入口](../../reviews/m01-av/index.md#m08-h60-cache-key-next)续接。[H60（S／C6）](../../plans/m08-device/queue-001.md#L60)仅核普通图形缓存键、游标和本地树寿命。下列定义为 `SourceLocated / Reviewed`（有限静态）；[H60a 包装消费与交付](methods-pipeline-shader-consumer.md#pipeline-shader-consumer-review)已计一键，仅回链。新列的节点构析此前只作消费旁证，未入账；本次只结转其键快照、子树持有与销毁职责。

## 键与遍历（四键）

- [x] [H60a `CHwShaderCacheNode::CHwShaderCacheNode(const HwPipelineItem &)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.cpp#L38-L48)：保存采样器编号 `dwSampler`、纹理坐标属性 `mvfaTextureCoordinates` 和 `pFragment` 指针；不复制 `dwStage` 或 `pHwColorSource`，不持有色源引用，也不为片段指针增持。节点初始无包装、失败状态为 `S_OK`，沿用既有消费证据。
- [x] [H60a `HRESULT CHwShaderCacheNode::GetChildNode(const HwPipelineItem &, CHwShaderCacheNode **)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.cpp#L60-L100)：只在当前父节点已有子项中，按数组次序比较三个字段，且 `pFragment` 比较指针身份，不比较内容。首个全等子项命中即写出借用指针；失配才创建节点并追加，追加成功才发布指针、将节点交给父级持有。分配失败返回内存不足，追加失败传回原 HRESULT 并删除尚未接管的新节点；两种失败都不写输出槽。[数组追加支持](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/dynarray.h#L143-L175)及[扩容分支](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/common/shared/dynarrayimpl.cpp#L441-L479)只作旁证：追加失败不提交新元素或增加计数。
- [x] [H60a `void CHwShaderCache::Reset()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.cpp#L167-L171)：游标回到同一个根；不清树、不释放包装，也不清节点上的失败记录。不是失效入口。
- [x] [H60a `HRESULT CHwShaderCache::AddOperation(HwPipelineItem &)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.cpp#L182-L196)：以当前节点为父并把游标本身作为输出槽；命中或追加成功推进一级，失败保留推进前的节点，不回根、不撤销此前成功的前缀。没有内部判空，调用前须建立游标。键是从根开始、按提交顺序由三字段组成的路径，不是按条目集合比较。

**调用边（不计键）：** [H59a `Setup`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L90-L98)先取得缓存再重置游标。[H59a 条目提交点](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderBuilder.cpp#L1261-L1299)先填条目再提交缓存；缓存推进失败只说明游标保留，本层不撤销此前的条目准备，不推定上游整体回滚。到达当前节点不等于包装命中：包装取得与已记失败的处理复用既有 H60 消费证据。

<a id="h60-static-closure"></a>

## H60 两文件本地覆盖与新增定义

H60a 1–349 无其他正文：四个键/遍历 + 五个树寿命 + [已审包装消费一键](methods-pipeline-shader-consumer.md#pipeline-shader-consumer-review) = 10。H60b 到 143，缓存类只有配对声明与成员；节点类以下三个内联定义此前仅作接口旁证，本批按实际签名补计：

| H60b 新增普通键 | 静态合同 |
| --- | --- |
| [`void CHwShaderCacheNode::SetFailedCompile(HRESULT)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.h#L52-L56) | 断言传入失败，按值覆盖节点失败状态；不释放包装、不移游标。 |
| [`void CHwShaderCacheNode::GetHwShader(CHwPipelineShader **, HRESULT *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.h#L58-L70) | 写出当前包装与失败状态；非空包装额外 `AddRef`，空时仍写输出，不重编、不改节点。 |
| [`void CHwShaderCacheNode::SetHwShader(CHwPipelineShader *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.h#L72-L80) | 断言旧槽为空、保存新包装并取引用；不替换并释放旧包装、不清失败状态。调用者提供非空包装。 |

两种计量/分配实例及包含留支持，未见独立条件签名；断言不作运行时错误处理。去重后 H60 a10/b3，普通静态 Reviewed **10→13**；本地差集为空，不推测资源生成过程、有效配置或运行绑定，正式门不变。

## 树和缓存本地寿命（五键）

- [x] [H60a `CHwShaderCache::CHwShaderCache(CD3DDeviceLevel1 *)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.cpp#L288-L296)：根和游标都为空；设备指针借用，不增持。
- [x] [H60a `HRESULT CHwShaderCache::Init()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.cpp#L324-L344)：用占位条目创建一个根：无效采样器、无纹理坐标属性、空片段指针。仅设置根，尚未建立游标；根分配失败返回内存不足。不把旧注释当成多根行为。
- [x] [H60a `HRESULT CHwShaderCache::Create(CD3DDeviceLevel1 *, CHwShaderCache **)`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.cpp#L131-L155)：缓存分配成功后先持有一份引用，初始化成功才将该引用移交输出；失败不写输出槽，共同出口归还仍由局部持有的引用。
- [x] [H60a `CHwShaderCache::~CHwShaderCache()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.cpp#L309-L312)：删除根；不另删借用的游标，也不释放借用的设备。
- [x] [H60a `CHwShaderCacheNode::~CHwShaderCacheNode()`](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.cpp#L112-L120)：归还本节点持有的包装引用，再逐个删除子节点，递归清理树；不等同于归还消费者另持的引用或解绑设备。

**留账／停止点：** [H60b 的声明与节点访问器](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.h#L42-L89)及[缓存声明与字段](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwShaderCache.h#L103-L140)只配读；包装节点的读写与失败记录沿用旧证据，不新增键。[H69a 缓存取得](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L258-L278)及[共享目标数据析构](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwsurfrtdata.cpp#L62-L68)、[H59a builder 引用归还](methods-h59-shader-builder.md#h59-shader-builder-review)仅作外部交接，不展开设备寿命、外部失效、并发或配置。发射／机器码、漏洞分析与利用不在审查范围。C6 生产绑定、候选映射与验收仍 `NeedsEvidence`；完整分母仍 `Unknown / MethodInventoryIncomplete`，运行 `NotRun`。[权威局部账](index.md#h60-cache-key-local)不推进正式门。
