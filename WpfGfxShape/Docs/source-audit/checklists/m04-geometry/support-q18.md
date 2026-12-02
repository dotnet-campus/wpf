# M04/Q18 支持账：Geometry.vcxproj

[任务](checklist-001.md#L74) · [队列](../../plans/m04-geometry/queue-001.md#L28) · [清册](../../inventory/m04-geometry/files-001.md#L43)

<a id="q18-closeout"></a>

F032:1–79 全文只读。项目 XML 本地无方法、内联任务或目标体；默认目标 `Build` 和导入声明是构建合同，不表示已执行。零本地方法，不计任何被列源码定义。

- **配置**（:2–41）：Debug/Release × arm64、Win32、x64，共 6 个声明组合；`StaticLibrary`、`CLRSupport=false`、目标名 `coregeometry`。不证明实际工具链、ABI 或任何实际产物，不把 Win32 组合赋予验证状态。
- **编译输入**（:42–77）：公共默认 `Use`、头名 `precomp.hpp`、附加本地 include 路径，`precomp.cpp` 以 `Create` 覆写，共 23 个 `ClCompile`（PCH 1＋普通 22）。普通项按顺序回连 F059/F019/F025/F023/F029/F047/F045/F055/F008/F042/F057/F015/F027/F001/F003/F021/F035/F017/F010/F012/F053/F005；PCH 源 F040，头 F041。大小写差异只记录字面输入，例如 `Scanner.cpp`↔`scanner.cpp`，不新建 owner。`sources.inc` 另归 Q33，不用它推断项目最终输入。
- **导入**（:33–35、78）：依次是 C++ Default.props、`$(WpfCppProps)`、C++ props，编译项后 C++ targets。只确认位置与顺序，未求值实际路径、宏、平台工具链或最终项集合。

**Q18-NE01**：项目声明和实际产物分开；没有 `.lib`、PCH、对象、架构、宏或链接消费证据，须沿 Q25/Q33/M13 后续另证。本批类/Reviewed 增量 0；正式门不勾，四格 NotRun，Stage3GlobalLocked。
