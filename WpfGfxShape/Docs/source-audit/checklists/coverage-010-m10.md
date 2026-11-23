# C14 Partial：M10 组/fileId 双向覆盖核对

[总索引](index.md) · [模块索引](m10-abi/index.md) · [规则](rules.md)

## 范围与证据

在M09报告实际写入并全文回读后，本次实际读取M10模块索引39行、checklist-001–003各74行、queue-001共71行、inventory files-001共56行及files-002共79行。仅核文档，不子委派，不使用终端/脚本或运行，不读取或修改源码，不新增方法审查。

下表每行已逐组核稳定任务ID、原queue组键/物理域和确切fileId集合；清单→queue→inventory集合相等，inventory每个M10 fileId→唯一组→唯一稳定任务反查成立。所有任务前缀均为 `M10-S2-`，原ID不重编号。I列为inventory页号，全部对应[queue001](../plans/m10-abi/queue-001.md)；[inventory001](../inventory/m10-abi/files-001.md)、[002](../inventory/m10-abi/files-002.md)。不是只比较总数。

## 清单001：17组/29文件

[实际页001](m10-abi/checklist-001.md)

| 稳定任务ID | 域 | 确切fileId集合 | I |
|---|---|---|---|
| M10-S2-A01 | A | A01a,A01b | 001 |
| M10-S2-A02 | A | A02a,A02b | 001 |
| M10-S2-A03 | A | A03a,A03b | 001 |
| M10-S2-A04 | A | A04a,A04b | 001 |
| M10-S2-A05 | A | A05a,A05b | 001 |
| M10-S2-A06 | A | A06a,A06b | 001 |
| M10-S2-A07 | A | A07a,A07b | 001 |
| M10-S2-A08 | A | A08a,A08b | 001 |
| M10-S2-A09 | A | A09a,A09b | 001 |
| M10-S2-A10 | A | A10a,A10b | 001 |
| M10-S2-A11 | A | A11a,A11b | 001 |
| M10-S2-A12 | A | A12a,A12b | 001 |
| M10-S2-A13 | A | A13 | 001 |
| M10-S2-A14 | A | A14 | 001 |
| M10-S2-A15 | A | A15 | 001 |
| M10-S2-A16 | A | A16 | 001 |
| M10-S2-D01 | D | D01 | 001 |

## 清单002：17组/20文件

[实际页002](m10-abi/checklist-002.md)

| 稳定任务ID | 域 | 确切fileId集合 | I |
|---|---|---|---|
| M10-S2-D02 | D | D02 | 001 |
| M10-S2-D03 | D | D03 | 001 |
| M10-S2-D04 | D | D04a,D04b | 001 |
| M10-S2-D05 | D | D05 | 001 |
| M10-S2-D06 | D | D06 | 001 |
| M10-S2-D07 | D | D07 | 001 |
| M10-S2-C01 | C | C01 | 002 |
| M10-S2-C02 | C | C02 | 002 |
| M10-S2-C03 | C | C03 | 002 |
| M10-S2-C04 | C | C04 | 002 |
| M10-S2-C05 | C | C05 | 002 |
| M10-S2-C06 | C | C06 | 002 |
| M10-S2-C07 | C | C07 | 002 |
| M10-S2-C08 | C | C08 | 002 |
| M10-S2-C09 | C | C09a,C09b | 002 |
| M10-S2-C10 | C | C10a,C10b | 002 |
| M10-S2-C11 | C | C11 | 002 |

## 清单003：17组/21文件

[实际页003](m10-abi/checklist-003.md)

| 稳定任务ID | 域 | 确切fileId集合 | I |
|---|---|---|---|
| M10-S2-I01 | I | I01 | 002 |
| M10-S2-I02 | I | I02 | 002 |
| M10-S2-I03 | I | I03 | 002 |
| M10-S2-I04 | I | I04 | 002 |
| M10-S2-I05 | I | I05 | 002 |
| M10-S2-I06 | I | I06 | 002 |
| M10-S2-I07 | I | I07 | 002 |
| M10-S2-I08 | I | I08a,I08b | 002 |
| M10-S2-I09 | I | I09 | 002 |
| M10-S2-I10 | I | I10 | 002 |
| M10-S2-I11 | I | I11 | 002 |
| M10-S2-I12 | I | I12a,I12b | 002 |
| M10-S2-I13 | I | I13 | 002 |
| M10-S2-I14 | I | I14a,I14b | 002 |
| M10-S2-I15 | I | I15 | 002 |
| M10-S2-I16 | I | I16a,I16b | 002 |
| M10-S2-I17 | I | I17 | 002 |

## 反向唯一性与M12边界

inventory001的36文件/23组全部回连清单001与002的A/D组；inventory002的M10所属34文件/28组全部回连清单002与003的C/I组。上表51个不同任务覆盖70个不同fileId各一次，无遗漏、重复或额外文件。19双文件组+32单文件组=70；四域A16组/28文件、D7/8、C11/13、I17/21，与queue及模块索引相等。分页17/29、17/20、17/21合计51/70。

inventory002另列的Generated11+processed5共16文件owner为M12，仅边界登记，不纳入上表、不建M10任务、不计M10分母，也不代表本次已核M12。四根文档范围86=70 M10+16 M12，不能把86写成M10覆盖。I02 gencode.pl、I07 wgx_av_types.w、I09 wgx_core_types.w仍归M10，保留生成/支持合同但不执行。跨语言cs/h仅合同配对，不证明定义一致；同名precomp/exports按完整物理路径保留，配置/资源/导出支持不推零方法。

## 状态与续接

M09与M10本次共核72组/103文件；沿用M01–M08的508/857，累计M01–M10已核580组/960文件。C14仍Partial，剩余M11–M13三模块396组/396文件及root全局双向核对未执行；976组/1356文件只是清单创建累计。

全部组PendingExpansion，模块/物理域/验收父框不勾；方法Unknown / MethodInventoryIncomplete，mapping=NeedsEvidence，review=NotReviewed。方法审查累计3、本次新增0；I001 NeedsEvidence、Confirmed0；唯一审查续接仍M01-B004，未执行。x86/x64/托管NotRun，Stage3=GlobalLocked，全部模块阶段二达门后仍须第三阶段独立授权。本报告不代表方法/支持审查或模块验收完成。
