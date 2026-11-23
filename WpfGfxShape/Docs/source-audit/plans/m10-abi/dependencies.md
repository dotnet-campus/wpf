# M10 风险、依赖及证据门

[索引](index.md) · [候选键](mapping.md) · [队列](queue-001.md)
以下仅为待核合同/风险，不是缺陷或等价结论。
全部NeedsEvidence / NotReviewed / GateClosed，类型/方法Unknown / MethodInventoryIncomplete，x86/x64=NotRun。

| 风险键 | 影响 | 正式小批前置与证据 |
|---|---|---|
| P | 项目/资源/PCH/导出配置、架构宏、DLL命名 | 先A13/D02/D06/D07/C06/C11/I03配置；只读导入、项目项、条件、.def及producer-consumer；不执行项目/脚本 |
| O | COM身份、引用计数、factory、对象所有权 | 先P与M11基础类型/分配/锁；完整IID/vtable顺序、构析、失败out参数、跨边界异常与释放配对 |
| L | ABI布局、pack、enum/BOOL、位宽/符号/对齐、调用约定 | x86/x64分别建签名/字段偏移/长度/指针/返回值矩阵；声明/定义/导入/候选四端一致性仍待核 |
| R | brush/render state/shader/light/mesh对象及跨后端状态 | 先O/L及M03/M04/M06/M08/M09合同；按操作族补输入输出、退化、失效、错误和寿命 |
| X | exports、loader初始化/卸载、线程/重入与回调 | 先P/O/L及M02/M11调度锁；.def与实际定义、NativeAOT出口、加载锁内动作、部分初始化回滚分别取证 |
| C | control共享内存/映射、安全权限、进程寿命及debug适用性 | 先P/L/X和M11系统调用；四导出、托管前端与control结构布局/跨进程寿命，不能因Debug名称排除 |
| G | schema→生成器→输出→消费者、版本/错误码/GUID | 先I03项目静态合同与M12输出/生成源引用；核顺序、常量、兼容定义及适用配置，禁止生成或改输出 |

## 唯一owner及跨模块合同

| owner | M10保留的边界，非重复方法分母 |
|---|---|
| M01 av | .def媒体/事件及include AV schema引用；原av定义仍留M01，known list不重计 |
| M02 uce | composition/channel及geometry_api/apifunc实现；M10仅导出/导入/项目引用合同 |
| M03 resources | brush、位图、3D资源及状态消费者；本地api文件仍归M10 |
| M04 geometry / M05 raster | 数学/几何/像素软件算法；只链接原owner和ABI边界 |
| M06 effects / M07 text | shader/effect/glyph合同与导出依赖，不搬移其原方法 |
| M08 device / M09 targets | 设备、目标、失效与中间目标；ABI中拥有/借用/销毁合同需双向追踪 |
| M11 foundation | core/common、regkeys、DynamicCall、shared等基础类型/锁/错误/系统调用；唯一下一阶段一模块 |
| M12 generation | include/Generated11文件及processed5文件物理归M12；codegen/tools源另由M12枚举。M10的gencode.pl及.w保留物理owner，仅跨链producer-consumer |
| M13 support | 原根/core/common直属构建及全根对账；这里common直属不包含core/common子树，后者为M11 |
| ExternalReference | Windows/COM/WIC、PresentationCore托管调用者、SDK及NativeAOT工具链；不复制入本根分母，版本/条件/调用者待核 |

## 支持文件与未知项

- 70 M10物理行全部唯一归组；额外16 M12排除行独立登记，不算M10组或第二份文件。
- B7配置、D2资源、E2导出表、T1生成器、S2 schema及NE56均保留；分类不是已审零方法或手写确认。
- 生成输出仅按物理子树划给M12，不因Generated名字扩散排除；其他文件的Generated/ThirdParty/Handwritten身份Unknown，须文件头/许可证/项目证据。
- h/cpp、h/inl、cs/h不机械作方法对等；自由函数、构析、运算符、模板、宏生成、内联及条件变体须按实际定义唯一methodId。
- spec_string.h来源和适用性未核，不擅自认定外部SDK或第三方而排除。
- revision/hash、dirty、官方二进制对应、SDK/runtime/GPU身份Unknown；配置和文本入口不能当已冻结或运行验证。

全部模块阶段一及M13根对账前，第二阶段GateClosed；之后每批先建完整方法分母，再一类或1–5方法，复杂方法单独，大类续拆。
第三阶段修复另派；ARM64范围NA非Passed；finding=NoneRecorded不是无缺陷。
本轮无子委派、终端、脚本、构建、测试、发布、运行、源码修改或artifacts整理。
