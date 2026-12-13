# I01-P12 单通道资源结构

Owner `M10-S2-I01` · [领取](i01-p11-channel-notifications.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p12-next)。原 `WpfGfx/include/exports.cs:1074–1157`，仅 `DUCE.Resource`。`:1084` 的 `Null` 调用本包构造器，静态字段初始化不另计签名。

- `I01:1096` `public DUCE.Resource.Resource(DUCE.ResourceHandle h)`：直接保存所给键，`DEBUG` 下另外把诊断通道置空；不做加引用、所有权转移或有效性查询。
- `I01:1107` `public bool DUCE.Resource.CreateOrAddRefOnChannel(object instance, DUCE.Channel channel, DUCE.ResourceType type)`：调试断言通道非空，`DEBUG` 下先记诊断通道，再委托给 [P08](i01-p08-channel-resources.md) 的 `Channel` 包装，按 `ref` 传字段并返回其结果；失败没有本地回滚诊断通道。
- `I01:1127` `public bool DUCE.Resource.ReleaseOnChannel(DUCE.Channel channel)`：调试断言通道非空，`DEBUG` 下检查为原通道；仅下游返回 true 时将本实例句柄置空，false 时保留，异常不在本地处理。
- `I01:1144` `public bool DUCE.Resource.IsOnChannel(DUCE.Channel channel)`：`DEBUG` 下对照缓存通道，结果只取决于本地句柄非空，不做通道表查询；不能当成任意通道成员关系测试。
- `I01:1156` `public DUCE.ResourceHandle DUCE.Resource.Handle.get`：按值返回字段，不刷新、不验证，不建立额外引用。

候选限 `WpfGfxShape/Code` 搜索 `Resource`／`ResourceHandle` 的 struct/class 声明与 `CreateOrAddRefOnChannel(`，未定位同形包装；已有 P08 底层候选边不重计，不能用无同名判缺实现。值复制后的别名、调用方持锁与最后引用、调试构建的实际约束仍 `NeedsEvidence`，下一步应沿具体资源所有者的调用与复制路径映射。

有限方法 +5／+5，支持与导入不增。I01 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P13：从 `exports.cs:1159` 核 `DUCE.ResourceHandle` 的显式布局、空值常量、构造、转换和空值查询，不扩至 `Map`。
