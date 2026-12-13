# A09 NE01–NE05 — 渲染状态生产与消费余差

Owner `M10-S2-A09` · [模块核验](module-verification-a03-a11.md#a09-verification)。原生短路径相对于 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core`。只查状态生产与消费的第一跳。

| 分栏 | 对账与处置 |
|---|---|
| 物理 | [清单 A09a/b](../../inventory/m10-abi/files-001.md#L29-L30) ↔ [队列](../../plans/m10-abi/queue-001.md#L20) ↔ [原组](checklist-001.md#a09-task)：1 组 2 文件，双向差集 0／0。 |
| 原签名定义 | [P08](a09-renderstate.md#p08) 由 EOF 盘点往返 P03–P06 与独立框，9 源＋1 头；[宏收口](a09-renderstate-static-closure.md) 的 `A09b:104@222–227`、`:109@54–56` 是非重叠的 6 分配＋3 COM，配[权威账](index.md#a09-closeout) 19／19，双向差集及重复均 0；宏声明及共享体不计。 |
| 支持 | 复用 [P07](a09-renderstate.md#p07) 的 API 源/PCH/聚合头，以及静态收口的 ProcessHeap/meter 和基类委派。不将精确创建词仅见本源、或内嵌状态生产当成类分配调用闭包。 |
| 映射 | K1/K3 沿 [P05/P06](a09-renderstate.md#a09-ne03)；另实核 `WpfGfxShape/Code/WpfGfxShape/Abi/BitmapRenderTargetExports.Drawing.cs:168–209`：软件路径用局部 state/context，以 `&state` 设前缀并暂挂 `&context`，槽调用处于 try 中，finally 清挂载、释放句柄及目标引用；这只是该本地路径，非外来 `CContextState` 的生产、持久 COM 对象或有效布局证明。 |
| 问题 | `uce/drawingcontext.cpp:161–176,5629–5633`：取得内部目标并切换成功后才写默认插值/AA、接 `&m_renderState`；GetState 返回同一成员地址，不是 CMILRenderState 的 GetRenderStateInternal。:4156–4214 直接保存/改成员；选项栈 push 失败会回弹类型栈，且尚未改状态。不经过 A09 setter 及唯一计数。限 core 搜 `GetUniqueCount(`、`GetUniqueness(`，可见画刷/显示等邻接消费者，未连到 A09；不外推无间接缓存。原 [NE01–05](a09-renderstate.md#L128) 全保留。 |
| 运行递延 | 有效双架构 PCH、堆、槽布局及原候选绑定待产物；失败清理、真实寿命、矩形失效与重复设置后缓存行为另须授权观察。四格 `NotRun`，`Stage3=GlobalLocked`。 |

**净减 3 束：原状态生产／借用、选项失败与计数消费者边界、候选局部上下文生产／清理。** 5 簇不销项，方法 +0／+0。
