# A06-P18 光照计算启停与空间状态

Owner `M10-S2-A06` · [领取](a06-p17-light-lifetime.md#next-scope) · [签名账](checklist-001.md#a06-task) · [权威账](index.md#a06-local) · [动态](../../reviews/m01-av/index.md#m10-a06-p18-next)。

<a id="evidence"></a>

实读 A06a:87–135、478–500，A06b:42–50、111–114。入口均无 HRESULT 或显式锁，无新增引用或所有权转移。

| 键 | 有限静态合同 |
|---|---|
| `A06a:87` EnableDiffuseAndSpecularCalculation | 独立覆盖两布尔槽，不派生另一槽，不立即重算。 |
| `A06b:42` IsDiffuseEnabled | const 读 diffuse 槽。 |
| `A06b:47` IsSpecularEnabled | const 读 specular 槽，不依赖 diffuse。 |
| `A06a:107` SetCameraPosition | 逐分量存入相机位置，无归一化、坐标转换或有限性筛选；空间由调用方决定。 |
| `A06a:130` SetReflectNormals | 写入 -1 或 +1，不就地改顶点法线。 |
| `A06b:111` GetNormalScale | const 返回当前比例，不消除 Reset 的哨兵。 |
| `A06a:479` Transform | 先方向灯后点/聚光数组，透传 type、matrix 和 scale；环境灯不变，无失败返回；零比例只有断言，不能视为 release 拒绝。 |

实读 `api_mesh3d.cpp:377–429`：LightingSpace 分支下使用逆 world-view 和逆比例，存其平移作为相机位置；两个读取器分别决定传给贡献计算的输出槽是否为空；另一分支要求 Copy、相机设原点并变换顶点。定位 `resources/modelrenderwalker.cpp:254/291` 写入及 `hw/HwLightingColorSource.h:143` 比例消费。灯子类变换只回链不结转。[P14](a06-p14-cpu-light.md#evidence)贡献计算不重审。候选生产根查上述六个非通用方法名及 `CMILLightData` 无命中；未单独以通用 `Transform` 判映射，[K4](../../plans/m10-abi/mapping.md#L15) 只作线索。

<a id="a06-ne06"></a>

`A06-NE06`：候选启停/空间传递未证。由候选模型遍历追到顶点与着色消费者，核四种开关组合、翻转法线、比例哨兵、均匀/非均匀变换及空集合；不把同名或投影入口当对应合同。+0 定位／+7 有限静态 Reviewed，原待证和正式门不动。

<a id="next-scope"></a>

唯一后继 A06-P19：RGB 自由函数独立包，限 `A06a:302/512/538`，随后另行处置支持与对账。
