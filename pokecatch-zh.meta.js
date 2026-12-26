// ==UserScript==
// @name PokeCatch 星轨演算室
// @namespace local.pokecatch.battle-simulator
// @author yybdpq · GPT、Aloha、Slime
// @version 4.60.37.41.11
// @description 对战塔分段运行、单路备用计算与停止响应优化。兼容网页安全策略，修复模拟线程启动与读取副本。同站头像加载、优化候选筛选、国内站与 GitHub 双源检查更新。地下通道监测偏好保存、自动编队防打断、同步 v0.6.33 夜间修正。全局战斗计算提速，覆盖地下排班、六图、团队首领、批量冲刺、糖果与对战塔。读取好友精灵的实际口味，用于团战、批量冲刺和地下通道。地下通道战斗计算提速，保留选队范围及复验局数。单坑快速选队，优化对战塔历史与批量冲刺借用好友。跨页监测、自动读取好友，优化地下通道与活动编队和横版布局。修复地区超级石团体战自动定位与上阵，支持从编队窗口识别首领。五阶参考支持好友模拟，可择优或必须借用，好友保留实际属性。修复智能排班复验完成后结果消失，可恢复已复验的队伍。好友借用支持下矿、传说、精英联盟、超级团战和异色团战。修正地下通道多队推荐的过期误报，按队刷新，成员被占用时单独补算。更新 v0.6.311 战斗规则。传说超级团体战支持同一首领跨阶段上阵，自动打开活动详情并按当前阶段编队。地下通道新增禁止超车、均衡十队预设，按出发顺序收菜并优先补派，支持自定义字号和经典横版，地下通道收获观星适配 v0.6.251 / v0.6.252 / v0.6.26，自动核对奖励规则，支持当日日程、团队首领、地下通道、糖果工厂、宝可方块及对战塔模拟。

// @match https://pokecatch-online.app/*
// @match https://*.pokecatch-online.app/*
// @match https://pokecatch-online.netlify.app/*
// @match https://pokecatch-online.pages.dev/*
// @match https://*.pokecatch-online.pages.dev/*
// @updateURL https://raw.githubusercontent.com/lamiasen3-cell/-/main/pokecatch-zh.meta.js
// @downloadURL https://raw.githubusercontent.com/lamiasen3-cell/-/main/pokecatch-zh.user.js
// @run-at document-idle
// @grant GM_getValue
// @grant GM_setValue
// @grant unsafeWindow
// @grant GM_xmlhttpRequest
// @connect lib.daliulian.top
// @connect raw.githubusercontent.com
// ==/UserScript==
