# I01-P18 多通道资源创建、复制与释放

Owner `M10-S2-I01` · [领取](i01-p17-map-read.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p18-next)。原 `WpfGfx/include/exports.cs:1669–1778`。`:1674–1677` 共享引用包装只声明 `_duceResource` 字段，无显式构造或方法；注释的对象大小不视为实测。`:1685` 内嵌非泛型 `Map`，沿 P16/P17。

- `I01:1697` `public bool DUCE.MultiChannelResource.CreateOrAddRefOnChannel(object instance, DUCE.Channel channel, DUCE.ResourceType type)`：先查映射，再传局部句柄引用调用 P08；仅原来未映射才插入，返回下游的创建标志，注释的释放表述不代表实现。如果下游修改已映射的局部句柄，不回写已有槽；下游或映射写入失败没有本地补偿。
- `I01:1722` `public DUCE.ResourceHandle DUCE.MultiChannelResource.DuplicateHandle(DUCE.Channel sourceChannel, DUCE.Channel targetChannel)`：读取源键；源存在与目标不存在只由调试断言约束，目标查询也在断言实参中。调用源通道复制，非零返回才登记目标；不提交源批，不在本地撤销失败。
- `I01:1760` `public bool DUCE.MultiChannelResource.ReleaseOnChannel(DUCE.Channel channel)`：取映射的值，未中仍会进入下游调用（调试断言并非替代分支）；只有下游报告删除才删映射并返回 true，不采用 `_map.Remove` 的布尔结果。

三个本体不含条件指令或本地锁，断言行为不计新键。Create/Release 注释要求多线程调用者持锁；沿 P08 的候选底层入口及 P14 的 `MultiChannelResource` 类型检索边，未建立同形资源拥有者映射，不能从底层候选锁推定整个包装操作原子。实际调用方持锁、零句柄约束、原生成功而记录失败的所有权、复制提交点与候选对应仍 `NeedsEvidence`；后续核拥有者和源批链。

有限方法 +3／+3，支持边不另计包，导入不增。I01 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P19：从 `exports.cs:1780` 核 `MultiChannelResource` 查询、按索引枚举与引用计数；不重计本包变更方法或 Map 本体。
