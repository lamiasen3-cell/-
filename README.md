# 星轨演算室

[国内下载站](https://lib.daliulian.top/) · [Windows 覆盖更新包](https://raw.githubusercontent.com/lamiasen3-cell/-/main/StarLab-Windows-4.61.3.zip) · [纯 ZIP](https://raw.githubusercontent.com/lamiasen3-cell/-/main/StarLab-Chrome-4.61.3.zip) · [油猴脚本](https://raw.githubusercontent.com/lamiasen3-cell/-/main/pokecatch-zh.user.js)

## Windows 覆盖更新

扩展 4.61.3    更新器 1.0.0    适用 Windows 10 / 11，建议 .NET Framework 4.8

### 已经在用独立版

1. 完整解压本包，把「星轨覆盖更新.exe」复制到原来的星轨文件夹，与 manifest.json 放在一起。无需卸载或再加载一套扩展。
2. 保存游戏进度，停止模拟和监测。双击「星轨覆盖更新.exe」。如果程序放在别处，点「选择目录」并打开原插件目录里的 manifest.json。
3. 核对目录和版本，点「备份并更新」。完成后，在 chrome://extensions 或 edge://extensions 找到星轨，点「重新加载」图标，再刷新游戏页面。

### 首次安装

把全部文件解压到固定目录，在 Chrome 或 Edge 扩展管理页选择「加载已解压的扩展程序」，选中含 manifest.json 的文件夹。只启用一份星轨。以后直接双击同目录下的「星轨覆盖更新.exe」。
如果刚解压的新包显示最新版，但游戏仍是旧版，请确认浏览器实际加载的目录。文件夹名称不代表里面的版本。

### 更新与恢复

程序从 lib.daliulian.top 和 GitHub 检查公开版本。下载纯 ZIP 后核对 SHA-256、文件清单、版本及权限。两边同版本校验值不同会中止。仅一个来源可用时会明确显示。旧版备份保存在插件目录的「星轨备份」子目录。需要还原时，请先保存游戏并停止任务，将对应时间的备份 ZIP 解压覆盖原目录，重新加载扩展并刷新页面。
更新器不读取或上传游戏存档，不常驻，不自动修改浏览器配置，不需要管理员权限。它只处理现有的 8 个扩展文件，更新器本身不会自动替换。旧版后台测试包或文件结构已变时，请手动更新。程序未做 Windows 代码签名，系统可能提示未知发布者。可在 GitHub 查看源代码与校验值，也可继续使用纯 ZIP。

[更新器源码和编译方法](StarLabUpdater.cs)

- Windows ZIP 的 SHA-256 为 `ee060a3664af3e2b39211bb955452764b5d640b66a365808fbd5112d4957e6c8`
- 更新器 EXE 的 SHA-256 为 `6398fa3bf9ab6cde2c3949a4e0da8cda036b05636bcd0b5704b119d90090b188`
