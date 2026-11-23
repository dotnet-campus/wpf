# 仓库维护检查与当前工作账

## 本轮最小范围与结论

OverallOpen。alpha-overlap-v1 x86/x64均PassedLimited。先读五current及实际scene/supervisor，完整核承接x86并将五页立即落为x86已核/x64待；随后当前未修改源码发布运行x64，同sandbox observe＋独立audit，最终更新五页并全文回读。

生产/验收源码及工程配置修改0；无新项目/Tools/报告，无终端脚本、委派、artifacts全扫/整理/清理。仅指定本轮Results定向列目录和读文件，candidate定位依项目默认配置及定向目录存在性；未扫整个artifact寻找Native。

## alpha独立调用账

| 阶段 | publish | sandbox | 内部observe/audit | 说明 |
|---|---:|---:|---|---|
| 承接x86 | 1 | 1 | 1 / 1 | 非本次亲历执行，已读完全部精简文本 |
| 本次x64 | 1成功 | 1完成 | 1 / 1 | 不retry，独立audit同sandbox运行 |
| alpha合计 | 2 | 2 | 2 / 2 | 不混历史clip/rotation账 |

独立build/test0，未跑clip或其他回归。publish现有分析器警告保留，未改标准。使用既有StrictRender配置，win-x64、自包含、runtime10.0.13，PublishDir=`d:/lindexi/Code/dotnetcampus/WpfLab/WpfGfxShape/WpfGfxShape/artifacts/strict-alpha-compact-x64-package/`；Native来自项目默认`artifacts/publish/WpfGfxShape/Release/win-x64/wpfgfx_cor3.dll`，实测hash符合可信值。未改源码，未触发x86同源重冻要求。

sandbox实际调用：sourceDirectory=`WpfGfxShape/artifacts/strict-alpha-compact-x64-package`；executableRelativePath=`WpfGfxShape.ComAcceptance.exe`；arguments=`--strict-render-observe alpha-overlap-v1`；outputRelativePath=`Results`；localOutputDirectory=`WpfGfxShape/artifacts/strict-alpha-compact-x64`；timeoutSeconds=600。没有全拉后audit重推。

## 实际出口计量

| 相对项目根Results | 目录实际文件数 | 收据不含自身的文件/字节 |
|---|---:|---|
| `artifacts/strict-alpha-compact-x86/Results` | 15 | 14 / 30890 |
| `artifacts/strict-alpha-compact-x64/Results` | 15 | 14 / 30894 |

总目录30文件含两收据；已计量载荷28文件61784字节，明确不含两收据，含收据总字节NotAvailable。各成功目录三raw各4096字节。出口收据全文已读，未回Package/runtime/源码/DLL/全manifest/modules；身份、完整清单与所有module hash仍在sandbox完整验证，没有删校验。成功无PNG，失败才额外PNG/首差异；空业务/parent日志按现有导出条件省略，audit-stderr空文件仍回传。

## 验证与人工边界

两summary各234行全分段读完（含此前x86截断尾部补读），两comparison、execution、出口收据及全部现存process/stdout/stderr全文读完。独立audit三侧raw各4096完整读取、official2稳定/candidate exact、diff0/first=-1/threshold0、原12契约与oracle契约一致。实际四预注册样点为00000000/00005555/99000099/990022BB，全图RGB<=A且非空，不只点像素或hash相等。

x86 observer532/父6060/业务7868,12428,6508/audit3656；x64 observer1276/父3816/业务6768,2492,3624/audit9912。两父六业务两audit均exit0、无超时、reaped/drained=true；业务killError=null。observer最外层OS exit NotAvailable；intendedExit0不冒作真实OS exit。summary通用旧边界中audit exit未记录的说法由真实audit-process收据纠正。

实测Native/harness/官方完整身份见[恢复入口](current-recovery.md)。各架构正确pack/private runtime10.0.13、同架构三侧harness一致、各业务唯一gfx/父observer前后零gfx，moduleFailures=[]；x86 module446/manifest693，x64 433/692，身份/hash/manifest门均true，无fallback。人工不逐模块重hash、不声称文本工具读取raw二进制；完整验证为独立audit程序实测。

历史clip有限通过与其他8case人工未全核边界保留；本次不扩认证。模块snapshot非连续拦截、签名非完整信任链、cleanup非无泄漏。普通full未运行、RequireReferenceData不关闭，旧失败及参考缺件保留，完整替换仍Open。
