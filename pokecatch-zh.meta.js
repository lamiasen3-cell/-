// ==UserScript==
// @name PokeCatch 星轨演算室
// @namespace local.pokecatch.battle-simulator
// @author yybdpq · GPT、Aloha、Slime
// @version 4.61.4
// @description 修复推荐队伍中借用好友精灵的实际口味读取。区分无口味与口味未知，刷新好友后重新模拟生效。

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
