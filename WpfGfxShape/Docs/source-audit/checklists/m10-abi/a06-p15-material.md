# A06-P15 材质色与高光参数

Owner `M10-S2-A06` · [领取](a06-p14-cpu-light.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p15-next)。

<a id="evidence"></a>

实读 A06a:280–443、A06b:52–58；颜色 setter 均先 scRGB→sRGB，再预乘。本片没有 HRESULT、堆所有权转移或显式锁；布尔返回表示缓存输入是否仍相同，不是调用成败。

| 已盘点签名键 | 定义与区别 |
|---|---|
| [A06a:282 `SetMaterialSpecularPower`](a06-p04-fourth-location.md#evidence) | :281–291，浮点 `!=` 时写并返 false，否则不写返 true；不验证范围，NaN 不相等、±0 相等。 |
| [A06a:326 `SetMaterialAmbientColor`](a06-p05-fifth-location.md#evidence) | :325–341，转换并预乘后清 alpha，仅按 RGB 数值相等比较；不等才更新并返 false。 |
| [A06a:359 `SetMaterialDiffuseColor`](a06-p05-fifth-location.md#evidence) | :358–373，保留预乘结果中的 alpha，对整个转换后颜色按字节比较；不等才更新并返 false，不可用仅 RGB 数值比较代替。 |
| [A06a:391 `SetMaterialSpecularColor`](a06-p06-sixth-location.md#evidence) | :390–406，转换并预乘后清 alpha，与 ambient 同为 RGB 数值比较；不等才更新并返 false。 |
| [A06a:422 `SetMaterialEmissiveColor`](a06-p06-sixth-location.md#evidence) | :421–429，直接写转换结果、预乘、清 alpha，无比较，无返回，不采信注释里的布尔返回描述。 |
| [A06a:440 `GetMaterialEmissiveColor`](a06-p06-sixth-location.md#evidence) | :439–443，按值返回所存的 emissive，不逆转换、不写状态。 |

源调用边：实读 `resources/diffusematerial.cpp:70–90` 的 diffuse/ambient 组合及 false 后进入重算分支；定位 `specularmaterial.cpp:80–81` 的 color/power 合取、`emissivematerial.cpp:76` 的 void setter 与 `hw/hwshader.cpp:248` 的 emissive 读回。`RGBAreEqual` 的 :302–308 仅核调用所需的 RGB 比较，不结转自由函数。候选生产根精确搜索上述六方法名，无命中；[K4](../../plans/m10-abi/mapping.md#L15) 仅邻域线索，不能据此判缺实现。

<a id="a06-ne03"></a>

`A06-NE03`（六签名；owner `M10-S2-A06`）：候选颜色转换、预乘顺序、alpha 及字节/数值比较、值布局与缓存失效绑定待证。后续从候选材质属性写入追到光照状态与重算消费者，对比 alpha-only、数值等而位不同及重复输入；不将判据当运行通过。+0 定位／+6 有限静态 Reviewed；正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next-scope"></a>

唯一后继 A06-P16：灯集合登记与计数职责片，审 `A06a:145/164/187/220/254/943` 与 `A06b:121/126/131`；共享运算只取调用边，不扩到其他原组。