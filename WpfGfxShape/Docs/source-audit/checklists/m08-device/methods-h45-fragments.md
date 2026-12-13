# M08 H45 — 着色器片段的图形语义与数据合同

<a id="h45-fragments-review"></a>
[物理归属](../../inventory/m08-device/files-002.md#L15-L16) · [队列 H45／S／C6](../../plans/m08-device/queue-001.md#L45) · [组清单](checklist-002.md#h45-task) · [权威账](index.md#h45-fragments-local)

## 实际范围与计数

`a` = `core/hw/HwHLSLShaderFragments.cpp`（1–1624），`b` = `core/hw/HwHLSLShaderFragments.h`（1–518），均相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`。两文件表面盘点只取图形源级语义、普通数据和所有权；HLSL 字符串按图形表达式取证，不是原生 C++ 方法，不讨论生成或编译结果。

原生普通显式定义：a 无；b 有 **8**（四个构造、一个转换、三个内联助手），每个签名与定义同处，无跨文件声明重复。以下三批按职责合并；只在前两批结转原生方法。a 有两个空阶段描述、27 个宏数据实例（17 VS、10 PS）、24 个组合对象和一张索引表。宏数据实例、构造器调用、枚举、特征特化、隐式成员、声明及断言不算方法；在此限定口径下，已定位普通显式余键为 `∅`。

## 一、片段描述、阶段配对及所有权（5 键）

- **b:42、48** · `_ConstantString(PCSTR, UINT)`、`operator PCSTR() const`（b37–52）。保存原指针，`cb` 从传入字节数减去一个 `char`，转换时返还同一指针，不复制、不取得所有权，也没有空串或长度特判。a29–53 的空阶段描述传入 `NULL, 0`，不可把它们描述成具有零长度正文的普通字符串；本组不证明消费者如何跳过空阶段。
- **b:183、234** · `VertexShaderFunction(PCSTR, UINT, UINT, VertexFunctionParameter::Enum const *, UINT, FunctionConstDataParameter const *, bool)`（b162–200）与 `PixelShaderFunction(PCSTR, UINT, UINT, PixelFunctionParameter::Enum const *, UINT, FunctionConstDataParameter const *)`（b214–249）。按值存计数，借用阶段正文、参数序列和常量描述数组；只有 VS 保存 `fLoopable`。未分配、复制数组、加引用或移交释放责任。像素描述的两个计数字段没有成员级 `const`，不要由本组静态实例推断类型全局不可变。
- **b:346** · `ShaderFunction(PCSTR, TransparencyEffect::Enum, VertexShaderFunction const &, PixelShaderFunction const &)`（b314–360）。保存名称指针、透明度分类和两阶段的借用引用；本组组合引用静态阶段描述，名称及常量名来自字面量。a56–111 的宏在命名空间中用静态正文与数组初始化描述；常量数组缺席为 `0/NULL`，VS 循环标志缺席为 `false`，有标志也只证明元数据，不证明实际执行循环。
- **组合索引合同**（b263–301、364；a1323–1622）：按 `ShaderFunctions::Enum` 顺序核对 24 项（0–23），`Total` 不入表。`C_ASSERT` 只核数量，不核顺序；Alpha 遮罩对象定义顺序为直通、变换，表项顺序则是变换、直通，与枚举一致。数组元素为指向 `const ShaderFunction` 的指针，表槽本身没有 `const`；不由声明推出外部写入、跨单元初始化顺序或消费者寿命保证。空组合是 `BlendsColorSource` 而非 `NoTransparency`；a1319–1321 仅记设计意图，不作跨组调用证明。

## 二、阶段参数、插值器与常量单位（3 键）

- **b:498** · `bool IsVertexToPixelInterpolator(VertexFunctionParameter::Enum)`（b496–513）。仅 TexCoord1/2/4 为真；Position、Diffuse、VertexUV2 等其余枚举不因是顶点输入而算作跨阶段插值器。b65–125、137–149 分开声明 VS/PS 参数枚举；描述记录的是有序参数类别和有序常量 `(名称, 类型)`，不是实际绑定或 GPU 资源所有权。
- **b:437、479** · `UINT GetShaderConstantRegisterSize(ShaderFunctionConstantData::Enum)`（b435–464）及 `UINT GetShaderConstantRegister(MILSPHandle)`（b477–484）。特征表（b382–420）中 Float/2/3/4 各返回 1，Matrix3x2 返回 2，Matrix4x4 返回 4；默认交给 `NO_DEFAULT`，无可证的普通数值返回。句柄助手原样返回句柄，不缩放、不解码。以源码的计数和透传为证；不把 b378–379、431–432、472–474 的字节注释当作布局、打包或上传合同。

## 三、图形片段组合（数据佐证，不加方法键）

| 图形职责 | 阶段图形语义及数据 | 表项与透明度 |
|---|---|---|
| 空组合与 2D 定位 | a29–53 是两个空阶段描述；a119–147 的 VS 消费 Position 和 Matrix4x4 投影常量，写白色 Diffuse 和投影 Position，配空 PS。 | 0–1，a1323–1340、1594–1596；依次 `BlendsColorSource`、`NoTransparency`。 |
| 顶点颜色、常量颜色与 Alpha | a155–222 以 TexCoord4 传漫反射，预乘组合乘 RGBA，非预乘输入组合只乘当前 Alpha。a396–487 中常量 `diffuse: Float4` 乘 RGBA；`alpha: Float4` 取 `.a`，分别调制 RGBA 或只调制 Alpha，后面三者均配空 VS。 | 2–3、6–8，a1346–1364、1392–1420、1597–1603；颜色三项 `BlendsColorSource`，常量 Alpha 两项 `HasTransparency`。 |
| 纹理与 Alpha 遮罩 | a266–388 用 `VertexUV2` 直通或经 `mat3x2TextureTransform` 仿射变换输出 TexCoord2；纹理和遮罩的变换描述各自独立。PS 接 TexCoord2 和采样器：纹理乘采样 RGBA，表中两种遮罩均以采样 Alpha 调制 RGBA（a495–516）。 | 4–5、9–10，a1370–1387、1425–1442、1599–1605；纹理 `BlendsColorSource`，遮罩 `HasTransparency`。 |
| 同心／偏心径向渐变 | 共用 UV 直通 VS。a552–601 同心按单位圆半径取样，至少取到首纹素中心；a608–734 偏心使用原点、首纹素区域中心、归一化跨度和半纹素（Float2、Float2、Float、Float），按首纹素区域及交点分支选择渐变坐标；无实交点或负坐标分支选末纹素。两者均取一维色带并调制当前 RGBA。 | 11–12，a1447–1464、1606–1607，均 `BlendsColorSource`。不证明采样器实际寻址配置。 |
| 3D 变换、法线与环境光 | a742–819 先描述三个 Matrix4x4 常量输出；另一 VS 用伴随转置变换并归一化法线、写投影位置但不在片段内对该输出除 W，对视空间工作位置除 W。a827–875 环境光写整组 Diffuse（`Color: Float4`），背面法线构件取反。 | 13–16，a1469–1508、1609–1612，均为 VS＋空 PS，`NoTransparency`。表序是索引序，不是运行调用序。 |
| 漫反射与镜面照明 | a883–1054 漫反射分别按方向、点光距离衰减/范围、聚光锥附加因子累加 RGB。a1062–1094 从 `SpecularPower: Float4` 取 `.x` 并将输出 Alpha 置零；a1102–1306 的三个镜面片段以面向光源为条件，按半角向量及指数累加 RGB，点光和聚光再应用各自衰减。常量序列中方向光为 Color/Direction，点光为 Color/Position/AttenAndRange，聚光再有 Direction/CosHalfPhiAndCosDiff；Direction 为 Float3，其余这些字段为 Float4。六个光种片段及取指数片段显式标记可循环。 | 17–23，a1514–1585、1613–1619，均为 VS＋空 PS，`NoTransparency`。该枚举是分类元数据，不等同于输出 Alpha 恒为 1。 |

**局部未入表项：** a230–258 的位置转 TexCoord2 VS、a524–545 的非预乘遮罩 PS 没有被 a1323–1620 的组合对象引用。分别保留其位置仿射、只调制 Alpha 的源级事实；不能据此断言生产路径不可达。27 个阶段宏数据实例中 25 个被组合引用，空阶段另计。H59 等消费者未作本批行为审查。

## 明确待证

- H45 有效包含/宏配置、`NO_DEFAULT` 的有效展开、空阶段消费者合同、实际参数与资源绑定、常量 ABI/打包/上传、外部生命周期、候选 C6 映射和图形运行验收：`NeedsEvidence`。只结转局部 `SourceLocated / Reviewed`；正式分母仍 `Unknown / MethodInventoryIncomplete`。
- 着色器发射、字节码/机器码、漏洞和利用明确不在本批，不审、不立结论。组及正式门不动，运行矩阵四格 `NotRun`，`Stage3=GlobalLocked`。
- [唯一串行记录及独立后继](../../reviews/m01-av/index.md#m08-h45-fragments-next)。

<a id="h45-static-closure"></a>

## 整组覆盖复核

在本页全文件 **a1–1624/b1–518** 的原证上分别反查：a 的命名空间及宏实例是静态描述数据（空阶段 2、片段 27、组合 24、索引表 1）；b 的四构造、一转换、三助手是全部八个本地 C++ 正文。`VertexShaderFunction` 的循环位、空阶段与 `Total` 边界、默认分支无普通数值返回均沿既审原证，不复制片段正文，不把 HLSL 数据或 traits 常量当成额外 C++ 方法，也不扩 H62/H59 的职责。未见独立条件方法待补；有效宏/编译及运行仍留待证，但不阻塞源码静态关组。八个已审键不重计。
