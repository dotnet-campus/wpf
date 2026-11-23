# 物理文件归属与清单规则

## 覆盖规则

模块索引定义原始根全部8个直属目录与根文件的分区；不是按候选类型名重分原始文件。
匹配按下表明确例外优先，之后取完整目录边界，不能用字符串前缀误匹配相邻目录。

| 路径规则（相对原始根） | owner |
|---|---|
| include/Generated/**、include/processed/** | M12 |
| include其余全部；core/api/**、core/dll/**、core/control/** | M10 |
| core/av/** | M01 |
| core/uce/** | M02 |
| core/resources/** | M03 |
| core/geometry/** | M04 |
| core/sw/**、common/scanop/** | M05 |
| core/fxjit/**、common/effects/** | M06 |
| core/glyph/** | M07 |
| core/hw/**、common/DirectXLayer/** | M08 |
| core/targets/**、core/meta/** | M09 |
| core/common/**、core/regkeys/**、common/DynamicCall/**、common/shared/**、shared/** | M11 |
| codegen/**、tools/** | M12 |
| DbgXHelper/**、exts/**；原根直属文件、core直属文件、common直属文件 | M13 |

新出现未匹配路径记M13隔离清单NeedsAssignment；先修订索引和边界后再展开，不默认为已覆盖。
同一物理文件被多个项目Include仍只计一次。候选嵌入原始shader同理。
文件大小写以实际目录结果保留；Windows匹配可不区分大小写，但禁止据大小写生成重复行。

## 清单格式

使用[清单模板](../templates/inventory-page.md)，按页编号，每页约150行以内。
文件行必须写唯一fileId、实际路径、owner、分类、纳入理由/排除理由、枚举状态及方法页。
分类至少区分Handwritten、Generated、ThirdParty、Build、Data、Tool、Debug、NeedsEvidence。
生成/第三方等排除项保留文件行；ExcludedGenerated不意味着忽略ABI/protocol合同。
头文件声明与cpp定义交叉引用，内联实现只在实际定义文件归属下计一次。
宏生成/模板实例/条件编译分支说明去重依据；无法确认时分母Unknown，不任意省略。

方法行写原完整签名及定位、候选路径/签名/行、状态与审查批次。
对一对多、多对一映射用methodId关联候选列表，不复制原方法行；真实路径/调用链证据后补。
候选物理文件可服务多个模块，每个原方法映射其合同切片；候选共享实现另指定主记录，其他模块链接。
若同一候选方法被多个合同共同依赖，缺陷统一建一问题单，相关原methodId交叉引用。

## 完整性与数量

[全根对账](root-reconciliation.md)已组合Parts 01–04逐模块完整递归对账与独立R/core/common/include直属范围闭包：1356唯一物理文件、976模块限定唯一组，FileInventoryReconciled / Stage1PlansReady / MethodInventoryIncomplete。
未匹配路径隔离集合当前为空；未来新增路径仍须NeedsAssignment隔离并补规则/清单后重新核，不自动归M13已覆盖。revision/dirty/hash=Unknown，不称冻结快照。
只有全部纳入文件的方法枚举结束，才能计算全局方法覆盖率；阶段一未结束前禁止“全覆盖”表述。
对已枚举但未审方法必须显式NotReviewed；未映射为Unmapped，不能写NoneRecorded代替未审。
