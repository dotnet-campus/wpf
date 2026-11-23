# M05 文件级候选入口与证据缺口

[索引](index.md) · [队列001](queue-001.md) · [002](queue-002.md)。
C=`WpfGfxShape/Code/WpfGfxShape/`；下表路径均C相对，行号来自实际文本搜索，不从名称臆造路径。
已取得候选项目完整文件列表，并在该候选根实际搜索类型声明及关键词；无候选方法体行为核读。
所有键mapping=NeedsEvidence；入口定位不等于方法映射、调用链或等价，不认定NotImplemented。

| 键 | 实际定位的候选入口 | 适用组/仍缺证据 |
|---|---|---|
| C0 | 无独立构建/PCH对等入口定位；候选WpfGfxShape.csproj仅项目列表存在 | Q15/Q20/Q22/Q23/Q42/Q43/Q44；配置、初始化、来源与包含合同需另核 |
| C1 | Core/SoftwarePathCoverage.cs:5；SoftwareImageCoverage.cs:3 | Q01/Q02/Q11/Q18；覆盖、扫描、clip到消费者的直接调用链未核 |
| C2 | Core/Direct3D9SoftwareBilinearSpan.cs:130；Direct3D9SoftwareImageRenderer.cs:6及Affine.cs:6、Float.cs:7、ImageMask.cs:6、SolidMask.cs:6 | Q03/Q05；地址、采样与span边界逐项合同待核 |
| C3 | Core/Direct3D9SoftwareRenderTargetSurface.cs:88；ConvertToSrgb:1069 | Q04/Q11/Q19；bounds、层、表面与裁剪入口切片待证，未定位独立BoundsRenderTarget |
| C4 | Core/SoftwareBrushRealization.cs:4；Abi/SoftwareBitmap.cs:7及SoftwareBitmap.Mil.cs:7 | Q05/Q09/Q10；缓存键、失效和颜色源寿命未建直接映射，SwBitmapCache搜索无同名命中 |
| C5 | Abi/DoubleBufferedBitmapExports.cs:7 | Q06；双缓冲状态、更新/交换路径及所有权未核 |
| C6 | Core/Direct3D9SoftwareScanPipeline.cs:35；Direct3D9SoftwareImageRenderer.cs:6 | Q07/Q08/Q18/Q21/Q28–Q33/Q35；操作选择、builder、标量/SIMD与缓冲顺序缺直接链 |
| C7 | Core/GeneratedGlyphAlpha.cs:7；该文件:40有CSWGlyphRunPainter文本命中 | Q12/Q13；run缓存、子像素、软件绘制调用与M07交接待核，不因注释判等价 |
| C8 | Core/Direct3D9SoftwareGdiPresenter.cs:35、同文件Direct3D9SoftwareWindowRenderTarget:346 | Q14/Q15/Q17；初始化、窗口尺寸/呈现与释放路径待核 |
| C9 | Core/Direct3D9SoftwareIntermediateRenderTargetCreator.cs:5；Direct3D9SoftwareIntermediateBuffers.cs:7、26；Direct3D9SoftwareRenderTargetBitmap.cs:6 | Q16；创建失败、缓冲布局/寿命与目标关系待核 |
| C10 | Abi/SoftwareBitmap.cs:7、SoftwareBitmap.Mil.cs:7 | Q24/Q25/Q35/Q40/Q41；系统位图、包装及写保护的专用实现未定位；不能由共享入口推已实现 |
| C11 | Abi/BitmapFormatConverter.cs:6；Core/Direct3D9SoftwareRenderTargetSurface.cs:1069、1086 | Q26/Q31/Q34/Q37/Q38/Q39；格式、alpha、gamma、sRGB与量化规则的逐项映射待核 |
| C12 | 无专用候选实现定位；仅C6/C10/C11邻近入口可继续追踪 | Q27/Q33/Q36/Q38/Q41；半色调、SSE2、抖动及写保护需实际调用/实现证据，NeedsEvidence非缺实现结论 |

## 实际搜索边界

- 类型正则：`class (Direct3D9Software|SoftwarePathCoverage|SoftwareImageCoverage|SoftwareBrushRealization|SoftwareBitmap|BitmapFormatConverter)|class DoubleBufferedBitmapExports|class GeneratedGlyphAlpha`，maxResults=60，返回以上声明入口，无截断提示。
- 关键词正则：`Halftone|WriteProtectedBitmap|ScanPipelineBuilder|ScanOperation|sRGB|Srgb|SwBitmapCache|SwGlyph|BoundsRenderTarget`，maxResults=40，返回13个文件，无截断提示；多处硬件sRGB命中不当作M05映射。
- Halftone、WriteProtectedBitmap、ScanPipelineBuilder、ScanOperation、SwBitmapCache、BoundsRenderTarget无同名文本命中；这只是本次搜索事实，非全仓库不存在实现证明。
- C7命中只是定位；候选文件名Generated不构成原始文件Generated分类证据。
- 未读取候选完整方法体，未核调用者、接口布局、HRESULT/异常、线程及所有权；第二阶段小批前补直接入口/完整签名与分支证据。
- 多对一共享候选只挂合同切片，不复制原方法分母；与M03/M04/M07/M08/M09/M10的重叠由原物理owner主记。
