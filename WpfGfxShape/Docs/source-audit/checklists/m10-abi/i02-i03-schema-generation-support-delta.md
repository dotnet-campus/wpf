# M10 I02／I03：schema 生成与发布支持余差

[原账](module-issue-reconciliation-i01-i05.md#i02-i05-issues)两组、3 个既有簇；复用 [I02 分发/写出](i02-gencode-static-closure.md)、[I03 项目](i03-graphics-include-static-closure.md)、[I01 消费界线](i01-p31-frontend-source-config-delta.md)。只核声明链，不执行。

- **有效工具前置。** `GraphicsInclude.nativeproj:3,15,18` 通过 `_NTDRIVE`/`_NTROOT` 引历史产品及 DevDiv targets，再把生成挂到 PrepareForBuild；按名称树内未定位两个被导入文件。`:23–36` 只消费 `PerlCommand`、中间和发布目录，而非定义。现代 `eng/WpfArcadeSdk/Sdk/Sdk.props:53` 有 Strawberry Perl 的路径表达式，但未证为历史项目的有效提供方。`gencode.pl:10–14` 后缀缺省为空、由环境分别覆盖，不能用现代 DLL `_cor3` 替代这两个环境值。
- **模板实际触发。** `wgx_av_types.w:25–95` 由 C#、C++ 单语块和公共枚举组成，未见该模板的外嵌指令；`wgx_core_types.w:27–30,270,329–344` 的 C# 兼容/Generated 片及 C++ SDK 版本/Generated 命令与资源片为 `include_header` 字面输入。仓内有对应 Generated/兼容片及头，脚本 `:382–519` 仍以读取路径为准，不从共处目录推断有效工作目录。普通公共行先 CPP 原行，再 C# 变换；头嵌入走不同分支、可能舍弃首个非注释行；现有模板块的静态锚不替缺终止时的行为。共同版本值可对 [I16](i16-sdk-version-static-closure.md)，不当作重生亦相等的证据。
- **写出与增量差。** 脚本 `:556–595` 先开模板、再开 C# 输出、再开 C++ 输出，独立覆写；第二输出打不开或后续嵌入失败时不能推断前一输出完整。`print`/`close` 无成对完成保障。I03 的 `Inputs` 只列 schema 和脚本，未显式列外嵌头/Generated 片和环境；`Outputs` 列中间 h/cs 与发布 cs，却未列发布 h，Copy 两种都有。只登记声明差，保留外部 targets 可能提供的增量边，不断言真实增量漏产。
- **消费者分账。** `processed/README.txt:1–3` 把盘上件说明为 NetFxDev1 中间复制；现代 `Graphics.props:108–120` 以“目的文件不存在”作复制条件，非本脚本调用，不能以有副本证明重生。M12 的 11 个 Generated、5 个 processed 文件仍归原 owner，四个类型副本的布局与现代 Common 项也不以 basename 绑定到这条历史发布链。

**限定差集：** 三簇仓内生产／消费前置与声明缺口已处置，未知条件不算零输入。有效外部导入、工作目录、工具/环境、展开后的依赖图、实际 h/cs 与消费二进制先取产物；生成失败行为、增量重现和 ABI 使用另行授权。无新增方法或物理键，不销项、不勾正式门，四格 `NotRun`；只从[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)领取。