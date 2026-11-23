# R05/D03：StateThread 有限既有文档对账

[D 队列](../../plans/m01-av/queue-d.md) · [物理库存](../../inventory/m01-av/files-002.md) · [完整签名、声明行与候选窗](../../inventory/m01-av/methods-003.md) · [真实框](../../checklists/m01-av/methods-d03.md) · [宏公共证据](d03-macro-evidence.md) · [I003](../../issues/m01-av/M01-AV-I003.md)。物理 owner M01/F060 `core/av/StateThread.cpp`、F061 `StateThread.h`；所有键为 default，仅既有文档的本地条件，不证明实际配置。物理表仍 NE/P/待建，与后续方法交付并存，不改原表。

| F060 键 | cpp 定义与专属报告（依次） | 候选既有证据范围 |
|---|---|---|
| M001–M005 | 37–42 [B025](M01-B025.md)、44–49 [B026](M01-B026.md)、51–58 [B027](M01-B027.md)、70–76 [B028](M01-B028.md)、88–96 [B029](M01-B029.md) | `StateThread.cs`:9–14/156–164，`MediaEventProxy.cs`:110–146；无基类构析、Init、owner筛选直接映射，Cancel另待证。 |
| M006–M010 | 101–115 [B030](M01-B030.md)、128–156 [B031](M01-B031.md)、168–184 [B032](M01-B032.md)、196–212 [B033](M01-B033.md)、222–263 [B034](M01-B034.md) | `StateThread.cs`:14–19/33–72/88–114，`MediaEventProxy.cs`:28–39；单槽 Acquire/事件线程不证明双槽及 apartment 分支。 |
| M011–M016 | 278–304 [B035](M01-B035.md)、318–332 [B036](M01-B036.md)、345–384 [B037](M01-B037.md)、398–440 [B038](M01-B038.md)、456–482 [B039](M01-B039.md)、484–491 [B040](M01-B040.md) | `StateThread.cs`:15–171 的 IID 搜索边界、Acquire/Release、队列及 ThreadId 切片；`MediaEventProxy.cs`:46–70/115–146 不是按项解链。 |
| M017–M024 | 505–557 [B041](M01-B041.md)、562–577 [B042](M01-B042.md)、579–613 [B043](M01-B043.md)、626–687 [B044](M01-B044.md)、689–699 [B045](M01-B045.md)、713–758 [B046](M01-B046.md)、771–912 [B047](M01-B047.md)、925–937 [B048](M01-B048.md) | `StateThread.cs`:17–72/88–170 的启动、等待、循环与退出切片；`MediaEventProxy.cs`:87–94/115–146 不是 owner 级独立取消。 |

F061 h:34 `CStateThreadItem` 的 M001–M006依次 [B049](M01-B049.md)、[B050](M01-B050.md)、[B051](M01-B051.md)、[B052](M01-B052.md)、[B053](M01-B053.md)、[B054](M01-B054.md)；h:116 `CStateThread` 的 M007–M012依次 [B055](M01-B055.md)、[B056](M01-B056.md)、[B057](M01-B057.md)、[B058](M01-B058.md)、[B059](M01-B059.md)、[B060](M01-B060.md)。每组六签名按 M11 `MemUtils.h`:230–235（标量/数组分配、标量/数组释放、placement 清零、placement 失败释放）；两个类的实例不合并，模板本体不迁入。候选 `StateThread.cs` 与 `MediaEventProxy.cs` 分配/Dispose 窗不映射原生存储，十二项 Unmapped 不判缺实现。

F060 M001–M024、F061 M001–M012各唯一对应库存、B025–B060专属报告及36个真实 Reviewed[x]；六向差集仅限该文档集合为空。F061 配对声明只回连 F060；[支持页](d03-declaration-support.md)与真实框 D001–D005 五勾仅确认纯虚 Run + 四条 private 禁复制/赋值的既有分类，不增方法键。Run 派生定义另归 owner（含 D04 F037-M009），不复制。

S001–S005 正式验收不勾：PCH/StateThread.tmh、WPP/SDK/ABI、DBG/PERFMETER、共享数据/模板与实际配置 Unknown。原→候选缺 apartment、owner 筛选/取消、重排队/引用及关闭合同；候选→原缺 IAvEventWorkItem/IDisposable、单槽队列和新增/隐式实体闭包。最小后续另派证据为真实消费者的线程选择、提交/取消/重排队及最终释放责任；I003 不关闭。有限组 +1、键 +36；组外片及 known/Reviewed/Confirmed/NotImplemented 不变，四格 NotRun，Stage3GlobalLocked。
