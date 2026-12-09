# M05 Q43：scanop 聚合头

[组门](checklist-002.md#L102) · [类进度](class-progress.md)。F073=`common/scanop/scanop.h:1–17` 全读；四格 NotRun，Stage3GlobalLocked。

<a id="q43-closeout"></a>
F073:6–15 固定顺序纳入 `colorutils`/`scanoperation`、位图基类/系统位图、`halftone`、管线/构建器、`srgb`、写保护、包装器；对应代码保留原物理文件/组。不含类型体、方法体、声明新增、配置分支或独立编译项。直接消费者 F072:15；另在 `core/sw/swlib/precomp.hpp:42`、`core/dll/precomp.hpp:12`、`core/targets/BaseSurfRT.cpp:466` 等找到跨模块包含边。项目头的可见性不证明最终构建或导出，也不能要求托管有同形聚合头；仍待核每个消费配置及实际 ABI。**0 定义、0 类、1 支持片。** 不勾正式门。
