# M10／A02-P06–P08 — 透明度、渐变属性和端点消费静态余差

唯一 owner `M10-S2-A02`。[原组](checklist-001.md#a02-task) · [原定义盘点](a02-basebrushes-inventory.md#a02-inventory) · [权威账](index.md#a02-closeout) · [正式待证](module-verification-a02.md#问题与待证往返) · [动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。复用[P01–P05 数据前置](a02-p01-p05-direct-gradient-data-delta.md)，不转领 P09–P12。

## 定义反查

先按原定义表取 opacity 体、三个属性源体、两个属性内联、两个端点体及 DBG 覆盖，再用原框与逐签名证据反核。下表不另立方法或分母，完整签名、SAL 和定义窗沿链接；除末项仅 `DBG`，均无局部显式条件。

| 定义键 | 原签名归属及证据 | 现有框 |
|---|---|---|
| `A02a:190` | `CGradientColorData::ApplyOpacity`，[P06 签名](a02-p06-apply-opacity.md#a02-p06-apply-opacity) | [P06](checklist-001.md#a02-p06-reviewed) |
| `A02a:257` | `CMILBrushGradient::SetColorInterpolationMode`，[P07 签名表](a02-p07-gradient-properties.md#a02-p07-evidence) | [P07](checklist-001.md#a02-p07-reviewed) |
| `A02a:278` | `CMILBrushGradient::SetWrapMode`，[P07 签名表](a02-p07-gradient-properties.md#a02-p07-evidence) | [P07](checklist-001.md#a02-p07-reviewed) |
| `A02a:439` | `CMILBrushGradient::GetUniquenessToken`（`STDMETHODIMP_(void)`），[P07 签名表](a02-p07-gradient-properties.md#a02-p07-evidence) | [P07](checklist-001.md#a02-p07-reviewed) |
| `A02b:165` | `CMILBrushGradient::GetColorInterpolationMode`，[P07 签名表](a02-p07-gradient-properties.md#a02-p07-evidence) | [P07](checklist-001.md#a02-p07-reviewed) |
| `A02b:200` | `CMILBrushGradient::GetWrapMode`，[P07 签名表](a02-p07-gradient-properties.md#a02-p07-evidence) | [P07](checklist-001.md#a02-p07-reviewed) |
| `A02a:340` | `CMILBrushGradient::SetEndPoints`，[P08 签名表](a02-p08-gradient-endpoints-tiling.md#a02-p08-evidence) | [P08](checklist-001.md#a02-p08-reviewed) |
| `A02a:360` | `CMILBrushGradient::GetEndPoints`，[P08 签名表](a02-p08-gradient-endpoints-tiling.md#a02-p08-evidence) | [P08](checklist-001.md#a02-p08-reviewed) |
| `A02b:147` | `CMILBrushGradient::MayNeedNonPow2Tiling`（仅 `DBG`），[P08 签名表](a02-p08-gradient-endpoints-tiling.md#a02-p08-evidence) | [P08](checklist-001.md#a02-p08-reviewed) |

9 个原定义（6 源＋3 头）各有独立已勾框及证据，定义减框／框减定义均为 0。非 DBG 继承的 `A02b:33` 回 P01；头配对声明、资源层 DBG 查询和共享宏不增键。

## 既有证据筛除与真余差

- **[P06](a02-p06-apply-opacity.md#a02-p06-ne01)：** 原实现化链已证，`gradientbrush.h:178–223` 在 `GetOpacity` 成功并追加完后乘 alpha，纯色退化／复制／软硬读边复用 P01–P05，不重复；输入钳位属 `brush.h:147–167`，本体不是逐通道预乘，也不钳位。候选静态接入补至 `Core/GeneratedProtocol.cs:460–461` 的两个 `ProcessVariableResourceUpdate` 分支，类型配对和构造在 `Core/GeneratedValueResources.cs:222–223/295–296`。它们能到协议更新合同，但 `Core/GeneratedBrushResources.cs:149–195` 中线性保存 opacity、径向只验证相关依赖并提交 stop，未定位逐 stop alpha 消费；纯色乘法不补此缺。有效的静态／动画取值来源、逐次乘精度与实际可见结果仍待证。
- **[P07](a02-p07-gradient-properties.md#a02-p07-ne01)：** 原构造默认、托管默认、环绕和插值 setter 的不同校验及候选 malformed 包的不同故障点沿旧证据，不混为同一接口。补核 `core/hw/HwLinearGradientBrush.cpp:119–183`：在用且同 token 未走此失效分支，异 token 刷新并使颜色源失效；非在用即使数值相等也初始化 token 并失效旧颜色源，随后仍接 `SetBrushAndContext`，不能由 token 相等推出纹理或上下文复用必成功。候选 bitmap token 是不同对象；协议枚举字段不证明有渐变缓存 token。仍须核实际默认传播、错误后状态和缓存观察。
- **[P08](a02-p08-gradient-endpoints-tiling.md#a02-p08-ne01)：** 线性三点、径向中心／边界点、软管线焦点分支和 DBG 平铺回 P08/P01。新增硬件焦点读边 `core/hw/HwRadialGradientColorSource.cpp:155–209`：先调用基础线性 shader data；成功且 `HasSeparateOriginFromCenter()` 时单独取 origin，经 world-to-texture 变换写入非居中参数，焦点并非第三端点。文字 POW2 闸门消费查询结果，不消费焦点或 wrap；候选协议字段、通用委托和 bitmap scratch 负证不构成渐变三点或 DBG 装接。有效 DBG 分支、实际焦点坐标与设备回退仍待证。

限定仓内直边已处置，候选未定位的搜索边界沿原三份证据及 P01–P05，不宣称候选分母闭合或缺实现。三个原 NE01 不销项；先补实际接线及有效配置，确有原生边界才验 x86/x64 ABI；后续另获授权按真实绑定验证 alpha、属性错误及缓存失效、居中／非居中和文字回退。未验证结果，不以假设绑定阻塞本片交付。净增方法／Reviewed 为 0，父门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
