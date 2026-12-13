# A06-P14 CPU 光照贡献

Owner `M10-S2-A06` · [领取](a06-p13-shader-pass.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p14-next)。

<a id="evidence"></a>

- [A06a:557 `GetLightContribution`](a06-p10-tenth-location.md#evidence)，实读 :556–752：按 `m_flNormalScale` 修正法线点积而不改输入法线；directional 先处理，随后按数组顺序处理 point/spot。两路均需 `N·L>0`；镜面计算再需 `N·H>0`，以光泽幂次加权。point/spot 排除距离平方不大于 0，范围上界含等号，并乘 `1/max(衰减多项式,1)` 和虚调用的 spotlight factor。Diffuse 先乘材质 RGB 再加 ambient×材质 ambient RGB；specular 单独乘材质 RGB。两者调用转换前只在此体显式截 RGB 上界 1。Diffuse alpha 取材质，恰为 1 走 OR `0xFF000000`，否则调 alpha 写入例程；specular 调零 alpha 转换。禁用的输出不写；启用的输出指针需有效，由断言表达，不返回 HRESULT，也无本地分配/取锁。原调用定位 `api_mesh3d.cpp:395/436`；未扩审 mesh。
- [A06a:917 `ComputeHalfVector`](a06-p12-source-tail.md#evidence)，实读 :917–930：从 camera 减 vertex，归一化后加 L，再归一化后写 H；上项 :601/:668 调用。同一 body 没有零向量、反向相消或非有限值的专用分支，也不返回错误；归一化底层在这些输入下的实际处理不由本体证明。

候选边界：生产 Core 搜 `GetLightContribution|ComputeHalfVector|GetSpotlightFactor|LightingColorSource`。实读 `Direct3D9GeometryRenderer.cs:527–549`，仅显示候选经委托构造并加入 builder，失败处置为传播 HRESULT 并释放已有 color source；`Direct3D9Pipeline.cs:304–352` 的邻接对象仅接线、处置及检查 disposed，不证明逐顶点计算或 half vector 对应。不据此判缺实现；不审邻组。

<a id="a06-ne02"></a>

`A06-NE02`（两个签名；owner `M10-S2-A06`）：逐顶点计算与实际委托绑定、归一化退化输入，以及打包舍入、alpha 和正反面输出的候选等价待证。后续追实际委托构造点和顶点颜色写入，确认上述分支及转换/归一化依赖，按距离零、恰在 range、镜面阈值和 alpha 边界比对。+0 定位／+2 有限静态 Reviewed；待证及正式门不关闭，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next-scope"></a>

唯一后继 A06-P15：材质色与高光参数职责片，仅审 `A06a:282/326/359/391/422/440`；自由函数 `A06a:302` 只作调用边，不在本批独立结转。