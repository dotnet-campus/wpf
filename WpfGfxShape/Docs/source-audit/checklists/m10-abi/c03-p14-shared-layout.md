# C03-P14 托管与原生共享布局对照

Owner `M10-S2-C03` · [领取](c03-p13-intermediate-target-max.md#next) · [原账](checklist-002.md#c03-task) · [权威账](index.md#c03-local) · [动态](../../reviews/m01-av/index.md#m10-c03-p14-next)。托管 `core/control/dll/exports.cs:30–74` 对照原生 `core/control/util/control.h:62–105,119–123`，只计 C03 支持包；C08 原生头文件仅交叉引用。

| 托管 / 原生声明行 | 槽数 | 声明对照 |
|---|---:|---|
| 34–37 / 65–68 | 4 | 共享渲染标志，`UInt32` 对 `BOOL`。 |
| 38–52 / 69–83 | 12 | 帧率、脏矩形和合成时长，以及三角形、填充像素、纹理更新各三槽；`UInt32` 对 `DWORD`。 |
| 54–59 / 85–90 | 5 | 显存保持当前、最小、最大顺序，随后软件、硬件目标；`UInt32` 对 `DWORD`。 |
| 62–67 / 93–98 | 4 | 硬件中间目标当前及最大，随后软件当前及最大；`UInt32` 对 `DWORD`。 |
| 69–73 / 100–104 | 5 | 末五个标志 `UInt32` 对 `BOOL`；同序第三槽托管 `PurpleSoftwareFallback`、原生 `RecolorSoftwareRendering`。 |

共 30 个声明槽，29 个同名同序、1 个仅同序。原生 `MemoryMappedFile` 另有 `_dwVersion` 再嵌入 `_data`，托管结构未声明版本前缀；本包不据此判定出参基址、成员偏移或异名字段等义。实际打包／大小、跨侧读写边、在用绑定及映射借用期仍 `NeedsEvidence`。

支持 +1、方法 +0／+0；C03 **47／47**，M10 **415／415**。C03 `PendingExpansion`，正式分母及门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 C03-P15：限核 `GetDataPtr` 由原生 `_data` 到托管 `_pFile` 的静态桥接和借用期边界；只计 C03 支持，不复计相邻 owner 的方法。
