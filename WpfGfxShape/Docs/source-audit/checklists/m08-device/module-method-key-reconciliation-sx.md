# M08 规范方法键对账：S／X 批

范围：[原物理清单003](../../inventory/m08-device/files-003.md#L19-L82)与 [C14](../coverage-008-m08.md)。D 取已存独立源码枚举／全文件静态复核中的定义投影，R 取原逐签名证据或具名支持合同；从 D 按原 fileId＋限定签名与位置回 R，反查 R 只取相同物理归属的实际定义。区间仅指所列签名族，非每行一个键。不重审旧行为，不把声明、使用、同 profile 或同名后端当定义。

## S：17 组／28 文件

| D 原件及定义投影 | R 逆向落点及排除 | 键 |
|---|---|---:|
| [S01 全文](support-s01-historical-shader-build.md)；[S02/S03/S04/S09 独立全件](static-group-s02-s03-s04-s09.md) | S01 命令序列，S02/S09 说明，S03 八资源条目及 S04 八 ID，均回原支持而非签名；模板产物不入 D/R。 | 0 |
| [七 `.fx` 全文枚举](static-group-effect-shader-sources.md) | S05:36/53、S06:39/54、S07:40/56、S11:39/54、S12:40/55 分别回[同源 VS](methods-s05-s06-s07-s11-s12-effects-vs.md)和五个各自 PS（[阴影](methods-s05-drop-shadow-ps.md)、[单输入](methods-s06-s11-single-input-blur-ps.md)、[多输入](methods-s07-s12-multi-blur-ps.md)）；S08:18、S10:29 回[各自单入口](methods-s08-s10-pass-through.md)，S10 两个目标 profile 只指同体。 | 12 |
| [S13 四文件独立枚举](static-group-s13-text-shader-bodies.md) | [声明支持](support-s13-text-shader-source.md)反查每个文件 CTSB/GSSB/CTTB/GSTB 恰一 technique/P0/源内 asm 块，16 块保留物理定位、不是 16 个 HLSL 函数；RC 和 ID 项另属 H80/H81。 | 0 |
| [S14 全件](methods-s14-code-generator.md) | a:24、39、61、122、170、199、226、255、296、338 逐一回 CCodeGen 构析、初始化、编译和六写出键；b 仅配对声明与字段。 | 10 |
| [S15 全件](methods-s15-fake-device.md) | a:24、46、58、69、82、101、118 及 188、190、246、247、253、256、257、264 回 15 个括号正文；a142、a144–265 除这八个行内显式体、a268–274 回各 `STUB` 实参签名，合计 122；b 原接口声明不计。 | 137 |
| [S16 全件](methods-s16-resource-generator.md) | a:24、39、61、102、150、179、206、235、276、318 逐一回 CResourceGen 十键，不借同名 S14 写出器；b 零。 | 10 |
| [S17 六文件](methods-s17-shadergen-entry-support.md) | a:20–49 的 `main` 回唯一签名；b/c/d/e/f 分别为 PCH 单元／头、项目、RC、宏，历史注释调用不入键。 | 1 |

S15 窄窗原件核实：`Device.cpp:138–142` 的 `STUB` 自带正文并由 `QueryInterface` 签名直接使用，宏定义不是第 123 键；`149/268` 的 `PresentEx` 参数数不同，`147/270` 与 `148/269` 各按 unsigned/int 及相应指针签名区分。`267` 只是注释而非条件门。S 合计 **170**（48 个显式函数正文＋122 个仓内显式具名宏实例）；原投影内双向未匹配为空，不推 SDK 展开。

## X：36 组／36 文件

| D 全件枚举 | R 的逆查投影（按原组顺序） | 键 |
|---|---|---:|
| [X01/X13/X28](support-color-specializations.md#color-specializations-static-closure) | 三空类体；借来的构造／打包和隐式成员无本地定义。 | 0 |
| [X02/X14/X36](support-x14-x36.md#backend-common-static-closure) | 两后端公共头零；X14:67–98 四构造/赋值，101–145 十个析构/错误体，147–170 四异常定义，175–202 两断言及[比较两键](methods-x14-comparer.md)均回本文件，外部库不入。 | 0/22/0 |
| [X03/X15/X29](static-math-extensions.md) | 回[六种逐签名](methods-math-extensions.md)：X03 与 X29 各自四变换、弧度和 π；X03:79–84 是主于该后端的一条函数模板定义，X29:78–81 是 `float` 体，不是它的实例。X15 六声明零。 | 6/0/6 |
| [X04/X30](static-matrix-backends.md) | 两文件各回[值操作](methods-matrix-backends.md)22/27、[相机/投影](methods-matrix-camera-projection.md)4/4、[逆/行列式/分解](methods-matrix-inverse.md)4/4。X23 基类及 X16 声明不回填，X04 的 `swap` 不在 X30。 | 30/35 |
| [X05/X24/X31](methods-quaternion-base.md#quaternion-backend-static-closure) | X05/X31 两后端回[原值键](index.md#quaternion-value-local)5/13，X24 回[基类](methods-quaternion-base.md#x24-quaternion-base-review)18 成员＋1 友元。不从 X17 的无体下标声明增键。 | 5/19/13 |
| [X06/X18/X32](static-shader-wrapper-coverage.md) | X06/X32 各回[缓冲](index.md#shader-compiler-ownership-local)7、[编译/诊断](methods-x06-x32-compile.md)2、[设备模板特化](methods-device-shader-profile-resource.md)2；X18 仅有 `data(void far*, int64_t)` 一体，四条主模板声明不可据后端正文另立键。 | 11/1/11 |
| [X07/X33/X09/X35](static-vector24-backends.md) | X07/X33 依[二维签名窗](methods-x19-x07-x33.md)分别为 2＋5、2＋4；X09/X35 依[四维签名窗](methods-vector4-value-class-end.md)及[索引/快照](methods-vector34-index-array.md)为 2＋5、9＋5。X33 无本地 const 整数成员，不用内建下标或基类转换补键。 | 7/6/7/14 |
| [X08/X34](static-vector3-backends.md) | 各反查索引/快照 5、包围盒 3、归一化/长度/积 4、[值交接](methods-vector3-value-transfer.md)3/12、[派生算术](methods-vector3-arithmetic.md)0/6；不纳 X20 的 create/转发或 X26 的继承成员。 | 15/30 |
| [X10/X11/X12](support-x10-x12-static-coverage.md) | 选择条件、包含及别名由原工厂证据反查，无本地正文；同一别名不能复制后端定义。 | 0/0/0 |
| [X16/X19/X21](methods-public-math-templates.md#public-math-static-closure) 与 [X17/X20](methods-public-math-templates.md#quaternion-vector3-template-static-closure) | 依次回各自转发构造；X20 另有 `create(const T&)`，只回自身值交接。配对声明、`inline` 拼写及别名不另计。 | 1/1/1；1/2 |
| [X22/X23](static-color-matrix-base.md) | 各回颜色及矩阵基类逐签名窗（含非成员友元）；X22 `clamp` 的体内条件不拆键。 | 26/26 |
| [X25/X26/X27](static-vector-base-coverage.md) | 各反查自己的全头签名窗；X26 两段 9＋11，X27 保留额外三维＋w 构造；左乘友元只入各自物理文件。 | 20/20/21 |

X 合计 **357**，上述原件投影内双向未匹配为空。S/X 合计 **53 组／64 文件、527 源级规范键**；这是既有证据的投影，不是生产配置执行结果，不新增 Reviewed。三处源码根分别递归重枚举：`core/hw/ShaderAssemblies` 12、`core/hw/shaders` 16、`common/DirectXLayer` 36。按完整路径与 inventory003 逐项比对，S/X 漏项、悬空及重复均为 0；H 直属路径差异不进入这三处。模块余项及调度分别见[模块账](index.md#m08-method-keys-local)和[唯一动态](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
