# M10／A／A02-P05 渐变数据复制与失败清空

<a id="a02-p05-evidence"></a>

[原范围](a02-basebrushes-inventory.md#L74) · [原组逐签名框](checklist-001.md#a02-p05-reviewed) · [M10 权威账](index.md#a02-local) · [唯一动态续接](../../reviews/m01-av/index.md#m10-a02-basebrushes-next)。唯一 owner `M10-S2-A02`；仅审 `A02a:152`。原路径相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape/`。

<a id="a02-p05-copy-from"></a>

## 原签名、状态与别名

`A02a core/api/api_basebrushes.cpp:151–176` — `HRESULT CGradientColorData::CopyFrom(__in_ecount(1) CGradientColorData const *pColorData)`；配对 `A02b core/api/api_basebrushes.h:80–82`，不另计。原注释 `A02a:141–154` 说明从另一实例复制渐变停靠点；本地无显式预处理条件。SAL 要求输入指向一个可读实例；没有显式出参，结果写入接收者；本体先清空接收者再解引用输入，不检查空指针，不承诺把无效输入转成 HRESULT。

| 分支 | 原文行为 |
|---|---|
| 两次复制成功 `:157–161/170–175` | `hr` 初始为 `S_OK`，入口 `Clear()` 丢弃目标旧逻辑内容，先复制颜色、再复制位置。共享 `Copy` 以各自源计数批量追加到已清空的目标数组；对独立有效实例，源保持不变，目标得到值拷贝而非共享源缓冲。顺序和值原样保留，不排序、不转换位置、不按单一计数重新配对；源两计数一致时目标一致，本体不验证或修复源计数失配。空源按零项复制，目标保持空。公共尾部不再清空，`RRETURN(hr)` 返回最终状态。 |
| 颜色复制失败 `:160/163–175` | 第一个 `IFC` 保留失败 `hr` 并跳至 `Cleanup`，不尝试复制位置；`FAILED(hr)` 再次清空两数组并返回该失败。 |
| 位置复制失败 `:161/163–175` | 已完成颜色复制；第二个 `IFC` 将位置失败送至同一清理，清空两数组（包括刚复制的颜色），返回位置复制的失败。 |

**自复制 `pColorData == this`：** 无别名保护或先行快照。入口 `Clear()` 已把 aliased 源的两个逻辑计数归零；随后 `Copy` 读取零计数，`Grow` 无需扩容，两次均走零项复制，按所读文本返回成功而结果为空，不是保留原值的 no-op。这是本地顺序的静态推导，不是调用方允许自复制或对任意重叠/无效缓冲的保证。源指针的 `const` 不阻止经 `this` 修改同一实例。

**错误边界 `:165–175`：** 注释以消费者只用一个计数解释失败时双清空；不是事务式恢复旧停靠点，也不释放容量或擦除元素字节。本地无错误码转换、重试、异常捕获或并发原子性承诺；不能把每种无效输入都视为可到达 `Cleanup` 的 HRESULT 失败。

## 仅回链的共享边

- 逻辑计数、借用视图及清空语义回链 [P02](a02-basebrushes-inventory.md#a02-p02-evidence)／[`Clear`](a02-basebrushes-inventory.md#a02-p02-clear)。`common/shared/dynarray.h:531–534` 的 `Copy` 转发 `sizeof(T)`、源 `Count` 与 `m_pData`；增长与失败来源（算术检查、分配／重分配）、`RtlCopyMemory` 后增加计数及 `IFC`／`RRETURN` 回链 [A02 支持边界](a02-basebrushes-inventory.md#a02-support-boundary)和 [P03 共享边](a02-p03-set-colors.md#a02-p03-set-colors)。其中 `dynarrayimpl.cpp:233–239` 的容量足够早退与 `:443–478` 的复制长度支持零项推导；不另立模板签名或扩分配器、宏配置闭包。
- 原生直接调用仅回链 `core/resources/lineargradient.cpp:66–81/174–178` 与 `core/resources/radialgradient.cpp:119–124/150–171/326–332`：所见路径传局部 `realizedGradientStops` 到画刷的 `GetColorData()` 目标，两者在这些路径是不同对象；复制用 `IFC`，失败不进入其后的端点设置，也跳过相应路径后续的输出指针赋值（不保证调用者原先持有的引用或状态被清除）。`GetColorData` 仅回链[原盘点 `A02b:203`](a02-basebrushes-inventory.md#L42)，不启动 P09，不转领资源方法，不外推全部调用或生产闭包。

<a id="a02-p05-ne01"></a>

## 限深候选与待证

在 `WpfGfxShape/Code` 按标识符检索 `CopyFrom|CGradientColorData|m_rgPositions|m_rgColors` 未命中。只沿 [P02 已定位窗口](a02-basebrushes-inventory.md#a02-p02-ne01)对照 `Core/GeneratedBrushResources.cs:14–15/89–101/149–158/165–173/186–195`：writer 将按顺序传入的成对 `MilGradientStop(double Position, MilColorF Color)` 复制入新包；更新端用 payload 形成数组，提交回调替换 `Stops`。所见窗口不是两个数据对象间的先清空后依次复制；没有可对照的同对象 `CopyFrom`。有效空 payload 在提交时可替换成空数组；所列 malformed 提前返回不替换 `Stops`，不是复制失败双清空。分配、依赖提交异常的状态，以及 `double` 到原 `FLOAT` 的实际位置投影，都不由此窗口证明。

`source=SourceLocated / review=Reviewed` 仅覆盖该原签名的有限静态审查；`mapping=NeedsEvidence / finding=NeedsEvidence` 留原组。待另行授权从实际线性／径向生产者及绘制消费者核实值复制、精度、别名、失败后可见状态（空、旧或部分）与生产绑定；确有原生边界再核有效配置及两架构 ABI。不据未命中或窗口差异判缺实现、缺陷或等价。正式门不动；x86 Native、x64 Native、x86 Managed、x64 Managed 均 `NotRun`，`Stage3=GlobalLocked`。
