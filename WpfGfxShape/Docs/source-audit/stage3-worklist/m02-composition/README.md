# M02 Composition

选题提示：`batch-visibility`（提交前后何时看见场景更新）、`channel-disconnect`（合成通道断开后未处理更新的去向和后续提交的结果）。

[阶段二入口](../../plans/m02-composition/index.md) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [ ] M02-0029 [核验] 跨线程合成停机时待处理普通批不晚到执行
  原版关闭排空可处理通道附着/拆离，但不执行普通批；候选停止置位后 worker 仍优先处理待办，是否执行对应普通更新未证。[证据](../../reviews/m02-composition/M02-F019-M012.md)
  候选：`Core/PartitionScheduler.cs:114–159,203–212`。在普通批已排队但未消费时触发对应停机，须与原版一样不执行该更新，通道拆离及调用完成结果一致。

- [ ] M02-0028 [差异] Visual 偏移写入折合为同一单精度值时不额外失效
  原版将双精度偏移转为单精度，仅在状态改变时传播失效；候选保留双精度并通知。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b13)
  候选：`Core/GeneratedVisualTargetResources.cs:152–165`。先重复写入相同偏移，再写入折合为相同单精度的不同值；须成功，坐标保持原值、不新增失效；真实偏移改变时正常失效。

- [x] M02-0027 [差异] 径向渐变只更新中心、原点或半径时刷新绘制参数
  原版更新中心、渐变原点和双半径；候选将四项值纳入当帧快照，即使色标不变也用新参数生成径向映射及焦点。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b58)
  入口：`GeneratedBrushResources.cs` → `GradientTexture.cs` → 普通软件及 D3D9 同心／偏心 `DrawGeometry` 和图元填充、描边。按源码逻辑验收，未做原版像素对照。

- [ ] M02-0026 [差异] 已绑定的线性渐变收到非整色标时按原版解绑并通知
  原版进入处理器便解绑，色标校验失败时仍通知；候选在校验通过前不提交，保留旧状态。[证据](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b57)
  候选：`Core/GeneratedBrushResources.cs:149–181`。已有色标及动画订阅时发送可解码但非整元素的负载，须同码拒绝、解除旧订阅并产生与原版一致的变更通知。

- [ ] M02-0025 [差异] 已有 PixelShader 收到带额外尾部或无效长度的更新时匹配原版状态
  原版先清旧码，按声明复制整 INT 字节码，不要求耗尽尾部、不在此校验模式，失败仍通知；候选先验模式及精确尾长，失败保留旧 generation。[分派](../../reviews/m02-composition/q15-dispatch-volume-3.md#q15-b46) · [资源](../../reviews/m03-resources/q51-effect-members.md#L5)
  候选：`Core/GeneratedEffectResources.cs:49–142`（更新 `66–84`）。从实际命令入口用相同有效字节码测恰好、额外尾部及声明超量，对齐接受边界、HRESULT、后续字节码／版本及变更通知。

- [ ] M02-0024 [差异] GuidelineSet 进入资源更新后拒绝无效轴长度时清除旧轴并通知
  已解码且目标类型正确时，原版进入更新即释放旧轴，长度失败清空两轴并通知；候选校验失败保留旧轴和动态位，不通知。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b03-update-contract)
  候选：`Core/GeneratedVisualTargetResources.cs:93–107`。已有非空参考线时送入非整 DOUBLE 的轴声明，须同码失败、清空旧轴、通知监听者；下次取集合不得继续用旧轴。外层拒绝则保留状态且不通知。

- [ ] M02-0023 [差异] 硬件路径消费有效参考线 Push 时正常绘制并配对 Pop
  原版可为参考线建立有效帧，或无可用轴线时压空帧；候选解析器接收 Push，但所核硬件分派返回不支持。[证据](../../reviews/m02-composition/M02-F025-M048.md)
  候选：`Core/GeneratedHardwareVisualRenderer.cs:81–137`。以确认进入该分派的有效轴向参考线绘制，须成功、像素对齐与原版相同，Pop 后后续绘制不继承该参考线。

- [ ] M02-0022 [差异] 有效 HWND 以 SoftwareOnly 创建时走原版目标路径
  原版创建命令先配置窗口与标志，不在该入口立即创建设备；候选在所核 HWND 路径对 SoftwareOnly 直接返回 NotImplemented。[证据](../../reviews/m02-composition/q24-hwnd-target.md#q24-b02)
  候选：`Core/GeneratedVisualTargetResources.cs:252–270`。在原版接受的软件模式、窗口和显示配置下，候选须成功创建并登记，后续首次合成能输出相同帧，不得因该模式返回 NotImplemented。

- [ ] M02-0021 [差异] 已创建 HWND 收到 DPI 更新后采用新比例
  原版将 DPI 更新与创建分开，委派给现有目标并成功；候选所核分派仅有枚举，合法命令落到 malformed。[分派](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b32) · [P26](../../checklists/m10-abi/i01-p26-p29-window-policy-direct-delta.md#L5)
  候选：`Core/GeneratedProtocol.cs:403–477`、[目标分派 `Core/GeneratedVisualTargetResources.cs`](../../checklists/m10-abi/i01-p26-hwnd-target.md#L8)。向已建目标发送两轴不同的新 DPI：HRESULT 须成功、目标标识不变，下一帧坐标使用两轴新比例，同批下一条有效命令仍执行。

- [ ] M02-0020 [差异] 更新 HWND 允许修改的标志时保留其他位
  原版合并旧标志的掩码外位，目标更新成功才提交；候选直接覆盖整个 Flags 并通知。[证据](../../reviews/m02-composition/q15-dispatch-volume-2.md#q15-b31)
  候选：`Core/GeneratedVisualTargetResources.cs:251`。目标预带目标 alpha 位，更新一项允许位后须保留该 alpha 位；重复同值不得触发原版不会发起的目标重配置。

- [ ] M02-0019 [差异] HWND 收到零面积或反向失效矩形时不登记脏区
  原版先清无屏幕访问标记，仅对正宽高矩形调用失效；候选通过包长校验后直接保存矩形、增计数并通知。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b30)
  候选：`Core/GeneratedVisualTargetResources.cs:244,250`。分别发送合法正面积、零面积和反向矩形，须同原版返回，只有正面积进入脏区，屏幕访问恢复一致。

- [ ] M02-0018 [差异] 未启用目标 alpha 的 HWND 清色变半透明时请求 alpha 和完整重绘
  原版保存清色、请求全绘，并在 alpha 小于 1 时尝试增加目标 alpha 标志；候选所核处理器只存颜色并通知。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b29)
  候选：`Core/GeneratedVisualTargetResources.cs:249`。由不透明改为半透明时，目标 alpha、全量重绘及像素须与原版一致；若增加标志失败，须返回对应错误。

- [ ] M02-0017 [差异] 目标处理器收到无效非零根句柄时按原版清除旧根
  若命令已到处理器，原版先注销并清空旧根，再查新根；候选先校验，失败保留旧根。[证据](../../reviews/m02-composition/q35-render-target.md#q35-b04)
  候选：`Core/GeneratedVisualTargetResources.cs:248`。在不会被上游预查拦截的配置下，已有根时提交错类型句柄，须返回 malformed、旧根解除订阅且不能再绘制；上游预查拒绝另测。

- [ ] M02-0016 [差异] 有效 HWND 收到分层抑制命令时无副作用地成功
  原版找到正确类型目标后直接成功，不改变目标；候选所核路由有枚举无处理分支，返回 malformed。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b26)
  候选：`Core/GeneratedProtocol.cs:403–477`。正确类型目标和合法包须成功且状态不变，同批后续命令继续；错类型目标仍须拒绝。

- [ ] M02-0015 [差异] Viewport3DVisual 带旧子项收到零句柄时拒绝并保留子项
  原 `Set3DChild` 替换前拒绝零或错类型子项；候选将零当清除并拆旧父链和监听。相机零键可解除监听，不适用于子节点。[分派](../../reviews/m02-composition/q15-b01-transport.md#q15-b22) · [P24 原消费](../../checklists/m10-abi/i01-visual-tree-3d-direct-delta.md#L7) · [候选](../../checklists/m10-abi/i01-p24-viewport3d.md#L8)
  候选：`Core/GeneratedRenderDataVisual3DResources.cs:270–275`。先绑定非空 3D 子树，再送合法长度的零子键命令；须返回 malformed，旧子树、父引用、监听及输出均不变。

- [ ] M02-0014 [差异] 重设相同 Viewport3D 视口时不额外发失效通知
  原版逐字段比较，仅变化时保存并传播失效；候选对合法包每次保存并通知。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b21)
  候选：`Core/GeneratedRenderDataVisual3DResources.cs:270,272`。重复同一有限矩形须成功且不发新增通知；随后只改一个字段，须更新该值并传播与原版相同的包围盒失效。

- [ ] M02-0013 [差异] Visual 滚动裁剪命令按有效性启用、保留或清除
  原版应用有限有序矩形，无效矩形成功但保留旧状态，禁用时移除；候选所核路由只有枚举，返回 malformed。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b19)
  候选：`Core/GeneratedProtocol.cs:403–477`。同一 Visual 依次发送有效启用、反向矩形和禁用，须依次应用、保留、清除，且 HRESULT、失效和滚动裁剪输出均与原版一致。

- [ ] M02-0012 [差异] Visual 内嵌参考线更新支持有效集合和合法清空
  原版按两轴计数严格匹配 float 尾长，接受有效集合与零计数清除，长度不符保留旧集合；候选所核路由只有枚举，正常包也返回 malformed。[分派](../../reviews/m02-composition/q15-b01-transport.md#q15-b18) · [P23 原消费及候选范围](../../checklists/m10-abi/i01-visual-tree-3d-direct-delta.md#L6)
  候选：`Core/GeneratedProtocol.cs:403–477`（`VisualSetGuidelineCollection`），经命令提交入口测已有集合：两轴不同须成功替换且像素对齐一致；非法计数或少一个 float 须拒绝并保留；零计数须清除，失效通知与原版一致。

- [ ] M02-0011 [差异] Visual 子项已有父项或不在列表时返回原版错误码
  原版拒绝重复插入已有父项的子项，或移除有效但不在列表的子项，返回 `E_INVALIDARG`；候选对应分支返回 malformed。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b17)
  候选：`Core/GeneratedVisualTargetResources.cs:192–205`。两种操作须分别返回 `E_INVALIDARG`，父链与列表保持原状，已记录脏区与原版一致。

- [ ] M02-0010 [差异] 有效 Visual 命令可设置并清除缓存模式
  原版按需建缓存包装并绑定模式，变化会标记预计算；候选所核分派只有命令枚举，无对应路由。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b14)
  候选：`Core/GeneratedProtocol.cs:403–477`。对同一有效 Visual 设置、重复设置再以零句柄清除，须与原版同样成功、保留或解除绑定，预计算失效一致。

- [ ] M02-0009 [差异] 已有 Visual 再收 Create 命令时拒绝且不改表
  对已经存在的正确类型 Visual，原版返回 `E_UNEXPECTED`；候选在包长正确时无操作地成功。[证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b13)
  候选：`Core/GeneratedVisualTargetResources.cs:152–165`。对已有槽发送合法 Create，须返回 `E_UNEXPECTED`，槽对象不变，原版终止本批时后续命令也不得执行。

- [ ] M02-0008 [差异] ETW 事件资源收到非零 ID 后在刷新时响应一次
  原版写 ID 置待发，`FlushChannels` 尝试发送并清位；候选所核路由无处理分支，落到 malformed，工厂只建通用对象。[分派](../../reviews/m02-composition/q15-b01-transport.md#q15-b12) · [P29 事件链](../../checklists/m10-abi/i01-p26-p29-window-policy-direct-delta.md#L8) · [候选](../../checklists/m10-abi/i01-p29-tail-notifications.md#L8)
  候选：`Core/GeneratedProtocol.cs:403–477`（`EtwEventResource`）、`Core/GeneratedValueResources.cs` 资源创建及提交链。在事件可观测配置下，提交非零 ID 须成功，刷新前无回告，首刷回告该 ID，无新更新再刷不重复；同次刷新前多次更新的 ID 与事件数须同原版，不得逐命令即发。

- [ ] M02-0007 [差异] 注册呈现监听后回告实际呈现结果而非请求时间
  原版由呈现管理器填充结果、刷新率和时间，遮挡早退可无消息；候选按显示及目标状态写固定 60/0、最小请求时间或 0。[证据](../../reviews/m02-composition/q08-presentation-timing-contract.md#b33-present-static-evidence)
  候选：`Core/SameThreadChannel.cs:29–83`。使用独立帧观测区分请求与实际时间；正常、遮挡、无目标分别要求回告有无、三字段的含义和监听消费次数与原版一致。

- [ ] M02-0006 [核验] 跨线程通道断连、销毁前后的待处理更新按原版执行或丢弃
  断连接导出不是通道内联标记；原版连接靠活通道引用保活，显式销毁先尝试 flush 再拆表。候选先摘连接身份，worker 销毁接管闭批，行为是否一致未证。[证据](../../reviews/m02-composition/M02-F005-M013-M014.md#m014) · [销毁](../../reviews/m02-composition/M02-F004-M021.md)
  候选：`Abi/UceChannelExports.cs:133–146,220–254`。保留活通道和待处理更新，分别在断开前后提交、再销毁；要求返回码、最终画面及未提交/已入队更新的执行或丢弃结果逐项与原版一致。

- [ ] M02-0005 [核验] 跨线程 SyncFlush 返回前达到原版的帧可见边界
  原版关批提交后等回复事件，需呈现时可在成功呈现后回复；候选等待调度工作项，空屏障本身不调用 Compose。[证据](../../reviews/m02-composition/M02-F004-M022.md)
  候选：`Abi/UceChannelExports.cs:463–484`。在受控 worker 下记录关批、提交、画面变化与 flush 返回；关批不得使更新生效，需呈现的帧不得晚于原版保证的返回边界，空屏障的帧数和返回码亦须一致。

- [ ] M02-0004 [差异] 分区已有失败时空 Commit 匹配原版返回与调度
  原版空闭批队列返回 `S_OK` 且不交批；候选直路可返回已记录失败，worker 路可排空合成工作；直路返回点不同于调度入队后的 worker 失败。[合成审查](../../reviews/m02-composition/M02-F004-M013.md) · [P07 提交对照](../../reviews/m02-composition/M02-F004-M013.md#L10-L17)
  候选：`Abi/UceChannelExports.cs:444–461`、`Core/SameThreadChannel.cs:437–459`。分区先记录失败，保留有效同线程通道，清空闭批后 `Commit`：直路与 worker 路均须 `S_OK` 且不推动额外合成；非空批失败另测，不代验空批。

- [ ] M02-0003 [差异] 有未结束命令时拒绝独立批且不入队
  原版独立批仍查开放命令，返回 `WGXERR_UCE_MISSINGENDCOMMAND`；候选验证合法包后直接封入独立队列，绕过开放命令检查。[证据](../../reviews/m02-composition/M02-F004-M008.md)
  候选：`Abi/UceChannelExports.cs:357–390`、`Core/SameThreadChannel.cs:416–423`。Begin 后用合法包请求独立批，须同码拒绝；后续正常关批提交不得执行被拒的命令。

- [ ] M02-0002 [差异] 通道创建失败不改写原生输出槽
  原版创建成功后才发布通道句柄；候选对有效输出指针提前写零，失败时调用者可观察到修改。[证据](../../reviews/m02-composition/M02-F006-M006.md)
  候选：`Abi/UceChannelExports.cs:149–218`。在 x86/x64 原生调用中预置非零哨兵并触发可配对的注册失败；须返回对应失败码且哨兵不变，失败通道不可用。

- [ ] M02-0001 [差异] 开放命令期间释放有效资源失败时不写输出
  原版在写可空输出前返回 `WGXERR_UCE_MISSINGENDCOMMAND`；候选通过通道检查后先把输出清零，再由释放路径拒绝。[证据](../../reviews/m02-composition/M02-F004-M006.md)
  候选：`Abi/UceChannelExports.cs:290–306`。用有效通道和资源键、开放命令及非零输出哨兵调用；须同码失败、哨兵不变且资源仍有效。
