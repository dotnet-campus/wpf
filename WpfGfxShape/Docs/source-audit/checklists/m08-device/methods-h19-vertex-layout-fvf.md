# M08 H19：三种普通图元顶点布局与 FVF 接缝

<a id="h19-vertex-layout-fvf-review"></a>

[H19 组框](checklist-001.md#h19-vertex-layout-fvf) · [权威账](index.md#h19-vertex-layout-fvf-local) · [文件键](../../inventory/m08-device/files-001.md#L34) · [P／C5 原队列](../../plans/m08-device/queue-001.md#L22)

**交付边界。** 原生路径均相对 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/`。实读 `d3dvertex.h:1–328` 定位边界；本包只审 H04 所用的 DUV2、DUV6、XYZNDSUV4 及其直接接缝。`:276–328` 为独立的 DUV8，原组保留，不评审、不计入；前文历史说明也不是现行配置或 ABI 证据。三类的轻量内联定义按类型和行为族一次交付，不展开下游提交。

## 字段、格式与支持（不计方法）

| 类型／原生行 | 声明的存储顺序（重叠视图不另占一组字段） | FVF 声明 |
|---|---|---|
| `CD3DVertexXYZDUV2` 105–123 | XYZ（与 `ptPt` 的 XY 视图重叠）、`DWORD Diffuse`、`ptTx[2]`（与两对命名 UV 重叠）；注释标 32 字节。 | `D3DFVF_XYZ \| D3DFVF_DIFFUSE \| D3DFVF_TEX2` |
| `CD3DVertexXYZDUV6` 220–242 | 同样的 XYZ／XY 和漫反射色，后接 `ptTx[6]`／六对命名 UV；注释标 64 字节。 | `D3DFVF_XYZ \| D3DFVF_DIFFUSE \| D3DFVF_TEX6` |
| `CD3DVertexXYZNDSUV4` 169–196 | XYZ／XY，`Nx, Ny, Nz` 与 `D3DVECTOR Normal` 重叠，再接 `DWORD Diffuse`、`DWORD Specular` 和 `ptTx[4]`／四对命名 UV；注释标 64 字节。 | `D3DFVF_XYZ \| D3DFVF_NORMAL \| D3DFVF_DIFFUSE \| D3DFVF_SPECULAR \| D3DFVF_TEX4` |

`TEX2/6/4` 对应声明的坐标组数，源码未另设每组坐标维数位；`ptPt` 不是独立顶点位置也不覆盖 Z。`:90–96` 的 `NUM_OF_VERTEX_TEXTURE_COORDS(VertexType)` 用 `ARRAYSIZE` 取 `ptTx` 数组元素数，非运行时读取也非从 FVF 解码；H75 `HwVertexBuffer.h:892` 仅为消费定位。`hw.h:33–34` 先纳入顶点头再纳入几何头。以上只证源声明，不证 SDK 常量值、实测大小／偏移或生产打包。

## DUV2（7 个普通显式定义）

| 已审签名（类内定义） | H19 行 | 合同 |
|---|---:|---|
| [x] `const MilPoint2F &UV0() const` | 125 | 借出 `ptTx[0]` 的 const 引用。 |
| [x] `const MilPoint2F &UV1() const` | 126 | 同上，索引 1。 |
| [x] `void UV0(const MilPoint2F &ptUV)` | 128 | 仅赋 `ptTx[0]`。 |
| [x] `void UV1(const MilPoint2F &ptUV)` | 129 | 仅赋 `ptTx[1]`。 |
| [x] `void SetXYUV0(float newX, float newY, float newU0, float newV0)` | 131–139 | 写 XY、Z=`0.5f`、Diffuse=`0xff000000` 和 UV0；不动 UV1。 |
| [x] `void SetXYUV1(float newX, float newY, float newU0, float newV0, float newU1, float newV1)` | 141–151 | 同一深度与默认颜色，写 UV0 和 UV1。 |
| [x] `void SetXYDUV0(float newX, float newY, D3DCOLOR newDiffuse, float newU0, float newV0)` | 153–161 | 与 `SetXYUV0` 的写入范围相同，颜色改取实参；不动 UV1。 |

## DUV6（13 个普通显式定义）

| 已审签名（类内定义） | H19 行 | 合同 |
|---|---:|---|
| [x] `const MilPoint2F &UV0() const` | 244 | 借出 `ptTx[0]` 的 const 引用。 |
| [x] `const MilPoint2F &UV1() const` | 245 | 同上，索引 1。 |
| [x] `const MilPoint2F &UV2() const` | 246 | 同上，索引 2。 |
| [x] `const MilPoint2F &UV3() const` | 247 | 同上，索引 3。 |
| [x] `const MilPoint2F &UV4() const` | 248 | 同上，索引 4。 |
| [x] `const MilPoint2F &UV5() const` | 249 | 同上，索引 5。 |
| [x] `void UV0(const MilPoint2F &ptUV)` | 251 | 仅赋 `ptTx[0]`。 |
| [x] `void UV1(const MilPoint2F &ptUV)` | 252 | 仅赋 `ptTx[1]`。 |
| [x] `void UV2(const MilPoint2F &ptUV)` | 253 | 仅赋 `ptTx[2]`。 |
| [x] `void UV3(const MilPoint2F &ptUV)` | 254 | 仅赋 `ptTx[3]`。 |
| [x] `void UV4(const MilPoint2F &ptUV)` | 255 | 仅赋 `ptTx[4]`。 |
| [x] `void UV5(const MilPoint2F &ptUV)` | 256 | 仅赋 `ptTx[5]`。 |
| [x] `void SetXYUV2(float newX, float newY, float newU0, float newV0, float newU1, float newV1, float newU2, float newV2)` | 259–272 | 写 XY、Z=`0.5f`、Diffuse=`0xff000000` 与 UV0–2；不动 UV3–5，不缩减 FVF。 |

## XYZNDSUV4（12 个普通显式定义）

| 已审签名（类内定义） | H19 行 | 合同 |
|---|---:|---|
| [x] `const D3DVECTOR &GetNormal() const` | 198 | 借出 `Normal` 的 const 引用。 |
| [x] `void SetNormal(const D3DVECTOR &_Normal)` | 199 | 仅复制法线表示，不归一化。 |
| [x] `const DWORD &GetSpecular() const` | 200 | 借出 `Specular` 的 const 引用。 |
| [x] `void SetSpecular(const DWORD &_Specular)` | 201 | 仅复制镜面色，不转换颜色。 |
| [x] `const MilPoint2F &UV0() const` | 204 | 借出 `ptTx[0]` 的 const 引用。 |
| [x] `const MilPoint2F &UV1() const` | 205 | 同上，索引 1。 |
| [x] `const MilPoint2F &UV2() const` | 206 | 同上，索引 2。 |
| [x] `const MilPoint2F &UV3() const` | 207 | 同上，索引 3。 |
| [x] `void UV0(const MilPoint2F &ptUV)` | 209 | 仅赋 `ptTx[0]`。 |
| [x] `void UV1(const MilPoint2F &ptUV)` | 210 | 仅赋 `ptTx[1]`。 |
| [x] `void UV2(const MilPoint2F &ptUV)` | 211 | 仅赋 `ptTx[2]`。 |
| [x] `void UV3(const MilPoint2F &ptUV)` | 212 | 仅赋 `ptTx[3]`。 |

## 直接消费、待证与去重

- [H04](methods-h04-primitive-vertex-buffer.md#h04-primitive-vertex-buffer-review) 的对应包装（H04b:111–121、140–150、167–177）分别使用三种类型的 `sizeof` 和类型化写区；清计数不等于重写顶点。H02b `d3ddevice.h:617–640` 三个 `StartPrimitive` 分别清对应缓冲并写出地址，再返回 `SetFVF` 对应 `Format` 的结果。DUV2 先写出地址再清，其余两种先清再写；FVF 失败在这层不撤销已写出地址或已清计数。只记录接缝，不重开 H04 或 [H02 提交](checklist-001.md#h02-b39)。
- DUV2 另有直接格式边：H02a `d3ddevice.cpp:6605–6633` 创建四顶点容量时用同一 `Format`，显式 `SetFVF` 复用它，流步长取同类型 `sizeof`；局部四次 `SetXYUV0` 不写 UV1。H75 `HwVertexBuffer.h:315–320` 转发 `TVertex::Format`，H02b `d3ddevice.h:647–650` 可见 DUV2 类型化缓冲入口。两者只作静态接缝，不推断未写槽的最终读取、生产实例或提交结果。
- 候选 `WpfGfxShape/Code/WpfGfxShape/Core/Direct3D9Device.cs:167–216,243–262,3405–3427` 有三种 `Sequential` 只读标量表示及相同类别的 FVF 组合；DUV2 的带 UV0 构造明确将 UV1 置零且深度来自实参，与原生 `SetXYUV0` 的局部更新及固定深度不是同一操作。候选集合不提供原生联合视图的证明，也不作等价结论。
- **E1/E2 待证（未运行）：** 有效 SDK／配置与打包，x86/x64 原生和托管大小／偏移、实际 FVF 值、步长、生产调用选路，以及复用时未写槽是否由调用者初始化或被消费、设置 FVF 的失败传播。保留 [G→L→A](../../plans/m08-device/dependencies.md#每组通用风险前置键)；静态候选定位不解除 `NeedsEvidence`。
- **口径：** 仅三类 7＋13＋12＝**32** 个 H19 普通显式内联定义；三类范围内余键为零。按 H19 签名起行和类型区分，引用借用不算复制；SAL、内联标记、宏、布局、枚举、隐式成员、外部消费者及候选不另计。DUV8 未展开，正式分母仍 `Unknown / MethodInventoryIncomplete`，H19 仍 `PendingExpansion`；物理账、`Confirmed`／`NotImplemented` 净增 0，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。
