# 星轨演算室

[国内下载站](https://lib.daliulian.top/) · [Windows 覆盖更新包](https://raw.githubusercontent.com/lamiasen3-cell/-/main/StarLab-Windows-4.62.0.zip) · [纯 ZIP](https://raw.githubusercontent.com/lamiasen3-cell/-/main/StarLab-Chrome-4.62.0.zip) · [油猴脚本](https://raw.githubusercontent.com/lamiasen3-cell/-/main/pokecatch-zh.user.js)

## 4.62.0 地下通道十二图与版本提醒

[进入更新页](https://lib.daliulian.top/update.html) · [油猴安装说明](https://lib.daliulian.top/update.html?edition=script)

- 游戏 v0.6.35 新增六图，可单独筛选。攻略图二的 12 队作为参考，实际阵容受持有、形态、好友借用、锁队和每日派遣限制。
- 在「地下通道 → 收益工具 → 下一趟收获观星」选择地图、预期楼层和好友加成。预测按当前派遣序号计算，开晶洞及首次奖励另计，满级好友给金币、晶石和道具加成 15%。
- 改进好友分组口味读取。更新后请刷新好友并重新模拟。未知口味按无加成估算。
- 游戏打开时自动检查新版。点「去更新」，在支持的浏览器选择原扩展目录，确认后先备份再覆盖。完成后重新加载扩展、刷新游戏。也可下载 ZIP 或使用 Windows 更新器。

## Windows 覆盖更新

扩展 4.62.0    更新器 1.1.0    适用 Windows 10 / 11，建议 .NET Framework 4.8

本版支持 v0.6.35 地下通道十二图、收益预测和游戏内新版提醒。可在 https://lib.daliulian.top/update.html 选择原目录并确认备份覆盖，也可使用本包的 Windows 更新器。更新后，点「刷新好友」再重新模拟。旧更新器 1.0.0 会拦截新增文件，请先换用本包的 1.1.0。

### 已经在用独立版

1. 完整解压本包，把「星轨覆盖更新.exe」复制到原来的星轨文件夹，与 manifest.json 放在一起。无需卸载或再加载一套扩展。
2. 保存游戏进度，停止模拟和监测。双击「星轨覆盖更新.exe」。如果程序放在别处，点「选择目录」并打开原插件目录里的 manifest.json。
3. 核对目录和版本，点「备份并更新」。完成后，在 chrome://extensions 或 edge://extensions 找到星轨，点「重新加载」图标，再刷新游戏页面。

### 首次安装

把全部文件解压到固定目录，在 Chrome 或 Edge 扩展管理页选择「加载已解压的扩展程序」，选中含 manifest.json 的文件夹。只启用一份星轨。以后直接双击同目录下的「星轨覆盖更新.exe」。
如果刚解压的新包显示最新版，但游戏仍是旧版，请确认浏览器实际加载的目录。文件夹名称不代表里面的版本。

### 更新与恢复

程序从 lib.daliulian.top 和 GitHub 检查公开版本。下载纯 ZIP 后核对 SHA-256、文件清单、版本及权限。两边同版本校验值不同会中止。仅一个来源可用时会明确显示。旧版备份保存在插件目录的「星轨备份」子目录。需要还原时，请先保存游戏并停止任务，将对应时间的备份 ZIP 解压覆盖原目录（退回 4.61.3 或更早版本时，将新版新增的 friend.js 移出插件目录），重新加载扩展并刷新页面。
更新器不读取或上传游戏存档，不常驻，不自动修改浏览器配置，不需要管理员权限。它只处理清单所列的扩展文件。4.61.4 在原有 8 个文件的基础上新增 friend.js，更新器本身不会自动替换。旧版后台测试包或文件结构已变时，请手动更新。程序未做 Windows 代码签名，系统可能提示未知发布者。可在 GitHub 查看源代码与校验值，也可继续使用纯 ZIP。

[更新器源码和编译方法](StarLabUpdater.cs)

- Windows ZIP 的 SHA-256 为 d34290d0c95898e4c42b28686e7587c011d77ff1b491c497d41f5e9635540c0d
- 更新器 EXE 的 SHA-256 为 4588f8418056caf5d252766eb5497c5988fe8971ac7b555df403f358c8310f41
