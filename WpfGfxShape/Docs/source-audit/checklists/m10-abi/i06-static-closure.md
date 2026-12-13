# I06 静态差集收尾：候选映射与项目文本

唯一 owner `M10-S2-I06` · [物理键 I06](../../inventory/m10-abi/files-002.md#L31) · [原队列](../../plans/m10-abi/queue-001.md#L51) · [原账](checklist-003.md#i06-task) · [权威账](index.md#i06-local) · [动态](../../reviews/m01-av/index.md#m10-i06-p02-next)。[P01](i06-p01-std-pch-types.md)／[P02 全文件盘点、八条签名及支持](i06-p02-native-api-reconciliation.md#i06-reconciliation)只回链；下文仅记录 NE01／NE02 的新增证据，不重审或重计旧项。

<a id="i06-ne01"></a>
## NE01：候选语义映射的静态处置

范围：在 `WpfGfxShape/Code` 检索 `Evict`、`Eviction`、`LinkedList<`、`LIST_ENTRY`、`D3DResourceManager`、`EndFrame`、`TryDequeue`，结合 [P02 的原消费边和同名搜索](i06-p02-native-api-reconciliation.md#i06-reconciliation)。候选主边 `Core/Direct3D9Device.cs:1573–1585` 调 `Direct3D9ResourceManager.EndFrame`，随后回收释放资源；后者 `:11–18` 是按语义命名的托管 List/Queue，不是侵入式节点。以下是操作到消费合同的对照，不声明 API 级一一映射或动态等价。

| 原键 | 候选源码边、可证差异与判定 |
|---|---|
| `I06:175` | `Direct3D9ResourceManager.cs:11–17,287–288` 用空容器和 `Clear` 表达初始化/跨帧重置，不重设节点的前后指针。是状态对应，无 ABI 对应。 |
| `I06:184` | 资源驱逐路径 `:233–242,273–288` 追加或批移，不提供首插节点原语。`Core/Av/CompositionNotifier.cs:22–45` 的 `AddFirst` 属 AV 注册，带锁、去重及 OOM 转 HRESULT；不是此驱逐列表的替代边。原共享包装的通用首插仅保留原证据，无直接候选绑定。 |
| `I06:200` | `Direct3D9ResourceManager.cs:130–157,233–242,248–278` 在注册/使用/退出 use context 时追加；use context 无效或注册异常有托管保护，不能等同原四次指针写入。 |
| `I06:216` | `:280–290` 要求无活跃 use context、在用列表为空；`AddRange` 再 `Clear` 顺次追加本帧条目并清空源容器。对应原帧结束的拼接—摘哨兵—重置三步；空源不移动条目但仍增加完成帧计数，且没有源哨兵可返回或摘除。 |
| `I06:231` | 驱逐主边未见返回哨兵的首摘原语；`Core/SameThreadChannel.cs:323–330` 为原通道消息消费的语义候选：在锁内 `TryDequeue`，空时清目标并返回 `false`，不是原裸函数的空表哨兵。 |
| `I06:247` | `Direct3D9ResourceManager.cs:219–246` 从尾部定位匹配深度后稳定迁移整个尾段并 `RemoveRange`；不是取单个尾节点，空段不返回占位项。候选搜索未定位独立尾摘/哨兵 ABI，不将原纹理池同类调用判缺实现。 |
| `I06:263` | `:190–210,273–277` 以 `Remove(resource)` 处理容器成员，忽略返回；销毁另行调用 `ReleaseFromManager` 并在 `finally` 脱离 manager、调整记账。无相邻指针比较，原摘节点本身不负责销毁。 |
| `I06:280` | `:226–242,280–288` 依据 `Count` 和深度检查状态；`:46–65` 的活动性还检查资源状态/成员归属，不能替代哨兵前链谓词。 |

**阶段二决定：静态映射处置闭合。** 已定位具体的替代容器和调用边；未定位的通用原语逐条保留“无直接绑定”，不是 `NotImplemented`。原函数不加锁，候选经理上述方法没有为列表修改加锁，通道/AV 路径的锁不能外推到经理。按合同仍不得把顺序、对象寿命、重入、安全发布或并发行为记为实测；如后续要求行为等价，应在独立授权中对照空源/空队列、嵌套 use context、跨帧顺序、销毁回调，记录顺序及资源状态，不扩张 I06 的原方法范围。

<a id="i06-ne02"></a>
## NE02：仓内项目与生成头文本闭合

| 文本链路 | 已核事实与可判边界 |
|---|---|
| 项目导入与 PCH | `WpfGfx/Directory.Build.Props:1–4` 先找上层 props，再引 `Graphics.props`；根 `Directory.Build.props:12–27,40–45` 区分显式测试 SDK、仓内 SDK 与解析器回退。`eng/WpfArcadeSdk/Sdk/Sdk.props:5–13,53–56` 引外部 Arcade 和本地 `FolderPaths.props`，给出 `WpfCppProps`；`tools/FolderPaths.props:13` 设 WpfGfx 根。`core/hw/hw.vcxproj:29–55,72` 设置 `CLRSupport=false`、引 VC/WPF props、PCH Create/Use 和编译单元；`core/dll/wpfgfx.vcxproj:124` 明列 hw 项目引用。有效外部属性不是仓内文本事实。 |
| 宏与架构 | `tools/Wpf.Cpp.props:7–21,51–53,288–305` 明列 v143/SDK 版本、SDK 根条件、Win32→x86、`CLRSupport` 对 `ManagedCxx` 的分支，Debug 且非托管时追加 `DBG=1`；Release 追加 `NDEBUG`，并不由此证明全链路 `DBG` 未定义。`Graphics.props:33–42,51–71` 给出 `override`、语言扩展、Debug `PERFMETER`、64 位警告及 DirectXMath 分支。入口的 `_MANAGED`、`_PREFIX_`、`_PREFAST_` 最终值不由这些局部元数据推出。 |
| 头文件顺序与覆盖 | `Graphics.Paths.props:2–6` 给出直属、shared/inc 根；`Graphics.props:13–38` 将既有 `GraphicsIncludePath`、`IncludePath`、直属、Generated、shared/inc、common/core/external/DX、UtilLib、`GraphicsIncludeProcessedFilesFolder`、`IntermediateOutputPath` 按文本顺序拼接，再追加到继承的 `AdditionalIncludeDirectories`；hw 项目另追加本目录和 `ResourceFileIncludePath`。文件名检索只找到仓内 `include/std.h`、`include/wgx_render.h`、`include/processed/wgx_core_types.h`、`shared/inc/AvalonUtilP.h` 对应实体，`dwrite.h` 未见仓内同名文件；这是仓内覆盖边界，不代表引号/角括号、继承元数据、SDK 或已有中间件的有效搜索结果。`dwmapi.h` 两处包含及 pack 风险沿用 P02，不猜 include guard 或布局。 |
| core schema 的两条生产路径 | `include/GraphicsInclude.nativeproj:3,10–36` 的旧项目依赖外部 DevDiv targets：schema 加 `gencode.pl` 产 `.h/.cs`，再复制到 intra path；不把它写成当前项目必跑前置。`processed/README.txt:1–3` 说明快照来自历史中间输出，`Graphics.props:108–120` 在中间路径非空时将快照复制到中间目录，且**已有目标文件不覆盖**；这就是 `std.h:371` 仓内可证的候选提供者/竞争点。`wgx_core_types.w:329,342–343` 有 MCG `wgx_misc/command_types/commands` 的模板并入边，不能仅凭边证明快照新鲜。 |
| 渲染与 WIC 生成边 | `std.h:369` → `include/wincodec_private.h:100` → `wincodec_private_generated.h`；`std.h:372` → `include/wgx_render.h:24` → `wgx_render_types.h:78` → `Generated/wgx_render_types_generated.h`。`codegen/mcg/README.md:18–19`、对应 `WincodecPrivateGenerated.cs:57–63`、`MilRenderTypesGenerated.cs:57–63` 可定位输出；schema 并入的三份片段各有 `MiscDef.cs:60–67`、`CommandType.cs:78–94`、`CommandStructure.cs:88–95` 输出。它们是 I06 跨 owner 的接入证据，不重审或重计 M12、I14、I15、I17。 |

**阶段二决定：本组项目文本处置闭合。** 在 I06 的直接 PCH、配置与生成输入边界，已核仓内声明顺序、静态候选和可见的覆盖条件；实际 MSBuild/VC/SDK 解析、已存在中间文件及生成产物一致性不能由这些文本裁决。不要把静态配置表写成有效编译结果，或把没有仓内头文件写成依赖缺失。

<a id="i06-disposition"></a>
## 父项重算、未证边界与交接

- [x] NE01／NE02 静态差集闭合；全文件、逐签名、非方法支持和跨账路径沿用 P01/P02。新增签名、支持包、物理键均为零。
- [x] I06 静态交付闭合（含 [NE03／NE04 已作静态递延处置](i06-p02-native-api-reconciliation.md#i06-evidence)）。P02 的 NE01／NE02 描述是该批写入时差集，本页给出后续处置；不改写其历史快照。
- [ ] 正式验收：NE03 须后续独立授权核实际 PCH 搜索与生成头来源、宏、packing、布局/回调 ABI、链接导入；NE04 须核分析器有效配置和诊断。沿用原风险与取证任务，保持 `NeedsEvidence`。I06 正式组门、I 域、M10 及全局门不勾；四格 `NotRun`，`Stage3=GlobalLocked`。

当前唯一后继由 [M01 动态索引](../../reviews/m01-av/index.md#stage2-evidence-blocker) 登记；不把后续取证排成并行任务。