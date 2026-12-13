# M10 整模块原始定义分母：仓内文本与有效配置分账

左集取[原物理清单 001](../../inventory/m10-abi/files-001.md)／[002](../../inventory/m10-abi/files-002.md)的原窗、定义表和可在仓内解析的宏落点；右集取[原队列](../../plans/m10-abi/queue-001.md)对应的独立已勾框及其签名证据。以下是对既有逐键证据的传递对账，不从索引的 652 个已登记键反填左集，不重审职责。身份沿原 `fileId:定义锚`，取限定签名及独立条件；宏键再带调用点和共享体锚。形参条件、体内分支、匹配声明、被调体、隐式成员和模板实例不造第二键。

| 原物理域／文件数 | 定义窗 → 原账与处分（多物理键按各自 a/b 留原归属） | 左集／右集 |
|---|---|---:|
| A01–A04／8 | [A01](a01-base-static-closure.md) 3 源＋6 头模板＋3 COM；[A02](a02-p09-p12-direct-lifetime-and-definition-reconciliation.md) 13 源＋10 头；[A03](a03-ne01-definition-reconciliation.md) 43 源＋27 头＋45 宏；[A04](a04-codec-factory.md#a04-finite-reconciliation) 3 条条件键。 | 153／153 |
| A05–A08／8 | [A05](a05-ne01-factory-consumer-lifetime-delta.md) 14 源＋1 头＋9 宏；[A06](a06-ne01-ne08-lightdata-direct-delta.md) 26 源＋9 头＋6 宏；[A07](a07-ne01-ne06-light-resource-direct-delta.md) 15 源＋6 头＋24 宏；[A08](a08-ne01-ne10-mesh-production-consumer-delta.md) 19 源＋10 头＋9 宏。 | 148／148 |
| A09–A11／6 | [A09](a09-ne01-ne05-renderstate-direct-delta.md) 9 源＋1 头＋9 宏；[A10](a10-ne01-ne09-shader-material-direct-delta.md) 17 源＋8 头＋33 宏；[A11](a11-ne01-validation-direct-delta.md) 1 源、头只配声明。 | 78／78 |
| A12–A16／6 | [A12–A14](a12-a14-api-pch-project-include-direct-delta.md) 4 支持文件，无本地方法；[A15](a15-ne01-ne02-rendercontext-direct-delta.md) 7 头内体；[A16](a16-p42-support.md) 两原窗至 EOF 的 57 显式＋[P43–P47 对账](a16-p47-reconcile.md) 9 宏；:631–699 是配对声明区，:628 的 `HrFindInterface` 声明回 :717。A16 不重审。 | 73／73 |
| D01–D07／8 | [D01](d01-p03-entry-support.md) 1 本地体；[D02–D07 各原窗](module-verification-a13-d07.md#覆盖证据和候选归属按队列)为 INC、RC、两 PCH、DEF、SLN、VC 项目，均为支持。实际入口、导出或包含者不计为本地体。 | 1／1 |
| C01–C11／13 | [C01](c01-control-entry-static-closure.md) 1、[C02](c02-control-exports-static-closure.md) 4、[C03](c03-p19-source-reconciliation.md) 47、[C09](c09-p07-native-layout-reconciliation.md) 14 源＋1 头；[C04–C08/C10–C11](module-verification-c01-i17.md#c-域覆盖与归属) 8 支持文件，C08 两条语句宏不是有体方法。 | 67／67 |
| I01–I08／9 | [I01](i01-original-definition-reverse-delta.md) 92、[I02](i02-p04-generator-cpp-reconciliation.md) 6；[I06](i06-p02-native-api-reconciliation.md#i06-p02-signatures) 8；[I07](i07-av-schema-static-closure.md#i07-definitions) schema 无有体键；[其余 I03–I05、I08a/b](module-verification-c01-i17.md#i-域覆盖与归属)无本地方法。 | 106／106 |
| I09–I17／12 | [I09](i09-core-schema-static-closure.md#i09-methods) 5、[I11](i11-effect-types-static-closure.md#i11-methods) 2、[I13](i13-import-static-closure.md) 1 静态构造、[I14a](i14-p01-hresult-contract.md#i14-p01-signatures) 5（[I14b](i14-p03-interface-consumption.md#i14-p03-guid) 零）、[I16a/b](i16-sdk-version-static-closure.md) 2／0、[I17](i17-wic-private-static-closure.md) 7 共享模板体＋4 内联；[I10、I12a/b、I15](module-verification-c01-i17.md#i-域覆盖与归属)无本地方法。 | 26／26 |

## 本轮补证与复算

- I07 `wgx_av_types.w:25–95` 的有效文本块为导入、收尾、枚举及数据结构，0 个本地定义；I09 `wgx_core_types.w` 的 `CSHARP_ONLY` 两构造器及三 getter 分别是 `45,55,63,72,105`，与[五个原框](checklist-003.md#i09-task)双向无差。该文件 `CPP_ONLY :238–354` 的占位句柄宏、枚举宏、防重入与 `WINVER` 分支仅产生类型/常量，0 个本地有体键。十处 `include_header` 只做外部输入归属；M12 的 16 个物理排除键、processed 与 Common 投影不重计。
- API 共享方法用[既有调用点账](module-static-gate-key-and-support-delta.md)的 **18×6＋13×3＝147** 个原消费实例；宏源与配对声明不重计。A01 `LocalMILObject` 的六个定义只计模板本体，三个 DBG 专有键含在其中；I17 模板七键计在 I 域本体，不为生成类型或其他实例重计。
- A **452**（305 非宏＋147 宏）、D **1**、C **67**、I **132**（含六个 Perl 子程序）。分区互斥，51 组／70 原文件，原定义 **652** ↔ 独立静态 Reviewed 签名证据 **652**；在**仓内原始定义口径**内，定义未入账／框无可回定义／重复 **0／0／0**；定位／Reviewed 增量 **0／0**。这不是有效翻译单元、有效导出、模板实例化或候选分母。

## 闭合条件：仓内原始分母已结转，正式签名门仍未勾

**静态待证一：有效原配置。** 需同一冻结源、明确架构/配置的 x86/x64 原生产输入：已求值 VC/SDK/强制包含和 `ClCompile` 清单、各相关 TU 的宏集/包含解析及保留来源行的预处理文本，供 A01/A04/A16、I06/I17 等回配实际选支和实例；托管需同一基线的已求值 `Compile` 路径/来源、编译器输入及 `DefineConstants`，以区分 I01/C03 与 Common 同名件及 I13/I14/I16 的投影。生成物需按[支持门](module-support-effective-input-gate.md)提供；外部被调体仍按原 owner，未物化项不填零。

**静态待证二：CandidateOnly 边界。** 仓内已知显式命名对照及局部无名适配器复用[已有证据](module-static-gate-key-and-support-delta.md)，但未穷尽无名槽／异名、生成及实际绑定。须给出候选生产输入的生成 C#、NativeAOT 链接/导出映射及同一基线的原／候选 PE 和托管导入元数据；源可见的对象生产→槽初始化→消费者另作定向回配。不能以不在 DEF 或无名称判缺实现。

这两类待证和[验收规则](../rules.md#模块与全局完成门)要求的支持、逐项处置及全链复算完成前，不勾正式签名门或父门。`NotRun` 属运行栏，与本次静态分母判定无关。
