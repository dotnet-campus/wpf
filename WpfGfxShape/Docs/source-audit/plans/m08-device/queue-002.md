# M08 有限文件队列002：shader与DirectXLayer

[索引](index.md) · [清单003](../../inventory/m08-device/files-003.md) · [候选](mapping.md) · [风险/前置](dependencies.md)
所有组owner=M08；方法Unknown / MethodInventoryIncomplete；NeedsEvidence / NotReviewed / GateClosed；x86/x64=NotRun。
每组文件恰为同名前缀fileId（单行或a/b/c等）；本页53组64文件，S17组28文件+X36组36文件。
Q域=shader源/工具（S编号组）；X域=DirectXLayer；与001七个域互斥，共9子域。
每个正式小批先补完整定义/签名/条件与去重，再一类或1–5方法；复杂方法单独、模板和大类继续拆。

| 唯一组 | 候选键 | 风险/前置 | 有限拆分方向 |
|---|---|---|---|
| S01 | CA | A | 历史脚本只读→输入→输出，不执行 |
| S02 | CA | A | 历史/当前生成说明→合同 |
| S03 | CA | A | RC模板→ID→生成输出边界 |
| S04 | C6 | S | shader标识→声明→消费者 |
| S05 | C6 | S | shadow输入→采样→输出 |
| S06 | C6 | S | 水平blur输入→核→输出 |
| S07 | C6 | S | 水平multi参数→采样→输出 |
| S08 | C6 | S | passthrough输入→输出 |
| S09 | CA | A | source说明→producer合同 |
| S10 | C6 | S | vertex输入→变换→输出 |
| S11 | C6 | S | 垂直blur输入→核→输出 |
| S12 | C6 | S | 垂直multi参数→采样→输出 |
| S13 | C3 | T | 11/20与A/L逐变体→入口→采样→输出，四文件分别拆 |
| S14 | CA | S | CodeGen输入→生成过程→错误 |
| S15 | CA | L | 工具device创建→使用→释放 |
| S16 | CA | S | ResourceGen输入→ID→输出 |
| S17 | CA | A | main/项目/RC/PCH/tools六文件逐个→配置→调度→错误，非一批全读 |
| X01 | C8 | X | color特化→转换→边界 |
| X02 | C8 | X | D3DX9后端类型→宏→包含 |
| X03 | C8 | X | extensions特化→每操作族续拆 |
| X04 | C8 | X | matrix特化→构造→操作→边界 |
| X05 | C8 | X | quaternion特化→构造→操作 |
| X06 | C8 | X | compiler表示→编译→常量→设备创建→释放 |
| X07 | C8 | X | vector2特化→构造→操作 |
| X08 | C8 | X | vector3特化→构造→操作 |
| X09 | C8 | X | vector4特化→构造→操作 |
| X10 | C8 | X | factory宏选择→include合同 |
| X11 | C8 | X | D3DX9 factory→类型聚合→消费者 |
| X12 | C8 | X | XM factory→类型聚合→消费者 |
| X13 | C8 | X | color模板声明/定义→特化去重 |
| X14 | C8 | X | 公共类型→分配辅助→数值辅助逐族 |
| X15 | C8 | X | extensions模板→操作族→特化去重 |
| X16 | C8 | X | matrix模板→内联→特化去重 |
| X17 | C8 | X | quaternion模板→内联→特化去重 |
| X18 | C8 | X | compiler模板→定义位置→特化去重 |
| X19 | C8 | X | vector2模板→内联→特化去重 |
| X20 | C8 | X | vector3模板→内联→特化去重 |
| X21 | C8 | X | vector4模板→内联→特化去重 |
| X22 | C8 | X | color基础→布局→操作族 |
| X23 | C8 | X | matrix基础→布局→操作族 |
| X24 | C8 | X | quaternion基础→布局→操作族 |
| X25 | C8 | X | vector2基础→布局→操作族 |
| X26 | C8 | X | vector3基础→布局→操作族 |
| X27 | C8 | X | vector4基础→布局→操作族 |
| X28 | C8 | X | color XM特化→转换→边界 |
| X29 | C8 | X | extensions XM特化→操作族 |
| X30 | C8 | X | matrix XM特化→构造→操作 |
| X31 | C8 | X | quaternion XM特化→构造→操作 |
| X32 | C8 | X | XM compiler→编译→设备创建→释放 |
| X33 | C8 | X | vector2 XM特化→构造→操作 |
| X34 | C8 | X | vector3 XM特化→构造→操作 |
| X35 | C8 | X | vector4 XM特化→构造→操作 |
| X36 | C8 | X | XM公共类型→布局→依赖 |

先H25/H78/H79配置合同，再X10/X11/X12后端选择与X14/X36公共表示，再接口→base→后端特化→compiler；不按头文件Include重复计定义。
S先producer/ID→shader源→消费者；S13须分别保留四种源变体，不能按文件名合并方法键。
模板不是第三方，也不是生成；泛型定义与实例化/显式特化区分，条件分支与实际消费者关系未核前不建立方法分母。
已确认外部SDK不复制入本根；本地adapter/编译/生命周期合同不能以ExternalReference豁免。
两页合计126组197文件；每个清单组只出现一次，详细方法批次数Unknown。
