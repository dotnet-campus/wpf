# A06-P19 RGB 自由函数

Owner `M10-S2-A06` · [领取](a06-p18-light-space.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p19-next)。

<a id="evidence"></a>

实读 A06a:298–308、511–546；三者为同文件的 `MIL_FORCEINLINE` 自由定义，不是类方法，无显式分支配置或锁，不转移所有权。

| 键 | 合同与边界 |
|---|---|
| `A06a:302` RGBAreEqual | 逐 RGB 数值 `==`，短路，不读 alpha；NaN 不相等、±0 相等，不是字节或容差比较，不写状态。定位 A06a:334/399 的 ambient/specular 缓存边，回链 [P15](a06-p15-material.md#evidence)。 |
| `A06a:512` AddColorRGB | 将 MilColorF 的 RGB 加至 dxlayer::color 对应分量；alpha 保留、无夹取或校验、无状态返回。`core/api` 精确调用形搜索仅见定义，不认定全库无调用。 |
| `A06a:538` MAddColorRGB | 将每个 RGB 分量乘标量后累加至 MilColorF，不读写 alpha，不钳制、不筛标量或报告错误；不假定实际指令是否融合。定位 A06a:591/614/658/685 的贡献计算边，回链 [P14](a06-p14-cpu-light.md#evidence)。 |

<a id="a06-ne07"></a>

`A06-NE07`：候选生产根精确搜三名称无命中，不等同缺实现。沿材质失效与 CPU 光照数据流找内联等责逻辑，核 alpha-only、±0/NaN 及乘加舍入边界。+0 定位／+3 有限静态 Reviewed；原待证、正式门不动。

<a id="next-scope"></a>

唯一后继 A06-P20：A06 两文件共享分配宏、内联/调试及头文件支持边处置；不把宏/包含者直接当新增原显式签名。
