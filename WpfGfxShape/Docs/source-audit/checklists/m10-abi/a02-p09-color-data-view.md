# M10／A／A02-P09 画刷颜色数据访问

<a id="a02-p09-evidence"></a>

[原范围](a02-basebrushes-inventory.md#L78) · [原组逐签名框](checklist-001.md#a02-p09-reviewed) · [M10 权威账](index.md#a02-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)。唯一 owner `M10-S2-A02`；仅审既有键 `A02b:203`。原生锚相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选锚相对 `WpfGfxShape/Code/WpfGfxShape/`。

## 原签名与借用合同

- `A02b core/api/api_basebrushes.h:203–204` — `__out_ecount(1) CGradientColorData *CMILBrushGradient::GetColorData()`。类内定义，位于 `public` 段（`:129`），无 `virtual`、无接收者 `const`，在 `DBG` 块之外（`:159` 已结束）。无运行分支；对有效、仍存活的画刷直接返回 `&m_ColorData`，即同一画刷内嵌成员（`:214`）的可写借用别名，而非拷贝、单独分配或停靠点缓冲首址。反复获取仍是该成员；不转移所有权、不增引用、不延长画刷寿命，不可独立释放或在画刷寿命结束后解引用。
- `__out_ecount(1)` 指向一个数据对象，不保证有一个有效停靠点；即使无停靠点也返回成员地址。数据变动不使该地址变成快照。此体不读计数、不校验停靠点、不修改成员、不更新 token、不派发通知、不加锁，无空值回退或 HRESULT。经返回的可写别名访问不应被视为经画刷 setter；后续数据操作由其各自合同约束。对象借用与内部元素缓冲的借用应分开：成员地址仍有效不代表旧元素地址或逻辑范围仍有效，见 [P02 的计数、颜色／位置视图与清空](a02-basebrushes-inventory.md#a02-p02-evidence)。

## 直接边（既有支持仅回链）

- 写边：[P05](a02-p05-copy-from.md#a02-p05-evidence) 已记录 `core/resources/lineargradient.cpp:174–178` 与 `core/resources/radialgradient.cpp:326–332`：以返回对象作 `CopyFrom` 目标，`IFC` 是调用者的失败边，不是 getter 的失败边。不重审复制或资源方法。
- 读边：回链 [P02](a02-basebrushes-inventory.md#a02-p02-evidence) 和 [P07](a02-p07-gradient-properties.md#a02-p07-evidence)。`core/sw/swlib/swrast.cpp:772–799/803–852` 先取计数，少于两个由消费者报错；线性、普通径向和焦点分支把计数、颜色及位置视图传给颜色源。`core/hw/hwlineargradientcolorsource.cpp:298–322/398–411` 将对象以 `const` 指针读取颜色及计数来判断不透明性，并在需填充纹理时解引用传给 `FillGradientTexture`。消费者的 `const` 用法不收紧 getter 的签名；这些窗口不证明被调端是否保留视图、并发可见性或实际生产派发。不增消费者、配对声明或模板方法键。

<a id="a02-p09-ne01"></a>

## 限深候选与待证

- 在 `WpfGfxShape/Code` 按完整标识符检索 `GetColorData|CGradientColorData|CMILBrushGradient` 未命中；`GetColorDataPixelFormat` 是不同标识符。按渐变资源类型及 `.Stops` 定位只见资源定义和工厂分支，未见该属性的直接绘制读点；不穷尽别名、生成和间接调用。
- 沿 [P02 候选窗口](a02-basebrushes-inventory.md#a02-p02-ne01)限深核对 `Core/GeneratedBrushResources.cs:14–15/149–158/165–173/186–195`：线性及径向协议更新进入 `CommitGradient`，合法记录 payload 转成成对 `MilGradientStop(double Position, MilColorF Color)` 的数组，在依赖提交回调中替换 `Stops`。getter 不复制而返回当前数组引用，`private set` 限制属性赋值而不使数组元素只读；持有旧数组不随属性切换到新数组。该局部形态可印证访问当前停靠点的相关职责，但不是向活画刷成员借出同一个 `CGradientColorData*`，也不是双缓冲、`FLOAT` 位置视图或生产读写链等价的证据。协议分派、依赖提交及工厂只回链 P02；K3 仅定位。

仅 `A02b:203` 记 `source=SourceLocated / review=Reviewed`，不重计定位。`mapping=NeedsEvidence / finding=NeedsEvidence` 留 A02：另获授权后从实际线性／径向绘制消费者核实数据对象别名、寿命、更新后可见状态及生产绑定；如确有原生边界，再核有效配置、x86/x64 对象布局与调用约定。当前不证明 ABI 或绑定，不判等价、缺实现或缺陷。正式门不动；x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。
