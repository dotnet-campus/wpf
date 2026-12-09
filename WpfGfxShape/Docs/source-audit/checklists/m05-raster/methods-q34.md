# M05 Q34：索引色与像素格式转换

[组门](checklist-002.md#L57) · [类进度](class-progress.md)。F060=`common/scanop/soconvert.cpp`。正常静态对比；四格 NotRun，Stage3GlobalLocked。

<a id="q34-closeout"></a>
## B01 · 分派、位序及转换范围

20 个自由核共享签名 `VOID FASTCALL Name(const PipelineParams *pPP, const ScanOpParams *pSOP)`，消费指定像素数、源及目标；索引色另借 Q28 `OSDPalette`。输出不做预乘。源与目标容量及有效调色板由调用方保证，核不返回 HRESULT；诊断断言或跟踪不是拒绝输出的分支。

| F060 定义起行（函数名） | 正常读写合同 |
|---|---|
| 73 `Convert_1_32bppARGB` | 最高位先，每字节最多 8 像素，末尾按计数停止；查两色，保留 palette 的 alpha。 |
| 107 `Convert_1BW_32bppARGB` | 同位序和尾部，输出不透明黑/白，不读 palette。 |
| 140 `Convert_4_32bppARGB` | 每字节高/低半字节依次查表；奇数尾部仅高半字节。 |
| 179 `Convert_2_32bppARGB` | 高两位开始，每字节最多 4 个，末尾取剩余数，保持 palette 原字。 |
| 219 `Convert_8_32bppARGB` | 字节直接查表；`DBG` 可记录缺项但仍执行查表，不将其写成失败返回。 |
| 248 `Convert_555_32bppARGB` | 5/5/5 每色用高位复制扩到 8 位，最高源位不当 alpha；输出不透明。 |
| 273 `Convert_565_32bppARGB` | 绿色为 6 位，用不同位扩展；红蓝 5 位，输出不透明。 |
| 298 `Convert_1555_32bppARGB` | 源最高位决定 alpha 0 或 255，仍展开各 RGB；F051 选择是注释而非活分派。 |
| 324 `Convert_24_32bppARGB` | 源 B/G/R 三字节，以对应位移写 32 位并补全 alpha。 |
| 346 `Convert_24BGR_32bppARGB` | 源 R/G/B，交换前后通道读取，alpha 全 1；不由函数名推测实际内存顺序。 |
| 368 `Convert_32RGB_32bppARGB` | 原字保留 RGB，高位 OR 全 alpha。 |
| 385 `Convert_48_64bppARGB` | 三 `INT16` 固定点槽按 B/G/R 装入 `GpCC64`，alpha 0xffff，不按 255 或浮点归一化。 |
| 410 `Convert_16bppGray_64bppARGB` | 复制一固定点灰值到三个通道，alpha 0xffff；注释中的灰值当 alpha 未执行。 |
| 443 `Convert_128RGB_128bppABGR` | 拷贝 `MilColorF` 并强制 alpha 1。 |
| 462 `Convert_32bppRGB101010_128bppABGR` | B/G/R 分别取最低起每十位并除以 1023，忽略最高两位，alpha 1。 |
| 489 `Convert_64bppARGB_48bppRGB` | 四个 16 位槽只复制前三槽，丢弃 alpha。 |
| 511 `Convert_48bppRGB_64bppARGB` | 复制三个 16 位槽，第四槽 0xffff，和固定点路径分开派发。 |
| 534 `Convert_32bppARGB_64bppARGB` | 交换首尾颜色槽，每字节复制到高低字节，即乘 257；alpha 同样扩位。 |
| 555 `Convert_64bppARGB_32bppARGB` | 交换首尾颜色槽，仅取每个字的高字节，不加取整偏置。 |
| 585 `Convert_32bppCMYK_64bppARGB` | 有实际近似写入，非空桩：每色反向量值与反向 K 相乘，再按 `0x2041` 比例右移 16 位，alpha `SRGB_ONE`；不等同 ICC 色彩转换。 |

Q28 的 F051:396–545 按源格式区分 indexed、BlackWhite、位域及高位色布局；Q30 的 F055:341–364 选择 BGRA32↔RGBA64。F052:239 `Convert_32bppGray_128bppABGR` 在有界同名搜索仅见声明，不冒领定义或和其他 Gamma 核合并。F060 PCH、宏与调色板依赖记一支持片；外部声明不重计。**局部合计 20 个独立自由函数定义、0 方法类、1 支持片、0 布局/标记。**

**托管比对（Q34-NE01）：** `Abi/BitmapFormatConverter.cs:69–95` 给 WIC 提供目标 GUID、可选调色板以及 0 dither，初始化 HRESULT 失败时释放 COM 临时对象；这不是原逐扫描核无错误返回的接口。托管委托文本未证原 MSB/尾部、位扩展、通道顺序、透明 palette 或 CMYK 近似与格式分派。映射及绑定待证，不改正式门。
