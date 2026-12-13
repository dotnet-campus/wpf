# M08 H57 渲染状态管理器：整组静态覆盖

<a id="h57-static-closure"></a>

按 [H57a/b](../../inventory/m08-device/files-002.md#L38-L39)、[原局部结转链](index.md#shader-binding-state-local)分别归账；旧证只回链，条件与共同支持不再计正文。

| 职责 | a/b 源级键 | 原证 |
| --- | ---: | --- |
| VS/PS 绑定与常量 | 11/2 | [绑定](methods-shader-binding-state.md)、[常量](methods-shader-constant-state.md)，包含覆盖 2D 寄存器窗的检查体。 |
| 变换与固定功能切换 | 8/2 | [World/非 World、读回及变换](methods-transform-state.md)。 |
| 阶段与采样、纹理绑定 | 5/6 | [坐标重置](methods-texcoord-index-state.md)、[纹理/采样](methods-texture-sampler-cluster.md)、[两自由索引助手](methods-h57-stage-sampler-indices.md)；阶段包装及内联不混作单一键。 |
| 顶点输入、裁剪与视口 | 7/10 | [输入](methods-vertex-input-state.md)、[逻辑/硬件裁剪](methods-scissor-clip-state.md)、[视口](methods-viewport-state.md)。 |
| 通用槽与深度模板 | 3/5 | [通用槽](methods-render-state-slot-cluster.md)与[深度模板](methods-depth-stencil-cluster.md)，区分写失败失效与尺寸字段。 |
| 生命周期、默认状态、诊断和 Ex | 6/1 | [生命周期与 DBG](methods-lifecycle-default-state.md)、[Ex 交接](methods-d3d9ex-handoff.md)。 |

头 b 的 26 个手写正文按起行反查：`98,112,167,178,219,247,267,294,310,337,364,381,399,435,462,497,508,516,519,524,527,530,537,546,557,574`；其余接口/强写仅配对声明、成员数据、支持宏。a 的 40 键按上述职责去重，尾部 a1897–2081 仅为已审 DBG 表体，读至 2087 无尾体。H57b:153 两条引用转发与 b701 六个分配形态保持宏实例归属；a33–34 计量/线框标签与诊断分支保持支持，不按展开数相加。H67 的模板正文和显式实例不属于本组。`SetIndices` 强写未写回缓存的事实保留，不从同族流提交推等价。

原 66 个静态键及本地支持对齐，两原文件出差，净增方法 0。生产配置、宏有效展开、设备实际状态、映射及运行验收仍待证，正式门不动。
