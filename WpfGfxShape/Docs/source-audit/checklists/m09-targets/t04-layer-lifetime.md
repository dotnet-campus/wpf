# M09／T04：CRenderTargetLayer 状态与寿命（有限静态）

[组内登记](checklist-001.md#t04-task) · [权威账](index.md#t04-local) · [原队列 L／C2/C3](../../plans/m09-targets/queue-001.md#L15) · [物理键 T04a／T04b](../../inventory/m09-targets/files-001.md#L20-L21)

<a id="t04-layer-evidence"></a>
## 范围与签名证据

读取 `RTLayer.h:1–132`／`RTLayer.inl:1–117` 定界。`RTLayer.h:25–26` 是栈的前置声明，42 是友元；129 包含 `.inl`，不复制定义。`CRenderTargetLayer<TBounds, TTargetSpecificData>`（a39–82）是本批整类；仅 a46、a54 两个本地显式方法定义，均为头内私有构析、无局部预处理分支。边界、AA、后端数据是成员，不是方法；不从模板实例和隐式生成成员推增本批计数。栈是独立类，本批只引用必要的构析接缝。

- `T04a:46` `CRenderTargetLayer()`（a46–52）：构造体把几何蒙版和画刷指针置空、常量 alpha 置 `1.0f`、保存的 ClearType 提示置 `false`。未显式初始化 `rcLayerBounds`、`rcPrevBounds`、`AntiAliasMode` 或 `oTargetData`；类类型成员仍按其类型默认初始化，不据此声明全部字段为零。体内无分配、后端调用、锁或错误返回。栈接缝 b57–72 在 `AddMultiple` 成功后才 placement-new，前置扩容失败不进入该构造体；具体类型默认构造合同另待证。
- `T04a:54` `~CRenderTargetLayer()`（a54–58）：先 `delete` 几何蒙版（空指针无动作），再对非空画刷执行一次 `Release`（`shared/util/UtilLib/UtilMisc.h:71`，宏不置空）；这是层内所持资源的释放，不等于删除画刷或清空整个栈。随后语言规则继续析构成员，包括 `oTargetData`；没有 HRESULT、显式锁或像素回滚。本体指向的寿命边界为栈退层和剩余元素清理（b101–113、b33–45）；不把栈方法计为本批 Reviewed。

<a id="t04-ne01"></a>
## 候选、反证边界与待证（owner=M09/T04）

按 C2 读 `Abi/BitmapRenderTargetExports.Layers.cs:7–11,51–66` 和 `Abi/BitmapRenderTargetExports.Internal.cs:157–172`：候选用仅含前驱指针和四边的 `NativeLayer` 节点，分配时写入节点、结束时摘链并释放、丢弃时遍历释放；该节点没有原层的蒙版引用、保存提示或模板后端数据字段，因此不能从顺序相似推出析构合同等价。对 `WpfGfxShape/Code/WpfGfxShape` 用 `\bCRenderTargetLayer(Stack)?\b` 精确词界检索无命中，仅说明该搜索面未见同名；C3 与完整生产路径未追，`mapping=NeedsEvidence`，不判缺实现或升级映射。

- [ ] `T04-NE01`：从原模板参数与 C2/C3 候选的实际所有权边取证，核默认层、持有几何／画刷的正常退层及整栈销毁，确认释放对象、次数、后端成员析构顺序、访问域和双架构边界；不重开 T02 既有方法或追其实际绑定。当前不证明等价、运行通过或完整配置覆盖。

<a id="t04-stack-next"></a>
## 同组栈类（已交付）

`CRenderTargetLayerStack<TBounds, TTargetSpecificData>`：a96–126／b33–113，后续批已核显式析构、Push/GetCount/Top/Pop 及容器扩容、借用引用和退栈合同；见[独立证据](t04-layer-stack-lifetime.md#t04-stack-evidence)，本页两旧键不重计。
