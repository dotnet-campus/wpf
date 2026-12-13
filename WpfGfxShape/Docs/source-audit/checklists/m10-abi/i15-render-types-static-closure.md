# M10 I15 — render types 静态对账

[物理清单](../../inventory/m10-abi/files-002.md) · [原账](checklist-003.md#i15-task) · [权威账](index.md#i15-local) · [动态](../../reviews/m01-av/index.md#m10-i15-next)

## 手写定义与消费

唯一原键 `src/Microsoft.DotNet.Wpf/src/WpfGfx/include/wgx_render_types.h` 全文 :1–82。:18 单次包含；:20–25 是注释而非 D3D 前置声明；:27 `MIL_FORCE_DWORD=0x7fffffff`，不可与扁平顶点枚举的 `0xffffffff` 哨兵混同。:29 `MilRectL` 是 `RECT` 别名，不是独立结构定义；:65 `MilVertexFormat` 是 `DWORD`。:35–54 按 A/R/G/B 24/16/8/0 位移、逐通道掩码打包及反解；不负责饱和或预乘，原 `common/shared/pixelformatutils.cpp:603,674` 是打包／alpha 读取的实际使用点。`MilColorB` 来源回连 [I09](i09-core-schema-static-closure.md)，不在此重新定义。

:67 的纹理阶段宏用 UV1 左移形成累计位掩码再与 UV8 相交，不是每阶段独立单比特，也不校验入参；`core/hw/HwShaderBuilder.cpp:723–733` 保留两分支：没有可引用 UV1 才按 sampler 计算，否则直接 UV1。:73–76 `MILSPHandle` 是带范围注解的 `UINT`，合法文本上界 `0xfffffffe`，`0xffffffff` 为无效哨兵；注解不是运行时校验。[M08 H38](../m08-device/methods-h38-constant-color-source.md)记录常量色释放复用时只重置句柄。:78 唯一生成包含；反向可由 `include/wgx_render.h:24`、`core/resources/precomp.hpp:24`、`core/uce/precomp.hpp:32` 到达。全文件无函数体、构析、可执行内联或模板方法；表达式宏只按支持分类，在消费定义处保持原 owner。

## 生成子集与字段顺序

`codegen/mcg/xml/Resource.xml:4214–4231` 的 17 个 `NativeMilRenderTypes` 选择与 `include/Generated/wgx_render_types_generated.h:1–356` 的 8 个普通枚举／9 个结构同名对账。`codegen/mcg/generators/MilRenderTypesGenerated.cs:55–81` 分别筛选枚举和资源并格式化，:83–96 特别取得 `MilCompoundStyle`，在 `COMPOUND_PEN_IMPLEMENTED` 下输出第 9 个枚举（头 :349–356）。

- 头 :13–95：`MilUnit` 2–8；`MilLineShape` 0–5；`MilLineJoin` 0–3；`MilClipCombineMode` 仅 And=0；`MilPathsRelation` 0–4；`MilCompositingQuality` 0–5；`MilAntiAliasMode` 0/1；有条件的 `MilCompoundStyle` 0–3。`BEGIN/END_MILENUM` 的有效展开留正式门，不能用声明文本认证布局。
- :97–116：扁平顶点属性枚举的 XY/Z/XYZ 为 1/2/3，Normal/Diffuse/Specular 为 4/8/16；UV1–8 从 `0x100` 到 `0xff00`，含累计位。独立的全 1 哨兵不进正常格式集合。
- :124–170：`MilRectU` 四个 UINT（left/top/right/bottom）；`MilPointAndSize3F` 位置三 FLOAT 后接长度三 FLOAT；`MilIccProfile` 为 DWORD/PVOID/DWORD，不能忽略指针宽度。:178–264 ICC 头含 `phDateTime[3]`、`phAttributes[2]`、`CIEXYZ` 及 `phReserved[44]`，不是指针版 profile。
- :272–347：XYD 为 2F+浮点色，XYUV 为两个 2F，XYDUV 为 2F+浮点色+2F，XYZDUV2 为 3F+DWORD 色+两个 2F，XYZNDSUV4 为位置及法向六 FLOAT、两个浮点色、四个 2F。每个都带对应属性组合的匿名 `Format` 枚举，非额外实例字段。生成输出/F114、模板与其他生产者不重计，归 [M12](../../inventory/m12-generation/files-003.md)。

## 候选接入、未映射与处置

- 候选 `Code/WpfGfxShape/Core/GeneratedVisualTargetResources.cs:18–19` 是 Pack=1 的四个有符号 int，`Abi/DoubleBufferedBitmapExports.cs:96–112` 构造/读取；仅证明矩形字段语义接边，不外推嵌入对齐。`Core/Direct3D9SurfaceRenderTarget.cs:17–21` 普通抗锯齿值 0/1 对上；没有据此证明原宏哨兵也存在。
- `Core/Direct3D9BitmapColorSourceDeviceState.cs:20–37` 为 `uint` 枚举：正常位和累计 UV 值对上，未声明原全 1 哨兵。`Core/Direct3D9Device.cs:167–195` 的 XYZDUV2 给出对应字段序列，但 :243–262 的同族 UV4 使用两个 uint 色，不能直接与生成头的两个浮点色按布局互换。`Core/Direct3D9ExpandedVertexConverter.cs:373` 有分通道位操作，不证明整个颜色转换及 alpha 合同等价。
- 在 `WpfGfxShape/Code` 精确搜索其余原类型名及 `MILSP_INVALID_HANDLE`，未得到同名边：矩形 unsigned、3F 尺寸、两个 ICC、XYD/XYUV/XYDUV 及 Unit/LineShape/LineJoin/ClipCombineMode/PathsRelation/CompositingQuality/CompoundStyle 只作原生支持或条件输出；不能据此判缺实现。候选语义映射由消费 owner 后续按实际布局、字段及边界值补证，不增加 Confirmed/NotImplemented。

<a id="i15-disposition"></a>
NE01 本地定义与零方法分类、NE02 输入／输出与实际包含、NE03 原候选边及差集静态处置闭合。NE04 有效预处理、生成再现、pack/size/offset（尤其 ICC 指针及顶点色布局）仍 `NeedsEvidence`；NE05 两架构的矩形、颜色、纹理坐标／句柄和条件枚举实际消费仍 `NeedsEvidence`。后续需冻结输入、编译配置与双方身份，再分别取得布局与真实消费收据；本轮不执行。1 既有物理键、1 支持包，方法 +0／+0；四格 `NotRun`，`Stage3=GlobalLocked`，各正式门不勾。
