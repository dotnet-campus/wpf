# A07-P13 两文件共享支持：有限静态处置

Owner `M10-S2-A07` · [领取](a07-p12-light-queries.md#next-scope) · [签名账](checklist-001.md#a07-task) · [权威账](index.md#a07-local) · [动态](../../reviews/m01-av/index.md#m10-a07-p13-next)。

<a id="evidence"></a>

| 有限证据 | 处置 |
|---|---|
| A07a:19–20 `precomp.hpp` 与 `using namespace dxlayer` | 源侧直接包含及名字解析边；不据此复原间接包含、有效编译配置或预编译产物。 |
| A07a:22–25 与 A07b:19–22 | 四个 `MtDefine` 和对应四个 `MtExtern` 按 Ambient、Directional、Point、Spot 一一配对；源有 `MILApi` 分类，头为声明侧，不把同一计量键作为两个方法。 |
| A07b:85/126/166/223 | 四派生类各有 `DECLARE_METERHEAP_ALLOC(ProcessHeap, Mt(...))`，均使用自身计量名；记录为宏使用与分配配置边，不据文本推定展开签名、可用重载、实际释放配对或候选分配器。 |
| A07b:62–69；A07a:41–43/179–181/322–324/491–498 | `DBG_ANALYSIS` 控制相关成员及写入；构造或环境灯设置清标志，方向与点灯 ViewSpace 置位，聚光灯两次调用间有条件清位。另有 `Assert` 消费位置，宏生产定义及有效条件不在该两文件内闭合。只回链 P08–P10，不重计。 |

<a id="a07-ne06"></a>

**A07-NE06（待证，owner `M10-S2-A07`）：** 另获授权后沿实际包含和配置核实计量、分配、诊断宏生产定义，展开身份、堆与释放配对、调试布局、x86/x64 和候选绑定。未执行、未展开；不改变 A06 共享支持的原归属。

+0 定位／+0 有限静态 Reviewed；A07 **21／21**，M10 **224／224**。原待证、正式分母 `Unknown / MethodInventoryIncomplete`、`PendingExpansion`、正式门、四格 `NotRun`、`Stage3=GlobalLocked` 不变。

<a id="next-scope"></a>

唯一后继 A07-P14：仅作 P01–P07 定位与 P08–P12 签名审查的显式键双向对账，并回挂 P13 与各待证；不代替正式门。