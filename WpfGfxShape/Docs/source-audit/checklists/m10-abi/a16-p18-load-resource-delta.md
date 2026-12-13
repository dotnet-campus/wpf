# A16-P18 模块资源借用余差

Owner `M10-S2-A16` · [原包装](a16-p18-load-resource.md) · [原簇](module-issue-reconciliation-a16-d07.md#a16-issues) · [D03 资源脚本](d03-wpfgfx-resource-static-closure.md)／[D07 项目](d07-wpfgfx-project-static-closure.md)。仅 `A16:112` 的宿主资源和直接消费，不重审签名。

- **生产者界限。** 原出口与候选都传空模块句柄查 `IMAGE`（同一进程的主可执行文件，不是提供该出口的 DLL）。原 `src/Microsoft.DotNet.Wpf/src/WpfGfx/core/dll/milcore.rc:6–8` 只有版本与 ETW 引用，其项目资源接线是 DLL 的声明，不是宿主 `IMAGE` 表；不以资源脚本的存在补作成功证据。按出口名查 `src/Microsoft.DotNet.Wpf/src` 只见定义和 DEF；查 `WpfGfxShape/Code` 只见候选声明。仓内列出的 `.rc` 及原 WpfGfx 项目资源声明未定位能证实主 EXE 具名 `IMAGE` 项的接线；不把 `Image` 对象、托管资源或 shader 资源当成该 Win32 类型，也不外推任意外部宿主无资源。
- **直接消费者界限。** `WpfGfxShape/Tests/WpfGfxShape.ComAcceptance/SystemPolicyTests.cs:27–36,57–62` 是可定位的对照调用：显式动态取出口，传故意不存在的名称，记录 HRESULT 与原指针 `123`、长度 `456` 是否保留；既不解引用，也不释放指针。只读了源文件，未执行。限定搜索未定位生产导入或成功指针读取/复制方，因此没有仓内成功消费链可继续追。失败写槽复用原包装；成功分支先交借用地址、再交 32 位大小，不交所有权，地址受实际主映像的资源映射约束，不能据此视为堆缓冲或用 DLL 句柄推导寿命。

- [x] **静态交付处置：** 解析宿主归属、保留失败哨兵的直接消费者、成功借用和生产负证边界；既有签名与原簇不重计。
- [ ] **正式验收待证：** 真实宿主的 PE 资源表及有效出口绑定不是上述脚本/声明能证明的；成功地址是否可读、大小、空地址/零大小和宿主映射期内借用仍未观察。另行授权后，在 x86/x64 用带已知名称与字节的 `IMAGE` 主 EXE、仅 DLL 带同名资源的负对照和缺失名，对照有效出口的 HRESULT/哨兵、成功地址与字节长度，只在宿主映射有效期内读取、不释放借用指针。风险是误选模块、错误长度或把借用当拥有。四格 `NotRun`，`Stage3=GlobalLocked`。
