# M10／A02-P01–P05 — 渐变数据生产与采样前置静态余差

唯一 owner `M10-S2-A02`。[物理清单](../../inventory/m10-abi/files-001.md#L15-L16) → [原队列](../../plans/m10-abi/queue-001.md#L13) → [原组及独立签名框](checklist-001.md#a02-task) → [组权威对账](index.md#a02-finite-reconciliation)；正式待证归[原核验账](module-verification-a02.md#问题与待证往返)，调度只见[唯一动态索引](../../reviews/m01-av/index.md#m10-module-static-verification-next)。本片只补 P01–P05 仓内直边，P06 以后只作边界回链，不重审或复计。

## 原始定义 → 独立签名框

先从[原始物理定义清单](a02-basebrushes-inventory.md#a02-inventory)的两张定义表取基础表示、数据视图、清空、设置、追加和复制，再按限定签名核原组框、逐签名证据和既有对账；不是从已勾框反推分母。`A02a` 为 `api_basebrushes.cpp`、`A02b` 为 `api_basebrushes.h`；下列均无局部显式预处理条件。“无局部条件”不是有效构建已证。

| 定义键 | 原签名及既有证据 | 独立框 |
|---|---|---|
| `A02b:33` | [`virtual bool CMILBrush::MayNeedNonPow2Tiling() const`](a02-basebrushes-inventory.md#a02-p01-npot) | [P01](checklist-001.md#a02-p01-reviewed) |
| `A02b:38` | [`virtual BOOL CMILBrush::ObviouslyHasZeroAlpha() const`](a02-basebrushes-inventory.md#a02-p01-alpha) | [P01](checklist-001.md#a02-p01-reviewed) |
| `A02b:86` | [`UINT CGradientColorData::GetCount() const`](a02-basebrushes-inventory.md#a02-p02-count) | [P02](checklist-001.md#a02-p02-reviewed) |
| `A02b:91` | [`__out_ecount(1) MilColorF *CGradientColorData::GetColorsPtr() const`](a02-basebrushes-inventory.md#a02-p02-colors) | [P02](checklist-001.md#a02-p02-reviewed) |
| `A02b:96` | [`__out_ecount(1) FLOAT *CGradientColorData::GetPositionsPtr() const`](a02-basebrushes-inventory.md#a02-p02-positions) | [P02](checklist-001.md#a02-p02-reviewed) |
| `A02b:101` | [`VOID CGradientColorData::Clear()`](a02-basebrushes-inventory.md#a02-p02-clear) | [P02](checklist-001.md#a02-p02-reviewed) |
| `A02a:33` | [`HRESULT CGradientColorData::SetColors(__in_ecount(nCount) MilColorF const *pColors, UINT nCount)`](a02-p03-set-colors.md#a02-p03-set-colors) | [P03](checklist-001.md#a02-p03-reviewed) |
| `A02a:111` | [`HRESULT CGradientColorData::AddColorWithPosition(__in_ecount(1) MilColorF const *pColor, FLOAT rPosition)`](a02-p04-add-color-with-position.md#a02-p04-add-color-with-position) | [P04](checklist-001.md#a02-p04-reviewed) |
| `A02a:152` | [`HRESULT CGradientColorData::CopyFrom(__in_ecount(1) CGradientColorData const *pColorData)`](a02-p05-copy-from.md#a02-p05-copy-from) | [P05](checklist-001.md#a02-p05-reviewed) |

9 个显式定义（6 头＋3 源）逐一回到 9 个原框和各自证据，定义减框／框减定义均为 0，重复、无回链为 0；结论限此静态定义集。头 `:70/75/80` 是配对声明，`:31/206` 为纯虚声明；`A02b:147` 是 P08 的 DBG 覆盖体，非 DBG 不另造继承体；画刷转发与数据方法同名异键，分别属于 P10/P11。缓存空子类、PCH、容器模板和宏沿[原支持账](a02-basebrushes-inventory.md#a02-support-boundary)去重，不增方法。K3 邻近实现不冒充 A02 本地 CandidateOnly 定义。

## 五个既有待证簇的仓内直接处置

原路径以 `WpfGfx` 为根；两个 `*GradientBrush.cs` 另相对原 `PresentationCore/System/Windows/Media`。候选路径相对 `WpfGfxShape/Code/WpfGfxShape`。以下是文本路径及有界负证，不以假设实际绑定阻塞静态判断。

- **[P01](a02-basebrushes-inventory.md#a02-p01-ne01)：平铺与零 alpha 分列。** 原基类两个默认返回假；`core/resources/BrushRealizer.cpp:656–660/888–903` 区分资源代理与立即画刷虚调用，立即路径空画刷不给提示。`core/hw/hwsurfrt.cpp:1955–2012` 在硬件文字可用且设备有 POW2 限制、实现器提示需要非二次幂平铺时禁用硬件尝试；source clip 是另一条件。`core/resources/brush.cpp:80–145` 只对非空 realization 的 `SourceOver` 应用零 alpha 虚查询，剪枝置空出参，不等同于硬件分流。候选 `Core/Direct3D9SurfaceRenderTarget.cs:3449–3508` 消费状态并分流到软件；`Core/Direct3D9ImmediateBrushRealizer.cs:143–147` 由注入委托查询非零句柄；`Abi/NativeImmediateSolidRealization.cs:176–203/259–262` 的固色／位图槽证据不能回填渐变或证明与该状态字段接线。实际派发目标、真实设备分流与剪枝可见性仍待证。
- **[P02](a02-basebrushes-inventory.md#a02-p02-ne01)：单计数和借用视图。** 原 `core/sw/swlib/swrast.cpp:760–850` 对线性和径向 `<2` 先报 `WGXERR_INVALIDPARAMETER`，否则用同一颜色计数和两指针交给线性／普通径向／焦点径向颜色源；`core/hw/hwlineargradientcolorsource.cpp:297–321/398–419` 的 `IsOpaque` 用颜色计数遍历（零项不解引用，局部返回真），系统面无效或颜色需更新时把数据交给纹理填充。这既不是资源入口对空画刷的语义，也不是已验证设备上传。`Clear` 只使逻辑计数归零，不承诺清零或延长元素指针寿命。候选 `Core/GeneratedBrushResources.cs:149–158` 的成对数组替换不是双视图；对候选代码树查 `Stops`、`MilGradientStop`，只定位该资源的数据读写与无关同名文字，未定位渐变绘制读边。仍须核真实采样来源、视图持有时长及清空／替换后的可见性。
- **[P03](a02-p03-set-colors.md#a02-p03-ne01)：等距入口不等于真实 stop 链。** 原树查 `SetColors(`，在 `api_basebrushes.cpp:33/379/393` 只见定义和画刷转发到数据对象，另有两条头声明；未定位该转发的原树调用方，不以“测试用途”注释证明唯一用途。`LinearGradientBrush.cs:176–201`、`RadialGradientBrush.cs:125–150` 从集合按索引写 `double Offset` 与转换后的颜色；空集合不写 stop，不生成等距位置。`core/resources/gradientbrush.h:185–221` 实现化才将位置转换为 `FLOAT`。P03 的单色复制到 0/1 及多色按公式生成位置，只适用于该入口。候选 `Core/GeneratedBrushResources.cs:89–101/149–158` 接受已配对的 `double` 序列，未定位候选等距生产或采样时精度投影；仍须核实际到达的生产入口与精度。
- **[P04](a02-p04-add-color-with-position.md#a02-p04-ne01)：按序追加、基数与失败。** 原 `core/resources/gradientbrush.h:185–221` 对输出先清空，再求 opacity，逐项追加且不排序；求 opacity 失败时尚未追加，追加任一数组失败则该方法双清空且上层停止遍历。原 `lineargradient.cpp:54–99`、`radialgradient.cpp:108–190` 从局部数据选择零项空、单项固色、多项进入渐变（径向另有中间面分支），不与直接渐变采样的 `<2` 拒绝混同。候选 writer／更新保留包内顺序且提交时替换整数组；无原追加到旧状态的局部同构边。候选畸形包保旧，原追加 HRESULT 失败清空，属于不同故障点；实际对失败及基数的消费仍待证。
- **[P05](a02-p05-copy-from.md#a02-p05-ne01)：别名和三层失败状态。** 原 `lineargradient.cpp:66–81/174–178`、`radialgradient.cpp:119–124/150–171/326–332` 的局部源不是画刷成员目的地；复制失败在此链跳过后续端点设置及对应输出赋值。数据层双清空；资源外层 `brush.cpp:124–145` 将调用出参置空、重新置 dirty，不证明旧外部借用已失效或缓存回滚。自复制清空后读零项是[原 body 与容器顺序推导](a02-p05-copy-from.md#a02-p05-copy-from)，不是已见生产调用。候选 `Core/GeneratedBrushResources.cs:149–195` 先物化数组再提交，所列验证早退保旧；`Core/GeneratedTransformResources.cs:146–165` 先加新 listener，交换依赖并提交，再移除旧 listener、通知，无通用回滚迹象，不能把提交前失败和提交后可见状态合为一个结论。仓内未定位同对象复制桥；实际失败调用方与观察者状态留待证。

## 静态交付与正式验收分开

本片仓内直边已逐簇区分并处置；候选采样桥、等距生产和自复制桥是有边界的未定位，不宣称全树差集为零、等价或缺实现。五个原 NE01 保留同一 owner 和原框，不新增问题；待先补有效配置、装接和真实调用边，存在原生边界才校验双架构槽位／布局／调用约定。未来另获授权后，以实际绑定核对 POW2／SourceOver 分流、空／单／多及位置投影、双视图替换前后、独立／自复制与各失败点的可见状态；这些是验收判据，不是通过记录。无新增方法或 Reviewed，不改原组、模块正式父门；四格 `NotRun`，`Stage3=GlobalLocked`。
