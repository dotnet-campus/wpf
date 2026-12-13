# M10 静态门现态：六项余差诊断

依据[六项实框](index.md#模块验收门)、[验收规则](../rules.md#模块与全局完成门)及[原诊断](module-static-gate-residual.md)。这是静态余差分流，不是运行授权，也不把已登记样本当全集。

| 门 | 当前证明力 | 剩余真工作／阻碍 |
|---|---|---|
| 组文件路径 | **已勾，维持。** [模块物理对账](module-static-verification.md)为 51 组／70 文件，组、文件余 0／0。 | 无新增组路径任务；16 个 M12 文件是物理排除，不是 M10 缺文件。 |
| 全部原方法签名及去重 | **未勾。** [仓内物理原定义往返](module-original-definition-denominator.md)已完成并结转至[权威实框](index.md#模块验收门)。 | 不重做已结转定义；有效 VC/SDK、编译清单、宏/模板和外部生成仍待实际输入，CandidateOnly 边界另待静态回配。 |
| 非方法支持／生成／构建 | **未勾。** 组级支持路径都有回链；D 域按[D01](d01-entry-lifecycle-delta.md)/[D03](d03-native-version-producer-delta.md)/[余 5 组](d02-d04-d07-main-dll-support-delta.md)，C 域按[24 簇回链](module-issue-reconciliation-c01-c11.md)，I01–I05 直接余差按[17 簇归口](module-issue-reconciliation-i01-i05.md)，I06–I17 按[35 已处置键](module-issue-reconciliation-i06-i17.md#i06-i17-issues)复用。 | 已有证据不再领取；A 域支持仍需确认原待证条文确有后续处置，未物化的外部头、生成输入/输出与生效编译配置不能写成零。[I03 有界核查](module-support-effective-input-gate.md)已记录静态缺件；与同模块无名槽的仓内回配分开。 |
| 候选映射与缺实现 | **未勾。** [命名权威账](index.md#m10-candidate-named-local)生产 107＋诊断 2，主 DEF 同名签名索引 106；主 DEF 侧的 1 条参考兼容、control 原侧 4 条未映射均已有归属边界。 | 不重扫同一显式名称清单；无名回调/虚表槽、异名语义边及未物化生成不属该清单。先补有可读对象生产者的缺口，例如 [A01-NE01](module-verification-a01.md)；真实 PE、跨侧绑定留产物。 |
| NeedsEvidence 逐项处置 | **未勾。** [已登记问题组](module-issue-reconciliation-i06-i17.md#module-issue-reconciliation)回链 0／0，84 编号键与 83 无编号簇不互加当分母。A16 32 簇/D 10 簇、C 24、I01–I05 17 已有已登记范围内的静态处置或负证边界。 | A01–A15 的 60 编号键已有往返，不等于均只剩运行。例如 A01 的对象生产边、[A02](module-verification-a02.md) 与 [A03](module-verification-a03-a11.md#a03-verification) 明列待追边；只从未被后来证据覆盖的边开工。有效产物与运行分列；未作规则要求的逐项穷尽/交付决定，不勾这一门。 |
| 全链双向和父项重算 | **未勾。** 组/文件和已登记问题 owner 往返可复用，但签名、支持、映射的逐条全链仍缺闭包。 | 必须用实际余差与各子项裁决重算；未知方法、候选有效全集及未登记问题不归零，正式四域/模块父门不动。 |

**仍可只读做：** 有界源码定义与签名反查，以及 A 域有明确原簇的直接生产/身份/寿命边；不需要等待已知外部材料才查这些。**仅有产物才可证：** 冻结 x86/x64 输入、宏展开、生成源/资源、对象/链接、PE 修饰及有效托管纳入；不把这些和行为混作一门。**另行授权的运行：** 实际加载/调用与异常、引用和释放、线程及设备效果，四格 `NotRun`。

本次诊断不新增勾选；保留已勾物理路径及既有三个限定候选子项。后继只见[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)，不调度其他模块；`Stage3=GlobalLocked`。