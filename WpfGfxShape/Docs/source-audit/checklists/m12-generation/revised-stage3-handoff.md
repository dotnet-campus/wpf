# M12 · 原索引列名的 C1–C7 生成链待证移交

[原索引映射边界](index.md#映射边界与待证)明确列 C1–C7；[当前续接](index.md#当前续接)只有历史 C13 创建和 M01-B004，没有 M12 审查余批、上次交付断点或对应的下一批锚点。以下沿[原映射及证据限度](../../plans/m12-generation/mapping.md)移交具名缺口，不扩到 Q01–Q08 全域，不认定生成物同名即同源。按同基线、SDK 和有效配置分别保留原/候选的输入、产物哈希及生产消费记录。

| 原合同 → 已知候选／影响 | 待授权取证、实施入口和判据 |
|---|---|
| C1：schema 命令布局和变长记录 → `Core/GeneratedProtocol.cs` 仅有结构/Writer/Router 线索，不能证明 pack 或错误边界；错读会破坏包分派。 | 从 `CommandStructure`/`FileCodeSink` 对照生成 h/cs 及候选 Writer/Router；双架构对比 ID、宽度、offset、pack、最短/变长/截断/长度溢出的字节和返回，不只比较类型名；修实际定义或序列化/消费处。 |
| C2：命令/资源 ID、别名和哨兵及资源寿命 → `MilResourceType`/`HandleTable` 为文本定位，错 ID 或所有权可能误分派或遗留句柄。 | 从 `CommandType`/`ResourceType` 及各输出取得 ID 表，对照发布包和 HandleTable 消费，验证未知/保留 ID、重复创建/释放与失败输出；修生成表或实际句柄入口。 |
| C3：版本输入、计算和生效条件 → 原已阅 rsp 未列 `ProtocolFingerprint`，候选只见四个协议常量；可能接错版本，未证实际启用。 | 从 F025/F084–F085 取得有效响应文件、生成记录、常量来源和双方版本检查入口；比较同版及错版拒绝、末 ID 和配置启用情况；有生产偏差才修输入/版本生成或检查处。 |
| C4：Render/WIC 类型及 enum 的宽度和取值 → 无全局候选对应，命令结构只覆盖局部，错宽会破坏封送或格式选择。 | 从 F022/F031 生成器、F114/F117 输出及实际 include/Compile 得布局/枚举清单；配对候选实际消费者，双架构核宽/偏移、已知与未知值；修绑定的类型定义、投影/消费接口。 |
| C5：生成结构到资源/渲染数据消费者 → `Generated3DResources`、`GeneratedBrushResources`、`GeneratedEffectResources` 为结构/Writer 线索，renderdata、动画、Element 路径未证。 | 从 README 列明的生产输出追实际入项；获取代表 3D/brush/effect 及 renderdata/动画/Element 路线的结构、Writer 和实际分派/依赖生命周期。验证适用消费者读取同一合同；修生成/绑定，资源行为归其原 owner。 |
| C6：processed 复制来源与生产消费 → 仅有历史复制说明，候选 `UceChannelExports`/`GeneratedProtocol` 只是消费者线索。 | 沿 [M10 I03 任务](../m10-abi/i03-revised-stage3-handoff.md)复用有效生成和 Copy 收据，在 F119–F122 回配 AV/core 独立生成身份及 `Graphics.props` 的已求值选择；路径/字节和实际消费者必须闭合，不重复取证；修真实生成/复制/消费处。 |
| C7：MCG/CSP 入口、模型及运行库提供的交付合同 → 原有 `ResourceGenerator.Main` 链及 CSP 项目线索，未定位候选同合同工具；可能影响输出再生和维护，不等于生产缺实现。 | 从原 MCG/CSP 已求值入口及实际生成清单对照候选项目/工具引用与产物来源；同输入比较可再生输出、失败及清理，区分不需要同工具但交付可再生与缺必要生产链；若证实后者，实施入口为实际生成/构建链。 |

各项若证实差异，按表修对应边并重取同条件产物和消费证据；若证据支持合同一致或明确不适用，逐条处置并保留依据；若缺配置、生成来源、绑定或运行证据，继续 `NeedsEvidence`。未执行生成或运行；四格 `NotRun`，正式门及阶段锁不动。若修订原交接另有 C1–C7 以外的余项，仍缺其组/职责、最近交付及下一批指针，不能从未勾父门反推。
