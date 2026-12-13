# M08 S13 文字着色器源：静态整组复核

<a id="s13-static-closure"></a>

[原组四文件](../../inventory/m08-device/files-003.md#L31-L34)与[旧声明账](support-s13-text-shader-source.md#s13-text-shader-source-review)双向核对。实读 [11A][11a] 至 194、[11L][11l] 至 199、[20A][20a] 和 [20L][20l] 各至 242（文件末）；每文件四个 technique、每个恰一 P0 与一源内 PS 块，无额外方法、条件或包含。下表复核 16 块，按四个原物理键区分。

| 职责 | S13a 11A／S13b 11L | S13c 20A／S13d 20L |
| --- | --- | --- |
| CTSB | 27：`t0/t1/t2` 分别提供子像素覆盖，A 取 `.a`、L 取颜色向量，以 c1–c3 组装覆盖并在末次累加饱和，c4/c5 修正后留 `r0`。 | 27：槽 s0 在 `t0`、`t0+c1`、`t0-c1` 取绿、蓝、红覆盖；A 读三个 `.a`，L 读对应 RGB，c2 缩放，输出 alpha 来自未做同样 RGB 修正的中心覆盖。 |
| GSSB | 70：`t0` 单样本，A 用 `.a`、L 用 RGB，与 c1 点积并饱和；c4/c5 修正标量，最后无掩码写 `r0`。 | 85：s0 单样本，A 用 `.a`、L 用 `.r`，乘 c2 alpha，c3–c5 参与修正，标量扩展后写 `oC0`。 |
| CTTB | a103/b106：`t0` 预乘画刷用 c5.a 缩放，`t1` 提供覆盖；A 全向量用覆盖 `.a`，L 分开用 RGB 和 `.b` 且 RGB 乘法无 `_sat`。c0 选通道并饱和，用选中预乘值与覆盖分别修正 RGB、alpha。 | 127：s0/t0 画刷、s1/t1 覆盖；A 用 `.a`，L 用 `.r`，以饱和组合、c0 选通道，c1–c4 参与修正并写 `oC0`。 |
| GSTB | a149/b153：同取画刷和覆盖，L 的 RGB 组合有 `_sat`，与 CTTB 的 L 不同；c0 加权预乘颜色给 alpha 修正，RGB 保留各通道输入。 | 185：同槽位与分量选择；c0 加权平均，不用 CTTB 的饱和单通道投影，RGB 保留各通道的预乘值，最后写 `oC0`。 |

纯色块修正含 `a(1-a)`；纹理块分别更新预乘颜色与 alpha。11 的 `r0` 与 20 的 `oC0` 是源级约定，不把注释、饱和点或 A/L 合同归并成设备数值等价。沿[旧证](support-s13-text-shader-source.md#s13-text-shader-source-review)反查 H80/H81 的四维名称与 H57 的 profile/格式选择；[S16][generator]、[S17][entry]只回链输入、调度及 ID 直边。无新增方法键；四变体移出 S13 整组静态差集，生成、产物、生产绑定及验收各留原账。

[11a]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/hlslTextShaders11A.fx
[11l]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/hlslTextShaders11L.fx
[20a]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/hlslTextShaders20A.fx
[20l]: ../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/shaders/hlslTextShaders20L.fx
[generator]: methods-s16-resource-generator.md#s16-resource-generator-review
[entry]: methods-s17-shadergen-entry-support.md#s17-shadergen-entry-support-review
