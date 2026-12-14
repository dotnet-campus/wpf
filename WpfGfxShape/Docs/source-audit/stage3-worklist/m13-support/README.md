# M13 Support

选题提示：`debugger-command-output`（调试扩展命令输出的诊断信息）、`debugger-unavailable-data`（调试辅助功能遇到不可读目标数据时的反馈边界）。

[阶段二入口](../../plans/m13-support/index.md) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [ ] M13-0004 [核验] `processed` 目标已存在时，替换产物不消费陈旧声明
  [M13 构建依赖](../../plans/m13-support/dependencies.md#L8)记录 `Graphics.props` 只在目标不存在时复制四个文件；候选实际消费路径未证，旧目标可能使产物读到过期布局。
  候选入口：`WpfGfxShape.csproj` 的生效输入与消费项；对照干净输出和预置旧目标后的增量输出，实际消费件均须与选定版本的布局一致；不走复制链则以实际路径和哈希证明。
- [ ] M13-0003 [核验] 栈捕获若绑定 `minnt.h` 声明，保持对应链表操作与位宽布局
  [移交](../../checklists/m13-support/revised-stage3-handoff.md#L9)未证头文件来源及候选对应；[交叉检索](../../checklists/m10-abi/i06-p02-native-api-reconciliation.md#L37)记录 `minnt.h` 的独立声明或同名定义及 `stackcapture.cxx` 的同名调用，未证明实际绑定。
  候选入口：对应栈捕获消费者的有效依赖；逐 Win32/x64 配置证明原版未绑定该头；如有绑定，候选须与原版有效声明的大小、偏移及空链和单节点操作结果一致。
- [ ] M13-0002 [核验] 未列 `Compile` 的源若参与链接，替换后保留其可调用诊断
  `exts/debug.cxx`、`hwndlookup.cxx`、`milanalyze.cxx`、`vsprite.cxx` 未列入显式 `Compile`，但实际包含、链接或注册及候选对应仍未知。[阶段二移交](../../checklists/m13-support/revised-stage3-handoff.md#L8)
  候选入口：`dbgxmain`／`wpfx.def` 所对应的实际诊断入口；逐文件逐 Win32/x64 配置证明原版不参与，或对已生效命令比对可调用性、成功输出与失败反馈。
- [ ] M13-0001 [核验] 解码调试命令时按匹配符号解释记录，版本不符不输出误解码结果
  原版生成的 `cmdstruct.h` 要求从符号文件动态读取类型；候选 `Core/GeneratedProtocol.cs` 只定位到版本常量和命令 ID，未证明能提供调试记录布局。[阶段二移交](../../checklists/m13-support/revised-stage3-handoff.md#L7)
  候选入口：实际调试命令解码器与生成表；x86/x64 的匹配符号样本须与原版大小、字段偏移和解码结果一致，版本不匹配样本须拒绝解码。
