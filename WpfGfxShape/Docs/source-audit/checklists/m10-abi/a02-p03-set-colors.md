# M10／A／A02-P03 等距停靠点数据设置与失败清空

<a id="a02-p03-evidence"></a>

[原范围](a02-basebrushes-inventory.md#a02-p03-scope) · [原组逐签名框](checklist-001.md#a02-p03-reviewed) · [M10 权威账](index.md#a02-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)。唯一 owner `M10-S2-A02`；本包独占 `A02a:33`，`A02b:70–73` 是配对声明，不另记键。原路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape/`。不审其他 A02 定义。

<a id="a02-p03-set-colors"></a>

## 原签名与分支

`A02a core/api/api_basebrushes.cpp:33–99` — `HRESULT CGradientColorData::SetColors(__in_ecount(nCount) MilColorF const *pColors, UINT nCount)`。注释 `:23–31` 指明等距颜色停靠点，并称当前用于测试代码；注释不是实际调用范围或生产绑定证据。无局部显式预处理条件。正数输入按 SAL 提供可读的 `nCount` 个颜色，方法不检查指针、范围或与内部缓冲的别名；不承诺自引用或无效指针会得到 HRESULT。没有出参；修改的是对象的颜色与位置数据。

| 分支 | 原文行为 |
|---|---|
| 共同入口 `:40–44` | `hr=S_OK`，先 `Clear()`；不保留旧 stop 作为失败回滚。 |
| `nCount==0` | 不读 `pColors`，不追加、不做减一或除法；进入公共尾部，返回 `S_OK`，两计数为 0。 |
| `nCount==1` `:46/52–56/71–83` | 同一颜色追加两次，位置为精确字面值 `0.0f`、`1.0f`；`nCount-1` 为 0 但中点循环不进，不除零。 |
| `nCount>=2` `:59–83` | 按输入顺序批量追加 `nCount` 个颜色；位置依次为 `0.0f`、`FLOAT(i)/FLOAT(nCount-1)`（`1 <= i < nCount-1`）、`1.0f`。两点时无中点；端点不经除法，中点按源 `FLOAT` 表达式，未承诺数学上的精确等距或浮点互异。正常成功时两计数各为 `nCount`。 |

**错误与清空 `:55–60/71–99`。** 每个颜色追加和首／中／末位置追加受 `IFC` 检查；遇失败即以对应 `hr` 跳到 `Cleanup`，可发生在尚无写入或已有部分写入之后。`FAILED(hr)` 时再次 `Clear()` 保证两计数归零，避免消费者用单一计数读越界；不是恢复旧数据，也不是释放或抹除缓冲。成功也经过公共尾部，但不再次清空；`RRETURN(hr)` 返回当前状态，不把失败改成成功。此方法没有本地错误码转换、重试或异常捕获。

**共享边（仅回链，不转领、不重计）：** 入口与失败清空回链 [P02 的 `Clear`](a02-basebrushes-inventory.md#a02-p02-clear)，单计数和两视图回链 [P02](a02-basebrushes-inventory.md#a02-p02-evidence)。追加和 HRESULT 宏回链[既有支持边界](a02-basebrushes-inventory.md#a02-support-boundary)：`dynarray.h:143–175` 是容量内复制或转增长路径；`dynarrayimpl.cpp:233–242/257–275/295–300/443–478` 是算术检查（含容量溢出分支）、分配／重分配与成功后复制的失败来源定位，不追分配器有效绑定。`instrumentationapi.h:507–515/707/242/304–313` 是 `IFC` 跳转与 `RRETURN` 返回检查的文本边，不扩配置或插桩闭包。

<a id="a02-p03-ne01"></a>

## 限深候选与待证

`WpfGfxShape/Code` 对 `CGradientColorData|AddMultipleAndSet|SetColors\(|uStopCountMinusOne|equally spaced` 的文本检索未命中；仅沿 [P02 已定位的候选窗口](a02-basebrushes-inventory.md#a02-p02-ne01)核对相近数据路径。`Core/GeneratedBrushResources.cs:14–15/89–101` 的线性／径向 writer 接收已经带 `double Position` 的 `MilGradientStop` 并复制入包，该处不由纯颜色序列计算位置或复制单色。`:149–158/165–173/186–195` 在检查包和依赖后才形成并提交 `Stops`；有效空 payload 可提交空数组，所列 malformed 提前返回路径不替换原 `Stops`。这个路径不是原签名的先清空、再填充、失败后双计数归零；不把包验证失败与原数组追加失败视为同一错误，也不外推提交／分配异常的回滚行为。

`source=SourceLocated / review=Reviewed` 只覆盖此签名的有限静态合同；`mapping=NeedsEvidence / finding=NeedsEvidence` 留原组。待另行授权，从实际 stop 生产者与绘制消费者核实：谁生成等距位置／复制单色，空、单、多 stop 与精度如何投影，写入或分配失败是否暴露空、旧或部分状态；如落在原生边界，再核有效配置和两架构 ABI。现不推定等价、不等价、生产绑定、ABI、缺实现或缺陷；不启动其他包，不改变正式门。x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`；`Stage3=GlobalLocked`。
