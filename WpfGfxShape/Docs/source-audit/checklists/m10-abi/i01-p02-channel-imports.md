# I01-P02 通道及呈现导入

Owner `M10-S2-I01` · [领取](i01-p01-lock-copy-resource-imports.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p02-next)。仅 `WpfGfx/include/exports.cs:173–196`，六条均是 `DllImport.MilCore` 的 `extern int` 声明。

| 声明行 | 入口与形状 |
|---|---|
| :174 | `MilConnection_CreateChannel`：两个 `IntPtr` 入参及 `out IntPtr` 通道槽。 |
| :180 | `MilConnection_DestroyChannel`：单一通道 `IntPtr`。 |
| :184 | 托管 `MilConnection_CloseBatch` 显式选 `MilChannel_CloseBatch`，单一通道 `IntPtr`。 |
| :188 | 托管 `MilConnection_CommitChannel` 显式选 `MilChannel_CommitChannel`，单一通道 `IntPtr`。 |
| :192 | `WgxConnection_SameThreadPresent` 未覆写入口名，单一连接 `IntPtr`。 |
| :196 | `MilChannel_GetMarshalType`：通道 `IntPtr` 及 `out ChannelMarshalType`，与 P01 枚举交叉引用。 |

只证声明的参数方向与入口拼写。实际 DLL 解析、错误码传播、通道句柄交付／销毁和枚举封送仍 `NeedsEvidence`；不凭单个同名项认定绑定。

支持 +1、导入声明 +6（I01 累计 8），方法 +0／+0；I01 **3／3**、M10 **433／433**。I01 `PendingExpansion`，正式分母和门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P03：`exports.cs:198–236` 的普通命令、分段命令、媒体与位图源命令六个导入；只计支持，资源释放从 :238 起另包。
