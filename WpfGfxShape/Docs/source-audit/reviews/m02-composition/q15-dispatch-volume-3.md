# M02-S2-Q15：F027 支持证据账（卷三）

[卷二：B31–B45](q15-dispatch-volume-2.md) · [逐片支持清单](../../checklists/m02-composition/methods-q15.md) · [唯一续接](../m01-av/index.md#stage2-evidence-blocker)。沿用卷二分派前提，owner M02/E/Q15；独立方法不增，正式门未勾。

<a id="q15-b46"></a>
## B46 · PixelShader 变长分派（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b46)。F027:2593–2625：DEBUG 核最小头长，必查 `TYPE_PIXELSHADER`，借用头、表和包尾交 `ProcessUpdate`，IFC 传播。`marshal_generated.cpp:3120–3210` 先清旧字节码再写模式及编译标志；非零声明不能超过余量且须按 4 对齐，复制声明部分，未查剩余为零；失败清理仍通知。

候选 `GeneratedProtocol.cs:413,524–539` 与 `GeneratedEffectResources.cs:66–84` 从状态体核模式上界、声明精确匹配余量和 4 字节对齐；先校验，再复制、替换 generation 并释放旧 generation。判据：对已安装着色器分别比较无字节码更新、有额外尾部的合法声明、长度拒绝与正常替换的 HRESULT、旧 generation 和变更通知；仅当上游能交付才归因尾部差别。ABI、实际通知及着色器编译效果待证，不展开字节码解释。

<a id="q15-b47"></a>
## B47 · 隐式输入画刷和定长效果

[切片](../../checklists/m02-composition/methods-q15.md#q15-b47)。共享卷二 B37 定长合同：DEBUG 核各自精确头长，必查同名具体资源类型，无独立尾部或次句柄预查，借用头和表交 `ProcessUpdate`，IFC 传播。候选 `GeneratedProtocol.cs:414–416,507–522,759–771` 精确核长并匹配目标，`GeneratedEffectResources.cs:12–19,86–143` 在提交前验证下列依赖。

- **ImplicitInputBrush（2627–2656）**：透明度动画及绝对/相对变换。判据：分别换绑或清除两种变换，核不串槽、错类型 HRESULT 与旧绑定。
- **BlurEffect（2658–2687）**：半径动画与 Kernel/Bias 上界。判据：单独改变半径、Kernel、Bias，比较处理结果、旧半径和模糊输出。
- **DropShadowEffect（2689–2718）**：深度、方向、透明度和半径为 Double 动画，颜色为 Color 动画，并核 Bias 上界。判据：各动画独立替换及错类型时比较 HRESULT、旧绑定和阴影参数。

实际 ABI、原版下游校验与渲染效果待证。

<a id="q15-b48"></a>
## B48 · ShaderEffect 变长分派（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b48)。F027:2720–2752 沿 B46 的 DEBUG 最小头长及借用尾部机制，但目标是 `TYPE_SHADEREFFECT`，IFC 传播；F027 不拆解尾部或预查次句柄。候选 `GeneratedProtocol.cs:417,524–539` 与 `GeneratedEffectResources.cs:21,146–191` 从 72 字节状态头后依次读取浮点、整数、布尔三对寄存器/值段和采样信息/句柄两段；总长、各段对齐、成对计数、寄存器非负和采样模式校验通过才提交 PixelShader 与 Brush 依赖。采样绑定上限为 16，全部声明段仍纳入总长。

判据：三对常量段分别核错配时 HRESULT 与旧状态；采样部分另核成对计数、错误类型/模式、上限处有效绑定以及旧订阅。原版消费边、实际 ABI 和绘制效果待证；本片不扩审着色器执行。

<a id="q15-b49"></a>
## B49 · DrawingImage 定长分派

[切片](../../checklists/m02-composition/methods-q15.md#q15-b49)。F027:2754–2783 沿卷二 B37 定长合同：DEBUG 核精确头长，必查目标 `TYPE_DRAWINGIMAGE`，无独立负载或 Drawing 次句柄预查，借用表及头交 `ProcessUpdate`，IFC 传播。候选 `GeneratedProtocol.cs:470,507–522,759–771` 走精确长度/类型路由；`GeneratedDrawingImageResource.cs:5–17,34–43` 声明 12 字节整包，按四字节状态体解析 Drawing 依赖，再提交。

判据：分别核有效绘图换绑、零句柄清除、错类型和长度不符的 HRESULT、旧 Drawing、通知与输出；原版处理器失败顺序和实际 ABI 待证，不扩审绘制。

<a id="q15-b50"></a>
## B50 · TransformGroup 变长分派（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b50)。F027:2785–2817 沿卷二 B44 的 DEBUG 最小头长及借用头、表和尾部机制，目标为 `TYPE_TRANSFORMGROUP`，有效后交 `ProcessUpdate`，IFC 传播；不在分派层解释数组。候选 `GeneratedProtocol.cs:447,524–539` 和 `GeneratedTransformResources.cs:186–219` 从四字节声明后取余量，要求长度精确相等且为 uint 倍数，拒绝零或非二维变换子项，再按输入顺序提交。

判据：用不可交换的二维变换检查顺序；空列表、错类型、零子项和声明不符分别比对 HRESULT、旧列表与通知。原版尾部消费及失败后状态、生产 ABI 与组合求值待证，不以 3D 组代证。

<a id="q15-b51"></a>
## B51 · 二维定长变换

[切片](../../checklists/m02-composition/methods-q15.md#q15-b51)。均沿 B47 定长分派：DEBUG 核各自头长，必查同名目标类型，借用头与表交 `ProcessUpdate` 并经 IFC 传播，无独立包尾或动画预查。候选 `GeneratedProtocol.cs:448–452,507–522,759–771` 与 `GeneratedTransformResources.cs:221–331` 校验长度与类型再提交。下表为候选状态体（不含前 8 字节）。

| 命令 / F027 | 载荷与独立判据 |
|---|---|
| TranslateTransform / 2819–2848 | 24 字节、两个 Double 动画；分别核 X/Y 不串槽。 |
| ScaleTransform / 2850–2879 | 48 字节、四个 Double 动画；核比例与中心分别变化。 |
| SkewTransform / 2881–2910 | 同为 48 字节及四个 Double 动画；核双角与中心，不用 Scale 输出代证。 |
| RotateTransform / 2912–2941 | 36 字节、三个 Double 动画；比较角度和中心各自更新。 |
| MatrixTransform / 2943–2972 | 52 字节、Matrix 动画而非 Double；核矩阵各分量及换绑。 |

各命令分别比较错类型或长度时的 HRESULT、旧状态和通知；实际 ABI、原版失败处置与求值待证。

<a id="q15-b52"></a>
## B52 · 基础定长几何

[切片](../../checklists/m02-composition/methods-q15.md#q15-b52)。三条沿 B51 定长机制，DEBUG 核各自头长，始终查对应同名 `TYPE_*`，无包尾或次句柄预查，借头表交 `ProcessUpdate` 并经 IFC 传播。候选 `GeneratedProtocol.cs:453–455,507–522,759–771` 精确核长及类型；`GeneratedGeometryResources.cs:185–295` 分别校验以下状态体（不含前 8 字节）后提交：

- **LineGeometry（2974–3003）**：44 字节；变换、起终点各有 Point 动画。判据：分别更换起止点，核不串槽及错类型时旧线段。
- **RectangleGeometry（3005–3034）**：64 字节；变换、两半径 Double 动画及 Rect 动画。判据：分别改变矩形与圆角，观察状态和边界。
- **EllipseGeometry（3036–3065）**：48 字节；变换、两半径 Double 动画及 Point 中心动画。判据：分别改变中心和半径，验证拒绝 Rect 动画、不误写旧绑定。

实际 ABI、原版消费失败状态与下游形状输出待证。

<a id="q15-b53"></a>
## B53 · GeometryGroup（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b53)。F027:3067–3099 沿 B50 的 DEBUG 最小头长、目标类型查表及借用包尾机制，本条目标为 `TYPE_GEOMETRYGROUP`，IFC 传播。候选 `GeneratedProtocol.cs:456,524–539` 与 `GeneratedGeometryResources.cs:297–325` 解析变换、填充规则和子项字节数；核填充枚举、精确尾长及 uint 对齐，拒绝零或错误几何类型的子项，然后提交。

判据：分别核空组、填充规则切换、子项错类型及长度不符的 HRESULT、旧集合及通知。实际原版尾部消费、ABI 与填充结果待证，不扩审几何渲染。

<a id="q15-b54"></a>
## B54 · CombinedGeometry 定长分派

[切片](../../checklists/m02-composition/methods-q15.md#q15-b54)。F027:3101–3130 沿 B52 定长机制，目标为 `TYPE_COMBINEDGEOMETRY`，无次句柄预查或独立尾部，按 `ProcessUpdate` 交接并由 IFC 传播。候选 `GeneratedProtocol.cs:457,507–522,759–771` 与 `GeneratedGeometryResources.cs:327–350` 核 16 字节状态体，验证组合枚举、变换和两路几何依赖之后提交。

判据：分别换绑或清除 Geometry1/2，使用非交换组合检查次序；错误枚举、长度或依赖类型时对账 HRESULT、旧值和通知。实际 ABI 与原版下游处置待证。

<a id="q15-b55"></a>
## B55 · PathGeometry 变长分派（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b55)。F027:3132–3164 沿 B53 变长机制，必查 `TYPE_PATHGEOMETRY`，将借用头、表和尾部交 `ProcessUpdate` 并由 IFC 传播；分派层不解读图形段。候选 `GeneratedProtocol.cs:458,524–539` 与 `GeneratedGeometryResources.cs:355–382` 按 12 字节状态头取变换、填充规则和 FiguresSize；核声明等于尾长并调用路径验证器，通过后复制尾部、提交状态及变换依赖。验证器入口要求内部几何头与精确长度，因此零字节不等于可接受的空图形表示。

判据：分别比较合法图形、合法空图形表示、长度不符、非法填充及错误变换的 HRESULT、旧路径和通知；原版下游长度门、失败保留与 ABI 待证，不展开段解析或渲染。

<a id="q15-b56"></a>
## B56 · SolidColorBrush 定长分派

[切片](../../checklists/m02-composition/methods-q15.md#q15-b56)。F027:3166–3195 沿 B52 定长机制，DEBUG 核精确头长，必查 `TYPE_SOLIDCOLORBRUSH`，无包尾或动画预查，交 `ProcessUpdate` 并 IFC 传播。候选 `GeneratedProtocol.cs:459,507–522,759–771` 与 `GeneratedBrushResources.cs:122–146` 核 40 字节状态体，校验 Double 透明度动画、Color 颜色动画与两个变换依赖后提交。

判据：分别更换颜色、透明度及各自动画，核参数不串槽、错误类型时 HRESULT 与旧状态；绝对/相对变换另核依赖归属和通知。原版处理器失败处置、生产 ABI 和像素效果待证。

<a id="q15-b57"></a>
## B57 · LinearGradientBrush 变长分派（独占）

[支持切片](../../checklists/m02-composition/methods-q15.md#q15-b57)。F027:3197–3229 在 DEBUG 核最小头长，必查 `TYPE_LINEARGRADIENTBRUSH`，空目标返回 malformed；借用头、表及包尾交 `ProcessUpdate`，IFC 传播，无新增独立方法。原版 `marshal_generated.cpp:5629–5799` 先解除旧通知，再写字段、解析透明度/端点动画与两类变换；非零 `GradientStopsSize` 不得超过可用尾部且须为 `sizeof(MilGradientStop)` 的倍数，只复制声明部分，未见要求剩余为零。失败路径再次解绑，完成路径和失败路径均通知。

候选 `GeneratedProtocol.cs:460,524–539` 沿变长路由；`GeneratedBrushResources.cs:149–181` 核最小 76 字节状态体、三项枚举、精确尾长、整色标及五项依赖，校验后复制色标并提交。判据：对已有色标的目标，分别比较有效替换、零色标和非整色标时的 HRESULT、旧参数/订阅和通知；若生产上游允许额外尾部，比较原版仅复制声明部分与候选在提交前拒绝的差别。实际生成绑定、跨架构 ABI、通知及像素效果仍待证；本片静态交付不代表正式验收。

<a id="q15-b58"></a>
## B58 · RadialGradientBrush 变长分派（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b58)。F027:3231–3263 沿 B57 的 DEBUG 最小头长、借用包尾与 IFC 合同，目标改为 `TYPE_RADIALGRADIENTBRUSH`。`marshal_generated.cpp:5913–6043` 写中心、双半径和渐变原点并解析动画，非零色标声明不得超余量且须为整元素，只复制声明部分，失败解绑且通知。

候选 `GeneratedProtocol.cs:461,524–539` 变长路由；`GeneratedBrushResources.cs:149–158,183–197` 核 100 字节最小状态头、枚举、精确尾长、整元素及七项依赖；提交色标和依赖，但该提交回调不保存径向参数。判据：保持色标不变，分别改变中心、原点和两半径，对账参数与输出；另比较错类型、非整色标和上游可达的额外尾部时的 HRESULT、旧色标及通知。生产绑定、实际 ABI 和像素效果待证。

<a id="q15-b59"></a>
## B59 · 定长平铺画刷

[切片](../../checklists/m02-composition/methods-q15.md#q15-b59)。沿 B56 定长合同：DEBUG 核各自头长，必查同名具体类型，不预查次句柄，借用原头和表交 `ProcessUpdate`，IFC 传播。候选 `GeneratedProtocol.cs:462–464,507–522,759–771` 和 `GeneratedBrushResources.cs:200–251` 共用 140 字节状态体，验证平铺、对齐、映射等枚举、变换及透明度/矩形动画，最后按各自谓词核来源再提交。

- **ImageBrush（3265–3294）**：`TYPE_IMAGEBRUSH` / `IsImageSource`；比较可用图像换绑、清除与非图像依赖拒绝。
- **DrawingBrush（3296–3325）**：`TYPE_DRAWINGBRUSH` / `IsDrawing`；核图形源替换、旧订阅和视口不变。
- **VisualBrush（3327–3356）**：`TYPE_VISUALBRUSH` / Visual 类型；核 Visual 源替换和被拒绘图源不改旧绑定。

每条分别核 HRESULT、绑定、通知和输出；实际 ABI、原版失败处置及绘制待证。

<a id="q15-b60"></a>
## B60 · BitmapCacheBrush（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b60)。F027:3358–3387 沿 B59 定长机制，必查 `TYPE_BITMAPCACHEBRUSH`，无独立尾部或次句柄预查，交 `ProcessUpdate`，IFC 传播。候选 `GeneratedProtocol.cs:465,507–522,759–771` 与 `GeneratedBrushResources.cs:368–381` 核 28 字节状态体，验证透明度动画、两变换、BitmapCache 和 Visual；提交回调先使缓存失效，再写状态。

判据：已有缓存时分别换绑、清除与传入错类的配置或目标，比较 HRESULT、旧依赖及缓存是否失效；原版处理器及实际重新生成仍待证，不审缓存绘制实现。

<a id="q15-b61"></a>
## B61 · DashStyle 变长分派（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b61)。F027:3389–3421 沿 B58 的 DEBUG 最小头长与借用包尾机制，按 `TYPE_DASHSTYLE` 查目标，交 `ProcessUpdate` 后 IFC 传播。候选 `GeneratedProtocol.cs:466,524–539` 和 `GeneratedDrawingResources.cs:112–128` 从 16 字节状态头取偏移、动画和声明长度；要求精确尾长及整 double 元素并验证动画类型，再复制数组并提交。

判据：分别核空数组、有效有序数组、非整 double 或错误声明及错类型动画的 HRESULT、旧数组与偏移、通知和实际描边；原版数组消费者及实际 ABI 待证。

<a id="q15-b62"></a>
## B62 · 定长画笔及绘图

[切片](../../checklists/m02-composition/methods-q15.md#q15-b62)。五条沿 B59 定长机制：DEBUG 核各自头长，必查同名 `TYPE_*`，无尾部或次句柄预查，借头表交 `ProcessUpdate`，IFC 传播。候选 `GeneratedProtocol.cs:467–472,507–522,759–771` 核定长与类型；`GeneratedDrawingResources.cs:155–200` 逐类验证状态体和依赖再提交。

| 命令 / F027 | 候选状态体及独立判据 |
|---|---|
| Pen / 3423–3452 | 44 字节；画刷、Double 厚度动画、DashStyle 及端帽/连接枚举；分别换绑虚线和厚度动画、核错误端帽拒绝。 |
| GeometryDrawing / 3454–3483 | 12 字节；Brush、Pen、Geometry；核填充、描边与几何分别更新。 |
| GlyphRunDrawing / 3485–3514 | 8 字节；GlyphRun、Brush；核字形与画刷换绑，不代证 GlyphRun 创建。 |
| ImageDrawing / 3516–3545 | 40 字节；矩形、图像源和 Rect 动画；核图像更换不串矩形动画。 |
| VideoDrawing / 3547–3576 | 40 字节；矩形、MediaPlayer 和 Rect 动画；核媒体换绑，拒绝普通图像。 |

每条分别核错误依赖时 HRESULT、旧绑定及通知；实际 ABI、原版失败处置和绘制待证。

<a id="q15-b63"></a>
## B63 · DrawingGroup（独占）

[切片](../../checklists/m02-composition/methods-q15.md#q15-b63)。F027:3578–3610 沿 B53 变长机制，必查 `TYPE_DRAWINGGROUP`，借用头、表及包尾，IFC 传播。候选 `GeneratedProtocol.cs:473,524–539` 与 `GeneratedDrawingResources.cs:202–217` 从 44 字节状态头核精确尾长、整句柄及三项渲染选项；分别查裁剪、透明度动画、蒙版、变换和参考线，拒绝零或错类型子项，随后按输入顺序提交。

3611 是分隔空行，下一 case 已由 B03 审过。

<a id="q15-b63-replacement-contract"></a>

| 路径 | 原版静态证据 | 候选静态证据 |
|---|---|---|
| 正常替换 | `marshal_generated.cpp:7459–7646` 先撤旧订阅，再解析五个可空依赖和透明度/渲染选项。数组 helper（58–180）按输入顺序解析 Drawing，查声明不超过余量并按句柄对齐；此更新体不检查消费后余量为零。先注册子项，再注册单槽，完成后调用通知。 | `GeneratedDrawingResources.cs:89–112,202–217` 要求尾长正好相等并先校验所有依赖，然后发布属性、按输入顺序的 `Children` 和槽，释放旧订阅并调用通知（`GeneratedTransformResources.cs:146–169`）。空列表和可空单槽用于清除旧关系。 |
| 常规失败 | F027 路由拒绝不进入更新体；已进入后，数组分配或注册 HRESULT 失败走清理，不恢复旧订阅或整体回滚标量，仍调用通知。数组 helper 失败释放临时缓冲并清空输出；子项注册失败撤掉已注册前缀，外层再清理。 | `GeneratedProtocol.cs:473,524–539` 的路由拒绝不进入更新体；更新体显式校验返回失败也发生在提交前，保留旧状态且不发本次变更通知。提交内分配及 listener 操作未见整体回滚，不能把显式返回失败的合同外推为异常原子性或 HRESULT 转换。 |
| 所有权 | 包头、尾部与表借用；组持有转换后的堆数组。`resslave.cpp:36–77,131–185` 与 `resslave.h:89–108` 表明成功登记才 AddRef，移除实际登记才 Release；撤销清空单槽、清零子项计数并释放数组。 | `GeneratedProtocol.cs:554–618` 每次成功加入 listener 都加一个引用、成功移除才释放；候选先接新再撤旧，同一子项保留或重复出现不按唯一对象折算槽。最终释放解除已记依赖（`GeneratedTransformResources.cs:171–179`），不把托管列表自身当成一个额外协议引用。 |

**验收仍待证（owner M02/E/Q15）：** 先确认实际生产入口、双架构 ABI、条件配置与封包消费边界；未来分别观察正常有序替换、空组、保留同一子项和常规处理失败的 HRESULT/停止点、订阅及引用余额、通知和后续消费。源码调用通知不等于实际传播或呈现通过；本批不运行、不造输入，不另计支持片或方法。见[组待证](../../checklists/m02-composition/methods-q15.md#q15-b63-pending)。

<a id="q15-static-reconciliation"></a>
## Q15 局部静态覆盖对账

对读[支持清单](../../checklists/m02-composition/methods-q15.md)的 B01–B63：B01–B10 的原页及 B11–B63 的分卷锚点各有去处；原页仍被引用，不清空。按物理顺序为首部 1–14（生成标记和 switch 首部）、B01（15–55）、B04–B63（57–3610）、B03（3612–3644）、B02（3646–3681，含 default 和末括号）。批间的单行空隙是分隔行，98/99 直接相邻；按已交付切片范围未见遗漏的分派区间或重复划归。尾部复用既有证据，未重审。

[原队列 Q15](../../plans/m02-composition/queue-001.md#L26)与[物理登记 F027](../../inventory/m02-composition/files-001.md#L39)一致；片段由 Q08/F013:M005 消费，case、宏调用、生成器和外部处理器不新增 Q15 方法，独立方法 0。生成输入/产物、实际项目及 DEBUG 配置、协议和 ABI、候选生产绑定及行为验收仍待证；只勾局部静态对账，组及正式父门不勾，四格 NotRun，Stage3GlobalLocked。
