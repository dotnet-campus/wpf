# M06 P-shader：创建、发布、引用与释放整责

<a id="p-shader-lifetime"></a>

[原组](checklist-004.md#p-shader-task) · [原队列](../../plans/m06-effects/queue-002.md#L39) · [F062](../../inventory/m06-effects/files-002.md#L34)／[F124](../../inventory/m06-effects/files-003.md#L47)。F062 的前置声明和 F124 的项目归属分别回链 [P-pch/P-build](checklist-004.md#p-pch-task)。F124 的两个局部变量载体（33–58）不属于发布接口；引用计数、译码对象、纹理变量和函数指针在 F062:99–102 各有独立字段。此处只闭合静态对象职责，不把代码产生、执行或指令实现算入。

| 定义键 | 签名与定义位置 | 本地静态合同 |
|---|---|---|
| F062:M001 | `GenerateColorsEffect* CPixelShaderCompiler::GetGenerateColorsFunction()` · F062:49–52 | 原样返回 `m_pfn`；无 AddRef、不移交释放责任、不另作成功检查。 |
| F124:M002 | `HRESULT CPixelShaderCompiler::Create(__in void* pCode, __in unsigned uByteCodeSize, __out CPixelShaderCompiler** ppPixelShaderCompiler)` · F124:105–127；F062:40–44 声明 `PS_HRESULT` | 分配、初始化成功才写输出，并把局部指针清空；失败走清理，不承诺清调用者输出，亦不释放输入。返回类型拼写按物理文件记录，不据此断言 ABI。 |
| F124:M003 | `CPixelShaderCompiler::CPixelShaderCompiler()` · 137–143；F062:55 | 三指针为空，初始计数 1。 |
| F124:M004 | `CPixelShaderCompiler::~CPixelShaderCompiler()` · 153–162；F062:56 | 删除译码对象，数组删除纹理变量，非空函数指针交 [F133 平台 `CodeFree`](l-platform-review.md#l-platform-review)；各释放机制不互换。 |
| F124:M005 | `HRESULT CPixelShaderCompiler::Init(__in void* pCode, __in unsigned uByteCodeSize)` · 173–190；F062:58–61 声明 `PS_HRESULT` | 以零 flags 构造 `RDPSTrans`，检查译码状态后才进入编译；失败向 `Create` 返回，由未发布对象负责清理。这里只核调用与责任，不重审 P-trans。 |
| F124:M006 | `UINT32 CPixelShaderCompiler::Release()` · 200–209；F062:47 声明 `unsigned` | 先减计数，零时删除自身；返回删除前存在局部变量的结果，不在删除后读取对象。 |
| F124:M007 | `UINT32 CPixelShaderCompiler::AddRef()` · 219–223；F062:46 声明 `unsigned` | 递增并返回计数；两计数方法没有可见原子操作，不据此推断线程模型或 COM 身份。 |

## 边界消费与总差集

- `core/resources/PixelShader.cpp:283–340` 的 `GetSwPixelShader` 缓存对象、交付时调用 `AddRef`；输入空则走直通，非内存类创建失败可通知并回退。缓存属于调用侧，不计为 `Create` 的内部行为。`core/sw/swlib/brushspan.cpp:1673–1693` 在 `PreparePass` 成功后取得弱函数指针；仅核该边，跨调用所有权与寿命仍待证。
- `F124:2173–2182、2392–2414` 仅为 `Compile` 输入/输出和收尾证据：从翻译结果借用记录，成功发布函数字段所需结果，若进入会话则退出；未核方法内部，不计 Reviewed。F124:M001 `OutputBreakpointTrace(const void* pCode)`（68–94）是 `DBG` 下的独立诊断；本责任不重计该诊断和 `HEX`／`JIT_TRACE` 宏。
- 物理定义定位：F062 1 项；F124 16 项（含上述条件诊断）。本次结转 7 个本地 Reviewed；余 10 个定义仅定位：F124:M001 诊断；M008–M010 `LoadTextureVariables`（234–235）、`ComputeEval`（276–277）、`LoadShaderConstants`（322–323）；M011–M012 两个自由函数 `SampleTexture`（347）、`ConditionalMultiply`（592）；M013–M016 `CompileInstruction`（614–615）、`PreloadConstant`（1160–1161）、`CompileDependentInstruction`（1428–1429）、`Compile`（2172–2173）。声明/定义配对不增长分母，未核部分不填正式计数。共享 C3 入口差异回链 [P-trans](p-trans-review.md#p-trans-review)；候选程序发布、状态、引用替代机制与消费证据尚须直连。正式门、四格 NotRun、Stage3GlobalLocked 不变。
