# M10 模块核验 — C01–I17 组合对账

[物理清单（C/I）](../../inventory/m10-abi/files-002.md#L13-L46) ↔ [原队列](../../plans/m10-abi/queue-001.md#L35-L62) ↔ [模块账](module-static-verification.md)。依序复用已登记定义、签名簇、声明及零方法证据，不以支持条目充作签名。候选只结转可回链的局部归属。

## C 域覆盖与归属

| 原组 | 文件／既有签名及回链 | 消费／候选边界 |
|---|---|---|
| [C01](checklist-002.md#c01-task) | 1／1，[EOF 与入口](c01-control-entry-static-closure.md) | C07 头、C06 CRT 元数据；非 D01；K8 无已证同责入口。 |
| [C02](checklist-002.md#c02-task) | 1／4，[四定义](c02-control-exports-static-closure.md) | C04 文本出口，C03 导入，C09 对象；借用 payload 不等于释放对象。 |
| [C03](checklist-002.md#c03-task) | 1／47，[P19 对账及 P14–18 支持](c03-control-managed-static-closure.md)，4 导入不计方法 | SafeHandle 与共享指针分账；同名 Common 文件不替代原键；K8 的四名未命中不作缺失结论。 |
| [C04](checklist-002.md#c04-task) | 1／0，[四文本符号](c04-control-def-static-closure.md) | C02 定义、C03 托管声明；不以文本配对充 PE。 |
| [C05](checklist-002.md#c05-task) | 1／0，[RC 包含](c05-control-dll-resource-static-closure.md) | C06 项目声明；不借用 D03 版本，也不从 K9 推资源。 |
| [C06](checklist-002.md#c06-task) | 1／0，[项目到 EOF](c06-control-dll-project-static-closure.md) | C11 引用；`Lib` 入口/DEF 非 D07 `Link`，未显列 C01/C03 不等于有效排除；K9 不替代。 |
| [C07](checklist-002.md#c07-task) | 1／0，[DLL PCH](c07-control-dll-pch-static-closure.md) | 与 C10 同名头分账，K9 SDK 不证明 PCH 配对。 |
| [C08](checklist-002.md#c08-task) | 1／0，[公共宏与直接消费](c08-control-common-static-closure.md) | C10 包含回边；不以 K8 候选缺边判布局或宏等价。 |
| [C09](checklist-002.md#c09-task) | 2／15，[P07 及职责簇](c09-control-util-static-closure.md)，14 源＋1 头 | C02 转发、C03 字段、UCE/渲染消费仍归原处；K8 尚无同一控制共享区绑定。 |
| [C10](checklist-002.md#c10-task) | 2／0，[两文件全文及 Create/Use](c10-control-util-pch-static-closure.md) | C11 配置、C08/C09 传递头；不从引用推跨库 PCH，K9 沿 C07。 |
| [C11](checklist-002.md#c11-task) | 1／0，[项目与双 DLL 引用](c11-control-util-project-static-closure.md) | C06/D07 不同属性写法，同 GUID 仅文本；D06 solution 不补 arm64，K9 不证实际库。 |

C 合计 **11 组／13 文件、67 签名**。[K8 有界记录](../../plans/m10-abi/mapping.md#L19)是缺映射线索，不是候选独有或 `NotImplemented` 判定。

## I 域覆盖与归属

| 原组 | 文件／既有签名及回链 | 生产／消费、候选边界 |
|---|---|---|
| [I01](checklist-003.md#i01-task) | 1／92，[P31 与七簇](i01-managed-frontend-static-closure.md)；19 导入和支持分账 | K0/K1/K6/K7 沿导入名回 D05 与各定义 owner，Common 同名件和 M12 不并入。 |
| [I02](checklist-003.md#i02-task) | 1／6，[P01–P04](i02-gencode-static-closure.md) | 原脚本定义与 I03 声明调用、M12 输出分离；K9 不作实际生成证据。 |
| [I03](checklist-003.md#i03-task) | 1／0，[输入输出与 Copy](i03-graphics-include-static-closure.md) | I02/I07/I09/M12 留原处；发布 h 不在 Outputs 只证文本差异，K9 不证明消费。 |
| [I04](checklist-003.md#i04-task) | 1／0，[8 个活动 GUID](i04-internal-guids-static-closure.md) | K0 连 I14/I17 接口消费，GUID 声明不证唯一存储或引用。 |
| [I05](checklist-003.md#i05-task) | 1／0，[P01–P03 注解分支](i05-string-annotations-static-closure.md) | SDK 宏及声明消费者不重记；K9 不替代实际分析配置。 |
| [I06](checklist-003.md#i06-task) | 1／8，[P02 逐键](i06-p02-native-api-reconciliation.md#i06-reconciliation)及[NE01/02](i06-static-closure.md) | 托管 List/Queue 为操作语义，非侵入链表 ABI；AV/通道邻接保留 owner，K9 项目只证文本。 |
| [I07](checklist-003.md#i07-task) | 1／0，[枚举、包与生成](i07-av-schema-static-closure.md) | M12 输出与 AV/K7 消费不计本地键；不从字段名推封送。 |
| [I08](checklist-003.md#i08-task) | 2／0，[名称和三方消费](i08-dll-name-static-closure.md#i08-consumers) | K9 AOT basename 一致限文本；历史名／调试标签不作加载，生产 Common 与 I01/I13 同名输入分开。 |
| [I09](checklist-003.md#i09-task) | 1／5，[方法与投影](i09-core-schema-static-closure.md#i09-methods) | K1/K3/K4/K6 按布局和实际文本消费，枚举/生成归原处，空矩形/投影不等价。 |
| [I10](checklist-003.md#i10-task) | 1／0，[类型、版本和配对](i10-core-compat-static-closure.md) | K9 条件和生成支持不证生产类型布局。 |
| [I11](checklist-003.md#i11-task) | 1／2，[构造及参数](i11-effect-types-static-closure.md#i11-methods) | K3 效果类型/参数消费边留 M06，不代实际 GUID 或资源行为。 |
| [I12](checklist-003.md#i12-task) | 2／0，[常量双向集合及传播](i12-hresult-static-closure.md) | K0/K5 返回码、异常消费者与 I14 分账，别名非额外方法。 |
| [I13](checklist-003.md#i13-task) | 1／1，[28 导入与唯一静态构造](i13-import-static-closure.md) | K1/K2/K7 原定义和候选声明只回链；I08 命名及 Common 生产文件不并入。 |
| [I14](checklist-003.md#i14-task) | 2／5，[P01 方法](i14-p01-hresult-contract.md#i14-p01-signatures)＋[P02 数据](i14-p02-data-layout.md)＋[P03 接口](i14-p03-interface-consumption.md) | K1/K3 原型/槽与消费者不重计，I12 HRESULT、I17 像素各归原处。 |
| [I15](checklist-003.md#i15-task) | 1／0，[类型与生成子集](i15-render-types-static-closure.md) | K1/K4 矩形等布局回实际文本消费者，生成输出仍属 M12。 |
| [I16](checklist-003.md#i16-task) | 2／2，[双值和生成/兼容](i16-sdk-version-static-closure.md) | K0 MIL 检查回 D05/M02/A05；DWM 同值不补实际消费，Common 副本不重复。 |
| [I17](checklist-003.md#i17-task) | 1／11，[B01–B03 与支持](i17-wic-private-static-closure.md)，4＋3＋4 | K2 像素/工厂/stream 局部对照回 I14/A04/A16/D05；不把生成输出或临时工厂等同原绑定。 |

I 合计 **17 组／21 文件、132 签名**。C/I 合计 **28 组／34 文件、199 既有签名**；物理键、已登记签名的组级双向差集 **0／0**，新增定位／Reviewed **0／0**。

## 独立缺口清单（只回链，不销项）

| owner | 正式缺口与下一证据 |
|---|---|
| C01 | [入口](c01-control-entry-static-closure.md#c01-disposition)：有效纳入、CRT／实际加载与候选生命周期。 |
| C02 | [四出口](c02-control-exports-static-closure.md#c02-disposition)：PE、两架构封送/out、失败和借用。 |
| C03 | [托管处置](c03-control-managed-static-closure.md#c03-disposition)：实际纳入、`MilCore-` 生产者、封送、共享布局与复位/借用。 |
| C04 | [DEF](c04-control-def-static-closure.md#c04-disposition)：有效导出、架构修饰及实际导入绑定。 |
| C05 | [版本资源](c05-control-dll-resource-static-closure.md#c05-disposition)：版本来源、有效资源搜索和产物。 |
| C06 | [项目](c06-control-dll-project-static-closure.md#c06-disposition)：有效导入、编译项及入口/DEF/资源/静态库。 |
| C07 | [DLL PCH](c07-control-dll-pch-static-closure.md#c07-disposition)：编译项、宏、实际头与 PCH。 |
| C08 | [公共头](c08-control-common-static-closure.md#c08-disposition)：头解析、宏覆盖展开与产物。 |
| C09 | [控制对象](c09-control-util-static-closure.md#c09-disposition)：有效布局版本、共享映射/同步、借用失效与 QPC/着色。 |
| C10 | [util PCH](c10-control-util-pch-static-closure.md#c10-disposition)：实际创建/消费选择与产物。 |
| C11 | [util 项目](c11-control-util-project-static-closure.md#c11-disposition)：属性、实际库和双 DLL 链接输入。 |
| I01 | [前端](i01-managed-frontend-static-closure.md#i01-disposition)：有效导入/架构绑定、锁、批次通知、资源寿命及失败。 |
| I02 | [生成器](i02-gencode-static-closure.md#i02-disposition)：有效调用、外部包含、写出及产物 ABI。 |
| I03 | [生成项目](i03-graphics-include-static-closure.md#i03-disposition)：导入、增量与产物消费。 |
| I04 | [GUID](i04-internal-guids-static-closure.md#i04-disposition)：宏、存储、链接和运行身份。 |
| I05 | [注解](i05-string-annotations-static-closure.md#i05-disposition)：SDK 展开、元素/字节计量及实际分析。 |
| I06 | [NE03/04](i06-static-closure.md#i06-disposition)：有效配置、链接及行为；NE01/02 既有静态处置不升级。 |
| I07 | [NE04/05](i07-av-schema-static-closure.md#i07-disposition)：有效生成/ABI 与 AV 消费行为。 |
| I08 | [NE04/05](i08-dll-name-static-closure.md#i08-disposition)：有效产物、加载和入口。 |
| I09 | [NE04/05](i09-core-schema-static-closure.md#i09-disposition)：真实布局和原/候选消费。 |
| I10 | [NE04/05](i10-core-compat-static-closure.md#i10-disposition)：生效分支、产物及实际消费者。 |
| I11 | [NE04/05](i11-effect-types-static-closure.md#i11-disposition)：有效 GUID/布局与参数/资源行为。 |
| I12 | [NE04/05](i12-hresult-static-closure.md#i12-disposition)：有效输入、真实错误/异常与 D3DImage。 |
| I13 | [导入处置](i13-import-static-closure.md#i13-disposition)：有效 ABI、绑定、句柄/out 与行为。 |
| I14 | [NE04/05](i14-p03-interface-consumption.md#i14-p03-disposition)：生效偏移和槽、真实调用/持有及失败语义。 |
| I15 | [NE04/05](i15-render-types-static-closure.md#i15-disposition)：有效生成布局和实际消费。 |
| I16 | [NE04/05](i16-sdk-version-static-closure.md#i16-disposition)：生成/部署与真实匹配失配、DWM 接入。 |
| I17 | [NE04/05](i17-wic-private-static-closure.md#i17-disposition)：生成、WIC 实际绑定、工厂引用、像素和 stream 回调。 |

此处核的是组级待证归属；未核逐包问题全集，正式验收不勾。末组后转[模块候选与问题收尾](module-candidate-issue-difference.md)。
