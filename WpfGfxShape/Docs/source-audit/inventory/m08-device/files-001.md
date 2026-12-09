# M08 物理清单001：硬件根前半

[计划](../../plans/m08-device/index.md) · [002](files-002.md) · [003](files-003.md)
R=`src/Microsoft.DotNet.Wpf/src/WpfGfx/`；P=`core/hw/`，下列每个路径为R+P+表内路径，保留实际大小写。
递归枚举core/hw及common/DirectXLayer，各maxResults=500，无截断提示；不排除任何文件。
本页55文件、31唯一组（H01–H42中实际存在组）；所有owner=M08、Enumerated。以下为创建基线；H01a/H01b 的局部方法与支持状态回连[组证据账 B01](../../checklists/m08-device/methods-h01.md#h01-source-lifetime)、[B02](../../checklists/m08-device/methods-h01.md#h01-valid-area)与[B03](../../checklists/m08-device/methods-h01.md#h01-lock)，不改物理分母及组级未完成状态。
分类NE=NeedsEvidence（来源/执行定义待核），B=Build，D=Data；其他来源须有证据才确认。
全部mapping=NeedsEvidence、review=NotReviewed、finding=NoneRecorded（非无缺陷）、GateClosed；x86=NotRun、x64=NotRun。
类型/方法Unknown / MethodInventoryIncomplete。每行fileId唯一；头/实现逻辑配对不重复计方法。
组的域、候选、风险及有限拆分见计划队列；文件行纳入理由为保留原物理分母和该组合同，不自动纳入语义方法分母。

| fileId | P下物理路径 | 分类 | 唯一组 |
|---|---|---|---|
| H01a | bitmapofdevicebitmaps.cpp | NE | H01 |
| H01b | BitmapOfDeviceBitmaps.h | NE | H01 |
| H02a | d3ddevice.cpp | NE | H02 |
| H02b | d3ddevice.h | NE | H02 |
| H03a | d3ddevicemanager.cpp | NE | H03 |
| H03b | D3DDeviceManager.h | NE | H03 |
| H04a | d3dgeometry.cpp | NE | H04 |
| H04b | d3dgeometry.h | NE | H04 |
| H05a | d3dglyphbank.cpp | NE | H05 |
| H05b | d3dglyphbank.h | NE | H05 |
| H06a | d3dglyphpainter.cpp | NE | H06 |
| H06b | d3dglyphpainter.h | NE | H06 |
| H15a | d3dswapchain.cpp | NE | H15 |
| H15b | d3dswapchain.h | NE | H15 |
| H16a | d3dswapchainwithswdc.cpp | NE | H16 |
| H16b | d3dswapchainwithswdc.h | NE | H16 |
| H17a | d3dtexture.cpp | NE | H17 |
| H17b | d3dtexture.h | NE | H17 |
| H18a | D3DTextureSurface.cpp | NE | H18 |
| H18b | D3DTextureSurface.h | NE | H18 |
| H19 | d3dvertex.h | NE | H19 |
| H20a | d3dvidmemonlytexture.cpp | NE | H20 |
| H20b | d3dvidmemonlytexture.h | NE | H20 |
| H21 | DelayComputedBounds.h | NE | H21 |
| H22a | gpumarker.cpp | NE | H22 |
| H22b | gpumarker.h | NE | H22 |
| H23 | hw.h | NE | H23 |
| H24 | hw.rc | D | H24 |
| H25 | hw.vcxproj | B | H25 |
| H26a | hw3dgeometrystreambuffer.cpp | NE | H26 |
| H26b | Hw3DGeometryStreamBuffer.h | NE | H26 |
| H27a | HwBitBltDeviceBitmapColorSource.cpp | NE | H27 |
| H27b | HwBitBltDeviceBitmapColorSource.h | NE | H27 |
| H28a | HwBitmapBrush.cpp | NE | H28 |
| H28b | HwBitmapBrush.h | NE | H28 |
| H29a | HwBitmapCache.cpp | NE | H29 |
| H29b | HwBitmapCache.h | NE | H29 |
| H30a | hwbitmapcolorsource.cpp | NE | H30 |
| H30b | HwBitmapColorSource.h | NE | H30 |
| H31a | HwBoxColorSource.cpp | NE | H31 |
| H31b | HwBoxColorSource.h | NE | H31 |
| H32 | HwBrush.h | NE | H32 |
| H36a | HwColorComponentColorSource.cpp | NE | H36 |
| H36b | HwColorComponentColorSource.h | NE | H36 |
| H37 | HwColorSource.h | NE | H37 |
| H38a | HwConstantColorSource.cpp | NE | H38 |
| H38b | HwConstantColorSource.h | NE | H38 |
| H39a | hwdestinationtexture.cpp | NE | H39 |
| H39b | hwdestinationtexture.h | NE | H39 |
| H40a | hwdestinationtexturepool.cpp | NE | H40 |
| H40b | hwdestinationtexturepool.h | NE | H40 |
| H41a | hwdevicebitmapcolorsource.cpp | NE | H41 |
| H41b | HwDeviceBitmapColorSource.h | NE | H41 |
| H42a | hwdisplayrt.cpp | NE | H42 |
| H42b | hwdisplayrt.h | NE | H42 |

对账：24双文件组+7单文件组=55；单组H19/H21/H23/H24/H25/H32/H37。
本轮路径对账删除21条悬空行（H07–H14、H33–H35），其余fileId不重编号；详见[Part 02](../reconciliation/part-02-m05-m08.md)。
NE53/B1/D1；不据扩展名认定纯声明、手写、第三方或生成，不遗漏条件调试代码。
