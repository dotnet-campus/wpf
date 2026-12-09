# M05 Q31：预乘与去预乘扫描核

[组门](checklist-002.md#L42) · [类进度](class-progress.md)。F057=`common/scanop/soalphamultiply.cpp`。正常兼容性静态核查，四格 NotRun，Stage3GlobalLocked。

<a id="q31-closeout"></a>
## B01 · 三种表示与边界

六核都是 `VOID FASTCALL Name(const PipelineParams *pPP, const ScanOpParams *pSOP)`，只用 `m_uiCount`、`m_pvSrc1`、`m_pvDest`。逐像素先读入局部副本再写回，允许完全同址，不扩展为任意重叠；无返回错误。F051:301–304,320–323,352–355 为三个预乘出口选择；472–475,491–494,524–527 为去预乘入口。

| F057 定义 | 正常合同 |
|---|---|
| `AlphaDivide_32bppPARGB` · 51–79 | 255 原样，0 整像素清零；中间 alpha 调 `Unpremultiply`：按 alpha 查固定点因子，RGB 乘后移 16 位并饱和至 255，alpha 原样。helper 自己对 alpha 0 的直通不改变本核显式清零。 |
| `AlphaMultiply_32bppARGB` · 83–113 | 255 原样，0 全清；中间值用 `MyPremultiply` 的带偏置与进位折返的整数取整，不以简单截断代替。 |
| `AlphaDivide_64bppPARGB` · 120–150 | 65535 原样，0 全清；中间逐通道 `(channel << 16) / alpha` 截断再上限饱和至 65535，保留 alpha。 |
| `AlphaMultiply_64bppARGB` · 154–184 | 65535 原样，0 全清；中间逐通道按源码 `INT` 乘积右移 16，不加半单位或除 65535；高值的编译配置行为不由源码外推。 |
| `AlphaDivide_128bppPABGR` · 188–228 | alpha 1 原样，0 只置 RGB 为 0；中间先算倒数再乘三个通道，不夹紧也不加 epsilon；保留 alpha 字段。 |
| `AlphaMultiply_128bppABGR` · 232–261 | alpha 1 原样，0 只置 RGB 为 0；否则逐通道乘 alpha，不夹紧。三种格式不宣称预乘/去预乘逐位互逆。 |

`common/shared/pixelformatutils.cpp:361–381` 与 `pixelformatutils.h:819–838` 仅回连 32 位 helper，不迁其定义；F052:331–339 六条声明只配对 F057。F057 的 PCH/类型化指针宏依赖记 1 支持片。**局部合计 6 个独立自由函数定义、0 方法类、1 支持片、0 布局/标记。**

**托管比对（Q31-NE01）：** `Core/Direct3D9SoftwareRenderTargetSurface.cs:954–955,1069–1083` 的清屏色先做 RGB gamma，再可选以夹紧 alpha 缩放并取整；这一单色路径不等于原六个扫描核，尤其不能替代固定点或保留扩展浮点范围的去预乘。同址、逐像素中间舍入、两方向选择及配置绑定仍待证，不改正式门。
