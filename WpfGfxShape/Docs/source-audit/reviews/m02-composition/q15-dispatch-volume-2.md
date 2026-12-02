# M02-S2-Q15：F027 支持证据账（卷二）

[卷一：B01、B11–B30](q15-b01-transport.md) · [卷三：B46 起](q15-dispatch-volume-3.md) · [逐片支持清单](../../checklists/m02-composition/methods-q15.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。沿用卷一生成/包含合同；owner M02/E/Q15，支持片不新增独立方法，正式验收未勾。

<a id="q15-b31"></a>
## B31 · Target 标志（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b31)。F027:1769–1796 在 DEBUG 核精确头长，按 `TYPE_RENDERTARGET` 查目标，借用表和头进行 `ProcessSetFlags` 虚调用，IFC 传播。`hwndtarget.cpp:689–713,766–779` 的 HWND 路径对允许掩码之外的位返回 `E_INVALIDARG`，合并保留旧标志的掩码外位，仅变化时先更新目标再提交标志。

候选沿 B29 状态路由，`GeneratedVisualTargetResources.cs:251` 核 12 字节、拒绝同名掩码外位，直接覆盖 `Flags` 并通知，无本入口的保留位合并或目标更新返回边。判据：在旧状态含初始化保留位时分别提交有效新值、相同值和不支持位，比较 HRESULT、保留位、变更通知和重新配置；另核原版目标更新失败后的留存状态。实际虚槽、掩码数值绑定和呈现效果待证。

<a id="q15-b32"></a>
## B32 · HwndTarget DPI 更新

[切片](../../checklists/m02-composition/methods-q15.md#q15-b32)。F027:1798–1825 在 DEBUG 核精确头长，必查 `TYPE_HWNDRENDERTARGET`，失败为 malformed；借用原头及表交 `ProcessDpiChanged`。`hwndtarget.cpp:431–438` 用 DpiX/Y 调 `DpiProvider::UpdateDpi` 后成功返回；不由此断定重绘或系统设置改变。候选 `GeneratedProtocol.cs:73,403–477` 有枚举却无该 case，走 malformed；在 `WpfGfxShape/Code` 同名只命中枚举。

判据：同一已创建 HWND 目标提交两轴不同的有效 DPI，比较 HRESULT、目标 DPI 状态、后续坐标处理和批继续性；另查生产是否通过其他 DPI 路径更新，区分创建时 DPI 与本条更新。生产发送、实际 ABI 和渲染可见影响待证。

<a id="q15-b33"></a>
## B33 · GlyphRun 创建（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b33)。F027:1827–1849 在 DEBUG 核最小头长，余下字节连同借用的通道、表和原头特派 `GlyphRun_Create`，无普通目标预查，IFC 传播。空槽创建、已有资源分支、初始化失败及引用交接复用 [Q08/F013:M030](M02-F013-M030.md)，不展开字形解析或重计。

据该证据，候选 `GeneratedProtocol.cs:726–735,748` 可补建非零缺失槽，再交整包；`GeneratedGlyphRunResource.cs:37–41` 校验最小头长，`SameThreadChannel.cs:490–505` 另有创建及交付判断。判据：分别核有效已有槽、非零缺槽及错类型的 HRESULT、是否进入处理器和表项；初始化失败另核字体引用、槽状态及下一包是否执行，不从静态路径推定泄漏。实际 ABI、生产绑定、包生命周期仍待证。

<a id="q15-b34"></a>
## B34 · 双缓冲位图更新（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b34)。F027:1851–1878 DEBUG 精确头长，始终查 `TYPE_DOUBLEBUFFEREDBITMAP`，空目标拒绝；借用头和表交 `ProcessUpdate`，IFC 传播。`doublebufferedbitmapres.cpp:187–236` 拒绝空接口，非空先释放旧接口并接管包已持引用，设置后备缓冲选择；清理尾部即使失败也通知。候选 `GeneratedProtocol.cs:412,746` 转类型化资源，`GeneratedDoubleBufferedBitmapResource.cs:56–69,86–91` 核精确长度，空接口先返回、不通知；非空装入槽并退役旧槽，再通知。`SameThreadChannel.cs:506–508` 的交付判断据活资源，不据处理成功。

判据：同一已有目标比较合法换绑、空接口拒绝、销毁后引用和通知；区分旧槽退役与即时释放，不把路由视为引用合同已证。实际包引用来源、延迟归还和 ABI 待证。

<a id="q15-b35"></a>
## B35 · 双缓冲位图向前复制（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b35)。F027:1880–1907：DEBUG 精确头长，必查 `TYPE_DOUBLEBUFFEREDBITMAP` 后交 `ProcessCopyForward`，IFC 传播。`doublebufferedbitmapres.cpp:251–287` 处理器未初始化返回 `WGXERR_NOTINITIALIZED`、后备缓冲模式返回 `E_FAIL`；复制成功才通知，进入处理器后无论结果均尝试置位并关闭完成事件。分派查表失败并未到达该清理路径。

候选沿 B34 路由，`GeneratedDoubleBufferedBitmapResource.cs:45–54,70–83` 核精确包长，处理器以 finally 完成事件；`SameThreadChannel.cs:506–508,556–560,604–610` 未交付的正确大小包由通道清理，置位并关闭。判据：有效复制、未初始化、后备缓冲、找不到目标分别核 HRESULT、复制/通知及恰好一次事件交付；目标拒绝须核原版外层处置，不假设一定遗漏。实际句柄来源、异常及 ABI 待证。

<a id="q15-b36"></a>
## B36 · 分区非交互策略通知（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b36)。F027:1909–1928 DEBUG 核精确头长，直接特派通道、表及原头，不做资源查表，IFC 传播。原版全局管理器布尔值及显示状态无效时的消费边复用 [Q08/F013:M020](M02-F013-M020.md)，不重审或重计。

候选 `SameThreadChannel.cs:533–536` 在通道内绕过普通路由，精确核 8 字节，按小端非零更新 `SameThreadPartition.RenderWithoutDisplays`；同文件 `20,40,68` 显示静态值及 `HasDisplays()` 的两处门。判据：同一无显示状态切换零/非零，比较命令 HRESULT、跨分区可见性与是否尝试渲染；另区分有显示、显示状态无效及不合包长时旧值。候选显示检测与原错误分支不是同一谓词，具体作用域、可见性和实际渲染待证。

<a id="q15-b37"></a>
## B37 · 3D 旋转定长分派

[切片](../../checklists/m02-composition/methods-q15.md#q15-b37)。共同合同：DEBUG 精确头长，始终按下列具体类型查目标，借用头和表交 `ProcessUpdate`，IFC 传播；F027 未预查动画句柄。候选 `GeneratedProtocol.cs:419–420,507–522,759–771` 无条件核完整定长，从偏移 8 交状态体并匹配目标资源；`Generated3DResources.cs:222–257` 先核状态体和依赖再交提交，不从此推定原版下游更新顺序。

- **AxisAngleRotation3D（1930–1959）**：`TYPE_AXISANGLEROTATION3D`；候选状态体 28 字节，偏移 20/24 要求 Vector3D/Double 动画。判据：有效轴与角、各自清除或错类型时比较 HRESULT、两路动画绑定和输出。
- **QuaternionRotation3D（1961–1990）**：`TYPE_QUATERNIONROTATION3D`；候选状态体 20 字节，偏移 16 要求 Quaternion 动画。判据：有效值和动画、更换或清除及错类型时比较 HRESULT、旧依赖与旋转输出。

实际 ABI、原版消费失败后的状态及动画求值待证。

<a id="q15-b38"></a>
## B38 · 3D 相机定长分派

[切片](../../checklists/m02-composition/methods-q15.md#q15-b38)。沿用 B37 定长机制，三条均 DEBUG 核各自头长、必查具体相机类型，借用头表交 `ProcessUpdate`，无独立尾部或次句柄预查。候选 `GeneratedProtocol.cs:421–422,507–522,759–771` 始终精确校验；`Generated3DResources.cs:27–45,222–260` 的投影相机共享 96 字节头、88 字节状态体及七项变换/动画依赖，矩阵相机走独立结构。

- **PerspectiveCamera（1992–2021 / `TYPE_PERSPECTIVECAMERA`）**：共享头中的投影值及其动画对应视场角；核换绑及错类型时 HRESULT、旧状态与投影。
- **OrthographicCamera（2023–2052 / `TYPE_ORTHOGRAPHICCAMERA`）**：同布局但投影值对应宽度；单核宽度动画、相机类型不可互换及投影效果。
- **MatrixCamera（2054–2083 / `TYPE_MATRIXCAMERA`）**：候选头 140 字节，视图/投影矩阵和 Transform；状态体 132 字节，仅偏移 128 的 Transform 依赖。核矩阵写入顺序、零或错类型变换及最终投影。

实际 ABI、原版处理器失败顺序和矩阵求值待证，不扩大处理器审查。

<a id="q15-b39"></a>
## B39 · Model3DGroup 变长分派（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b39)。F027:2085–2117 在 DEBUG 核最小头长，必查 `TYPE_MODEL3DGROUP` 后交借用的头、表和尾部，IFC 传播。`marshal_generated.cpp:933–1002` 的直接消费边先解除旧通知，处理可空 Transform，以 `ChildrenSize` 交 `TYPE_MODEL3D` 数组解包，失败清理仍通知；不展开数组解包。

候选 `GeneratedProtocol.cs:423,524–539` 核 16 字节最小头，并从偏移 8 交状态体；`GeneratedValueResources.cs:184,257` 与 `Generated3DResources.cs:274–288` 的组处理要求声明字节数精确等于尾长且按 uint 对齐，子句柄非零并匹配模型类型，先验后提交。判据：合法有序孩子、空表、声明不符、错类型和零项分别比较 HRESULT、旧集合/通知和 Transform；原版数组尾部策略、失败所有权与生产 ABI 待证。

<a id="q15-b40"></a>
## B40 · 3D 灯光与几何模型定长分派

[切片](../../checklists/m02-composition/methods-q15.md#q15-b40)。原版沿 B37 定长机制，DEBUG 逐条按相应头长校验，各目标以同名 `TYPE_*` 必查，均无独立尾部或次句柄预查；有效后交 `ProcessUpdate`，IFC 传播。候选 `GeneratedProtocol.cs:424–428,507–522,759–771` 统一精确长度和目标匹配；`Generated3DResources.cs:222–240,261–265` 的状态体/依赖如下，长度均不含前 8 字节。

| 命令 / F027 | 候选体长与依赖 | 独立判据（均比较 HRESULT、旧绑定与输出） |
|---|---|---|
| AmbientLight / 2119–2148 | 24；变换、颜色动画 | 分别清除变换和颜色动画，确认无位置或方向依赖。 |
| DirectionalLight / 2150–2179 | 40；再含 Vector3D 方向动画 | 对比合法方向与错类型动画的方向更新和拒绝边。 |
| PointLight / 2181–2210 | 88；变换、颜色、Point3D 位置及四个 Double 动画 | 分别核位置、范围和衰减，不将双精度槽合为单一判据。 |
| SpotLight / 2212–2241 | 128；点光源同类依赖外另有 Vector3D 方向与两个 Double 锥角动画 | 单核方向、内外锥角换绑与错类型，不用点光源结果代证。 |
| GeometryModel3D / 2243–2272 | 16；变换、MeshGeometry3D、正反面材质 | 分别清除或换绑前后材质及网格，核两面不串槽。 |

原版下游依赖解析、失败后的状态、运行时 ABI 与渲染求值待证，不扩审灯光或模型实现。

<a id="q15-b41"></a>
## B41 · MeshGeometry3D 变长分派（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b41)。F027:2274–2306 沿 B39 变长分派，DEBUG 核最小头长，必查 `TYPE_MESHGEOMETRY3D`，借用表、头和包尾交 `ProcessUpdate`，IFC 传播。候选 `GeneratedProtocol.cs:429,524–539` 无条件核最小头长；`Generated3DResources.cs:291–301` 从状态体读四个字节数，要求总长相等，逐段分别按 12/12/8/4 字节元素校验并复制，再提交位置、法线、纹理坐标及三角索引数组。本入口未见索引值的语义检查，不据此推断下游。

判据：逐一改变四段，比较 HRESULT、已更新的数组与顺序；空段、声明不符及每段非整元素分别检查旧网格是否保持。原版消费器四段边界、ABI、失败后的旧状态及后续绘制仍待证。

<a id="q15-b42"></a>
## B42 · MaterialGroup 变长分派（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b42)。F027:2308–2340 沿 B39 最小头长（DEBUG）、借用包尾与 IFC 合同；必查 `TYPE_MATERIALGROUP`。`marshal_generated.cpp:2172–2223` 先解除旧通知，用 `ChildrenSize` 解包 `TYPE_MATERIAL` 子项，再注册通知；失败也解除并发变更通知。与 B39 不同，无单独变换字段。

候选 `GeneratedProtocol.cs:430,524–539` 转变长路由，`GeneratedValueResources.cs:264` 和 `Generated3DResources.cs:274–288` 使用 4 字节状态头、无单独依赖；声明须匹配整 uint 尾部，子项须非零且匹配材质类型，再提交。判据：空集合、可辨顺序的材质列表、零子项、错类型与尾长不符分别比较 HRESULT、订阅和旧集合。原版数组消费者的尾部规则及 ABI 待证。

<a id="q15-b43"></a>
## B43 · 三类定长材质

[切片](../../checklists/m02-composition/methods-q15.md#q15-b43)。沿 B37 定长机制：DEBUG 核精确头长，必查各自同名 `TYPE_*`；无尾部或 Brush 预查，借头和表交 `ProcessUpdate`，IFC 传播。候选 `GeneratedProtocol.cs:431–433,507–522,759–771` 与 `Generated3DResources.cs:123–142,266–268` 无条件精确核长，经资源处理器核可空 Brush 依赖后提交。

- **DiffuseMaterial（2342–2371）**：候选整包 44 字节，主色、环境色、Brush；分别改两色，比较状态和输出是否串槽。
- **SpecularMaterial（2373–2402）**：36 字节，颜色、double 高光指数、Brush；独立核指数在颜色和 Brush 不变时的效果。
- **EmissiveMaterial（2404–2433）**：28 字节，仅颜色、Brush；核发光色与清除 Brush 后的输出。

逐条另核错类型 Brush 的 HRESULT 与旧绑定；跨架构布局、原版处理器失败状态及渲染求值待证。

<a id="q15-b44"></a>
## B44 · Transform3DGroup 变长分派（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b44)。F027:2435–2467 沿 B42 的最小头长与借用尾部机制，但目标是 `TYPE_TRANSFORM3DGROUP`。`marshal_generated.cpp:2474–2525` 在解包前解除旧订阅，将 `ChildrenSize` 和 `TYPE_TRANSFORM3D` 交数组消费者；失败再执行解绑且仍通知。

候选 `GeneratedProtocol.cs:430,524–539` 共用 12 字节最小头，`GeneratedValueResources.cs:268` 及 `Generated3DResources.cs:274–288` 核 4 字节状态头和精确 uint 尾长，子项须非零且为 3D 变换，再按输入顺序提交。判据：用两个不可交换的变换验证顺序，并分别核空组、错类型及声明长度不符的 HRESULT、旧订阅和旧集合；原版尾部消费规则、失败留存与组合求值待证。

<a id="q15-b45"></a>
## B45 · 3D 定长变换

[切片](../../checklists/m02-composition/methods-q15.md#q15-b45)。四命令沿 B37 定长机制：DEBUG 检各自头长，始终查各自同名 `TYPE_*`，无独立尾部或动画预查，按 `ProcessUpdate` 交接并经 IFC 传播。候选 `GeneratedProtocol.cs:434–437,507–522,759–771` 与 `Generated3DResources.cs:222–254,269–272` 共用先核状态体和依赖再提交；下表长度不含前 8 字节。

| 命令 / F027 | 候选状态体 | 独立判据 |
|---|---|---|
| TranslateTransform3D / 2469–2498 | 36 字节，三个 Double 动画 | 分别绑定三轴及错类型，核轴分量、HRESULT 和旧状态。 |
| ScaleTransform3D / 2500–2529 | 72 字节，六个 Double 动画 | 分别核比例和中心三轴不串槽。 |
| RotateTransform3D / 2531–2560 | 40 字节，三个 Double 动画及轴角/四元数旋转依赖 | 比较旋转类型切换、清除和错误绑定。 |
| MatrixTransform3D / 2562–2591 | 64 字节，无外部依赖 | 使用可区分元素的矩阵核顺序及错误长度时旧矩阵。 |

实际 ABI 和原版处理器失败状态、变换求值待证；此处不扩审下游。
