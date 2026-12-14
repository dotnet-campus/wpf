# M12 Generation

选题提示：`generated-declarations`（生成与预处理头文件向下游暴露的声明）、`generator-diagnostics`（生成输入无效时工具调用方收到的诊断与退出结果）。

[阶段二入口](../../plans/m12-generation/) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [ ] M12-0006 [差异] 同步刷新和资源清理包长度不符时，保持原版对应配置的分派与返回
  原命令生成模板只在 `DEBUG` 校验定长包；候选对这两条路由无条件校验，失配不调用委托。实际出口能否把这类输入交到路由仍未证。[生成与分派证据](../../reviews/m02-composition/q15-b01-transport.md#q15-b01)
  候选 `Core/GeneratedProtocol.cs` 路由。分别在调试和发布配置对照原版同包：合法包的调用及返回一致；长度不符时按实际可达路径比较最先拒绝的位置、结果和委托是否被调用，不给原版未定义输入补造合同。

- [ ] M12-0005 [差异] UV4 顶点带两路颜色时，按原生成字段解释并保留颜色与 alpha
  `wgx_render_types_generated.h` 的 `XYZNDSUV4` 用两组浮点色，候选用两个 `uint`，布局不可按位互换；分通道位操作不证明生产链转换等价。[顶点证据](../../checklists/m10-abi/i15-render-types-static-closure.md#L18-L27) · [布局与候选](../../checklists/m10-abi/i15-render-types-static-closure.md#L19-L23)
  候选：`Core/Direct3D9Device.cs:243–262`、`Core/Direct3D9ExpandedVertexConverter.cs`。x86/x64 用两路颜色及非零 alpha 均不同、四组 UV 可区分的顶点：跨边界步幅／偏移须匹配原声明，比较实际顶点声明、提交字节解码的双路颜色／alpha／UV 及绘制像素，须与原版一致。

- [ ] M12-0004 [核验] 取出 Tier/Caps 通知时，按原生成的消息布局返回载荷
  原 `MIL_MESSAGE` 为 pack 1，类型和保留字段后在偏移 8 叠放载荷；`Tier` 与托管 `Caps` 同为 `0x04`。候选生成 64 字节消息，取出时也以 64 字节为上限；未证与实际原生联合大小及载荷匹配。[布局](../../checklists/m10-abi/i01-p05-message-layout.md#L5-L8) · [生产](../../reviews/m02-composition/M02-F013-M045.md#L7-L9) · [读取](../../reviews/m02-composition/M02-F004-M024.md#L9-L17)
  候选 `Core/ChannelGraphicsCapabilities.cs`、`Abi/UceChannelExports.cs`。x86/x64 用完整缓冲及带尾部标记的缓冲读同类通知，比较类型、保留位、载荷偏移、复制边界及调用端解包；不能以固定 64 代替原版实际尺寸。

- [ ] M12-0003 [核验] 生效协议版本变更时，确保生成声明与 DLL 版本检查不会脱节
  原生成器向原生／托管写同一对指纹；已读 `Resources.rsp` 未列 `ProtocolFingerprint`。候选声明和两入口当前同值，但入口独立字面量不会随常量自动同步。[响应清单](../../plans/m12-generation/mapping.md#L9) · [版本](../../checklists/m10-abi/i16-sdk-version-static-closure.md#L16-L25) · [消费](../../checklists/m10-abi/i16-sdk-version-static-closure.md#L15-L20)
  入口：`Core/GeneratedProtocol.cs`、`Abi/ComIdentityExports.cs`（`MilVersionCheck`）、`Abi/BitmapRenderTargetExports.cs`（`MILCreateFactory`）。核实际输入、声明与 x86/x64 二进制：两入口须接受新值，以 `WGXERR_UNSUPPORTEDVERSION`（`0x88982F0B`）拒绝旧值，工厂拒绝不写有效输出槽，空槽优先报 `E_INVALIDARG`。指纹未启用则核实际来源，不强制新增生成器。

- [ ] M12-0002 [核验] 生成命令声明变更后，消费端不能继续读取旧的 core 投影
  历史目标 `Inputs` 未显式列外嵌 Generated 片，发布头不在 `Outputs`；现代复制在目的已存在时跳过，托管 `Common` 又是另一条编译路径。未证实际配置会留下旧声明。[生成声明](../../checklists/m10-abi/i02-i03-schema-generation-support-delta.md#L6-L8) · [M12 产物移交](../../checklists/m12-generation/revised-stage3-handoff.md#L12)
  候选入口为实际选入的 core 声明及项目引用。复用 I03 收据：分别检查干净构建与修改 `wgx_command_types.h` 后的增量构建；实际 include/Compile 必须回配生效输入版本，不能继续暴露旧命令 ID。

- [ ] M12-0001 [核验] 生产生成链收到不合法的 Resource XML 时，保留调用方可见的失败结果
  原 `mcg.proj` 经 CSP 进入 `ResourceGenerator.Main`，`Resource.xml` 有配套 XSD，输出经 `FileCodeSink`；候选是否有承担同一交付职责的步骤、如何上报失败均未证。[构建和输出边界](../../plans/m12-generation/dependencies.md#L7-L11) · [工具移交](../../checklists/m12-generation/revised-stage3-handoff.md#L13)
  候选入口为实际生产项目的生成步骤（未定位）。确认适用后，以合法输入作对照，再输入违反 XSD 的 Resource XML；对照原版退出结果、诊断输出与失败后已发布产物状态，不能把部分产物当成功；若无此步骤，须证明生产不依赖该生成调用。
