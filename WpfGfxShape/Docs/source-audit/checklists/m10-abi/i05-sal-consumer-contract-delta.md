# M10 I05：SAL 只读结果、计数与分析回退

[原簇](module-issue-reconciliation-i01-i05.md#i02-i05-issues)的 P01–P03 同责合批。复用[P01 条件与只读](i05-p01-string-readonly-annotations.md)、[P02 计数](i05-p02-pointer-count-annotations.md)、[P03 空替换](i05-p03-string-fallback.md)，不重计宏或消费者定义。路径相对 WpfGfx。

- **基础宏与选支。** `include/wgx_render.h:22–26` 先纳 `spec_string.h`，后纳 WIC/渲染/效果头；`Graphics.props:14–39` 提供图形 Include 候选。`spec_string.h:10–19` 自述补充 SpecStrings，并未直接导入基础头；在 `src` 未定位 `specstrings.h` 或 `__elem_readableTo`/`__byte_readableTo` 的本地定义。`eng` 未检出强制 `_PREFAST_` 的配置字面；原生 `DBG` 或配置名不是它。fxjit 的 `salextra.h:12–17` 是另一局部补充且使用 `MIDL_PASS`，不是 I05 的 `__midl` 条件或基础宏提供证据。
- **可空与只读消费。** `renderdata.h:85–96` 同一帧指针在 Begin 是 `inopt`、End 是 `outopt`，注解变更的是解引用前/后可空，不是外层槽可空；`HwBitmapColorSource.h:395–397` 的源链引用同样是输入时可空。`api_mesh3d.h:100–115` 的位置/法线借出成员指针和 `cbSize`，用 `_bcount`，不把数量当 vector 个数；`Display.h:266–289` 的 bounds 单项及 `guidelinecollection.h:223–233` 的 xcount 是另两种声明。只读语义仍依 C++ `const` 和实际拥有者；注解不赠送引用、不延寿。
- **两层计数与回退。** `scanner.h:524–528` 的首尾点引用用 `(1,1)`；`marshal_generated.cpp:19–25,59–65` 的输入内层 `cbRawArray` 是字节，输出内层 `cResources` 是元素，外层各 1。保留 P02 所指 `plength`/`_ecount` 与内部 byte 宏的文字差，不以用途反推修正展开；活动分支两个 inout 空宏与 fallback 同为空，其余活动注解到 fallback 消去，独立于指针实际访问。

**裁决：** 1 簇的限定仓内前置与直接消费余差已处置。有效 VC/SDK/SAL 定义、各消费者选支和预处理文本属产物证据；实际分析效果、内存范围与寿命仍待证，不以空替换证明安全。不增方法、不勾正式门，四格 `NotRun`；调度见[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。