# M13 支持范围有限队列

[索引](index.md) · [清单](../../inventory/m13-support/files-001.md) · [映射](mapping.md) · [依赖](dependencies.md)。G均为M13模块局部编号，与同号F一一对应。
全部NeedsEvidence / NotReviewed / GateClosed；类型/方法Unknown / MethodInventoryIncomplete；x86/x64=NotRun。下列是未来取证顺序，不授权当前进入第二阶段。

| 顺序/子域 | 唯一组 | 文件数 | 有限拆分及风险 | 前置/候选 |
|---|---|---:|---|---|
| Q01 构建与导出支持 | G004、G026、G040–G045 | 8 | 先根路径/导入，再两项目/解决方案/def逐文件；核配置、显式源、项目引用、导出与processed复制，不执行 | ownership；mapping C1；dependencies B/P |
| Q02 调试辅助库 | G001–G003、G005–G017 | 16 | 先precomp/公共头，再dbghelpers、debug、event、flags、input、output头源交叉；minnt独立核来源；每类再拆1–5方法 | Q01；mapping C2；dependencies D/L |
| Q03 调试扩展与命令元数据 | G018–G025、G027–G039 | 21 | 先dbgxmain/milexts、argparse/help/cmd，再helpers/dumptable/milresource/stackcapture；未列Compile四源单列适用性；cmdstruct核生成链；其余头/PCH不得漏计内联 | Q01/Q02；mapping C3/C4；dependencies D/G/A |

8+16+21=45，G001–G045每个恰好出现一次；不按头源配对减少物理组。Q03含Generated G021，保留合同不做手写比较。零文件common直属不伪建组。
正式审查前先为目标类/文件建立完整methodId与定位，声明/定义互链；自由函数、构析、运算符、内联、模板、宏/条件分支按证据去重。复杂方法独立、大类续拆，不把整个Q当一个方法批。
未定位的候选不判NotImplemented；配置/生成/调试身份不能推出零方法或不适用。

下一唯一串行文档任务：M13全根物理分母及owner去重对账（不是继续支持文件实现审查）。重新递归枚举WpfGfx全根，与M01–M13逐文件清单比较，登记缺项/重项/NeedsAssignment隔离项并补分派规则，回读后更新总入口；本任务未执行该对账，仍GateClosed。
