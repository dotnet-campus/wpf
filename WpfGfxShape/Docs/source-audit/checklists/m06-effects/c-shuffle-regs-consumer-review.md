# M06 C-ShuffleRegs：记录消费合同

<a id="c-shuffle-regs-consumer-review"></a>

[原组](checklist-004.md#c-shuffle-regs-task) · [F115 六构造/访问键](c-shuffle-regs-record-review.md#c-shuffle-regs-record) · [记录交接与项目/PCH](c-shuffle-regs-support-tail.md#c-shuffle-regs-support-tail)。F114:1–90 全文件：前段标头与 PCH，以下为唯一显式定义。

- [x] F115:63 ↔ F114:25–89 `void CShuffleRecord::Assemble(CAssembleContext &actx, CMapper const &mapper)`：28–48 源未定义走栈位置到目标槽，断言目标已定义；49–69 目标未定义走源槽到栈位置。二者通过变量 ID 从 mapper 取位置，再由上下文形成帧记录，方向不互换。70–89 两槽都已定义则不查变量 ID，断言槽组一致并交接槽间搬移。没有双空槽的正常路径，也没有独立校验或错误返回。

三支均按 `m_vt` 处理指针、32 位整数、向量整数、标量浮点及向量浮点；同一位置的专用类别在宏真支为 MMX、否则为宽整数。仅记录其类型、宽度及方向合同，不复写指令表。三处未知类型均落 `NO_DEFAULT`；类型正确性、变量 ID 对应与槽有效性依赖上游，不以断言代替实际绑定证明。F087:169–172 负责链遍历，本定义不增删记录或改链。

**本地 7/7（F114 1/1、F115 6/6）**，Reviewed +1，已知净增 0。结合已有直接支持移出原组差集；实际平台配置、布局、所有权、消费者与 C4 待证，正式门不勾，不生成机器码、不执行。
