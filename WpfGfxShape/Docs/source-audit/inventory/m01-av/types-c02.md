# C02 类型、完整本地定义清单与去重

owner=M01；queue-c真实fileId：F021=`src/Microsoft.DotNet.Wpf/src/WpfGfx/core/av/EvrFilterWrapper.cpp`（全文1–513），F022=同目录`EvrFilterWrapper.h`（全文1–151，截断尾部已续读142–151）。revision/hash Unknown。

| 类型/实体 | 本地完整枚举 |
|---|---|
| CEvrFilterWrapper : IMediaSeeking | F022:24–150；F021有25个显式体M001–M025；F022:28宏引入六个inline体H001–H006，共known31。 |
| CriticalSectionGuard_t | F022:149，CGuard<CCriticalSection> typedef，不是新方法。 |
| IMediaSeeking / CCriticalSection | 基类/成员外部类型，非本组定义，不扩入本地方法分母。 |

25个声明在F022各与F021定义按限定名、参数及default键去重；无剩余仅声明方法、纯虚或禁止复制声明。隐式特殊成员不当作显式源体。F022无显式手写inline体；但DECLARE_METERHEAP_CLEAR绝不能漏计，其真实定义见`src/Microsoft.DotNet.Wpf/src/WpfGfx/shared/util/UtilLib/MemUtils.h`:229–235，六体由本调用点归属F022，宏定义共享支持文件不重复增加本组分母。STDMETHOD/STDMETHOD_/STDMETHODIMP只规范签名，SAL/virtual/static不增体；MtExtern/MtDefine为计量登记，不是本地方法。TRACE/IFC/IFCOOM/IFCN/EXPECT/RRETURN/ReleaseInterface是体内依赖，不将其展开当新方法。

两文件无显式#if分体、模板、自由函数、lambda或其他操作符体；default只是可见文本配置键。MemUtils.h:128–132有PERFMETER Heap别名分支，247–275有DBG/RETAILDEBUGLIB/PERFMETER辅助宏分支；实际包含链、WPFAllocClear/WPFFree、WPP tmh及编译配置闭包NeedsEvidence，不把每种配置复制计数。x86/x64/托管NotRun。

完整签名短分页：[001](methods-c02-001.md) → [002](methods-c02-002.md) → [003](methods-c02-003.md) → [004](methods-c02-004.md)。对应真实框从[001](../../checklists/m01-av/methods-c02-001.md)起。审查记录：[M001及N01–N03](../../reviews/m01-av/M01-C02-M001.md)、[M002–M006五独立段及N002–N006](../../reviews/m01-av/M01-C02-M002-M006.md)、[M007–M011五独立段及N007–N011](../../reviews/m01-av/M01-C02-M007-M011.md)、[M012–M016五独立段及N012–N016](../../reviews/m01-av/M01-C02-M012-M016.md)、[M017–M021五独立段及N017–N021](../../reviews/m01-av/M01-C02-M017-M021.md)。[M022–M026五独立段及N022–N026](../../reviews/m01-av/M01-C02-M022-M026.md)已全文实读，真实四个cpp签名及F022-M001/H001登记闭环。[M027–M031五独立段及N027–N031](../../reviews/m01-av/M01-C02-M027-M031.md)已全文实读1–68并核对真实签名，F022-M002/H002至M006/H006五框及inventory004已登记Reviewed，004为Reviewed6/known6，C02本地31体均已登记有限静态Reviewed；N027–N031仍NeedsEvidence，不等价、不修复。逐方法状态见inventory及真实框；当前累计与交付以[唯一review索引](../../reviews/m01-av/index.md)为准，本页只作索引链接，不复制动态累计。候选均CandidateOnly / NeedsEvidence，Confirmed0；枚举全文读取不等于行为审查。

本地显式及宏体InventoryComplete=31；支持/配置/映射闭包Unknown，C02/M01/全部13模块父验收未勾。必要支持局部不另计Reviewed。完整M01分母Unknown / MethodInventoryIncomplete，known不是全模块分母或覆盖率。Stage3GlobalLocked至全部13模块第二阶段结束且另获授权；不修复、不推Equivalent/NotImplemented、不整理artifacts。
