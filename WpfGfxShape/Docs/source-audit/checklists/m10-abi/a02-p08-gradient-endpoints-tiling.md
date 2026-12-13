# M10／A／A02-P08 渐变几何端点与平铺查询

<a id="a02-p08-evidence"></a>

[原范围](a02-basebrushes-inventory.md#L77) · [原组逐签名框](checklist-001.md#a02-p08-reviewed) · [M10 权威账](index.md#a02-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)。唯一 owner `M10-S2-A02`；仅审三个既有定义。原生锚相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选锚相对 `WpfGfxShape/Code/WpfGfxShape/`。

## 原签名、分支与条件

`A02a` 为 `core/api/api_basebrushes.cpp`，`A02b` 为同名 `.h`。以下以有效接收者为前提。

| 独占定义键与原签名 | 原文合同 |
|---|---|
| `A02a:340` `void CMILBrushGradient::SetEndPoints(__in_ecount(1) MilPoint2F const *pptStartPointOrCenter, __in_ecount(1) MilPoint2F const *pptEndPoint, __in_ecount(1) MilPoint2F const *pptDirPointOrEndPoint2)`（`:340–349`；配对 `A02b:176–180`） | 无局部预处理条件或运行分支。依参数次序解引用并按值写入三个 `MilPoint2F` 成员（`A02b:210–212`）；不保留指针。不按线性／径向分派，不转换或校验坐标，不设置独立焦点，不更新 token。三个输入须各可读一个点；没有空参、退化点或非有限坐标的错误返回或回退。 |
| `A02a:360` `void CMILBrushGradient::GetEndPoints(__out_ecount(1) MilPoint2F *pptStartPointOrCenter, __out_ecount(1) MilPoint2F *pptEndPoint, __out_ecount(1) MilPoint2F *pptDirPointOrEndPoint2) const`（`:359–369`；配对 `A02b:194–198`，首参名 `pptCenter`） | 无局部预处理条件或运行分支。按成员顺序无条件写出三个点；不重算、不转换、不读独立焦点、不改变 token。三个输出须各可写一个点；若输出同址，后写覆盖前写，不承诺独立快照；无 HRESULT、空参回退或错误分支。 |
| `A02b:147` `override bool CMILBrushGradient::MayNeedNonPow2Tiling() const`（`:131–159`，保留源拼写） | 仅 `#if DBG` 有这个体：限定调用 `CMILBrush::MayNeedNonPow2Tiling()`，断言结果为 `false`，然后原样返回该结果，不是直接硬编码返回，也不按点、纹理尺寸或环绕模式重新判断。原注释解释硬件渐变实现为 Pow2 纹理。非 DBG 文本无该覆盖体，沿继承路径使用基类行为；基类的 `false` 仅回链 [P01／A02b:33](a02-basebrushes-inventory.md#a02-p01-npot)，不重审、不新建继承键，不据此判断实际配置或虚槽。 |

## 坐标和消费者（调用窗口，只作支持）

- **线性**：三点依次是起点（也是原点）、终点、确定与起点相交的等色线方向的点，不是三个停靠点，也不是第三个渐变端点。`core/resources/lineargradient.cpp:163–182/230–235/264–298` 取当前起终点转为 `MilPoint2F`，仅在 `RelativeToBoundingBox` 时先换成绝对画刷坐标，再以起点 `S` 和终点 `E` 得到方向点 `S + (-(E.Y-S.Y), E.X-S.X)`，随后对三点施加画刷变换，再将实现点传入 setter。这些换算不在 setter 内。
- **径向**：三点依次是终止椭圆中心、右侧边界点、上侧边界点，不是中心加两个裸半径，也不是焦点。`core/resources/radialgradient.cpp:312–335/392–468` 中，变换前的两边界点为 `(Cx+Rx, Cy)` 与 `(Cx, Cy-Ry)`；与中心和焦点一起转为 `MilPoint2F`，相对模式先经 sizing bounds 转绝对坐标，然后各自应用画刷变换。独立焦点标志在计算前用中心与焦点的双精度坐标做精确比较；实现端点后再走单独 `SetGradientOrigin`，不把焦点塞进三点。
- **读端**：`core/sw/swlib/swrast.cpp:785–798/816–852` 按同序读三点；径向根据 `HasSeparateOriginFromCenter()` 选普通／焦点颜色源，后者另传 origin。`core/hw/hwlineargradientcolorsource.cpp:107–135` 把三点连同世界到采样空间的变换、径向标志及 wrap 传入纹理尺寸/映射计算，硬件请求归一化纹理坐标；这不是 `GetEndPoints` 输出归一化坐标。只记直接窗口，不审渲染算法。
- **平铺查询**：`core/resources/BrushRealizer.cpp:888–902` 即时路径无画刷时返回 `false`，有画刷才调用查询。`core/hw/hwsurfrt.cpp:1968–1989` 的硬件文本判定先看能否绘制；尝试硬件且设备有 `D3DPTEXTURECAPS_POW2` 时，查询为真可取消硬件尝试，源裁剪条件也是独立否决项。查询为假不保证走硬件，也不等于禁用渐变的 Tile／Flip 环绕（[P07](a02-p07-gradient-properties.md#a02-p07-evidence)只回链）。资源层 `core/resources/gradientbrush.h:60–80` 是另一个 DBG 查询，注释区分中间纹理内已处理平铺与 Pow2 渐变纹理，不并入此定义。

<a id="a02-p08-ne01"></a>

## 限深候选与待证

- `Core/GeneratedBrushResources.cs:161–179` 的线性协议更新读取并提交两个 `MilPoint2D` 起终点及 mapping mode，并解析变换和点动画依赖；该窗口未生成变换后的三点或存取方向点。`:183–194` 的径向更新在所见窗口解析变换及点/半径动画依赖、提交停靠点，属性提交回调为空，未从该更新体证成中心、两界点或独立焦点的实现。包中存在几何字段（`:51–57`）不等于画刷有三点状态。`Core/GeneratedValueResources.cs:295–296` 只是资源类型构造分支。
- `Core/Direct3D9ImmediateBrushRealizer.cs:46–81/143–147` 是通用回调边：已释放则抛出，句柄为零则返回 `false`，否则调用注入委托。`Core/Direct3D9SurfaceRenderTarget.cs:1040–1061` 所见 `false` 委托属于 bitmap scratch 路径，不是渐变 DBG 覆盖。限 `WpfGfxShape/Code` 文本检索，`SetEndPoints|GetEndPoints|CMILBrushGradient` 未命中，平铺名称命中上述通用候选；不据此认定无替代实现。K3 仍只作定位。

仅三键记 `source=SourceLocated / review=Reviewed`；两条配对声明、P01 与其他回链不计数。`mapping=NeedsEvidence / finding=NeedsEvidence` 留 A02；候选三点与焦点的实际坐标传播、渐变平铺查询和文字回退的生产绑定、DBG 有效选择、`MilPoint2F`/SAL 及虚槽 ABI 未证。不判缺实现、缺陷或等价，不启动 P09。正式门不动；x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。
