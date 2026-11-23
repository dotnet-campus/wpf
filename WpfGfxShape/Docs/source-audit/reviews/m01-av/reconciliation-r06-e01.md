# R06/E01：F014 128 键有限既有文档对账

[物理库存](../../inventory/m01-av/files-001.md#L25) · [类型与声明](../../inventory/m01-av/types-e01.md) · [组父门](../../checklists/m01-av/checklist-002.md#L54)。唯一 owner 为 M01/E01/F014 `core/av/d3ddevicewrapper.h` / `CD3DDeviceWrapper`；仅核既有文档，不重读原件或候选源码。所有键带 `M01-F014-` 前缀，完整签名、ABI 宏和物理位置见逐行库存。

| 真实 Reviewed 框 | 唯一库存 | 对应报告（按行序，每个专属段对应一个键） |
|---|---|---|
| [001，25 键](../../checklists/m01-av/methods-e01-001.md#L18) | [001 的 22 键](../../inventory/m01-av/methods-e01-001.md#L23)＋[002 首三键 H169/H181/H191](../../inventory/m01-av/methods-e01-002.md#L28) | [M001–M005](M01-E01-M001-M005.md)、[M006/H065/H068/H071/H091](M01-E01-M006-H091.md)、[H097/H103/H107/H112/H117](M01-E01-H097-H117.md)、[H120/H124/H131/H138/H143](M01-E01-H120-H143.md)、[H147/H153/H169/H181/H191](M01-E01-H147-H191.md) |
| [002，25 键](../../checklists/m01-av/methods-e01-002.md#L22) | [002 余 25 键](../../inventory/m01-av/methods-e01-002.md#L31) | [H200/H209/H220/H231/H238](M01-E01-H200-H238.md)、[H243/H248/H286/H290/H294](M01-E01-H243-H294.md)、[H297/H300/H315/H320/H325](M01-E01-H297-H325.md)、[H331/H335/H339/H343/H347](M01-E01-H331-H347.md)、[H352/H357/H362/H367/H372](M01-E01-H352-H372.md) |
| [003，25 键](../../checklists/m01-av/methods-e01-003.md#L7) | [003 首 25 键](../../inventory/m01-av/methods-e01-003.md#L12) | [H377/H382/H387/H392/H395](M01-E01-H377-H395.md)、[H399/H403/H407/H412/H417](M01-E01-H399-H417.md)、[H423/H429/H435/H441/H445](M01-E01-H423-H445.md)、[H450/H455/H459/H463/H467](M01-E01-H450-H467.md)、[H471/H475/H478/H482/H485](M01-E01-H471-H485.md) |
| [004，25 键](../../checklists/m01-av/methods-e01-004.md#L7) | [003 末三键 H491/H500/H507](../../inventory/m01-av/methods-e01-003.md#L37)＋[004 首 22 键](../../inventory/m01-av/methods-e01-004.md#L13) | [H491/H500/H507/H518/H527](M01-E01-H491-H527.md)、[H532/H536/H540/H544/H548](M01-E01-H532-H548.md)、[H553/H557/H561/H567/H573](M01-E01-H553-H573.md)、[H579/H585/H591/H597/H604](M01-E01-H579-H604.md)、[H611/H616/H621/H625/H629](M01-E01-H611-H629.md) |
| [005，25 键](../../checklists/m01-av/methods-e01-005.md#L7) | [004 末六键 H634–H660](../../inventory/m01-av/methods-e01-004.md#L35)＋[005 首 19 键](../../inventory/m01-av/methods-e01-005.md#L23) | [H634/H638/H642/H648/H654](M01-E01-H634-H654.md)、[H660/H666/H672/H678/H684](M01-E01-H660-H684.md)、[H690/H694/H699/H706/H717](M01-E01-H690-H717.md)、[H729/H736/H739/H742/H745](M01-E01-H729-H745.md)、[H748/H758/H766/H787/H790](M01-E01-H748-H790.md) |
| [006，3 键](../../checklists/m01-av/methods-e01-006.md#L7) | [005 末三键](../../inventory/m01-av/methods-e01-005.md#L42) | [H793/H805/H811](M01-E01-H793-H811.md) |

五页库存 22＋28＋28＋28＋22、26 份报告的 128 专属段、六页 128 个真实 Reviewed[x] 正反对应；库存↔报告、库存↔框、报告↔框六向键差集只在这套既有文档中为空。H38 的 CLEAR 分配/释放六实例按 A230–235 分键；H068/H097/H103/H117/H147/H153/H475/H482 八显式体独列；其余 114 是 `NOTIMPL_METHOD` 实例，不将共享宏模板重计为 M01 或 M11 方法。H717/H729 是两个重载；H748/H758/H766 保留 `STDMETHODIMP`，H793/H805/H811 保留 `THIS_`，宏体后的分号不改变归属。M08 设备旁证不迁入。

[20 条仅声明](../../inventory/m01-av/types-e01.md#仅声明20项不计可执行known不勾reviewed)另列，实际定义 owner Unknown；继承、外部 meter、字段及 pragma 不新增键。物理库存 `NE/P/待建`、库存/框原建表未审摘要和组旧首审入口是历史登记差异，不覆盖真实 Reviewed 行和专属报告；本账不将其当缺失方法或重启首审。

证据只到专属报告所载源体/宏和候选局部窗口，不认定等价或缺实现。正式待证：实际 DBG/PERFMETER、诊断宏、SDK/ABI/PCH、生成与链接、20 条外部定义及调用可达性均 Unknown / NeedsEvidence；原→候选待区分 M08 通用设备与 AV wrapper 路由、HRESULT/out 及 COM/堆所有权，候选→原亦未逐项解释设备状态、资源、呈现与 MF/DXVA 能力。最小正式补证为定位声明真实 owner 后核一条 wrapper→设备/服务→候选责任链及配置，不在本有限任务内执行。

本组有限覆盖组 +1、键 +128；组外片及 known/Reviewed/Confirmed/NotImplemented 均 +0。正式父门不勾，四格 NotRun，Stage3GlobalLocked。下一有限组 E02（F017/F018）。
