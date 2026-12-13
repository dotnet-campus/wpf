# M10／A／A02-P04 单停靠点数据追加与失败清空

<a id="a02-p04-evidence"></a>

[原范围](a02-basebrushes-inventory.md#L73) · [原组逐签名框](checklist-001.md#a02-p04-reviewed) · [M10 权威账](index.md#a02-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)。唯一 owner `M10-S2-A02`；本包独占 `A02a:111`，配对声明不另计。原路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape/`。不审画刷转发入口或其他 A02 定义。

<a id="a02-p04-add-color-with-position"></a>

## 原签名与分支

`A02a core/api/api_basebrushes.cpp:110–139` — `HRESULT CGradientColorData::AddColorWithPosition(__in_ecount(1) MilColorF const *pColor, FLOAT rPosition)`，配对 `A02b core/api/api_basebrushes.h:75–78`。原注释 `A02a:103–107` 界定为追加一个停靠点；本地无显式预处理条件。SAL 要求 `pColor` 指向一个可读颜色，方法直接解引用，不检查空指针或别名，不承诺无效输入会得到 HRESULT。位置以 `FLOAT` 原值传给位置数组，不在本地验证范围、有限性或顺序，不夹取或排序。无显式出参，状态变化发生在对象的两数组中。

| 分支 | 原文行为 |
|---|---|
| 两次追加成功 `:118–138` | `hr` 初值为 `S_OK`；不预清空，先颜色 `Add(*pColor)`，后位置 `Add(rPosition)`。两次均成功时保留旧元素和顺序，各追加一项；从计数一致的入口得到计数一致的结果，新颜色与位置按同一末尾索引配对。公共尾部不执行 `Clear()`，`RRETURN(hr)` 返回最终状态。 |
| 颜色追加失败 `:120/123–138` | 第一个 `IFC` 保留失败 `hr` 并跳至 `Cleanup`，不尝试追加位置；`FAILED(hr)` 触发 `Clear()` 清空两数组的逻辑范围（包括旧停靠点），返回该失败。 |
| 位置追加失败 `:121/123–138` | 颜色已先追加，第二个 `IFC` 将位置追加的失败送至同一清理；`Clear()` 清空两边，包括新追加的颜色和旧停靠点，返回位置追加的失败。 |

清理不是单项回滚：`A02a:125–132` 说明消费者只用一个计数，失配可能导致越界读取，而 `RemoveAt` 自身可能失败；本体不调用它、不保留旧状态，也不重试或转换失败码。清空保留缓冲容量，不释放或抹除元素字节；无本地异常捕获或并发原子性承诺。

**共享证据只回链，不重审、不重计：** 双数组、单计数、借用视图与直接消费者见 [P02](a02-basebrushes-inventory.md#a02-p02-evidence)，逻辑清空见 [P02 `Clear`](a02-basebrushes-inventory.md#a02-p02-clear)；追加／增长失败来源与 `IFC`／`RRETURN` 文本合同回链 [A02 支持边界](a02-basebrushes-inventory.md#a02-support-boundary)及 [P03 共享边](a02-p03-set-colors.md#a02-p03-set-colors)，不扩模板、分配器、宏配置或生产闭包。

<a id="a02-p04-ne01"></a>

## 限深候选与待证

在 `WpfGfxShape/Code` 文本查 `AddColorWithPosition|CGradientColorData|m_rgPositions` 未命中；只沿 [P02 已定位窗口](a02-basebrushes-inventory.md#a02-p02-ne01)对照 `Core/GeneratedBrushResources.cs:14–15/89–101/149–158/165–173/186–195`。线性／径向 writer 接收成对的 `MilGradientStop(double Position, MilColorF Color)` 序列（可含单条），按输入复制到包；更新端从 payload 形成新数组并提交替换 `Stops`，未在所读窗口按传入单条对现有 `Stops` 追加。有效空 payload 可提交空数组；所列 malformed 提前返回不替换 `Stops`，不是原签名两次追加任一次失败即清空，也不代表候选分配或提交异常的处置。此窗口只证明局部协议数据路径，不穷尽别名、间接生产者或有效绑定。

`source=SourceLocated / review=Reviewed` 仅指该原签名及分支。`mapping=NeedsEvidence / finding=NeedsEvidence` 留原组：待另行授权从实际停靠点生产者及绘制消费者核实单条追加顺序、已有元素保留、位置精度和失败后可见状态（空、旧或部分）；确有原生边界再核有效配置与两架构 ABI。不据窗口差异或未命中判等价、缺实现或缺陷，不推定生产绑定。正式门不动；x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。
