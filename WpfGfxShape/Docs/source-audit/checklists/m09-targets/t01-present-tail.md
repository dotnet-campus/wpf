# M09／T01：呈现决策与类内尾项（有限静态）

[组内签名框](checklist-001.md#t01-present-tail) · [模块权威账](index.md#t01-local) · [原队列 B／C0/C1](../../plans/m09-targets/queue-001.md#L12) · [物理键 T01a／T01b](../../inventory/m09-targets/files-001.md#L14-L15)。`a`／`b` 为 `core/targets/BaseRT.cpp`／`BaseRT.h`；唯一 owner 为 M09/T01。

<a id="t01-present-decision"></a>

## 呈现决策 · T01a:363

`HRESULT CBaseRenderTarget::ShouldPresent(__in_ecount(1) RECT const *pInputRect, __out_ecount(1) CMILSurfaceRect *pResultRect, __inout_bcount((CDirtyRegion2::MaxDirtyRegionCount) * sizeof(RECT) + sizeof(RGNDATA)) RGNDATA **ppDirtyRegion, __out bool *fPresent)`；核读 a347–449，配对声明 b62–67，不另计。定义本身不在 `#if DBG` 中；宽高上界是断言，不是一般矩形验证。`tagMILDisablePresent` 另受下列支持宏约束。

| 分支 | 原生静态合同 |
|---|---|
| 禁呈现跟踪标签启用 | 从 a385–388 直接到 `Cleanup`；`hr` 仍为 `S_OK`，跳过三个出参写入，不等同于写 `false`。 |
| 空失效标记／无失效 | 输入矩形先复制到局部结果。空失效标记优先，写呈现为真、原输入矩形、空脏区；若无任何失效，仍写原输入矩形和空脏区，但呈现为假。 |
| 简单失效／复杂失效相交后不再复杂 | 简单失效直接从累计区域取边界；复杂失效与输入矩形做 `RGN_AND`，变成简单或空区域时从临时区域取边界。两路对局部矩形求交，让 `Intersect` 返回值决定是否呈现，不写非空脏区。未据此体推断空交矩形的精确表示。 |
| 相交仍复杂 | 把相交后的临时区域交给既有 [T01a:311 导出合同](checklist-001.md#t01-region-clip-alpha)，呈现为真，保留输入矩形，返回成员缓冲的借用地址；不移交所有权。 |
| 失败与临时句柄 | a406／409／414／432 检查失败转 `Cleanup`，在三个出参的共同写入点之前。a440 的 `DeleteObject` 只在失效分支正常顺序上可达；共同出口没有第二次释放。这里仅记录控制流，不判实际失败复现或生产影响。 |

原生直接边：`core/hw/hwdisplayrt.cpp:377–398,427–447` 与 `core/sw/swlib/swhwndrt.cpp:369–395,422–430` 均初始化 `fPresent=false`、脏区指针为空，在 `IFC` 成功且呈现为真时才消费输出；硬件非 COPY 路径舍弃脏区，软件向 presenter 传入同一源／目的矩形及脏区。跨组仅取调用边，不重计、不重新验收。

候选在 `WpfGfxShape/Code` 按 `ShouldPresent|DisablePresent|DbgAssertNothingInvalid|AssertNothingInvalid` 限定搜索。`Core/Direct3D9SurfaceRenderTarget.cs:3765–3788,3814–3833,3862–3913,3915–3950,3968–3989` 可追到决策与提交：托管先初始化两个 `out`，先拒绝退化输入，再检查空失效标记；再按失效矩形逐项求交，用交集面积之和与包围框面积判断返回裁剪矩形还是交集列表。追加失效矩形时扣除已存覆盖；这解释面积比较的前提，但不证明与 GDI 区域分解、输出寿命或实际序列化等价。决策只返回 `bool`，未见此体对应的禁呈现标签或 GDI `HRESULT` 通道。候选 COPY 提交才携带矩形与列表，其他模式传空；这些是已读调用边，不证明实际生产绑定。

<a id="t01-debug-tail"></a>

## 诊断尾项 · T01a:455

`void CBaseRenderTarget::DbgAssertNothingInvalid() const`；核读 a451–464 和 b69–71，声明与定义均为 `#if DBG`。仅断言累计区域 `GetRgnBox(m_hrgnInvalidRegion, &rect) == NULLREGION`，不清区域、不改失效标记、无对外状态返回，不可作为发布路径验证。工作区精确名检索只见声明及定义；上述候选限定搜索未命中对应诊断，不能排除异名或配置生成调用，不判缺实现。

<a id="t01-explicit-delta"></a>

## 显式定义差集与支持尾项

按 T01a 限定类型签名筛选（剔除注释与宏参数伪命中），核文件首部以及呈现段至 EOF；T01b 用 b1–78、b98–160 与已交付 b79–97 对接。旧键只回链：[基础状态、创建与引用](t01-base-state-creation-reference.md) 为 a32/55/76/107/188/215；[失效、裁剪和 alpha](checklist-001.md#t01-region-clip-alpha) 为 a230/252/293/311、b79/89。相对旧 12 键，原合批显式差集仅 a363、a455；其余头声明只配对，b125 为注释。**该类在 T01a/b 的本地显式方法已有证据；未声明完整预处理、SDK、ABI、生成或 M09 分母闭合。**

串行回核：T01a 的限定名命中剔除 a25 的计量字符串及注释后，定义键为 a32/55/76/107/188/215/230/252/293/311/363/455；T01b 类体内只有 b79/89 有方法体，b62–67 与 b69–71 分别配对 a363 与 a455，不另计。回读至两文件 EOF（a464、b160），未见追加定义。以已结转的 14 键为基线，剩余显式定义差集为空；`ShouldPresent` 与 `DBG` 诊断保留在同一原批，不拆成后继入口。

| 支持位置 | 可证尾项与归属边界 |
|---|---|
| a23、b22 | 实现依赖本地 `precomp.hpp`；`precomp.hpp:35` 纳入 targets 聚合，`Targets.h:29` 与 `BaseSurfRT.h:25` 纳入 `BaseRT.h`。头用 `#pragma once`，不把聚合包含或派生类另计为 T01 定义。PCH 与聚合组另有其 owner。 |
| a25、a27 | `AvalonDebugP.h:192,214–218,229–235`：`PERFMETER` 分支中 `MtDefine` 注册计量项，另一支为空；T01 的既有分配点 a166/326 消费 `Mt(DirtyRegionData)`，只回链。`AvalonDebugP.h:562–572,604–605,635`：`DBG`、`RETAILDEBUGLIB` 均不为 1 时 `DeclareTag` 为空、`IsTagEnabled` 恒假；另一支注册默认关闭的标签，a385 消费。两项均为条件支持，不新增方法键。 |
| b65、b146–156 | SAL 引用 `core/uce/dirtyregion.h:114` 的 `MaxDirtyRegionCount`；b146 初始容量常量和 b148–156 的句柄、成员缓冲、容量及标记是状态支持，不是方法。未据注释或初始容量推定实际输出上限或双架构布局。 |

<a id="t01-present-tail-needs-evidence"></a>

## 验收待证（M09/T01）

- [ ] 呈现输出与错误：后续先定位真实硬件／软件候选绑定和输入约束；对照退化输入叠加空失效标记、简单／空交／复杂交、禁呈现与 GDI 失败。验收需分别核是否提交、三个出参是否写入、矩形与覆盖范围、`HRESULT` 保留、临时区域释放与缓冲借用期，以及 COPY／非 COPY 交接。当前仅有分支与调用边，未证实际绑定或运行结果。
- [ ] 诊断与支持：后续核实际 `DBG`／`RETAILDEBUGLIB`／`PERFMETER` 定义、PCH/宏绑定、诊断消费者和双架构 `RGNDATA` 边界；若仍无候选，记录实际配置搜索范围与处置。不从静态名称命中推发布可达性。

两键 `SourceLocated`／有限静态 `Reviewed`；`mapping=NeedsEvidence`，未判 `Equivalent`、`Confirmed` 或 `NotImplemented`。既有待证不变，正式门不勾；四格 `NotRun`，`Stage3=GlobalLocked`。
