# A16-P41 WIC 颜色上下文生产与查询直接合同

Owner `M10-S2-A16` · [原包](a16-p41-wic-context.md) · [DEF 132–134](d05-p10-geometry-tail.md) · [问题账](module-issue-reconciliation-a16-d07.md#a16-issues)。仅 `A16:948/:976/:1002`。`ColorContext.cs:339–384` 由解码器/帧先探上下文数量，经 WIC 工厂逐个创建句柄再交回填充，随后用拥有型句柄构造托管对象；`:594–601` 还可由 profile 字节创建并初始化。`UnsafeNativeMethodsMilCoreApi.cs:913–949,1042–1045` 的创建/初始化走 WindowsCodecs，三查询走 MilCore；候选 `ColorContextExports.cs:8–29` 接收外部上下文并调用槽，不生产或持有该对象。`SafeMILHandle.cs:61–65` 才是通用释放边。

| 原键 | 静态余差处置 |
|---|---|
| `:948` ProfileBytes | 原虚方法、本地槽 7 都原样转发 `uint` 容量、可空 BYTE 缓冲及必需的实际长度槽；不预清。`ColorContext.cs:48–63` 使用 0/null 探测，成功且长度非零才分配重读，成功后用第二次实际长度交给 profile 解析；失败不消费缓冲。缓冲不足 HRESULT、失败后的长度和数组回写不能从包装确定。 |
| `:976` GetType | 原虚方法、本地槽 6 返回类型出参；托管导入用 uint 底层枚举，`:40–48,140–146` 先查 HRESULT，成功才分 Profile(1)、Exif(2) 与默认，拒绝时原/候选不写。无法由槽声明证明实际对象的类型值。 |
| `:1002` GetExifColorSpace | 原虚方法、本地槽 8 传 `uint*`，不转换值；`:66–71,100–138` 失败早退，成功 1/65535 才替换为重新创建并以 sRGB 字节初始化的上下文，旧句柄先 Dispose，其他值不合成为 profile。回退是托管责任，不是代理的色域转换。 |

**正式递延决定。** 保留原一簇。另获授权后核 x86/x64 有效导入及来自 WindowsCodecs 的实际 WIC 接口槽，记录零容量／精确／不足、无效实例或失败哨兵、类型 0/1/2 与 EXIF 支持/非支持值，区分 WIC 写槽、封送及调用方消费和引用。当前不执行。三既有键直接静态余差已处置，不重计；四格 `NotRun`，`Stage3=GlobalLocked`。
