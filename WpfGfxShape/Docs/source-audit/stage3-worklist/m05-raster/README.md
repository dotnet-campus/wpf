# M05 Raster

选题提示：`edge-coverage`（软件光栅化中边缘像素的覆盖量）、`alpha-blending`（半透明源像素与目标像素混合后的颜色及透明度）。

[阶段二入口](../../plans/m05-raster/) · [编写规范](../AUTHORING.md) · [总入口](../README.md)

## 待办

- [ ] M05-0008 [核验] 写保护位图释放最后一个写锁时按原版配置恢复页状态
  原版 DBG 写锁先解保护，`Unlock` 按计数为零才尝试恢复，但本组未见自减；非 DBG 无此解锁分支。候选写锁调用 `VirtualProtect`，最终页状态未证。[Q41](../../checklists/m05-raster/methods-q41.md#q41-closeout)
  候选入口：`Abi/SoftwareBitmap.cs` 的写锁与释放路径。分别在对应配置对照一次成功写锁释放、一次基锁拒绝，要求 HRESULT、像素页权限和守卫页权限与原版一致，不预设最后一锁必恢复。

- [ ] M05-0007 [核验] 64 位 ARGB 转 CMYK 的多像素 span 匹配原版实际写入字节
  原版量化核循环末尾修改 `*pDest` 而不是推进指针，多像素反复写首个槽；候选只证 WIC 委托，尚未证这条原核在目标场景的分派及写入结果。[Q38](../../checklists/m05-raster/methods-q38.md#q38-closeout)
  候选入口：`Abi/BitmapFormatConverter.cs` 的 CMYK 转换。确认实际分派，以两个不同的半透明像素和带哨兵的目标比较 HRESULT、首槽、后续槽及哨兵字节；不得把按槽递进当作原版预期。

- [ ] M05-0006 [核验] 555/565 软件输出在透明像素后保持原版抖动相位
  原版二元转换启用抖动时按 `(x&3,y&3)` 选表；标量 SourceOver 即使透明跳写也推进相位，且不读转换开关。候选已见的 WIC 入口传 `dither=0`，实际软件混合是否另有路径未证。[Q36](../../checklists/m05-raster/methods-q36.md#q36-closeout)
  候选入口：`Abi/BitmapFormatConverter.cs` 与软件 span 的 555/565 分派。在四种横纵相位下，比较有透明前缀、后接量化阈值像素时的逐字输出；在实际派发路径分别对照二元转换开关和 SourceOver，透明目标须按原版保留。

- [ ] M05-0005 [差异] 32 位 PARGB SourceOver 遇全零源时匹配原版目标写回规则
  原标量核对全零源字跳写，已核候选非仿射 span 仍写回旧值，原地时字节可碰巧一致；原 x86 SSE2 全零组跳写，混合组内零源槽却写入 DestIn，余尾走标量。[标量 Q32](../../checklists/m05-raster/methods-q32.md#q32-closeout) · [SSE2 Q33](../../checklists/m05-raster/methods-q33.md#q33-closeout)
  候选入口：`Direct3D9SoftwareImageRenderer.cs` 的非仿射 `BlendSpan` 及实际混合分派。以全零组、混合组和 1–3 像素尾对照实际写入；若调用允许分离 DestIn/Out，使用不同初值验证保留与复制，并比较半透明各通道。

- [ ] M05-0004 [核验] 软件 ClearType SourceCopy 分别写出颜色和逐通道 alpha
  原版文字管线的 ClearType Copy 分别绑定 DEST/AUX，painter 写颜色和三通道 alpha；候选已见灰度路径，图像渲染器注入的文字回调返回未实现，但未证实际字形调用落到该回调。[Q08](../../checklists/m05-raster/methods-q08.md#q08-closeout) · [Q12](../../checklists/m05-raster/methods-q12.md#q12-alpha) · [Q30](../../checklists/m05-raster/methods-q30.md#q30-closeout)
  候选入口：`GeneratedGlyphAlpha.cs` 与 `Direct3D9SoftwareScanPipeline` 的文字分派。用原版确实选中 ClearType 的非等 RGB 覆盖字形跑 SourceCopy，比较返回值、最终颜色及独立 alpha 的消费结果；灰度回退不能算通过。

- [ ] M05-0003 [核验] 浮点到非预乘 BGRA32 的 Gamma 转换不将 alpha 乘进 RGB
  原扫描核对 RGB 做 scRGB→sRGB 并独立线性量化 alpha；已核候选单色转换在 `premultiply` 为真时额外缩放 RGB，两支输出不同；不把合法预乘调用判为错误，尚待确认非预乘扫描的实际路由。[Q27](../../checklists/m05-raster/methods-q27.md#q27-closeout)
  候选入口：`Direct3D9SoftwareRenderTargetSurface.ConvertToSrgb` 及 BGRA32 扫描转换分派。固定非零 RGB，比较 alpha 为 0、0.5、1 的多个像素：非预乘输出 RGB 不随 alpha 改变，四个通道字节均与原版一致。

- [ ] M05-0002 [核验] 斜边跨 clip 顶部或端点落在扫描位时匹配原版边覆盖
  原版以 28.4 顶点起步，按 AA 偏移及整数 DDA 进位算交点，并排除末端 Y；候选裁剪及量化后直接求交，相同填充规则不能证明首尾覆盖一致。[Q02](../../checklists/m05-raster/methods-q02.md#q02-initialize-edges)
  候选入口：`SoftwarePathCoverage.cs` 的边裁剪和 `GetSamples`。用相同量化顶点在 AA/非 AA 下测试正负斜边跨 clip 顶和端点恰落扫描位，要求首末有效行、交点 X 与最终边缘像素同原版。

- [ ] M05-0001 [核验] 启用补集覆盖时按独立边界及源 alpha 计算写入
  原版在独立边界内提交补集 span，8 位路径将舍入后的样本权重（有源 alpha 时先合入 alpha）从满尺度扣除；已核候选非浮点仿射调用传 `complementAlpha=false`，未定位同场景的实际入口。[Q01](../../checklists/m05-raster/methods-q01.md#q01-complement)
  候选入口：`Direct3D9SoftwareImageRenderer.Affine.cs` 的覆盖混合及补集请求分派。用因子 0/0.5/1 和不带 alpha/半透明源，比较边界内零、部分、全覆盖的写入及像素；边界外不提交，边界内原覆盖为零按原版满尺度处理。
