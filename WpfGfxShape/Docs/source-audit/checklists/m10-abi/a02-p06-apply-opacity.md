# M10／A／A02-P06 渐变数据透明度

<a id="a02-p06-evidence"></a>

[原范围](a02-basebrushes-inventory.md#L75) · [原组逐签名框](checklist-001.md#a02-p06-reviewed) · [M10 权威账](index.md#a02-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)。唯一 owner `M10-S2-A02`；仅审 `A02a:190`。原路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape/`。

<a id="a02-p06-apply-opacity"></a>

## 原签名、分支与边缘值

`A02a core/api/api_basebrushes.cpp:178–212` — `HRESULT CGradientColorData::ApplyOpacity(FLOAT rOpacity)`；配对 `A02b core/api/api_basebrushes.h:67–69/84`，为公开非 `const` 成员，无显式出参，无本地显式预处理条件；配对声明不另计。接收者须有效，非空颜色数据须有有效可写缓冲；无空接收者或坏缓冲的 HRESULT 合同。

| 路径 | 原文行为 |
|---|---|
| 入口 `:195–203` | 先断言 `0 <= rOpacity <= 1`，随后从 `m_rgColors` 取计数和缓冲；再断言缓冲非空或计数为零。不读位置计数，不核对两数组是否配对。两处 `Assert` 都不是钳位、空指针回退或 HRESULT 校验分支。 |
| 空数据 `:199–211` | 即使取得空缓冲也不解引用；计数为零则跳过循环，不写元素。入口 opacity 断言仍在循环之前。 |
| 单项／多项 `:205–211` | 按 `UINT` 索引依序写每个逻辑颜色的 `a *= rOpacity`；不改 RGB、位置、计数、容量、缓冲地址或顺序。不分配、不调用清空、不生成新数组；不是逐通道预乘。本体未触碰 token 或发出通知；没有原子更新或并发保证。 |
| 返回 `:211` | 所有正常完成路径均为 `RRETURN(S_OK)`，没有失败 HRESULT、清理或回滚分支；断言诊断或无效内存访问不等于返回失败码。 |

**边缘值：** `0` 对有限 alpha 乘至数值零，`1` 对有限 alpha 数值不变；没有 0／1 快速分支，非空时仍遍历并写回。反复调用以当前 alpha 为基数逐次乘（原注释 `:184–187` 例为 `0.5` 再 `0.4`，不是将倍率替换为 `0.4`）；不承诺浮点位级等价于先合并倍率。负数、`>1`、NaN、±∞ opacity 不满足断言；若诊断不阻止执行，源码仍走同一乘法，不拒绝或规范化这些值。原 alpha 也不做有限性或范围检查，不将 `0` 解读为对非有限 alpha 的强制置零。舍入、非有限结果、带符号零和断言的有效配置未作运行验证。

## 共享边仅回链

- 颜色计数和借用缓冲回链 [P02 读视图](a02-basebrushes-inventory.md#a02-p02-count)与[颜色指针](a02-basebrushes-inventory.md#a02-p02-colors)；`RRETURN`、`Assert`、`MilColorF` 及模板归属回链 [A02 支持边界](a02-basebrushes-inventory.md#a02-support-boundary)。不重审或重计共享体。
- 原生直接调用锚 `core/resources/gradientbrush.h:178–223`：先 [Clear](a02-basebrushes-inventory.md#a02-p02-clear)，经 `GetOpacity` 成功才逐项 [追加](a02-p04-add-color-with-position.md#a02-p04-add-color-with-position)，仅前序 `IFC` 均未失败才到 `:219`，空 stop 也可到达。上游 `core/resources/brush.h:147–167` 在 `GetDoubleCurrentValue` 成功后以 `ClampAlpha` 钳位并转 `FLOAT`；`common/shared/utils.h:67–95/125–164` 的比较次序使 NaN／低于 0 落到 0，高于 1 落到 1。这是该调用边的输入处理，不是本签名的防御逻辑。线性／径向入口锚 `core/resources/lineargradient.cpp:70`、`core/resources/radialgradient.cpp:121`，[下游复制回链 P05](a02-p05-copy-from.md#a02-p05-copy-from)。只记录边与必要前置，不转领资源或钳位方法，不外推生产闭包。

<a id="a02-p06-ne01"></a>

## 限深候选与待证

在 `WpfGfxShape/Code` 查 `ApplyOpacity|CGradientColorData` 标识符未命中；仅沿 [P02 候选窗口](a02-basebrushes-inventory.md#a02-p02-ne01)和精确资源类型名取证。`Core/GeneratedBrushResources.cs:149–179/183–195` 的 `CommitGradient` 从有效 payload 建数组并在提交回调替换 `Stops`；线性更新另存 `double Opacity`，解析 `DoubleResource` 依赖；径向更新解析同类依赖，但该窗口回调为空，不见读取或应用 opacity。两者在所见更新窗口均未逐项写 alpha；畸形包提前返回与原方法正常 `S_OK` 不是同一边界。限于资源更新，不据此判绘制时不应用 opacity。

`Core/SoftwareBrushRealization.cs:17–49` 仅在所见纯色分支检查 opacity 有限性并钳位后生成带乘积 alpha 的颜色值，不是渐变 stop 原地缩放；该入口的 fallback 不代表其他绘制路径。K3 仍是定位标签。未定位静态／动画 opacity 应用到线性和径向 stop 的生产绑定，也未证原地乘与逐次调用的精度、可见状态及失败合同等价。

仅 `A02a:190` 记 `source=SourceLocated / review=Reviewed`；`mapping=NeedsEvidence / finding=NeedsEvidence` 留原组。待另行授权自实际渐变绘制消费者逆核静态／动画输入及钳位时点、空／单／多 stop、逐次 alpha、精度和失败可见状态；确有原生边再核有效配置和两架构 ABI。不判缺实现、缺陷或等价。正式门不动；x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。
