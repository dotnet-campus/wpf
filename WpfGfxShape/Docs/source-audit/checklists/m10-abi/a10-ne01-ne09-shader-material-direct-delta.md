# A10 NE01–NE09 — 材质到 shader 的交接与清理余差

Owner `M10-S2-A10` · [模块核验](module-verification-a03-a11.md#a10-verification)。原生短路径相对于 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core`，止于首次绘制和清理，不追后端或重领画刷。

| 分栏 | 对账与处置 |
|---|---|
| 物理 | [清单 A10a/b](../../inventory/m10-abi/files-001.md#L31-L32) ↔ [队列](../../plans/m10-abi/queue-001.md#L21) ↔ [原组](checklist-001.md#a10-task)，1 组 2 文件，双向差集 0／0。 |
| 原签名定义 | [P15](a10-shader.md#p15) 从 P01–P06 对 P07–P14 及原框，17 源＋8 头；[收口](a10-shader-static-closure.md#a10-disposition) 按四个调用点各补 6 分配、三个调用点各补 3 COM；宏声明不重复计三项既审查找，与[权威账](index.md#a10-macro-closeout) 为 58／58，双向差集及重复均 0。 |
| 支持 | 复用 [P15](a10-shader.md#p15) 的 PCH、`PERFMETER`、ProcessHeap、接口依赖及诊断/释放宏与[静态收口](a10-shader-static-closure.md#L62-L66) 的项目接线；材料调用不证明所有分配重载被选。 |
| 映射 | K3 的三种托管材质构造和 brush 依赖、默认 Material9、Abi 的 P12/P14 有界反查均回[旧处置](a10-shader-static-closure.md#L64-L66)；具体动态类型的原路径见下，不把候选资源分类当 shader IID、引用或同效着色的证据，不增 `CandidateOnly`。 |
| 问题 | `resources/{diffusematerial.cpp:96–121,emissivematerial.cpp:74–102,specularmaterial.cpp:106–131}` 三处各取 brush realizer，传空 factory 创建具体 shader；仅 specular 同时传资源 power。成功才将 shader 引用写给调用者并清局部；Cleanup 尝试释放未交接 shader 和局部 brush，不等于 shader 自身不持 brush。`resources/modelrenderwalker.cpp:400–441` 每项局部 shader 先置空，Realize 后 DrawMesh3D，二者失败均到 SubCleanup1；非空先 FreeBrushRealizations 再 Release，之后失败终止后续材质，外层恢复插值。保留 [NE01–09](a10-shader.md#L277-L280)，不推绘制写入回滚、跨线程保活或外部 QI。 |
| 运行递延 | 有效 x86/x64 PCH、SDK、堆、槽位、身份与候选绑定待产物；分配失败、部分绘制、末次释放及真实 QI 另须授权观察。目前四格 `NotRun`，`Stage3=GlobalLocked`。 |

**净减 2 束：三材质动态构造及所有权移交、逐材质绘制失败与清理。** 9 簇不销项，方法 +0／+0。
