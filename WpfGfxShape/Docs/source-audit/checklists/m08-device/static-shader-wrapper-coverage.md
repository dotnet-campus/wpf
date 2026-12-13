# M08 X06／X18／X32 着色器包装整组覆盖

<a id="shader-wrapper-static-closure"></a>

复用[包装与缓冲原账](index.md#shader-compiler-ownership-local)、[普通编译/诊断原证](methods-x06-x32-compile.md)和[设备 profile 原证](methods-device-shader-profile-resource.md#device-shader-review)，仅对账本地方法及条件，不调用编译器、不生成或读取输出。

| 原组 | 完整范围及差异 |
| --- | --- |
| X06 | 197 行，7 个缓冲体＋编译与诊断各 1＋2 个设备模板特化＝11。缓冲视图采用底层 `DWORD` 长度；COM 转发到底层，不当作包装寿命。诊断体的状态映射临时量不作为最终返回（返回原 `hResult`）；日志受 DBG/DEBUG/_DEBUG 是否定义控制。 |
| X18 | 74 行，仅 `data(void far*, int64_t)` 一个普通体；保存借用地址和长度。`macro` 为字段载体，抽象缓冲与四个主模板方法是声明，后端特化不计。 |
| X32 | 292 行，7＋2＋2＝11。`SIZE_T` 显式转换到 `int64_t`，日志另由 `TESTUSE_NOTRACETAG` 排除；映射临时量同样不是最终返回。profile、输出包装及错误诊断保持原后端差异，不由方法形似认定实际绑定。 |

三原组本地定义与预处理/pragma 支持覆盖，无未计尾部体；23 个既有键不重计。正式分母、有效工具链、编译结果、设备绑定和验收留原账；X 静态区别于正式门。
