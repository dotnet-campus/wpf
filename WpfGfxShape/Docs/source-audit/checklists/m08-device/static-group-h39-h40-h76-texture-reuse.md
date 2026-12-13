# M08 H39／H40／H76 目的纹理与显存复用：整组静态对账

<a id="h39-h40-h76-static-closure"></a>

按[原 H39/H40](../../inventory/m08-device/files-001.md#L61-L64)和 [H76](../../inventory/m08-device/files-002.md)分别保留 a/b；复用旧证的本地方法合同，不重计调用闭包。

| 原组 | 已审正文与本地余项 |
| --- | --- |
| H39 | [原账](methods-h39-destination-texture.md#h39-destination-texture-review) a13/b2 普通体。a686–731 的 `HRESULT DbgSetContentsInvalid(CD3DDeviceLevel1 *)` 借纹理后取第零层临时原生面、整面填诊断紫色，两个失败都走同一清理，归还非空表面并返回原 HRESULT；没有重置 `m_fValidRealization`。a514–523 用 `IGNORE_HR` 调它，不改主复制结果。a467–479 检查描述副本尺寸，a572–579 设置分析坐标标签，均在既审体内。b119–124 的 `PERFMETERTAG GetPerfMeterTag() const` 返回目的纹理计量标签，不改状态。条件两体单列，不重计普通键。 |
| H40 | [全文件原证](methods-h40-destination-texture-pool.md#h40-destination-texture-pool-review) a1–307/b1–113：a9/b1，余下是配对声明、计量分配、4 项配额和诊断支持。归还先入头，超配额摘尾；池自身释放与最后在途归还共用计数，不把已有包装判为内容有效。 |
| H76 | [全文件原证](methods-h76-vidmem-texture-manager.md#h76-vidmem-texture-manager-review) a1–394/b1–94：a11/b2，DBG 锁标记是既审锁/解锁体内状态；b88–91 是字段；a381–391 在断言表达式中向设备传所需描述及条件非二次幂标志，不假定设备实际修改描述或生产启用。上传取裸面、不走 H18 包装缓存。 |

[H39 调试方法](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.cpp#L686-L731) · [H39 计量体](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/hwdestinationtexture.h#L119-L124) · [H76 调试描述](../../../../../src/Microsoft.DotNet.Wpf/src/WpfGfx/core/hw/HwVidMemTextureManager.cpp#L381-L391)。

三组本地源码差集闭合；原 38 个普通键不重计。跨组资源/设备寿命、配置、映射、验收仍待证，不改正式门。
