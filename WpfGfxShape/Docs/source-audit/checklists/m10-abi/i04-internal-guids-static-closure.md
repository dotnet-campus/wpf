# M10 I04 — 内部 GUID 静态收口

[原账](checklist-003.md#i04-task) · [物理键](../../inventory/m10-abi/files-002.md#L29) · [差集](static-open-difference.md#closeout-delta) · [动态](../../reviews/m01-av/index.md#m10-i04-closeout-next)。

唯一原键 `include/InternalGUIDs.h:1–69` 的全文件、八条活动 `DEFINE_GUID`、注释旧值及直接包含清单均回链 [P01](i04-p01-internal-guids.md)。旧 ResourceCache 值不算第九条；零本地方法，比较及调用均留各自原 owner。

声明身份与存储／运行身份分开：文字比较或 QueryInterface 调用位置可证消费关系，不证明宏生成唯一实体、大小写不同的包含均在有效路径解析，或跨库引用与引用计数等价。接口及 WIC 的既有边界不因同类 GUID 而合并。

<a id="i04-disposition"></a>
静态父项可勾：1 原键、8 条既有活动声明、零本地方法。正式 `NeedsEvidence` 保留宏展开、定义的唯一存储、链接及运行身份／引用合同。方法 +0／+0，M10 **562／562**，四格 `NotRun`，`Stage3=GlobalLocked`。
