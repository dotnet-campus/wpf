# M08 H59 着色器构建器整组静态覆盖

<a id="h59-static-closure"></a>

[组原证](checklist-003.md#h59-task)及[末批逐键对账](index.md#h59-lighting-local)保留 17 个 H59a 普通键：组装生命周期、纹理与混合项、常量主色/Alpha、径向输入及照明。H59b 1–142 无手写体，`SetupPerPrimitiveAntiAliasingBlend` 是未定位配对的声明，不判缺实现；继承入口、字段和宏形参不另计。

**条件正文单列。** a1376–1427 `#if NEVER` 内的 `void CHwShaderPipelineBuilder::ReplacePiggybackedItem()` 取已记录的 AA 附带项，按 Alpha-only 分支选择对应的片段描述指针，将该项纹理坐标属性设为 `MILVFAttrNone`；所取常量色源未被修改，注释提到缓存不变，实际不重推缓存、不写新句柄。保持外层条件，不推定实际编入或运行。读至 a1432 无额外尾体。GetShaderParameterHandles 的类型数组为 DBG 形参支持，不复制成另一个入口。其他 DBG 断言及标签不作方法键。

两文件本地定义与条件支持闭合，17 个既有普通键不重计。有效宏、完整生产配置、候选和验收留证；不执行或审实际生成步骤，正式门不动。
