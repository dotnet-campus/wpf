# M07 A-build：有效配置和链接记录缺件

<a id="a-build-effective-blocker"></a>

[原组](checklist-001.md#a-build-task) · [项目声明](a-build-reference-reconciliation.md#a-build-reconciliation) · [模块门差集](module-local-reconciliation.md#m07-local-reconciliation)。有限查证：在 `WpfGfxShape/Docs` 按 `glyph\.binlog|glyph\.lib|glyph\.vcxproj.*(evaluat|binlog|求值|链接)|Link\.command\.1\.tlog` 检索，只见已有的项目引用/导入声明；在可见工作区按名称分别查 `.binlog`、`glyph.lib` 无匹配。未定位同源有效记录；不声明工作区外或其他命名位置不存在，不重复扫描。

**缺件与唯一责任：M07／A-build。** 请提供同一源码版本、构建入口、目标配置/平台及工具链的既有可读记录：（1）glyph 与 wpfgfx 的实际属性、导入、编译项和项目引用求值，含继承/覆盖后的 `WpfCppProps`、平台、宏与 PCH 元数据；（2）能关联同一次配置的 glyph 生产输出及 wpfgfx 实际链接输入/引用记录（例如既有日志的可读摘录及来源标识）。只有项目文件、未关联的库文件或历史运行状态均不能替代。恢复时先校验记录同源，再将可证明的 PCH/ABI/条件事实回连原 owner；本次不生成记录、不冒充通过。

本地定义/支持覆盖不回退，方法计数净增 0。有效配置、产物与正式验收仍待证，四格 NotRun，Stage3GlobalLocked。此缺件不占用不依赖它的静态审查续接。
