# M10 静态门：原键、共享支持与映射补差

[规则](../rules.md#模块与全局完成门) · [权威实框](index.md#模块验收门) · [前态](module-static-gate-current-diagnosis.md)。只核仓内源码与既有记录，不重做 A16 直接审。下表裁决针对所列证据范围；未穷尽项明确保留。

| 门 | 本批静态处置与可复用证据 | 剩余与决定 |
|---|---|---|
| 组／文件 | [物理往返](module-static-verification.md) 51 组／70 文件、组和文件差集 0／0；M12 的 16 生成／processed 键仍属 M12。 | 限定勾选维持；不以文件覆盖替代定义或支持闭包。 |
| 原定义与共享展开 | API 范围定向反查 `DECLARE_COM_BASE`、`DECLARE_MIL_OBJECT`、`DECLARE_METERHEAP_ALLOC` / `CLEAR`、`DEFINE_METERHEAP_ALLOC`；实际命中见下表。I02 另按行首 `sub`、特殊阶段块及 `eval` 反查 WpfGfx include，六个键均回 [P04](i02-p04-generator-cpp-reconciliation.md)，无其他匹配；脚本顶层为支持，非第七个子程序。 | 本批两项有界定义复核完成，不增签名或重复；仍须按原物理键反查尚未独立证全的显式／条件／模板定义，特别是 schema 内嵌及托管显式成员。有效展开不等同仓内定义清单。方法门未勾。 |
| 非方法／生成／构建 | C08 定向反查 `core/control` 函数形宏，命中 `util/common.h:19–20` 两个语句替换，[原支持](c08-control-common-static-closure.md)有两条 PCH 边和直接消费者；无类内分配／COM 宏拼写命中。I04 [GUID 存储](i04-guid-storage-consumption-delta.md)、I05 [SAL 前置](i05-sal-consumer-contract-delta.md)、I02/I03 [生成及发布](i02-i03-schema-generation-support-delta.md)、[A12–A14 配置](a12-a14-api-pch-project-include-direct-delta.md)按已处置的 producer/consumer 和条件复用，不重计。 | 本批定向宏边界可静态交付，非全支持门。已知需产物的分别保留：I04 SDK 展开／对象唯一存储，I05 实际 SDK SAL 选支，I02/I03 有效外部输入与生成/Copy 声明差集，A12–A14 外部 VC 导入及有效包含/库。未物化文件不填零。 |
| 候选映射 | 生产命名 107、诊断 2、主 DEF 同名 106、1 条历史参考兼容及 4 个 control 缺映射沿[权威命名账](index.md#m10-candidate-named-local)和[名称差集](module-candidate-residual-contracts.md)。**独立组槽处置：** 候选生产根无名 `UnmanagedCallersOnly` 搜索有截断，只取完整窗口 `Core/Av/EventProxy.cs:5–11,53–87`：CreateCom 对原 `I14b:82` 的 IID 做槽 0 QI，成功才把保留指针转交给 descriptor；`ReleaseCom`/`RaiseCom` 无入口名，分别转槽 2／3。它们是适配调用，不是 `Abi/EventProxyExports.cs` 的发布槽或新 CandidateOnly。回 [I14 NE03](i14-p03-interface-consumption.md#i14-p03-disposition) 与 [M01-B013](../../reviews/m01-av/M01-B013.md)，不改 A16。 | 这对回调的静态归属已完成。剩余无名槽按对象生产者／槽位／消费者分片去重，补异名反配；未见名称不是缺实现。有效槽与 PE 另用产物，真实调用与回调时序是行为风险。映射门未勾。 |
| NeedsEvidence | 本批对共享实例、I02 本地子程序、C08 宏及无名事件适配器只交付下列限定静态结论。[已登记问题往返](module-issue-reconciliation-i06-i17.md#module-issue-reconciliation)及本轮 [A15](a15-ne01-ne02-rendercontext-direct-delta.md)回原 owner。 | 不把这几项当完整簇已穷尽，不勾簇验收。实际 SDK、生成文本、PE 或对象可先静态核取，无须执行；真实时序、身份、引用和失败观察另作运行待证。 |
| 全链与父项 | 已登记签名/支持的 A/D/C/I 组账由[模块账](module-static-verification.md)回 inventory→queue→checklist，分别接 [A01](module-verification-a01.md)、[A02](module-verification-a02.md)、[A03–A12](module-verification-a03-a11.md)、[A13–D07](module-verification-a13-d07.md)、[C/I](module-verification-c01-i17.md)的 review 回链，再反查既有问题 owner。 | 只对已登记键，不用 652／652 代完整分母；未证的定义反差、无名及异名映射、未物化支持仍阻断全链与父项。六项复算仍仅第一项已勾，无新增勾选。 |

| API 类内宏调用点（按原 fileId） | 分配 `@222–227` | COM `@54–56` |
|---|---|---|
| A01b、A03b、A05b | —；59/118/173/275/521；39 | 28；63/122/177/279/525；38 |
| A06b、A07b、A08b、A09b | 33；85/126/166/223；38；104 | —；—；37；109 |
| A10b、A16 | 76/126/167/216；629 | 132/175/224；628 |

本表点位按每行 fileId 左到右对应。[共享分配](a10-shader-static-closure.md#allocation)与[共享 COM](a10-shader-static-closure.md#com)本体在 `MemUtils.h:221–227`、`milcom.h:53–57`；`api_base.h:45–48` 只是包装及一项查找声明，不再增加 COM 体。18×6 和 13×3 共 147 个既有实例键，与各原组共享体收口一致，本范围双向差和重复均 0；A16 只复用 [P47](a16-p47-reconcile.md)，不审本体。相邻宏定义、展开后的声明、模板实例和调用方不重复计。`CLEAR` 对应共享源 :229–235，非从它派生的这 18 个点。

**净减四项限定静态余差：** API 共享宏调用点往返、I02 可见子程序往返、C08 语句宏归类、I14/M01 两条无名适配回调归属。方法定位／Reviewed +0／+0，正式问题不销项。四格 `NotRun`，`Stage3=GlobalLocked`。
