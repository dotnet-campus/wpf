# M04 文件级候选入口与证据边界

[计划](index.md) · [队列](queue-001.md)。P=`WpfGfxShape/Code/WpfGfxShape/`，表内候选路径相对此根。
所有组mapping=NeedsEvidence，路径存在不等于方法CandidateMapped、SourceLocated、等价或缺实现。
文件级合同假设置信度低至中；候选架构可多对多，原方法分母始终按原物理定义唯一归属。

| 键 | 已定位实际候选文件入口 | 缺证据、影响、下一动作 |
|---|---|---|
| C0 支持/数值 | 项目枚举定位`Abi/GeometryUtility.cs`，文本定位类型第6行；`Abi/GeometryExports.cs`第8行 | BaseTypes/精确与区间算术/支持头/项目/算法说明无直接对应证明；从实际几何调用者追数值表示、配置和使用方，不据未搜到同名断言NotImplemented |
| C1 曲线/路径 | 项目枚举及类型文本定位`Core/SoftwareAnimationPath.cs`、`Core/SoftwareArcConverter.cs`、`Core/SoftwareBezierFlattener.cs`均第3行；项目还定位`Core/SoftwareFillBezier.cs` | 原bezier/BezierD/路径/展平的容差、长度、切向与退化合同未映射；第二阶段追各原定义及候选调用/共享工具，文档公式仅支持证据 |
| C2 形状/数据/sink | `Abi/NativeShapeReader.cs`类型第5行、`Abi/NativeGeneratedPath.cs`第10行；`Core/FrozenGeometry.cs`第3行；`Core/GeneratedGeometryResources.cs`第169/297行；项目定位`Core/GeneratedPrimitiveGeometry.cs` | 原figure/builder/sink/紧凑形状与托管表示非一一对应；需布局、枚举、闭合、所有权、失败输出及全部partial/消费者证据；资源包装不代替算法 |
| C3 笔/描边 | `Abi/NativePlainPen.cs`第8行、`Abi/NativeStrokeReader.cs`第6行；`Core/SoftwareStrokeContours.cs`第5行、`Core/SoftwareStrokeDashes.cs`及`Core/SoftwareStrokeWidening.cs`第3行；项目另定位`Core/SoftwareCurvedStrokeContours.cs`、`Core/SoftwareGroupStrokeContours.cs`、`Core/GeneratedNativeStroke.cs`、`Core/GeneratedStrokeGeometry.cs`、`Abi/NativeWidenedShape.cs` | 原CPen/widener/sink到轮廓及ABI桥调用链未核；需端帽/连接/虚线/宽度、变换、失败与内存寿命证据，候选多入口不能重计原方法 |
| C4 拓扑/面积/相交 | `Core/SoftwareBooleanContours.cs`类型第3行、`Core/SoftwarePathCoverage.cs`第5行；项目定位`Core/SoftwareFillBezier.cs`、`Abi/GeometryUtility.cs` | scanner/布尔/面积/精确谓词/裁剪/分解是否由这些入口承担待证；补填充规则、重合边、事件排序、交点数值与输出拓扑，不将覆盖采样当精确算法等价 |
| C5 bounds/资源桥 | `Core/GeneratedGeometryBounds.cs`类型第5行；项目定位`Abi/GeometryExports.cs`、`Core/GeneratedGeometryResources.cs`、`Core/FrozenGeometry.cs` | M03资源、M02导出调用与M04算法合同边界待证；补bounds/命中/变换/退化的实际调用链，原模块之间只链接不转owner |
| C6 分解/输出消费 | `Core/Direct3D9GeometryRenderer.cs`类型第16行；项目定位`Core/Direct3D9PathFillPipeline.cs`、`Core/Direct3D9SoftwareRasterizer.cs`、`Core/SoftwarePathCoverage.cs` | 原tessellator/clipper/sink到软硬件输出存在架构差异；需顶点/索引、裁剪规则、失败传播和消费位置证据，不因渲染器存在就认证算法映射 |

## 本次实际读取范围

- 原始`core/geometry/**`递归物理枚举上限500，完整60文件、0子目录、无截断，清单含文档及构建项。
- 原始`geometry.h`1–71全文：聚合前向声明与本域头包含；include大小写与实际文件不同处，以物理枚举规范键为准。
- 原始`precomp.hpp`1–43全文：std.h、common/common.h、geometry.h及优化pragma；不展开外部基础实现。
- 原始`Geometry.vcxproj`1–79全文：StaticLibrary、CLRSupport=false、Win32/x64/arm64配置、PCH与22个算法cpp加precomp.cpp编译项；项目项不替物理文件分母。
- 原始`sources.inc`1–35全文：上级sources.inc、警告配置、22个算法源项；相对项及大小写不新增物理文件。
- 原始`scanner.h`1–55：多边形扫描说明、DBG宏和组合不变量/失败说明；其余未读，不作行为或fallback结论。
- 两份二进制说明文档未解析正文，内容适用性/版本/公式与实现关联NeedsEvidence；保留Data物理行。
- 候选项目文件枚举定位上表所有路径；Core/Abi文本搜索只定位具名类型行，未读方法体、不声称候选类型/方法完整。
- 未重复M03源码深审；仅回读其11份交付文档并重新列resources物理目录对账。

## 第二阶段证据动作

全部模块阶段一Ready且M13全根对账后，每正式小批先补原完整签名、定义位置、限定类型、条件分支与methodId。
构析/自由函数/运算符/模板/宏/可执行内联全部分类，声明与定义交叉引用不重计；支持头也不预判零方法。
随后追候选partial/调用者/消费者，按可观察合同关联一对多/多对一；CandidateOnly单列不挤入原分母。
未查到对应仍NeedsEvidence，不能从目录或同名推NotImplemented；类型/方法分母Unknown / MethodInventoryIncomplete。
本轮未行为审查、无缺陷认定、未运行；review=NotReviewed、GateClosed，x86/x64=NotRun，ARM64范围NA非Passed。
