# M06 DBG_DUMP：诊断句柄转接与状态

<a id="dump-handle-review"></a>

[J-access 原证据](support-j-public.md#j-access) · [C-Program 原账](checklist-003.md#c-program-contract) · [C-Dump](c-dump-review.md#c-dump-review)。仅补同一诊断职责内三个原来未审的定义；分属 F026 和 F111，不迁移归属。F058:45–47 的声明没有函数体，不重计。

| 原归属、定义与条件 | 签名 | 本地合同 |
|---|---|---|
| J-access · F026:321–327（311–328 的 `DBG_DUMP`） | `void CJitterAccess::SetDumpFile(WarpPlatform::FileHandle hDumpFile)` | 取当前程序并断言存在，将原句柄转给下项；无空上下文回退、无句柄检查、不创建或关闭文件。 |
| C-Program · F111:324（323–327 的 `DBG_DUMP`） | `void CProgram::SetDumpFile(WarpPlatform::FileHandle hDumpFile)` | 仅覆盖句柄字段，空句柄亦可写入；不释放之前的值，不证所有权移交。 |
| C-Program · F111:325（同条件） | `bool CProgram::IsDumpEnabled() const` | 只测试句柄是否非空，不检查能否写入，不改变状态。 |

F111:493–495 的字段与 F110:107–109 的初始空状态都在 `DBG_DUMP` 源条件内。普通 Dump 的开关消费及临时句柄保存/恢复回 F095，不新增计数；平台取得当前程序和文件接口回 F133。现有 C2/C4 候选未建立同一诊断句柄接口；不据此判缺实现。实际宏、当前会话有效性、配置纳入、句柄寿命和写入仍待证；不勾正式门。

本地诊断转接职责 3/3；J-access 和 C-Program 的其他未审职责保持原账，不宣称两组闭合。
