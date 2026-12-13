# I01-P03 命令发送导入

Owner `M10-S2-I01` · [领取](i01-p02-channel-imports.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p03-next)。仅 `WpfGfx/include/exports.cs:198–236` 六条 `DllImport.MilCore` 声明。

- :199 `MilResource_SendCommand` 接收字节指针、`uint` 长度、是否另批的布尔及通道。:206 `MilChannel_BeginCommand` 另外声明额外长度；:214 `MilChannel_AppendCommandData` 递交通道、字节指针与大小；:221 `MilChannel_EndCommand` 只有通道。这些是声明，不证明调用顺序或何时复制数据。
- :225 `MilResource_SendCommandMedia` 将资源句柄、`SafeMediaHandle`、通道与通知布尔分开；:233 `MilResource_SendCommandBitmapSource` 用 `BitmapSourceSafeMILHandle`，无通知布尔。类型和注释不证明引用保留或释放时点。
- 六条均给出显式入口名并返回 `int`；实际绑定、缓冲区生命周期、分段事务及布尔／安全句柄封送仍 `NeedsEvidence`。

支持 +1、导入声明 +6（I01 累计 14），方法 +0／+0；I01 **3／3**、M10 **433／433**。I01 `PendingExpansion`，正式分母和门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P04：从 `exports.cs:238` 核资源释放与通知、通道消息的紧邻导入，限批，不复计 P03。
