# A15 NE01／NE02 — 渲染上下文直接消费与寿命

Owner `M10-S2-A15` · [模块核验](module-verification-a13-d07.md)。原生短路径相对于 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core`。止于首次消费，不重领 A09、A05。

| 分栏 | 对账与处置 |
|---|---|
| 物理 | [清单 39](../../inventory/m10-abi/files-001.md#L39) ↔ [队列 26](../../plans/m10-abi/queue-001.md#L26) ↔ [原组](checklist-001.md#a15-task)：一头，双向差集 0／0。 |
| 原签名定义 | [P07](a15-rendercontext.md#p07) 从 P02–P04 逐键对 P05/P06 与签名框，3＋4＝7，无独立宏增补，与[收口](a15-rendercontext-static-closure.md)及[权威](index.md#a15-local)一致；双向差集、重复均为 0。 |
| 支持 | A14:72 直接包含沿 P07。`WpfGfx/shared/util/UtilLib/UtilMisc.h:67–69` 仓内 `ReleaseInterface` 判空后释放/清空，`ReplaceInterface` 先释放旧槽再赋新、条件增引；不由此保证同地址替换的外部保活或有效宏选择。 |
| 映射 | 复用 [A09 候选快照](a09-ne01-ne05-renderstate-direct-delta.md)与[A05 工厂](a05-ne01-factory-consumer-lifetime-delta.md)；均不是 A15 构析及弱借用的等价证明，不作缺实现裁决。 |
| 问题 | **NE01：** `hw/hwsurfrt.cpp:2501–2541` 的 `TRUE` 局部构造直接给 effect brush context，设备一支显式 Ensure2DState；不外推所有 2D 构造。`uce/drawingcontext.cpp:295–348` 先改 viewport/重置光照，目标 Begin3D 成功才置 `In3D`；End3D 先清标志再调用目标，失败不恢复。**NE02：** `meta/metaiterator.cpp:250–266` 调整成功且上下文非空才传显示索引；`common/display.cpp:2086–2099` 越界返回该显示集默认设置。`uce/rendertarget.cpp:77–129` QI 成功时经 drawingcontext 写弱指针并马上释放局部 QI 引用；QI 失败分支不清原槽，ReleaseDrawingContext 则先清再释放。`glyph/baseglyphpainter.cpp:110–118` 将弱指针和显示设置传给 scale 选择；未证明所有交错下的寿命。两个原簇留 [P05／P06](a15-rendercontext.md#a15-ne01)。 |
| 运行递延 | 有效布局、宏、断言及 x86/x64 绑定须产物；3D 失败、引用替换、DPI 置换与销毁交错另须授权观察。四格 `NotRun`；`Stage3=GlobalLocked`。 |

**净减 3 束：2D／3D 首次消费及失败边界、显示索引及引用支持、DPI 借用生产／清空／消费。** 2 簇不销项，方法 +0／+0。
