# M11 Foundation

选题提示：`registry-defaults`（注册表配置缺失时可见的默认行为）、`optional-api-fallback`（系统 API 无法动态解析时调用方可见的回退或失败）。

[阶段二入口](../../plans/m11-foundation/) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [ ] M11-0008 [差异] 最终适配器标识查询失败时保留默认厂商和设备 ID
  原版在写入 ID 前退出，保留初始 Unknown 并标记坏驱动；候选负返回也标记坏驱动，但会写入查询出参 ID。[显示侧静态对照](../../checklists/m08-device/support-h44-graphics-card-table.md#h44-graphics-card-table-review)
  候选 `Core/Direct3D9DisplaySetFactory.cs` 的 `ReadDisplayDriverSnapshots`：令最终查询返回失败且出参带非零 ID；消费者读取的厂商和设备 ID 均应为 `0`、`IsBadDriver` 为真；成功查询仍保留实际 ID。

- [ ] M11-0007 [核验] 硬件加速注册表键或值缺失时保持适配器默认启用
  原版从 HKCU `Software\Microsoft\Avalon.Graphics` 查询 `DisableHWAcceleration`，开键或四字节查询失败时默认启用；候选托管读取的异常和类型分支尚未证实等价。[注册表静态对照](../../inventory/m08-device/methods-hd04.md#hd04-methods) · [候选配置消费](../../reviews/m01-av/reconciliation-r04-c07-m006-n06.md#L11)
  候选 `Core/Direct3D9RegistryDatabase.cs` 的 `ReadDisableHardwareAcceleration`：固定其他渲染策略，x86/x64 分别对照缺键、缺值、DWORD 0、非零 DWORD 和超出四字节的值；读入结果及适配器启用状态逐例与原版一致才通过。

- [ ] M11-0006 [核验] 颜色换算跨 Gamma 查表边界时保持像素值
  原版使用 `GammaLUTs.inc`；候选实际消费的表或算法尚未对应，常量、索引或舍入变化可能改写像素。[具名移交](../../checklists/m11-foundation/revised-stage3-handoff.md#L21)
  候选入口从生产颜色换算调用者定位：同一输入覆盖表两端和相邻索引切换两侧，比较实际消费的换算值及输出像素；逐样本相同才通过。

- [ ] M11-0005 [核验] 延迟调用遇到缺模块或缺符号时保持返回与句柄寿命
  原版 `DelayCall`／`ModuleHandle` 有独立的解析失败与句柄所有权合同；候选通用调用端未定位，不能由 D3D 工厂推定。[具名移交](../../checklists/m11-foundation/revised-stage3-handoff.md#L20)
  候选入口从对应生产调用者的延迟解析或调用边定位：x86/x64 分别对照缺模块、缺符号及随后正常调用的返回值、是否执行目标调用和句柄释放时机；三者逐例一致才通过。

- [ ] M11-0004 [核验] 能力跨 Tier 阈值或配置覆盖时发布相同级别
  原版 Tier 判定涉及设备能力与注册表开关；候选能力计算与配置、发布消费者的绑定尚未核实。[C4 移交](../../checklists/m11-foundation/revised-stage3-handoff.md#L10)
  候选 `Core/Direct3D9HardwareCapabilities.cs`、`Core/ChannelGraphicsCapabilities.cs`：固定硬件与驱动，对照阈值两侧、配置默认与覆盖、硬件不可用；同一生产消费者收到的 Tier 和能力位逐例一致才通过。

- [ ] M11-0003 [核验] 拓扑或 DPI 变化时更新显示集并保持旧集通知寿命
  原版替换后在显示管理锁外通知，通知返回后归还旧集引用；候选刷新失败时的快照状态及发布顺序未证。[C3 移交](../../checklists/m11-foundation/revised-stage3-handoff.md#L9) · [原通知边](../../checklists/m08-device/checklist-001.md#h03-display-change-handoff)
  候选 `Core/Direct3D9DisplaySetManager.cs`、`Core/Direct3D9DisplaySetFactory.cs`：对照拓扑变化、仅 DPI 变化及刷新失败时的快照、状态和通知；替换通知须在锁外且旧集在通知返回前保持有效。

- [ ] M11-0002 [核验] D3D 系统入口不可用或工厂失败时保持返回与清理
  原版 D3DLoader 装载、解析失败与释放寿命尚未与候选工厂对齐；存在同名入口不足以证明失败合同一致。[C2 移交](../../checklists/m11-foundation/revised-stage3-handoff.md#L8)
  候选 `Core/Direct3D9Factory.cs`：x86/x64 分别对照模块不可用、符号不可用、工厂返回失败及随后重试；工厂输出、HRESULT 和模块或对象引用的清理顺序逐例一致才通过。

- [ ] M11-0001 [核验] 缓冲读写遇到截断或长度越界时保持失败后状态
  原版 reader/writer 的失败状态尚未映射到候选生产链；候选边界保护设施不证明失败后的游标或目标内容相同。[C1 移交](../../checklists/m11-foundation/revised-stage3-handoff.md#L7)
  候选从 `Core/BoundsCheckProtection.cs` 的实际读写调用者定位：对照零长度、恰好容纳、截断和超长请求；返回码、游标、复制字节数与目标缓冲内容逐例一致才通过。
