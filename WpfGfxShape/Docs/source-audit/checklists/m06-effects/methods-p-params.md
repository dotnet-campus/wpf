# M06-S2-P-params · F057 正常参数合同

<a id="p-params-contract"></a>

**先区分 E-list。** `include/wgx_effect_types.h:24–45` 定义 E-list 所用的 `EffectParams` 空基类及 `AlphaScaleParams`（`scale`）、`AlphaMaskParams`（`matTransform`，配一个位图资源）；见 [E-list](methods-e-list.md)。[F057](../../inventory/m06-effects/files-002.md#L29) `core/fxjit/Public/effectparams.h:1–158` 定义的是软件像素着色器状态和跨度调用参数；未见继承、类型别名或直接参数传递关系。只审 F057；其他文件仅取调用合同截面，不转移归属。

## 声明与布局

| F057 行 | 类型／支持项 | 按声明顺序的字段及正常含义 |
| --- | --- | --- |
| 13–19、28–34 | `#pragma once`、两个容量宏、`CSamplerState` | 16 个采样槽、32 个常量寄存器；单槽为 `unsigned*` 源像素、`unsigned` 宽、高、双线性标志（不是 `bool`）。 |
| 43–137 | `CPixelShaderState` | `m_samplers[16]` → `m_rgOffsetUV[4]` → `m_rgDeltaUVDownRight[4]` → `m_rgShaderConstants[32][4]`（每寄存器四个 `float`）→ 私有 `unsigned m_uWhite`。 |
| 143–154 | `GenerateColorsEffectParams`、函数类型 `GenerateColorsEffect` | 状态指针 → `int nX/nY/nCount` → `unsigned* pPargbBuffer`。`void (__stdcall GenerateColorsEffect)(__in GenerateColorsEffectParams *pParams)`，一个参数块指针、无返回值；typedef 不是函数定义。 |

布局仅为静态推算：若 `int`、`unsigned`、`float` 均为 4 字节、成员按声明顺序放置、指针为 4/8 字节并自然对齐且无 pack 覆盖，三结构的 `sizeof`（x86 / x64）分别为 `16 / 24`、`804 / 936`、`20 / 32` 字节。按上表字段顺序，偏移分别为：采样槽 `0/4/8/12` 和 `0/8/12/16`；着色器状态 `0/256/272/288/800` 和 `0/384/400/416/928`；跨度块 `0/4/8/12/16` 和 `0/8/12/16/24`。这些数值不是实测 ABI；F057 没有本地 pack 指示或按架构拆开的声明。

## 本地定义（有限 Reviewed）

- [x] `CPixelShaderState::CPixelShaderState()` · 稳定键 `F057:49`，定义 49–93；本组库存未列既有 methodId，无条件分支版本。16 个默认槽指向构造对象自身的 `m_uWhite=0xffffffff`，均为 1×1、最近邻；四个 UV 偏移分量为零，增量为 `(0, 1/1000, 1/1000, 0)`，供调用者覆盖；32×4 常量全零。构造只初始化成员，无返回状态、资源获取或回调；不以此推定复制后的指针绑定。全头仅此一个显式可执行定义；容量宏、另外两个结构、函数类型均为支持项，无本地自由函数、运算符、模板或其他可执行宏／内联体；隐式特殊成员不另计显式键。

## 正常生产与消费截面

- `core/sw/swlib/brushspan.cpp:1660–1662,1674–1693,1705–1722`：`Initialize` 初始化成员状态，经 `PreparePass` 成功后取颜色回调；清理先清回调再释放编译器引用。`GenerateColors` 在回调已就绪的合同下，把状态、跨度起点 `(nX,nY)`、像素数 `nCount`、可写目标按字段装入局部参数块，同步传地址；参数块只用于本次调用，不转交所有权。
- `core/resources/ShaderEffect.cpp:1041–1051,1070–1106,1154–1186`：生产者逐寄存器写四值；采样槽写入源、宽高和标志（显式双线性为 1，其余为 0），位图路径由 `SamplerData` 持有读锁覆盖软件着色期间。实际生产者写 UV 偏移 `[0],[1]`、按右移和下移两组基向量写增量四分量；`core/fxjit/PixelShader/pshader.cpp:292–306` 读取同一槽位，即 `u=offset[0]+x*delta[0]+y*delta[2]`，`v=offset[1]+x*delta[1]+y*delta[3]`。F057:102–120 的偏移示例和方向措辞不可代替该读写合同。
- 消费端只核源码字段绑定：`pshader.cpp:247–254,2220–2228` 通过声明成员取得采样槽与跨度参数；`core/fxjit/PixelShader/shaderreg.cpp:75–85` 取得四分量常量行。不延伸到其他组的实现或机器码。

<a id="p-params-ne"></a>

**验收待证：** `P-PARAMS-NE01` 保留有效配置下的 pack、大小/对齐/偏移、调用约定与实际绑定，声明和静态推算均不足以验收。`P-PARAMS-NE02`：在 `WpfGfxShape` 子树按 `CPixelShaderState`、`GenerateColorsEffectParams`、`GeneratedSoftwareShaderSampler` 定位，实读 `Core/GeneratedSoftwareShaderEffect.cs:22–42,72–119` 和 `Core/GeneratedSoftwareShaderSampler.cs:7–51`；可对照 16 个默认白采样槽、32 个四分量常量、宽高和过滤标志，但候选用托管数组、归一化坐标和逐像素调用，不是已证的同布局跨度回调。待用相同的正常跨度、非单位 UV 变换、常量与过滤模式核对输出及资源有效期；不据名称或局部相似性确认等价或缺实现。见[模块现行账](index.md#p-params-local)与[唯一续接](../../reviews/m01-av/index.md#stage2-evidence-blocker)。
