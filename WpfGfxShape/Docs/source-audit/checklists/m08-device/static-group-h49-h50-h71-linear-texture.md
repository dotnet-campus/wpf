# M08 H49／H50／H71 线性渐变与纹理色源：整组静态对账

<a id="h49-h50-h71-static-closure"></a>

依据[原物理账](../../inventory/m08-device/files-002.md)保留三组各自 a/b。只复用本地签名和职责，不扩外部消费。

| 原组 | 既审正文 | 本地支持和条件余项 |
| --- | --- | --- |
| H49 | [画刷旧证](methods-h49-linear-brush.md#h49-linear-brush-review) a7/b0；色源 factory、token 与缓存状态、引用交接、提交和析构。 | 头内七个配对声明；计量分配实例与基类的池支持不重复计数，无独立条件体。缓存失败不改设置 HRESULT；池实现不属于本组。 |
| H50 | [线性色源旧证](methods-h50-linear-color-source.md#h50-linear-color-source-review) a9/b4（469/114 行）；端点映射、纹素生成/上传、采样器状态和资源借用。 | a180–185 仅在成功设置映射并重置句柄后写诊断空间：Device 标记 sample，其余分支标记 world；实现化的条件非二次幂参数是既勾方法内的诊断支持。计量/配对声明不另计。 |
| H71 | [纹理色源旧证](methods-h71-textured-color-source.md#h71-textured-color-source-review) a15/b10（564/235 行）；映射、遮罩交付、采样及常量提交。 | b178–183 的 `CD3DDeviceLevel1 *DbgGetDevice() const` 仅返回借用指针；b187–195 的 `void DbgMarkXSpaceToTextureUVAsSet(XSpaceDefinition)` 只设有效位及空间标签。两条均为 `DBG` 条件支持，此次静态复核，不混入既有普通计数。b44–67 为三个既审访问器的断言，b226–231 仅字段；a38–40 初始清有效位，a286–288 成功重置句柄后写诊断标记。 |

三组原文件的正文及本地支持已对账，普通既有键 45 个不重复结转。有效配置、设备及遮罩寿命、候选和运行照旧留证；既不凭断言推定运行验证，也不关闭正式门。

[H71b 条件体](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwTexturedColorSource.h#L178-L195) · [H50a 标记](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwlineargradientcolorsource.cpp#L180-L185)
