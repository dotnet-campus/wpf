# M08 H22／H44／H47 设备诊断、标识与启动：静态整组对账

<a id="h22-h44-h47-static-closure"></a>

依据 [C14 原组](../coverage-008-m08.md)分别保留 H22a/b、H44、H47a/b；只确认本地定义及直接交接。

| 原组 | 闭合依据 |
| --- | --- |
| H22 | [六个既审签名](methods-h22-gpu-marker.md#h22-gpu-marker-review) a5/b1；只有 PCH、声明配对、计量声明/定义和分配宏作为支持，无本地条件正文。`Reset` 清状态保留查询，析构归还交入引用；`CheckStatus` 只有实际 `S_OK` 才缓存完成，`S_FALSE` 归一但仍未完成。不重计 H02 队列和失效策略。 |
| H44 | [全头既有数据证据](support-h44-graphics-card-table.md#h44-graphics-card-table-review)与 `HwGraphicsCards.h` 1–48 全文复核一致：两枚举、Unknown 与宽度占位，无查找逻辑、条件方法或额外数据。匹配留显示与设备原组，`MIL_FORCE_DWORD` 不是设备 ID。 |
| H47 | [启动与关停原证](methods-h47-startup.md) a1–61/b1–27 正文 a2/b0；a35 原样传播管理器 `Create` 的 HRESULT，a54/55 是一条 `void HwShutdown()`，仅调用 `Delete`；b 两条配对声明。上游 attach/detach 的 DBG 或 logger 条件不属 H47，亦不增加本地定义。 |

三组五文件本地差集为空，8 个既有方法不重计。真实设备状态、配置绑定、候选与运行留原组，正式门不动。
