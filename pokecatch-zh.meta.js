// ==UserScript==
// @name PokeCatch 星轨演算室
// @namespace local.pokecatch.battle-simulator
// @author yybdpq · GPT、Aloha、Slime
// @version 4.61.3
// @description 适配游戏 v0.6.342 地下通道历史最高层，修复智能排班只推荐第 1 层，显示可选起点上限。保留锁队和筛选，支持双源检查更新。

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
