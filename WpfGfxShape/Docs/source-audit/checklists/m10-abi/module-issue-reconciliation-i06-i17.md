# M10 I06–I17 待证往返与模块问题对账

[原组账](checklist-003.md#i06-task) · [模块差集](module-candidate-issue-difference.md)。按原账 NE 标记定向回读处置段；以下键以原组加 NE 编号去重。每行从组账到证据，并由证据返回同组；只核归属和状态，不复审行为。NE 编号不是方法或缺陷数。

<a id="i06-i17-issues"></a>
## 已处理的静态项

| 原 owner（`M10-S2-` 后缀） | 已处理编号与证据 |
|---|---|
| [I06](checklist-003.md#i06-task) | [NE01](i06-static-closure.md#i06-ne01) 候选语义；[NE02](i06-static-closure.md#i06-ne02) 项目前置。P01/P02 回链；P02 的未补描述是历史，现态以最终处置为准。 |
| [I07](checklist-003.md#i07-task) | [NE01–03](i07-av-schema-static-closure.md#L69)：生成投影、事件枚举、包字段与转发。 |
| [I08](checklist-003.md#i08-task) | [NE01–03](i08-dll-name-static-closure.md#L27)：名称定义、适用配置、生产消费者。 |
| [I09](checklist-003.md#i09-task) | [NE01–03](i09-core-schema-static-closure.md#L47)：定义、生成消费、布局与映射。 |
| [I10](checklist-003.md#i10-task) | [NE01–03](i10-core-compat-static-closure.md#L37)：定义、投影、类型配对与标志差异。 |
| [I11](checklist-003.md#i11-task) | [NE01–03](i11-effect-types-static-closure.md#L37)：定义、GUID、字段及消费差异。 |
| [I12](checklist-003.md#i12-task) | [NE01–03](i12-hresult-static-closure.md#L37)：结果范围、别名、生产与传播差异。 |
| [I13](checklist-003.md#i13-task) | [NE01–03](i13-import-static-closure.md#L43)：导入分族、生产边、签名与值差异。 |
| [I14](checklist-003.md#i14-task) | [NE01–03](i14-p03-interface-consumption.md#L59)：P01 错误、P02 数据、P03 接口；P01 的其余静态待核由 P02/P03 后续处理。 |
| [I15](checklist-003.md#i15-task) | [NE01–03](i15-render-types-static-closure.md#i15-disposition)：定义、生成及原候选消费。 |
| [I16](checklist-003.md#i16-task) | [NE01–03](i16-sdk-version-static-closure.md#i16-disposition)：签名、版本投影、MIL 入口及 DWM 缺边。 |
| [I17](checklist-003.md#i17-task) | [NE01–03](i17-wic-private-static-closure.md#i17-disposition)：头分支、生成枚举、像素／工厂／流。 |

**35 个静态处置键**（2＋11×3）。I06 P02 勾选 NE03/04 的是静态递延处置，不计入 35，也不是正式通过。

## 正式未证（均保持 NeedsEvidence，另行授权）

下表 owner 与上表同一原组；I14 的数据、接口及错误传播分支不重复计编号。

| 原组 | 有效输入／ABI 等验证门 | 实际消费／行为等验证门 |
|---|---|---|
| [I06](checklist-003.md#i06-task) | [NE03](i06-static-closure.md#L41)：PCH、生成头、宏、packing、回调 ABI、链接导入 | [NE04](i06-static-closure.md#L41)：有效分析器配置及诊断 |
| [I07](checklist-003.md#i07-task) | [NE04](i07-av-schema-static-closure.md#L71)：有效项目、复制/产物、布局及回调约定 | [NE05](i07-av-schema-static-closure.md#L72)：真实包、字符串边界、HRESULT、发布/订阅、时序和后端（FakePP 单列） |
| [I08](checklist-003.md#i08-task) | [NE04](i08-dll-name-static-closure.md#L28)：实际预处理、版本、链接与 PE 名称 | [NE05](i08-dll-name-static-closure.md#L29)：加载请求、路径、身份和入口 |
| [I09](checklist-003.md#i09-task) | [NE04](i09-core-schema-static-closure.md#L48)：生成增量、选取副本、预处理和布局 | [NE05](i09-core-schema-static-closure.md#L49)：实际绑定、梯度、矩阵、序列化和哨兵 |
| [I10](checklist-003.md#i10-task) | [NE04](i10-core-compat-static-closure.md#L38)：历史/当前输入、枚举、`MilPenData` 布局与绑定 | [NE05](i10-core-compat-static-closure.md#L39)：多屏裁剪、脏区、呈现、分层和画笔 |
| [I11](checklist-003.md#i11-task) | [NE04](i11-effect-types-static-closure.md#L38)：有效 GUID、空基类、参数布局及槽 | [NE05](i11-effect-types-static-closure.md#L39)：scale、矩阵、回滚、资源、HRESULT 和输出 |
| [I12](checklist-003.md#i12-task) | [NE04](i12-hresult-static-closure.md#L38)：SDK 值、有效副本、入口与异常转换 | [NE05](i12-hresult-static-closure.md#L39)：短路、重试、UCE/AV、D3DImage 非共享表面＋MSAA 和清理 |
| [I13](checklist-003.md#i13-task) | [NE04](i13-import-static-closure.md#L44)：实际导入／导出、绑定、bool 宽度与 BStr | [NE05](i13-import-static-closure.md#L44)：错误、out、引用／释放与策略消费（原证据合列） |
| [I14](checklist-003.md#i14-task) | [NE04](i14-p03-interface-consumption.md#L60)：预处理、SDK 类型、IID、导出、槽及布局；含 [P02 数据分支](i14-p02-data-layout.md#L45) | [NE05](i14-p03-interface-consumption.md#L61)：QI、引用／锁、脏区、媒体与目标、效果资源；含 [P02 像素分支](i14-p02-data-layout.md#L46)及 [P01 错误传播](i14-p01-hresult-contract.md#L21)，后者只与 I12 互引 |
| [I15](checklist-003.md#i15-task) | [NE04](i15-render-types-static-closure.md#L27)：有效生成、ICC 指针及顶点色布局 | [NE05](i15-render-types-static-closure.md#L27)：矩形、颜色、纹理及条件枚举消费 |
| [I16](checklist-003.md#i16-task) | [NE04](i16-sdk-version-static-closure.md#L25)：生成、传播、绑定和部署身份 | [NE05](i16-sdk-version-static-closure.md#L25)：匹配／失配、空 out 优先、DWM 接入及错误传播 |
| [I17](checklist-003.md#i17-task) | [NE04](i17-wic-private-static-closure.md#L46)：选头、实例/宏、生成、WIC 导入及 COM ABI | [NE05](i17-wic-private-static-closure.md#L46)：像素边界、错误、工厂引用及流槽、回调和寿命 |

**24 个正式未证键**（12×2）。I06–I17 有限已登记集合共 **59 个键**；正向无遗漏、反向无孤项，状态两列不交叠。没有新增定位、Reviewed、Confirmed 或 NotImplemented。

<a id="module-issue-reconciliation"></a>
## 整体问题账差集

| 原组范围 | 已回链的文档集合 | 组数 |
|---|---|---:|
| A01–A12、A13–A15 | [原模块账](module-static-verification.md#已结转与剩余核验范围)：56＋4 个既有编号开放待证 | 15 |
| A16、D01–D07 | [原逐包账](module-issue-reconciliation-a16-d07.md)：53 包、42 个开放追踪簇 | 8 |
| C01–C11 | [原逐包账](module-issue-reconciliation-c01-c11.md)：35 包、24 个开放追踪簇 | 11 |
| I01–I05 | [原逐包账](module-issue-reconciliation-i01-i05.md)：40 包、17 个开放追踪簇 | 5 |
| I06–I17 | [本轮登记](#i06-i17-issues)：35 个已处置、24 个正式未证 | 12 |

原 51 组与问题账 owner 往返 **0／0 组**，待反查 **0 组**；只对已登记文档集合成立，不把 83 个无编号簇与 84 个编号开放键混成问题分母，不把未登记问题或候选差集判零。模块完整方法分母仍 `Unknown / MethodInventoryIncomplete`。剩余独立门：候选生产／诊断／生成与外部边界的静态范围及双向映射；既有开放项的有效输入、产物、绑定、ABI、行为及分析验证。四域、M10、全局正式门不动；四格 `NotRun`，`Stage3=GlobalLocked`。
