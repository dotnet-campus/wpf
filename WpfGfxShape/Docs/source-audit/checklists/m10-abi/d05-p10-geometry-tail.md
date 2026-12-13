# D05-P10 几何及剩余出口

Owner `M10-S2-D05` · [领取](d05-p09-player-messages-commands.md#next) · [原账](checklist-002.md#d05-task) · [权威账](index.md#d05-local) · [动态](../../reviews/m01-av/index.md#m10-d05-p10-next)。只核 `wpfgfx.def:101–140`，候选位置相对 `WpfGfxShape/Code/WpfGfxShape/Abi`。以 `WpfGfx` 原名称检索及既有 owner 键交叉定位，以 `WpfGfxShape/Code` 的同名 `EntryPoint` 对照，不复审方法。

原键索引：[Q17/F030](../m02-composition/methods-q17.md) = `core/uce/geometry_api.cpp`；[Q02/F003](../m02-composition/methods-q02.md) = `core/uce/apifunc.cpp`；[Q50/F090](../m02-composition/methods-q50.md) = `core/uce/vt_api.cpp`；[Q38/F070](../m02-composition/methods-q38.md) = `core/uce/rsapi.cpp`；H77a = `core/hw/InteropDeviceBitmap.cpp`，见[生命周期](../m08-device/methods-h77-interop-bitmap-lifetime.md)及[快照](../m08-device/methods-h77-software-snapshot.md)；[A16](a16-exports-tail.md) = `core/api/exports.cpp`。

| `.def` 行与出口 | 原定义行／键 | 候选同名 `EntryPoint` |
|---|---|---|
| 101 `MilUtility_ArcToBezier` | Q17 :862／M014 | `GeometryExports.cs:10` |
| 102 `MilUtility_PathGeometryWiden` | Q17 :151／M003 | 同文件 :39 |
| 103 `MilUtility_PathGeometryOutline` | Q17 :219／M004 | 同文件 :35 |
| 104 `MilUtility_GetPointAtLengthFraction` | Q17 :278／M005 | 同文件 :247 |
| 105 `MilUtility_PathGeometryCombine` | Q17 :332／M006 | 同文件 :69 |
| 106 `MilUtility_PathGeometryFlatten` | Q17 :421／M007 | 同文件 :31 |
| 107 `MilUtility_PolygonBounds` | Q17 :476／M008 | 同文件 :130 |
| 108 `MilUtility_PathGeometryBounds` | Q17 :535／M009 | 同文件 :125 |
| 109 `MilUtility_PolygonHitTest` | Q17 :612／M010 | 同文件 :186 |
| 110 `MilUtility_PathGeometryHitTest` | Q17 :684／M011 | 同文件 :181 |
| 111 `MilUtility_PathGeometryHitTestPathGeometry` | Q17 :754／M012 | 同文件 :222 |
| 112 `MilUtility_GeometryGetArea` | Q17 :809／M013 | 同文件 :102 |
| 114 `SetMilPerfInstrumentationFlags` | Q02 :953／M036 | `PerformanceInstrumentation.cs:13` |
| 116 `MilVisualTarget_AttachToHwnd` | Q50 :24／M001 | `HwndBindingExports.cs:26` |
| 117 `MilVisualTarget_DetachFromHwnd` | Q50 :67／M002 | 同文件 :36 |
| 119 `MilContent_AttachToHwnd` | Q38 :115／M002 | 同文件 :43 |
| 120 `MilContent_DetachFromHwnd` | Q38 :152／M003 | 同文件 :51 |
| 122 `MIL3DCalcProjected2DBounds` | `core/common/exports.cpp:26` | `ProjectedBoundsExports.cs:9` |
| 124 `InteropDeviceBitmap_Create` | H77a:29 | `InteropDeviceBitmapExports.cs:195` |
| 125 `InteropDeviceBitmap_Detach` | H77a:90 | 同文件 :395 |
| 126 `InteropDeviceBitmap_AddDirtyRect` | H77a:113 | 同文件 :408 |
| 127 `InteropDeviceBitmap_GetAsSoftwareBitmap` | H77a:162 | 同文件 :440 |
| 129 `MilGlyphRun_GetGlyphOutline` | Q02 :970／M037 | `GlyphOutlineExports.cs:34` |
| 130 `MilGlyphRun_ReleasePathGeometryData` | Q02 :1024／M038 | 同文件 :68 |
| 132 `IWICColorContext_GetProfileBytes_Proxy` | A16:948 | `ColorContextExports.cs:10` |
| 133 `IWICColorContext_GetType_Proxy` | A16:976 | 同文件 :17 |
| 134 `IWICColorContext_GetExifColorSpace_Proxy` | A16:1002 | 同文件 :24 |
| 136 `GetNextPerfElementId` | Q02 :1055／M039 | `SystemPolicyExports.cs:31` |
| 138 `RenderOptions_ForceSoftwareRenderingModeForProcess` | `core/common/renderoptions.cpp:15` | 同文件 :11 |
| 139 `RenderOptions_IsSoftwareRenderingForcedForProcess` | `core/common/renderoptions.cpp:21` | 同文件 :14 |
| 140 `RenderOptions_EnableHardwareAccelerationInRdp` | `core/common/renderoptions.cpp:27` | 同文件 :17 |

新增 31 条，累计 106／106 文本命名对照；无新增方法或分支键。M039 的 AMD64 intrinsic 别名仍归 Q02 S01，不是 `.def` 别名或独立导出。投影与渲染选项仅定位；签名、有效配置及实际绑定待证。D05 `PendingExpansion`，正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D05-P11：有限支持对账，仅核原 `.def` 到链接消费、候选命名到产物配置的静态边，逐项保留有效 `.i`、PE、绑定及 ABI 待证；不得据文本关门。
