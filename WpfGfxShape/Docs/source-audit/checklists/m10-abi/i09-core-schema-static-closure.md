# I09 core schema：类型、生成、消费与静态收口

唯一 owner `M10-S2-I09` · [物理键](../../inventory/m10-abi/files-002.md#L35) · [队列 K1/K3/K4/K6](../../plans/m10-abi/queue-001.md#L54) · [原账](checklist-003.md#i09-task) · [权威账](index.md#i09-local) · [唯一动态](../../reviews/m01-av/index.md#m10-i09-next)。以下 `.w` 为 `WpfGfx/include/wgx_core_types.w:1–356`；WPF 路径相对 `src/Microsoft.DotNet.Wpf/src`，候选路径相对 `WpfGfxShape/Code/WpfGfxShape`。

<a id="i09-projection"></a>
## NE01：全文件与生成边（静态闭合）

- `:1–18` 为说明；`:19–237` 为 `CSHARP_ONLY`，含导入、命名空间、四条外部输入和 12 个直接结构（其中梯度停止点嵌于 `partial DUCE`），两构造器和三个显式 getter。`:238–354` 为 `CPP_ONLY`，含防重入、配置守卫、类型/宏/常量、六条外部输入；`:355–356` 无有效定义。没有共享块；外部文本不算 I09 本体。
- C# `:27–30` 引 I10 兼容文件、Generated 的 misc / command_types / resource_types。C++ `:270,329,338,342–344` 引 I16 SDK 版本头、Generated 的 misc / resource_types / command_types / commands / renderdata_commands。[M12 F108–F113、F115–F116](../../inventory/m12-generation/files-003.md#L25) 为这些 Generated 输入；[F121/F122](../../inventory/m12-generation/files-003.md#L38) 是整合快照，只回链，不重计定义。
- [I02](index.md#i02-local) 的 `include_header` 合同与 [I03](index.md#i03-local) 的 `GraphicsInclude.nativeproj:10–36` 解释历史 producer（中间 `.cs/.h` 与 intra 复制）；项目文本 `Inputs` 仅显式列 schema 和脚本，十条间接输入不在该表达式保证的增量边内。`Graphics.props:108–120` 是另一条边：`IntermediateOutputPath` 非空才在 `Build` 前安排复制，目标存在即跳过；未证明有效配置使用何副本。
- 原生 `include/std.h:371` 及 `core/{api,meta,resources,targets,uce}/precomp.hpp:67,22,25,21,31` 取同名头；托管 `PresentationCore.csproj:19,41` 显式采用 `Common/Graphics/wgx_core_types.cs`，非中间快照。以下仅核 I09 直接投影和必要接口，不宣告十个外部输入、M12 各全集或生产二进制等价。

<a id="i09-methods"></a>
## NE02：两个构造器与三个 getter（静态闭合）

| 物理定义键／完整签名（属性列 getter） | 静态路径、边界与对应 |
|---|---|
| `I09:45` `internal MilRectD(double left, double top, double right, double bottom)` | 原样保存四边，包含 NaN、反向及无穷；无归一化。两托管投影同体；原生快照只有四边字段，候选 `Core/GeneratedValueResources.cs:14` 是点和尺寸，不是该构造器的直接对应。 |
| `I09:55` `static internal MilRectD Empty { get; }` | 四边为零的值副本；表示零尺寸，不能等同 `Rect.Empty` 的哨兵。两托管投影同体；候选 `Abi/GeometryExports.cs:170–174` 的空输出按出口合同为无穷，不是同 getter。 |
| `I09:63` `static internal MilRectD NaN { get; }` | 四边均为 `Double.NaN`，每次返回值；`PresentationCore/System/Windows/Media/PathGeometry.cs:790` 有无效边界路径。两投影同体；候选查 `GeneratedValueResources.cs` 与 `GeometryExports.cs` 未见独立四 NaN getter。 |
| `I09:72` `internal Rect AsRect { get; }` | 仅在右≥左且下≥上时构造差值矩形，零宽高可达；反向及任一 NaN 比较失败返回 `Rect.Empty`。不另行验证无穷相减。原 `PathGeometry.cs:700,730`、`StreamGeometry.cs:177` 消费；候选几何出口区分四边与点尺寸但未证该托管投影等价。 |
| `I09:105` `internal D3DMATRIX(float m11, float m12, float m13, float m14, float m21, float m22, float m23, float m24, float m31, float m32, float m33, float m34, float m41, float m42, float m43, float m44)` | 顺序一对一写入 16 个显式槽；不转置、不筛数值。`MILUtilities.cs:17` 以它构造单位矩阵；两托管投影同体，原生类型由外部 D3D 合同提供，候选生产源码未定位同名构造器。 |

五项均为值类型局部操作，无借用、资源释放、锁、回调或 HRESULT；不把消费方行为算入定义。`processed/*.cs:895–1098` 与 `Common/*.cs:892–1095` 对 `.w:32–234` 的类型、字段偏移和五个方法体一致；Common 两处 `internal static` 对 `static internal` 仅修饰词顺序。未定位候选直接映射的项不判缺实现；正式验收看调用路径及产物合同。

<a id="i09-layout"></a>
## NE03：布局、分支与静态差集（静态闭合）

下表数字为 C# 源码偏移；末列的原生字段顺序与对应类型由 F122 复核，不能据此宣称实际 `sizeof`、`alignof` 或派生结构偏移。

| `.w` 直接类型范围 | 字段偏移与形状 | 原生边／使用 |
|---|---|---|
| `:32–40` `MIL_GRADIENTSTOP` | double Position 0／MilColorF Color 8，Pack 1 | F122 `:1334–1338`；托管 Linear/RadialGradientBrush 按 `sizeof` 发送，原生 `marshal_generated.cpp:5760,6005` 按 `sizeof(MilGradientStop)` 校验；候选 `GeneratedBrushResources.cs` 有相应命令长度字段，不作运行等价。 |
| `:42–100` `MilRectD/F` | 左上右下四槽，分别 0/8/16/24 与 0/4/8/12 | F122 `:1280–1286,1308–1314`；候选矩形字段名语义不同，几何出口显式区分四边与点尺寸。 |
| `:102–147` `D3DMATRIX` | 16 个 float，0 到 60 每 4 字节 | 无 `.w` CPP 定义；不要求快照添加 C# 构造器。 |
| `:149–169` `MIL_PATHGEOMETRY` / `MIL_PATHFIGURE` | 几何 Size/Flags/Bounds/FigureCount/ForcePacking 0/4/8/40/44；图元 BackSize/Flags/Count/Size/StartPoint/OffsetToLastSegment/ForcePacking 0/4/8/12/16/32/36 | F122 `:1346–1375`，Flags 是 DWORD、点为两个 double 的 MilPoint2D；托管 `ByteStreamGeometryContext.cs:27–35,312–318` 写，原生 `pathgeometry.cpp:176–196` 读。 |
| `:172–211` 基段、直线、三次、二次 | 公共 Type/Flags/BackSize 0/4/8；后三组有 ForcePacking 12、点从 16 每隔 16 字节（1/3/2 点） | F122 `:1382–1439` 以继承展开；Type 为原生 enum、Flags 为 DWORD。 |
| `:213–234` 弧、多点 | 公共前三槽相同；弧 LargeArc/Point/Size/XRotation/Sweep/ForcePacking 12/16/32/48/56/60；多点 Count 12，后接点序列，不在 struct 内 | F122 `:1446–1470`；候选 `GeneratedGeometryResources.cs:371–450` 明示 48/40/12 字节三头及段 32/64/48/64、变长 16+16×Count，并校验前后尺寸、类型与图元计数。仅对照字段和读边，不替代原生布局或有效负载行为验收。 |

- CPP 本体与 F122 `:8–100,3370–3374`：守卫内原生 `D3DCOLORVALUE` 四 FLOAT，已有 `D3DCOLORVALUE_DEFINED` 则不重复定义；`MilColorF` 别名不混 `UINT32 MilColorB`。`MAX_LENGTH_TASK_NAME=64`、`WINVER<0x0600` 的 `TITLEBARINFOEX` 后备（DWORD size、RECT bar、DWORD 状态数组及 RECT 数组）、`MILTYPES_DEFINED` 标记均可配对。`MilEmptyPointAndSizeD` 为 `{0,0,-1,-1}`，不是 C# `MilRectD.Empty`；原生 `lineargradient.cpp:130` 和 `drawingcontext.cpp:1083,1114` 有消费。
- `.w:272,287–300` 与 F122 `:45,60–73`：`HMIL_OBJECT/RESOURCE/CHANNEL` 是 UINT32；`MIL_CHANNEL/HMIL_CONNECTION` 是占位结构指针，`HMIL_PLAYER` 是 `void*`，其余三种为 manager／command transport／cross-thread transport 指针。x86/x64 的指针宽度不同，固定槽不随之扩大；[I01](index.md#i01-local)、M02 通道/资源只回链。宏仅声明类型，不记方法。
- `.w:306–329,336–348` 的 kernel 分支仅在未提供时定义两套 enum 开/闭/引用宏，misc 自带分段守卫；协议 pack 1 覆盖 resource types 及仅非 kernel 的三组命令，随后恢复。F122 `:80–107,1220,1681,1687,1799,3368–3370` 保有这些隔离层；不能把协议 pack 1 套到其前的几何派生结构。`Generated/wgx_misc.h:1240–1370` 使用 typedef 形态，F122 同族呈具名 struct／继承；不声明 Generated 与历史整合头逐字同源。C# 直接定义均在两份托管投影有对应，无多余直接定义；枚举、版本与协议体来自外部输入并按各 owner 处理，不把额外展开文本视作 I09 漏项。未发现 I09 原定义在三个输出边内还有未处置的静态差集。

<a id="i09-disposition"></a>
## 静态父项与正式待证

- [x] I09 静态父项：NE01–NE03 闭合；一物理键、一个支持包、五条方法签名，对账完成。不为快照、类型、字段、宏、消费或转引另造方法键。
- [ ] NE04（`NeedsEvidence`）：获授权后核有效输入、间接依赖变化后的生成/增量行为、已存在中间件的选取、有效预处理与 x86/x64 `sizeof`／偏移／对齐；不由源码字段顺序宣布 ABI 通过。
- [ ] NE05（`NeedsEvidence`）：获授权后核生产路径中原/候选真实绑定及梯度、矩阵、序列化图形与边界哨兵消费；候选局部对应和缺少同名成员不作 Confirmed/NotImplemented。

四格 `NotRun`，`Stage3=GlobalLocked`；I09、I 域、M10 与全局正式门不勾，待证保留在本 owner。
