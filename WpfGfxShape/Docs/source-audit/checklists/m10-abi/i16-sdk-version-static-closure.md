# M10 I16 — SDK 版本静态对账

[物理清单](../../inventory/m10-abi/files-002.md) · [原账](checklist-003.md#i16-task) · [权威账](index.md#i16-local) · [动态](../../reviews/m01-av/index.md#m10-i16-next)

## 完整本地盘点（两条访问器，同一有限批）

`src/Microsoft.DotNet.Wpf/src/WpfGfx/include/` 下 `I16a wgx_sdk_version.cs:1–56` 和 `I16b wgx_sdk_version.h:1–23` 为原账既有两键。I16a 只有一个静态类及下列两个有体访问器；无 setter、字段初始化、显式构造器或配置分支。方法键以 I16a 物理路径＋限定类型＋访问器签名＋无条件分支组成，属性不另计；各为 `SourceLocated / CandidateMapped / Reviewed / NeedsEvidence / NotRun / NotRun`，映射指值合同，不是同签名实现或行为等价。

| 方法 ID／完整访问器 | 定义和行为 | 头／候选 |
|---|---|---|
| I16a:30 · `internal static uint MS.Internal.Composition.Version.MilSdkVersion.get()` | :28–37 无入参、无副作用，unchecked 返回 `0x200184C0` | I16b:17 `MIL_SDK_VERSION`；候选 `Core/GeneratedProtocol.cs:8` 同值常量 |
| I16a:44 · `internal static uint MS.Internal.Composition.Version.DwmSdkVersion.get()` | :42–51 无入参、无副作用，unchecked 返回 `0x0BDDCB2B` | I16b:20 `DWM_SDK_VERSION`；候选 `Core/GeneratedProtocol.cs:9` 同值常量（前导零不改数值） |

I16b 只有 `#pragma once` 和两个对象式宏；没有原生可执行方法。`include/wgx_core_types.w:270` 引入该头，`include/processed/wgx_core_types.h:39,42` 可见两宏同值。`Common/Graphics/wgx_sdk_version.cs:24–46` 是另一物理路径的同值副本，`PresentationCore.csproj:39` 显式编入该副本；不是把 `include` 下 I16a 当作该工程直接输入，也不增加 M10 方法／文件键。

## 生成与实际文本消费者

`codegen/mcg/generators/ProtocolFingerprint.cs:59–132` 路径模板为 `src\\WpfGfx\\Include\\Generated`，把填充后命令按 DWM/Redirection 与其补集分别重置种子、混合；`:141–148` 从 `Version.xml`/`Version.xsd` 加入手工修订值（XML :17–18 均为 771，并非最终指纹），`:155–218` 向 C++ 两宏与 C# 两访问器序列化同一对结果。模板输出路径、I16 实存位置、Common 副本及 processed 并不等于已重现部署复制链；生成器、输出副本和消费方法都不在 I16 重计。

- `PresentationCore/.../MediaSystem.cs:33–55` 在加组合锁、注册上下文及初始化前将 MIL 值送 `MilVersionCheck`，先过 `HRESULT.Check`；`core/uce/apifunc.cpp:37–57` 等值 S_OK，否则记录失配并返回 `WGXERR_UNSUPPORTEDVERSION`。候选 `Abi/ComIdentityExports.cs:8–9` stdcall，同值 0，失配 `0x88982F0B`；此处仅连接 [M02 Q02](../m02-composition/methods-q02.md#q02-b01) 与 [D05 版本出口](d05-p07-buffer-stream-version.md)，不审核其方法。
- `PresentationCore/.../FactoryMaker.cs:18–36` 只在工厂为空时传 MIL 值，检查成功后才推进实例计数；`core/api/api_factory.cpp:29–63` 先判空 out 为 E_INVALIDARG，再精确比较版本，失配不创建、不写 out；成功后才转交实例。候选 `Abi/BitmapRenderTargetExports.cs:62–76` 保持判空优先、版本失配早退、成功才写 out；不外推实际创建／释放合同。错误别名见 `include/wgx_error.h:43` 及 [I12](i12-hresult-static-closure.md)。两候选入口使用的是字面量，不是已证明绑定到 `GeneratedProtocol` 的消费者。
- 在 `src/Microsoft.DotNet.Wpf` 搜索两对版本符号，只定位 DWM 的生成、声明和聚合文本，未定位同类实际 DWM 入口；在 `WpfGfxShape/Code` 搜索两数值及两属性名只见候选常量与上述 MIL 检查，显式 `GeneratedProtocol.MilSdkVersion/DwmSdkVersion` 无命中。此边界不证明全世界不存在 DWM 消费，不作缺实现判断。

<a id="i16-disposition"></a>
NE01 完整签名／零原生方法分类、NE02 生成与双值对账、NE03 MIL 兼容入口及 DWM 缺边静态处置闭合。NE04 保留有效生成／副本传播、二进制绑定与部署身份；NE05 保留两架构真实匹配／失配、空 out 优先、DWM 是否实际接入及错误传播。待冻结协议输入、生成器及两边二进制，再按独立架构取收据。本轮 1 支持包、2 既有物理键、方法 +2／+2，Confirmed／NotImplemented +0；正式 `NeedsEvidence`，四格 `NotRun`，`Stage3=GlobalLocked`。
