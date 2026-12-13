# M08 独立增量审查路径 001

[文件账](../../inventory/m08-device/files-delta-001.md#m08-delta-inventory) · [原始物理差集](../../inventory/reconciliation/m08-h-physical-baseline-delta.md)。本页只登记物理组、边界与证据落点，不作第二调度；只认[唯一动态](../../reviews/m01-av/index.md#stage2-evidence-blocker)。所有正式子门未勾。

约定：下列未枚举组从对应两文件源级从头至尾做正文／声明／数据／宏分类；先独立落盘定义清单再作签名审查和回读。条件体既保留位置也按同限定签名去重；宏实例与显式模板实例另留支持或具名证据。文件编号为 `M08-HDF` 后缀。不凭原组交叉边已经审过，未枚举不记零；未建立候选绑定不提升为候选已审。

| 增量组 | 一次归属的文件 | 审查路径、边界及当前状态 |
|---|---|---|
| <a id="hd01"></a>HD01 字形运行 | 001/002 | 按类拆字形缓存、子字形分配/归还、运行实现；H05/H06 只作交接边。[静态整组：21 键](../../inventory/m08-device/methods-hd01.md#hd01-methods)，候选未映射。 |
| <a id="hd02"></a>HD02 可锁纹理 | 003/004 | 按普通纹理、纹理对、锁守卫拆签名，PERFMETER 正文和配对声明分别记；H17/H82 不迁键。[静态整组：17 键](../../inventory/m08-device/methods-hd02.md#hd02-methods)，候选未映射。 |
| <a id="hd03"></a>HD03 设备日志 | 005/006 | 先核外层 DBG、宏/数据及实际日志入口；H06 的日志消费边不代表有效展开。[静态整组：7 DBG 键](../../inventory/m08-device/methods-hd03.md#hd03-methods)，候选未映射。 |
| <a id="hd04"></a>HD04 D3D 注册表接口 | 007/008 | 先核默认值、键/句柄与返回合同；PCH 仅入口，不认定外部配置。[静态整组：8 键](../../inventory/m08-device/methods-hd04.md#hd04-methods)，候选未映射。 |
| <a id="hd05"></a>HD05 设备渲染状态 | 009/010 | 按设备状态类、通道和滤波职责分簇；H02 的 B16 旁系旧勾与 H57 管理器逐物理位比对，禁止重复迁入。[静态整组：79 体／76 键](../../inventory/m08-device/methods-hd05.md#hd05-methods)，候选未映射。 |
| <a id="hd06"></a>HD06 资源与管理器 | 011/012 | 按基类、管理器、池/引用支持分簇；区分主模板、宏转发、计量与失效回调；H15/H17 只回关联边。[静态整组：45 键](../../inventory/m08-device/methods-hd06.md#hd06-methods)，候选未映射。 |
| <a id="hd07"></a>HD07 设备统计 | 013/014 | 分清计数、条件体、声明与数据；H02 诊断消费者不再算入。[静态整组：7 DBG 键](../../inventory/m08-device/methods-hd07.md#hd07-methods)，候选未映射。 |
| <a id="hd08"></a>HD08 D3D 表面 | 015/016 | 按构析、包装工厂、DC/锁和显存交接拆簇；H18 的派生表面不等于基类定义。[静态整组：15 键](../../inventory/m08-device/methods-hd08.md#hd08-methods)，候选未映射。 |
| <a id="hd09"></a>HD09 画刷上下文 | 017/018 | 核矩阵/边界重载和转换视图，H21 归原键；模板实例与源定义分开。[静态整组：11 键](../../inventory/m08-device/methods-hd09.md#hd09-methods)，候选未映射。 |
| <a id="hd10"></a>HD10 画刷池 | 019/020 | 按池、可缓存画刷、暂借包装拆分；H28/H49/H54 由各自定义文件保留。[静态整组：24 键](../../inventory/m08-device/methods-hd10.md#hd10-methods)，候选未映射。 |
| <a id="hd11"></a>HD11 能力读口 | 021 | [独立方法账](../../inventory/m08-device/methods-delta-001.md#hd11-methods)全头：四正文静态 Reviewed、一条外定义声明不重计；Unmapped 与生产有效性待证。 |

物理登记 11 组／21 文件；已静态审查 HD01–HD11（11 组／21 文件／235 个显式规范键），已登记组内显式差集为零。[增量总对账与剩余证据](../../inventory/m08-device/delta-001-reconciliation.md#delta-closeout)分开记录候选和产物。正式完整分母仍 Unknown；四格 NotRun，Stage3=GlobalLocked。
