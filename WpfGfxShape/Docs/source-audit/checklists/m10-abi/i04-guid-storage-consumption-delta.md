# M10 I04：内部 GUID 宏、存储与身份消费

[I04-P01](i04-p01-internal-guids.md)的一个原簇、八条活动宏。复用 [D02/D07 工程边界](d02-d04-d07-main-dll-support-delta.md)及 [A01 身份合同](a01-interface-identity.md)。不重计消费者签名。

- **物理与宏前置。** WpfGfx 树按文件名只定位 `include/InternalGUIDs.h`；原 P01 的四条包含拼写不同。`Graphics.Paths.props:3–5` 和 `Graphics.props:14–39` 给工程候选搜索根，不保证不同工具的大小写解析。`core/av/precomp.hpp:18–34` 在 Windows/图形头之前定义 `INITGUID` 并经 `api_include.h:50` 到 I04；`av.vcxproj:44–51` 声明该 PCH 的 Use/Create。这是仓内存储候选。`core/uce/precomp.hpp:20–85` 却先经 API 头，再定义 `INITGUID` 并包含 `guiddef.h`，且 I04 有 `#pragma once`，不能把后置定义视作另一处 I04 展开。SDK `DEFINE_GUID` 的实际选支、对象发射和链接去重未见产物，不宣布唯一存储。历史 `dllsources.inc:68` 列 `InternalGUIDs.lib`，未定位现代同名工程/链接消费，不把历史库当作当前提供者。
- **渲染/资源身份。** `BaseRT.cpp:32–50` 的内部和公开渲染目标 IID 共走 `IRenderTargetInternal*`；`effectlist.cpp:41–65` 分开返回公开接口和具体 `CEffectList*`；`metabitmaprt.cpp:171–205` 给内部类 IID 返回自身，其他未匹配的 IID 下交基类；`bitmap.cpp:40–70` 的内部缓存 IID 返回 `IMILResourceCache*`，不与位图接口或注释旧值合并。对照 [P01 请求端](i04-p01-internal-guids.md)，不把内部指针同义化为标准 COM 身份。
- **媒体/流身份。** `fakepp.cpp:879–912` 区分 renderer 和 provider；`videoslave.cpp:253–290` provider 的 QI 引用在首次绑定搬到成员，已有成员时比较，临时引用在 Cleanup 释放。`mediabuffer.cpp:375–415` 的内部 IID 返回具体媒体 buffer，和两个公开接口的转换分开；注释说明查找层不 AddRef，由基类负责。`api/exports.cpp:716–742` 同样区分 `IStream*` 与 `IManagedStream*`。其余 renderer 命中仍回原 [P01](i04-p01-internal-guids.md)，查找分支成功不等于已观察 QI 交付或引用配对。

**裁决：** 已处置一个原簇的头路径、有效宏前置与仓内消费余边；存储数仍未知。先在 x86/x64 的有效预处理及对象/链接证据中核实际定义、相同值与唯一性，再另行授权观察 QI 身份、失败出参和引用交付；不勾正式门，不增方法或问题，四格 `NotRun`。调度只见[唯一动态](../../reviews/m01-av/index.md#m10-module-static-verification-next)。