# M13 支持文件清单 001

[计划](../../plans/m13-support/index.md) · [队列](../../plans/m13-support/queue-001.md)。原始根为`src/Microsoft.DotNet.Wpf/src/WpfGfx`；下表路径相对此根，revision/hash Unknown。
本任务限定分母45：DbgXHelper递归17、exts递归24、根直属3、core直属1、common直属0。前两目录各0内部子目录；三处直属枚举不递归，不纳入所列子目录文件。五次实际目录枚举均无截断（上限300/300/100/100/100）。不是全根分母。
每行唯一fileId=M13:F编号、唯一组=M13:G同号；表内省略模块前缀。owner均M13，文件枚举Complete，方法Incomplete/未建，类型/方法分母Unknown。全部mapping=NeedsEvidence、review=NotReviewed、GateClosed，x86=NotRun、x64=NotRun。
Debug仅表示调试支持角色，不确认手写/第三方来源；Build按项目/配置/导出定义角色；Generated仅F021已读自动生成标记。分类不代替适用性审查，未确认来源仍NeedsEvidence。不因未列Compile而排除物理文件。
证据D=DbgXHelper.vcxproj全文，E=exts.vcxproj全文；H=exts/cmdstruct.h:1–30；P=四个直属props静态读取。其余按实际扩展名及所在调试目录作角色初分，内容/来源待证。

| fileId | 唯一组 | 原始物理路径 | owner | 分类 | 纳入/排除理由 |
|---|---|---|---|---|---|
| F001 | G001 | DbgXHelper/dbghelpers.cxx | M13 | Debug | 纳入；D显式源 |
| F002 | G002 | DbgXHelper/dbghelpers.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F003 | G003 | DbgXHelper/dbgxhelper.h | M13 | Debug | 纳入；支持头，来源待核 |
| F004 | G004 | DbgXHelper/DbgXHelper.vcxproj | M13 | Build | 纳入；D，静态库项目 |
| F005 | G005 | DbgXHelper/debug.cxx | M13 | Debug | 纳入；D显式源 |
| F006 | G006 | DbgXHelper/debug.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F007 | G007 | DbgXHelper/event.cxx | M13 | Debug | 纳入；D显式源 |
| F008 | G008 | DbgXHelper/event.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F009 | G009 | DbgXHelper/flags.cxx | M13 | Debug | 纳入；D显式源 |
| F010 | G010 | DbgXHelper/flags.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F011 | G011 | DbgXHelper/input.cxx | M13 | Debug | 纳入；D显式源 |
| F012 | G012 | DbgXHelper/input.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F013 | G013 | DbgXHelper/minnt.h | M13 | Debug | 纳入；来源/第三方身份待核 |
| F014 | G014 | DbgXHelper/output.cxx | M13 | Debug | 纳入；D显式源 |
| F015 | G015 | DbgXHelper/output.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F016 | G016 | DbgXHelper/precomp.cpp | M13 | Debug | 纳入；D预编译头入口 |
| F017 | G017 | DbgXHelper/precomp.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F018 | G018 | exts/argparse.cxx | M13 | Debug | 纳入；E显式源 |
| F019 | G019 | exts/argparse.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F020 | G020 | exts/cmd.cpp | M13 | Debug | 纳入；E显式源 |
| F021 | G021 | exts/cmdstruct.h | M13 | Generated | ExcludedGenerated手写比较；H标记；保留协议合同 |
| F022 | G022 | exts/dbgxmain.cxx | M13 | Debug | 纳入；E的DbgXMain.cxx，大小写不重计 |
| F023 | G023 | exts/debug.cxx | M13 | Debug | 纳入；物理存在，E未显式列Compile，适用性待核 |
| F024 | G024 | exts/debug.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F025 | G025 | exts/dumptable.cxx | M13 | Debug | 纳入；E显式源 |
| F026 | G026 | exts/exts.vcxproj | M13 | Build | 纳入；E，wpfx动态库项目 |
| F027 | G027 | exts/help.cxx | M13 | Debug | 纳入；E显式源 |
| F028 | G028 | exts/helpers.cxx | M13 | Debug | 纳入；E显式源 |
| F029 | G029 | exts/helpers.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F030 | G030 | exts/hwndlookup.cxx | M13 | Debug | 纳入；E未显式列Compile，适用性待核 |
| F031 | G031 | exts/milanalyze.cxx | M13 | Debug | 纳入；E未显式列Compile，适用性待核 |
| F032 | G032 | exts/mildbglib.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F033 | G033 | exts/milexts.cxx | M13 | Debug | 纳入；E显式源 |
| F034 | G034 | exts/milresource.cxx | M13 | Debug | 纳入；E显式源 |
| F035 | G035 | exts/precomp.cpp | M13 | Debug | 纳入；E预编译头入口 |
| F036 | G036 | exts/precomp.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F037 | G037 | exts/stackcapture.cxx | M13 | Debug | 纳入；E显式源 |
| F038 | G038 | exts/stackcapture.hxx | M13 | Debug | 纳入；支持头，来源待核 |
| F039 | G039 | exts/vsprite.cxx | M13 | Debug | 纳入；E未显式列Compile，适用性待核 |
| F040 | G040 | exts/wpfx.def | M13 | Build | 纳入；E链接导出定义，正文待核 |
| F041 | G041 | exts/Wpfx.sln | M13 | Build | 纳入；解决方案支持，正文待核 |
| F042 | G042 | Directory.Build.Props | M13 | Build | 纳入；P，上级props与Graphics.props导入 |
| F043 | G043 | Graphics.Paths.props | M13 | Build | 纳入；P，include/shared路径 |
| F044 | G044 | Graphics.props | M13 | Build | 纳入；P，图形配置与processed复制 |
| F045 | G045 | core/Directory.Build.Props | M13 | Build | 纳入；P，上级props导入 |

分类互斥合计Debug36+Build8+Generated1=45；确认Handwritten/ThirdParty/Tool/Data数均0不表示不存在。Generated1保留物理分母与合同，不是物理排除。
五个物理范围，三个非空队列子域；common直属零文件是实际枚举结果，不是缺失页。core/common/**（含exts）递归归M11；WpfGfx/exts/**是本模块，禁止混同。
本页45行一对一覆盖G001–G045；未建方法页、未把配置/声明/生成文件机械置零。后续[Part 04](../reconciliation/part-04-m12-m13.md)已完成本页逐路径双向核验，并以独立根范围闭包组合Parts 01–03：未分派隔离集合为空。此处45仍仅本模块分母，不以它单独证明全根；revision/dirty/hash仍Unknown。
