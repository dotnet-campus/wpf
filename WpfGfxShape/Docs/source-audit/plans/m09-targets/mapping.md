# M09 文件级候选实际入口

[索引](index.md) · [队列](queue-001.md) · [风险依赖](dependencies.md)
C=`WpfGfxShape/Code/WpfGfxShape/`；以下实际路径均相对C。
本轮在C递归按RenderTarget（上限150）、Meta/Desktop/Layer（各上限100）查文件名；结果无截断提示。
未读候选方法体、未追调用链；文件存在不证明类型/完整签名或合同对应。
全部mapping=NeedsEvidence、review=NotReviewed、GateClosed，方法Unknown，x86=NotRun、x64=NotRun。

| 键 | 已实际定位的候选文件入口 | 仅供后续定位的合同切片/缺口 |
|---|---|---|
| C0 | Core/Direct3D9SurfaceRenderTarget.cs；Core/Direct3D9TextureRenderTarget.cs | 基础目标及surface/texture邻近消费者；不认定与BaseRT/BaseSurfRT继承或方法对应 |
| C1 | Abi/BitmapRenderTargetExports.cs；Abi/BitmapRenderTargetExports.Drawing.cs；Abi/BitmapRenderTargetExports.Internal.cs | 位图目标及绘制边界的搜索入口；meta聚合/多目标与dummy对应Unknown |
| C2 | Abi/BitmapRenderTargetExports.Layers.cs | layer合同候选文件；RTLayer的模板/内联、栈与恢复方法对应Unknown |
| C3 | Core/Direct3D9SoftwareIntermediateRenderTargetCreator.cs；Core/Direct3D9SoftwareRenderTargetBitmap.cs；Core/Direct3D9SoftwareRenderTargetSurface.cs | 软件/中间目标边界入口；具体分配、所有权及与meta位图目标关系未核 |
| C4 | Abi/HardwareRenderTargetExports.cs | HWND/desktop呈现边界的邻近搜索入口；未找到Desktop同名文件，不证明缺实现 |
| C5 | C0及C1文件作为裁剪/变换/边界搜索起点；无独立ShapeClipperForFEB或metaadjust逐文件对等入口定位 | 只是已存在文件内的后续搜索范围，不能认定其中已有相应方法 |
| C6 | 未定位独立原生PCH/聚合头/vcxproj对等入口 | 配置与包含合同待核；托管默认机制不是对等证据，不作NotImplemented结论 |
| C7 | C1/C4文件作为meta聚合、dummy及iterator的邻近入口；没有Meta/Desktop文件名命中 | 方法映射Unknown；须按生产调用者和可观察合同补检索，不能因无同名而判缺实现 |

## 使用限制

- 每个队列组都有上述键；同一候选文件可供多组搜索，不将候选文件重复计为原文件或原方法。
- Layer文件名搜索还返回GeneratedMediaPlayerResource.cs、RetailPlayerExports.cs；只是字符串命中，本轮不将其列作目标合同候选。
- 本轮没有对ShapeClipperForFEB、dummy或iterator作全仓内容否定搜索；“未定位”仅指当前文件级证据不足。
- 候选Abi路径不改变原owner：本轮只规划targets/meta的原合同；M10原api/dll/control/include合同留M10。
- 正式小批先定位原完整签名/定义/调用者/条件变体，再核候选完整签名与调用者；一对多、多对一用原唯一methodId关联。
- 共享候选方法及问题只建唯一主记录，跨模块链接；不得由同名、文件名或历史绿升级CandidateMapped、Equivalent、Passed或NotImplemented。
