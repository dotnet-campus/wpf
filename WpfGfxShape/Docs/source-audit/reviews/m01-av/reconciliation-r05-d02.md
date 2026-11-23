# R05/D02：eventproxy 有限既有文档对账

[D 队列](../../plans/m01-av/queue-d.md) · [物理库存](../../inventory/m01-av/files-001.md) · [唯一方法库存](../../inventory/m01-av/methods-002.md) · [真实框](../../checklists/m01-av/methods-d02.md) · [I002](../../issues/m01-av/M01-AV-I002.md)。M01 owner：F019 `core/av/eventproxy.cpp`、F020 `core/av/eventproxy.h`，下列均 default（非实际配置）。完整签名及声明位置以逐键库存/真实框为准。E=`Core/Av/EventProxy.cs`，A=`Abi/EventProxyExports.cs`；候选行窗为既有库存所引证据，非本轮源码读取。

| F019 键 | 定义位置及报告 | 候选边界 |
|---|---|---|
| M001 描述符构造 | 33–38 [B009](M01-B009.md) | E:5–11/64 隐式零初始化。 |
| M002 代理构造 | 45–66 [B010](M01-B010.md) | E:16–29 初值；跟踪初始化未证。 |
| M003 显式析构 | 73–125 [B011](M01-B011.md) | E:101–135 降零释放；SEH/最终线程待证。 |
| M004 Create | 132–151 [B012](M01-B012.md) | E:31–51/A:38–72；发布与失败所有权待证。 |
| M005 RaiseEvent | 158–174 [B013](M01-B013.md) | E:145–167/A:111–117；与关闭交错待证。 |
| M006 Shutdown | 181–200 [B014](M01-B014.md) | E:169–175；不等于在途排空。 |
| M007 AddRef | 206–209 [B015](M01-B015.md) | E:89–99/A:96–101；合法存活/调用者待证。 |
| M008 Release | 211–222 [B016](M01-B016.md) | E:101–135/A:104–108；降零、线程和运行时合同待证。 |
| M009 QueryInterface | 224–251 [B017](M01-B017.md) | A:78–93；ABI/外部调用者待证。 |
| M010 Init | 253–266 [B018](M01-B018.md) | E:31–51 并入 Create；报告简写不另造 SAL 签名键。 |
| M011 ExceptionFilter lambda | 82–102 [B019](M01-B019.md) | E:101–135/A:104–108，无直接筛选映射。 |
| M012 Dispose lambda | 112–122 [B020](M01-B020.md) | 同窗仅释放/finally及 ABI 转换，无直接包装映射。 |

| F020 h:64 宏实体 | M11 MemUtils.h 模板行及独立报告 | 候选边界 |
|---|---|---|
| M001 标量 new | 222 [B021/M001](M01-B021-M001.md) | E:41–49/A:48 是不同分配域线索。 |
| M002 数组 new[] | 223 [B021/M002](M01-B021-M002.md) | E:31–51/A:38–72 仅单对象。 |
| M003 标量 delete | 224 [B022/M003](M01-B022-M003.md) | E:101–135/A:66–70 仅描述符/root/identity 清理。 |
| M004 数组 delete[] | 225 [B022/M004](M01-B022-M004.md) | E:31–136/A:38–73 不证明数组释放。 |
| M005 placement new | 226 [B023/M005](M01-B023-M005.md) | E:31–136/A:38–73 未证同一调用者存储。 |
| M006 placement delete | 227 [B024/M006](M01-B024-M006.md) | E:101–136/A:38–73 未证失败释放分配域对应；原调用 WPFFree 非空操作。 |

F019 M001–M012、F020 M001–M006：库存键、专属报告键及真实 Reviewed[x] 三集合相同，六向差集仅限现有文档为空。映射 8 CandidateMapped、2 NeedsEvidence（F019 M003/M010）、8 Unmapped；均 SourceLocated / Reviewed，不判 NotImplemented。历史 B023 与 B024 不重复，M013–M018 是 D02 显示别名；析构引述不替代两独立 lambda。F020 配对声明回连 F019，既有文档未列未配对显式成员；描述符未见显式析构，隐式构析及字段不造键。

PCH/`eventproxy.tmh`、WPP_INIT_TRACING、LogAVDataX、MtExtern/MtDefine、STDMETHOD/SDK、实际 ABI/架构配置 Unknown；F004/F009/F028 与 M11/M12 仅支持引用。原→候选待跟踪、SEH/关闭及六分配域责任；候选→原待 `Abi/EventProxyExports.cs` 身份、root/descriptor/client/回调持有、消费者和隐式/新增实体闭包。最小后续证据：实际 WPP 配置与受支持运行时的合法最终 Release 线程、关闭期回调/所有权合同，另派，I002 仍 NeedsEvidence。

有限组 +1、键 +18，组外片及 known/Reviewed/Confirmed/NotImplemented 不变；不勾 D02/R05/M01 正式父门。四格 NotRun，Stage3GlobalLocked。
