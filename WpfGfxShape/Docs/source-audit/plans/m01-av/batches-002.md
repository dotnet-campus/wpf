# M01 第二阶段有限批次草案 002：eventproxy

## 范围与门

仅为[methods-002](../../inventory/m01-av/methods-002.md)18个已知实体的有限草案，不是审查记录。
前页[001](batches-001.md)保留B001–B008；本页承接B009–B023，不提前为未知方法创建空批次。
源码/候选完整签名和位置见方法页、[mapping-002](mapping-002.md)；revision/hash=Unknown。
每批1–2方法，复杂方法单独；所有状态GateClosed，十三模块计划完整与M13全根对账前不得启动。
计划记录路径相对Docs/source-audit，均约定路径而非已存在reviews；未创建问题单。

| batchId | 原methodId | 类型/方法数 | 后续证据范围（本轮不审） | 计划记录路径 | 状态 |
|---|---|---|---|---|---|
| M01-B009 | M01-F019-M001 | CEventProxyDescriptor/1 | 显式构造与default布局/字段零值待证 | reviews/m01-av/M01-B009.md | GateClosed |
| M01-B010 | M01-F019-M002 | CEventProxy/1 | 构造字段、计量与追踪初始化；不继承历史绿 | reviews/m01-av/M01-B010.md | GateClosed |
| M01-B011 | M01-F019-M003 | CEventProxy/1 | 复杂析构/回调/SEH寿命切片，独占；lambda仅交叉引用 | reviews/m01-av/M01-B011.md | GateClosed |
| M01-B012 | M01-F019-M004 | CEventProxy/1 | 复杂工厂、Init及失败释放、ABI身份，独占 | reviews/m01-av/M01-B012.md | GateClosed |
| M01-B013 | M01-F019-M005 | CEventProxy/1 | 复杂锁/回调/重入/关闭，独占 | reviews/m01-av/M01-B013.md | GateClosed |
| M01-B014 | M01-F019-M006 | CEventProxy/1 | 关闭与初始化未完成交接，独占 | reviews/m01-av/M01-B014.md | GateClosed |
| M01-B015 | M01-F019-M007 | CEventProxy/1 | 引用增量与ABI转接 | reviews/m01-av/M01-B015.md | GateClosed |
| M01-B016 | M01-F019-M008 | CEventProxy/1 | 复杂零引用释放/并发/身份回收，独占 | reviews/m01-av/M01-B016.md | GateClosed |
| M01-B017 | M01-F019-M009 | CEventProxy/1 | QI身份/IID/输出/引用/ABI，独占 | reviews/m01-av/M01-B017.md | GateClosed |
| M01-B018 | M01-F019-M010 | CEventProxy/1 | Init拆并、描述符与锁失败，独占 | reviews/m01-av/M01-B018.md | GateClosed |
| M01-B019 | M01-F019-M011 | 析构ExceptionFilter闭包/1 | 复杂SEH结构、参数及筛选，独占 | reviews/m01-av/M01-B019.md | GateClosed |
| M01-B020 | M01-F019-M012 | 析构Dispose闭包/1 | 复杂SEH回调包装，独占；筛选体引用B019 | reviews/m01-av/M01-B020.md | GateClosed |
| M01-B021 | M01-F020-M001/M002 | CEventProxy/2 | 宏inline new/new[]及候选分配映射缺口 | reviews/m01-av/M01-B021.md | GateClosed |
| M01-B022 | M01-F020-M003/M004 | CEventProxy/2 | 宏inline delete/delete[]与owner引用 | reviews/m01-av/M01-B022.md | GateClosed |
| M01-B023 | M01-F020-M005/M006 | CEventProxy/2 | placement new/delete配对及失败清理 | reviews/m01-av/M01-B023.md | GateClosed |

## 事实与未决

已完整读取原组h/cpp及两候选核心文件；展开6个宏inline、枚举2个lambda，不把它们藏在析构或宏名下。
只拟定将来取证边界，未对上述行为作审查；定位置信度高、等价性Unknown。
父析构批不重复关闭lambda方法键；共有候选Release切片可交叉引用，不复制原方法分母。
WPP配置展开方法/变体Unknown，本页不假装覆盖所有生成实体；全M01批次数仍Unknown。
累计23个有限批草案覆盖26个已知实体（旧8批/8定义，本页15批/18定义），均GateClosed。
review=NotReviewed，finding=NoneRecorded；无Issue确证；x86/x64=NotRun，托管=NotRun。
未运行终端/脚本/构建/测试/发布/程序/子委派；未改源码或整理artifacts。
18实体保留为初步known list，不是模块分母且不重计；当前下一唯一阶段一任务M02 core/uce，见[queue](queue.md)。未枚举内容转第二阶段小批前补清单；不得提前启动本页任一批次。
