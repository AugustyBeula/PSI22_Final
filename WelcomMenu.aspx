<%@ Page Language="VB" AutoEventWireup="false" CodeFile="WelcomMenu.aspx.vb" Inherits="WelcomMenu" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
<meta charset="UTF-8"/>
<meta name="viewport" content="width=device-width,initial-scale=1"/>
<title>Smart Navigation</title>
<link rel="preconnect" href="https://fonts.googleapis.com"/>
<link href="https://fonts.googleapis.com/css2?family=Sora:wght@300;400;500;600;700&family=JetBrains+Mono:wght@400;500&display=swap" rel="stylesheet"/>
<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/@tabler/icons-webfont@latest/tabler-icons.min.css"/>
<style>
:root{
  --bg:#08090d;
  --bg2:#0f1117;
  --bg3:#161820;
  --bg4:#1e2030;
  --border:#ffffff0d;
  --border2:#ffffff18;
  --accent:#4f8ef7;
  --accent2:#a78bfa;
  --accent3:#34d399;
  --accent4:#f472b6;
  --accent5:#fb923c;
  --text:#e8eaf0;
  --text2:#9399a6;
  --text3:#555c6e;
  --glow:rgba(79,142,247,.18);
  --card-h:rgba(255,255,255,.03);
  --radius:14px;
  --radius-sm:8px;
  --font:'Sora',sans-serif;
  --mono:'JetBrains Mono',monospace;
}
/* ── LIGHT THEME overrides ── */
body.light-mode{
  --bg:#f0f2f8;
  --bg2:#ffffff;
  --bg3:#e8eaf2;
  --bg4:#dde0ee;
  --border:#d0d4e8;
  --border2:#b8bdd6;
  --text:#1a1d2e;
  --text2:#4a5068;
  --text3:#8890a8;
  --glow:rgba(79,142,247,.10);
  --card-h:rgba(0,0,0,.03);
}
body.light-mode .bg-mesh{
  background:
    radial-gradient(ellipse 60% 40% at 20% 10%,rgba(79,142,247,.08) 0%,transparent 70%),
    radial-gradient(ellipse 50% 50% at 80% 80%,rgba(167,139,250,.06) 0%,transparent 70%);
}
body.light-mode .grid-overlay{
  background-image:linear-gradient(rgba(0,0,0,.04) 1px,transparent 1px),
    linear-gradient(90deg,rgba(0,0,0,.04) 1px,transparent 1px);
}
/* ── THEME TOGGLE BUTTON ── */
.btn-theme{
  width:34px;height:34px;border-radius:99px;
  background:var(--bg3);border:1px solid var(--border2);
  display:inline-flex;align-items:center;justify-content:center;
  cursor:pointer;font-size:16px;color:var(--text2);
  transition:background .18s,color .18s,border-color .18s;
  flex-shrink:0;
}
.btn-theme:hover{background:var(--bg4);color:var(--text)}
*{box-sizing:border-box;margin:0;padding:0}
html{scroll-behavior:smooth}
body{
  font-family:var(--font);
  background:var(--bg);
  color:var(--text);
  min-height:100vh;
  overflow-x:hidden;
  transition:background .3s,color .3s;
}

/* ── BG MESH ── */
.bg-mesh{
  position:fixed;inset:0;pointer-events:none;z-index:0;
  background:
    radial-gradient(ellipse 60% 40% at 20% 10%,rgba(79,142,247,.07) 0%,transparent 70%),
    radial-gradient(ellipse 50% 50% at 80% 80%,rgba(167,139,250,.06) 0%,transparent 70%),
    radial-gradient(ellipse 40% 30% at 60% 40%,rgba(52,211,153,.04) 0%,transparent 60%);
}
.grid-overlay{
  position:fixed;inset:0;pointer-events:none;z-index:0;
  background-image:linear-gradient(rgba(255,255,255,.015) 1px,transparent 1px),
    linear-gradient(90deg,rgba(255,255,255,.015) 1px,transparent 1px);
  background-size:48px 48px;
}

/* ── LAYOUT ── */
.wrap{position:relative;z-index:1;max-width:1200px;margin:0 auto;padding:0 24px 60px}

/* ── HEADER ── */
header{
  display:flex;align-items:center;justify-content:space-between;
  gap:12px;flex-wrap:nowrap;            /* keep everything on ONE row */
  padding:18px 28px;                    /* full-width bar — own side padding (was inside .wrap) */
}
.logo{
  display:flex;align-items:center;gap:10px;
  flex:1 1 auto;min-width:0;            /* brand grows → empty space goes to company name */
  font-size:15px;font-weight:600;letter-spacing:-.3px;color:var(--text);
}
.logo .company-name{
  flex:1 1 auto;min-width:0;
  overflow:hidden;text-overflow:ellipsis;white-space:nowrap;
}
.logo-icon{
  width:40px;height:40px;
  border-radius:10px;padding:0;
  background:transparent;
  overflow:hidden;flex-shrink:0;
  display:flex;align-items:center;justify-content:center;
  text-decoration:none;
  transition:box-shadow .25s,opacity .25s;
}
.logo-icon img{width:40px;height:40px;object-fit:contain;display:block;}
.logo-icon:hover{opacity:.85;box-shadow:0 0 14px rgba(79,142,247,.4);text-decoration:none}
.btn-logout{
  display:inline-flex;align-items:center;gap:6px;
  padding:6px 14px;border-radius:99px;
  background:transparent;border:1px solid rgba(239,68,68,.4);
  font-size:12px;font-weight:600;font-family:var(--font);
  color:#f87171;letter-spacing:.02em;text-decoration:none;
  transition:background .18s,border-color .18s,color .18s;
}
.btn-logout:hover{background:rgba(239,68,68,.12);border-color:rgba(239,68,68,.7);color:#fca5a5;text-decoration:none}
.btn-logout i{font-size:14px}
.header-meta{
  display:flex;align-items:center;gap:12px;
  flex:0 0 auto;flex-wrap:nowrap;       /* button group stays fixed on the right */
  font-size:12px;color:var(--text3);
}
.header-badge{
  padding:4px 10px;border-radius:99px;
  background:var(--bg3);border:1px solid var(--border2);
  font-size:11px;color:var(--text2);
  display:flex;align-items:center;gap:5px;
}
.dot{width:6px;height:6px;border-radius:50%;background:var(--accent3);box-shadow:0 0 6px var(--accent3)}

/* ── HOME BUTTON ── */
.btn-home{
  display:inline-flex;align-items:center;gap:6px;
  padding:6px 14px;border-radius:99px;
  background:linear-gradient(135deg,var(--accent),var(--accent2));
  border:none;cursor:pointer;
  font-size:12px;font-weight:600;font-family:var(--font);
  color:#fff;letter-spacing:.02em;
  text-decoration:none;
  box-shadow:0 0 14px rgba(79,142,247,.35);
  transition:opacity .18s,box-shadow .18s;
}
.btn-home:hover{opacity:.88;box-shadow:0 0 22px rgba(79,142,247,.55);color:#fff;text-decoration:none}
.btn-home i{font-size:14px}

/* ── HERO SECTION ── */
.hero{
  text-align:center;padding:52px 0 44px;
}
.hero-label{
  display:inline-flex;align-items:center;gap:6px;
  font-size:11px;font-weight:500;letter-spacing:.12em;text-transform:uppercase;
  color:var(--accent);margin-bottom:16px;
  font-family:var(--mono);
}
.hero-title{
  font-size:clamp(28px,4vw,46px);font-weight:700;
  line-height:1.15;letter-spacing:-.03em;
  color:var(--text);margin-bottom:12px;
}
.hero-title span{
  background:linear-gradient(90deg,var(--accent),var(--accent2));
  -webkit-background-clip:text;-webkit-text-fill-color:transparent;
}
.hero-sub{font-size:14px;color:var(--text2);line-height:1.7;max-width:480px;margin:0 auto 36px}

/* ── SEARCH BOX ── */
.search-wrap{
  position:relative;max-width:680px;margin:0 auto;
}
.search-box{
  width:100%;padding:17px 56px 17px 54px;
  background:var(--bg3);
  border:1px solid var(--border2);
  border-radius:16px;
  color:var(--text);font-size:15px;font-family:var(--font);
  outline:none;transition:all .25s;
  box-shadow:0 4px 32px rgba(0,0,0,.4),inset 0 1px 0 rgba(255,255,255,.04);
}
.search-box::placeholder{color:var(--text3)}
.search-box:focus{
  border-color:var(--accent);
  box-shadow:0 0 0 3px var(--glow),0 4px 32px rgba(0,0,0,.4),inset 0 1px 0 rgba(255,255,255,.04);
}
.search-icon{
  position:absolute;left:18px;top:19px;
  font-size:20px;color:var(--text3);pointer-events:none;transition:color .2s;
}
.search-box:focus~.search-icon,.search-icon.active{color:var(--accent)}
.search-clear{
  position:absolute;right:16px;top:16px;
  width:26px;height:26px;border-radius:50%;
  background:var(--bg4);border:none;cursor:pointer;
  display:none;align-items:center;justify-content:center;
  color:var(--text2);font-size:14px;transition:all .15s;
  z-index:5;
}
.search-clear:hover{background:var(--border2);color:var(--text)}
.search-count{
  position:absolute;right:50px;top:22px;
  font-size:11px;color:var(--text3);font-family:var(--mono);
  display:none;
  z-index:5;
}

/* ── SHORTCUT PILLS ── */
.shortcut-row{
  display:flex;align-items:center;justify-content:center;
  gap:8px;flex-wrap:wrap;margin-top:14px;
}
.shortcut-pill{
  padding:5px 12px;border-radius:99px;font-size:11px;font-weight:500;
  background:var(--bg3);border:1px solid var(--border);
  color:var(--text2);cursor:pointer;transition:all .15s;
  display:flex;align-items:center;gap:5px;
}
.shortcut-pill:hover{background:var(--bg4);border-color:var(--border2);color:var(--text)}
.shortcut-pill.active{background:rgba(79,142,247,.12);border-color:rgba(79,142,247,.35);color:var(--accent)}

/* ── SUB PANELS (All Modules grouped sections) ── */
.sub-panel{
  background:var(--bg2);
  border:1px solid var(--border);
  border-radius:var(--radius);
  margin-bottom:8px;
  overflow:hidden;
  transition:border-color .2s;
}
.sub-panel:hover{border-color:var(--border2)}
.sub-panel-header{
  display:flex;align-items:center;justify-content:space-between;
  padding:16px 20px;cursor:pointer;user-select:none;
  transition:background .15s;
}
.sub-panel-header:hover{background:rgba(255,255,255,.025)}
.sub-panel-title{
  display:flex;align-items:center;gap:12px;
  font-size:14px;font-weight:600;color:var(--text);
}
.sub-panel-title i{font-size:18px}
.sub-panel-count{
  padding:3px 10px;border-radius:99px;
  background:var(--bg4);border:1px solid var(--border2);
  font-size:11px;color:var(--text2);font-family:var(--mono);
  font-weight:400;
}
.sub-panel-chevron{
  font-size:18px;color:var(--text3);
  transition:transform .25s;
}
.sub-panel.collapsed .sub-panel-chevron{transform:rotate(-90deg)}
.sub-panel-body{padding:0 16px 16px}
.sub-panel.collapsed .sub-panel-body{display:none}

/* ── SEARCH RESULTS ── */
#search-results{display:none;margin-top:8px}
.results-panel{
  background:var(--bg2);border:1px solid var(--border2);
  border-radius:var(--radius);overflow:hidden;
  box-shadow:0 20px 60px rgba(0,0,0,.6);
}
.results-header{
  padding:10px 16px;border-bottom:1px solid var(--border);
  font-size:11px;color:var(--text3);font-family:var(--mono);
  display:flex;justify-content:space-between;align-items:center;
}
.result-item{
  display:flex;align-items:center;gap:14px;
  padding:12px 16px;cursor:pointer;
  border-bottom:1px solid var(--border);
  transition:background .12s;
  text-decoration:none;
}
.result-item:last-child{border-bottom:none}
.result-item:hover,.result-item.focused{background:var(--card-h)}
.result-item:hover .result-arrow,.result-item.focused .result-arrow{opacity:1;transform:translateX(0)}
.result-icon{
  width:34px;height:34px;border-radius:9px;flex-shrink:0;
  display:flex;align-items:center;justify-content:center;
  font-size:16px;
}
.result-text{flex:1;min-width:0}
.result-name{font-size:13px;font-weight:500;color:var(--text);white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.result-name mark{background:rgba(79,142,247,.25);color:var(--accent);border-radius:3px;padding:0 2px}
.result-path{font-size:11px;color:var(--text3);font-family:var(--mono);margin-top:2px}
.result-badge{
  font-size:10px;padding:2px 7px;border-radius:99px;
  font-weight:500;white-space:nowrap;flex-shrink:0;
}
.result-fav{
  background:none;border:none;cursor:pointer;flex-shrink:0;
  width:28px;height:28px;border-radius:7px;
  display:flex;align-items:center;justify-content:center;
  font-size:16px;color:var(--text3);transition:all .15s;
}
.result-fav:hover{color:#f59e0b;background:rgba(245,158,11,.1)}
.result-fav.starred{color:#f59e0b}
.result-arrow{
  font-size:16px;color:var(--text3);
  opacity:0;transform:translateX(-4px);transition:all .15s;flex-shrink:0;
}
.no-results{
  padding:32px;text-align:center;
  font-size:13px;color:var(--text3);
}
.no-results i{font-size:28px;display:block;margin-bottom:8px;color:var(--text3)}

/* ── SECTIONS ── */
.sections{margin-top:48px;display:flex;flex-direction:column;gap:40px}
.section-header{
  display:flex;align-items:center;justify-content:space-between;
  margin-bottom:16px;
}
.section-title{
  display:flex;align-items:center;gap:9px;
  font-size:13px;font-weight:600;letter-spacing:-.01em;color:var(--text);
}
.section-title i{font-size:17px}
.section-count{
  font-size:11px;color:var(--text3);font-family:var(--mono);
  background:var(--bg3);border:1px solid var(--border);
  padding:2px 8px;border-radius:99px;
}
.see-all{
  font-size:11px;color:var(--accent);cursor:pointer;
  display:flex;align-items:center;gap:4px;
  background:none;border:none;font-family:var(--font);
  transition:opacity .15s;
}
.see-all:hover{opacity:.7}

/* ── CARD GRIDS ── */
.card-grid{display:grid;gap:10px}
.grid-4{grid-template-columns:repeat(4,1fr)}
.grid-5{grid-template-columns:repeat(5,1fr)}
.grid-3{grid-template-columns:repeat(3,1fr)}

/* ── MODULE CARD ── */
.m-card{
  background:var(--bg2);border:1px solid var(--border);
  border-radius:var(--radius);padding:16px;cursor:pointer;
  transition:all .2s;position:relative;overflow:hidden;
  text-decoration:none;display:block;
}
.m-card::before{
  content:'';position:absolute;inset:0;
  background:var(--card-accent,rgba(79,142,247,.06));
  opacity:0;transition:opacity .2s;
}
.m-card:hover{border-color:var(--border2);transform:translateY(-2px);box-shadow:0 8px 32px rgba(0,0,0,.3)}
.m-card:hover::before{opacity:1}
.m-card-icon{
  width:38px;height:38px;border-radius:10px;
  display:flex;align-items:center;justify-content:center;
  font-size:19px;margin-bottom:12px;flex-shrink:0;
}
.m-card-name{font-size:12px;font-weight:600;color:var(--text);margin-bottom:3px;line-height:1.3}
.m-card-module{font-size:11px;color:var(--text3)}
.m-card-fav{
  position:absolute;top:10px;right:10px;
  background:none;border:none;cursor:pointer;
  font-size:15px;color:var(--text3);transition:all .15s;padding:2px;
}
.m-card-fav:hover{color:#f59e0b}
.m-card-fav.starred{color:#f59e0b}

/* ── REPORT card subtle distinction ── */
.m-card-report{border-style:dashed}
.m-card-report:hover{border-style:solid}
.m-card-type-badge{
  display:inline-flex;align-items:center;gap:3px;
  margin-top:5px;
  font-size:10px;font-weight:600;letter-spacing:.3px;
  color:var(--text3);
  background:rgba(167,139,250,.12);
  border:1px solid rgba(167,139,250,.25);
  border-radius:4px;padding:2px 6px;
  text-transform:uppercase;
}

/* ── FORM / REPORT TABS inside a group panel ── */
.tab-bar{
  display:flex;align-items:center;gap:4px;
  border-bottom:1px solid var(--border);
  margin-bottom:14px;padding-top:10px;
}
.tab-btn{
  display:inline-flex;align-items:center;gap:6px;
  padding:7px 16px;border-radius:8px 8px 0 0;
  font-size:12px;font-weight:600;font-family:var(--font);
  cursor:pointer;border:none;background:transparent;
  color:var(--text3);transition:color .15s,background .15s;
  border-bottom:2px solid transparent;margin-bottom:-1px;
}
.tab-btn i{font-size:14px}
.tab-btn:hover{color:var(--text);background:rgba(255,255,255,.04)}
.tab-btn.active{color:var(--accent);border-bottom-color:var(--accent);background:rgba(79,142,247,.06)}
.tab-btn.active.report{color:var(--accent2);border-bottom-color:var(--accent2);background:rgba(167,139,250,.06)}
.tab-pill{
  background:var(--bg4);border:1px solid var(--border);
  border-radius:99px;font-size:10px;color:var(--text3);
  font-family:var(--mono);padding:1px 7px;
}
.tab-pane{display:none}
.tab-pane.active{display:block}

/* ── RECENT CARD (horizontal) ── */
.r-card{
  background:var(--bg2);border:1px solid var(--border);
  border-radius:var(--radius-sm);
  padding:12px 14px;cursor:pointer;
  transition:all .2s;display:flex;align-items:center;gap:12px;
  text-decoration:none;
}
.r-card:hover{border-color:var(--border2);background:var(--bg3)}
.r-card-icon{
  width:32px;height:32px;border-radius:8px;
  display:flex;align-items:center;justify-content:center;
  font-size:15px;flex-shrink:0;
}
.r-card-body{flex:1;min-width:0}
.r-card-name{font-size:12px;font-weight:500;color:var(--text);white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.r-card-meta{font-size:11px;color:var(--text3);margin-top:2px}
.r-card-time{font-size:10px;color:var(--text3);font-family:var(--mono);flex-shrink:0}

/* ── ACTIVE CARD (with bar) ── */
.a-card{
  background:var(--bg2);border:1px solid var(--border);
  border-radius:var(--radius-sm);
  padding:14px;cursor:pointer;transition:all .2s;
  display:flex;align-items:center;gap:12px;
  text-decoration:none;
}
.a-card:hover{border-color:var(--border2);background:var(--bg3)}
.a-rank{
  width:22px;font-size:11px;font-weight:600;
  color:var(--text3);font-family:var(--mono);flex-shrink:0;text-align:center;
}
.a-rank.top{color:var(--accent5)}
.a-icon{
  width:32px;height:32px;border-radius:8px;
  display:flex;align-items:center;justify-content:center;
  font-size:15px;flex-shrink:0;
}
.a-body{flex:1;min-width:0}
.a-name{font-size:12px;font-weight:500;color:var(--text)}
.a-bar-wrap{height:3px;background:var(--bg4);border-radius:99px;margin-top:5px;overflow:hidden}
.a-bar{height:100%;border-radius:99px;transition:width 1s cubic-bezier(.4,0,.2,1)}
.a-count{font-size:11px;color:var(--text3);font-family:var(--mono);flex-shrink:0}

/* ── FAVOURITE EMPTY STATE ── */
.fav-empty{
  grid-column:1/-1;
  padding:28px;text-align:center;
  background:var(--bg2);border:1px dashed var(--border2);
  border-radius:var(--radius);color:var(--text3);font-size:13px;
}
.fav-empty i{font-size:26px;display:block;margin-bottom:8px;color:var(--text3)}

/* ── CATEGORY CHIP ── */
.cat-chip{
  display:inline-flex;align-items:center;gap:5px;
  font-size:10px;font-weight:500;padding:2px 7px;
  border-radius:99px;
}

/* ── TOAST ── */
#toast{
  position:fixed;bottom:24px;right:24px;z-index:999;
  background:var(--bg3);border:1px solid var(--border2);
  border-radius:var(--radius-sm);padding:10px 16px;
  font-size:13px;color:var(--text);
  display:flex;align-items:center;gap:8px;
  box-shadow:0 8px 32px rgba(0,0,0,.4);
  transform:translateY(80px);opacity:0;
  transition:all .3s cubic-bezier(.34,1.56,.64,1);
  pointer-events:none;
}
#toast.show{transform:translateY(0);opacity:1}
#toast i{font-size:16px}

/* ── BACK TO TOP BUTTON ── */
#backToTop{
  position:fixed;
  bottom:190px;          /* sit ABOVE the Astra launcher so it's not covered/unclickable */
  right:24px;
  z-index:10000;         /* above the launcher so the arrow is always clickable */
  width:42px;
  height:42px;
  border-radius:50%;
  background:var(--accent);
  border:none;
  cursor:pointer;
  display:flex;
  align-items:center;
  justify-content:center;
  font-size:20px;
  color:#fff;
  box-shadow:0 4px 18px rgba(79,142,247,.45);
  opacity:0;
  transform:translateY(20px);
  transition:opacity .3s, transform .3s, box-shadow .2s;
  pointer-events:none;
}
#backToTop.visible{
  opacity:1;
  transform:translateY(0);
  pointer-events:auto;
}
#backToTop:hover{
  box-shadow:0 6px 24px rgba(79,142,247,.65);
  background:var(--accent2);
}
#backToTop .tip{
  position:absolute;
  right:50px;
  background:var(--bg3);
  border:1px solid var(--border2);
  color:var(--text2);
  font-size:11px;
  white-space:nowrap;
  padding:4px 10px;
  border-radius:6px;
  opacity:0;
  pointer-events:none;
  transition:opacity .2s;
  font-family:var(--font);
}
#backToTop:hover .tip{ opacity:1; }

/* ── FOOTER ── */
footer{
  margin-top:60px;padding:20px 0;
  border-top:1px solid var(--border);
  display:flex;align-items:center;justify-content:space-between;
  font-size:11px;color:var(--text3);
}

/* ── RESPONSIVE ── */
@media(max-width:900px){.grid-4,.grid-5{grid-template-columns:repeat(3,1fr)}}
@media(max-width:640px){
  .grid-4,.grid-5,.grid-3{grid-template-columns:repeat(2,1fr)}
  .hero-title{font-size:24px}
  .header-meta{display:none}
}
@media(max-width:380px){.grid-4,.grid-5,.grid-3{grid-template-columns:1fr}}

/* ── ANIMATIONS ── */
@keyframes fadeUp{from{opacity:0;transform:translateY(16px)}to{opacity:1;transform:translateY(0)}}
.animate{animation:fadeUp .5s ease both}
.delay-1{animation-delay:.05s}.delay-2{animation-delay:.1s}
.delay-3{animation-delay:.15s}.delay-4{animation-delay:.2s}

/* ── DASHBOARD LINK BUTTON ── */
.btn-dashboard{
  display:inline-flex;align-items:center;gap:6px;
  padding:6px 14px;border-radius:99px;
  background:linear-gradient(135deg,#4f8ef7,#a78bfa);
  border:none;cursor:pointer;
  font-size:12px;font-weight:600;font-family:var(--font);
  color:#fff;letter-spacing:.02em;text-decoration:none;
  box-shadow:0 0 14px rgba(79,142,247,.35);
  transition:opacity .18s,box-shadow .18s;
}
.btn-dashboard:hover{opacity:.88;box-shadow:0 0 22px rgba(79,142,247,.55);color:#fff;text-decoration:none}
.btn-dashboard i{font-size:14px}


</style>
</head>
<body>

<form id="form1" runat="server">

<script type="text/javascript">
  // Mark this as the "Home" tab and keep a heartbeat in localStorage so other
  // tabs (e.g. the Quotation form) can detect the Welcome Menu is already open
  // and re-use / focus this tab instead of duplicating it.
  try { window.name = 'PSI_HOME'; } catch (e) {}
  (function () {
    function beat() { try { localStorage.setItem('psi_home_alive', String(Date.now())); } catch (e) {} }
    beat();
    setInterval(beat, 1500);
  })();
</script>

<div class="bg-mesh"></div>
<div class="grid-overlay"></div>

  <%-- HEADER — full-width (outside .wrap) so it spans the page like the
       Quotation app bar: logo + full company name + extra space + buttons right. --%>
  <header class="animate">
    <div class="logo">
      <a href="#" class="logo-icon" title="OneSource - Perfect Systems Integrator">
        <img src="images/logo.png" alt="Logo" />
      </a>
      <span class="company-name"><asp:Literal ID="litCompanyName" runat="server" Text=""></asp:Literal></span>
    </div>
    <div class="header-meta">
      <%-- Home button hidden on the menu page itself (you're already here). --%>
      <%-- Dashboard button removed: PSI22 has no Dashboard.aspx. Restore this block if a Dashboard page is added. --%>

          <a href="General/DB_CollectionCommandCenter.aspx" class="btn-dashboard" title="Collection Command Center">
    <i class="ti ti-layout-dashboard"></i> Dashboard
  </a>

      <div class="header-badge">
        <i class="ti ti-user" style="font-size:12px"></i>
        <asp:Literal ID="litUserName" runat="server" Text=""></asp:Literal>
      </div>
      <div class="header-badge">
        <i class="ti ti-login" style="font-size:12px"></i>
        <asp:Literal ID="litLoginDT" runat="server" Text=""></asp:Literal>
      </div>
      <a href="General/GN_Branch.aspx" target="_blank" class="header-badge" style="text-decoration:none;cursor:pointer" title="Branch">
        <i class="ti ti-git-branch" style="font-size:12px"></i>
        <asp:Literal ID="litBranch" runat="server" Text=""></asp:Literal>
      </a>
      <a href="Maintenance/TN_Change_Finyear.aspx" target="_blank" class="header-badge" style="text-decoration:none;cursor:pointer" title="Change Financial Year">
        <i class="ti ti-calendar" style="font-size:12px"></i>
        FY <asp:Literal ID="litFinYear" runat="server" Text=""></asp:Literal>
      </a>
      <button type="button" class="btn-theme" id="themeToggle" title="Toggle Light / Dark Mode" onclick="toggleTheme()">
        <i class="ti ti-moon" id="themeIcon"></i>
      </button>
      <a href="General/Logout.aspx" class="btn-logout" title="Logout">
        <i class="ti ti-logout"></i> Logout
      </a>
    </div>
  </header>

<div class="wrap">

  <%-- HERO --%>
  <div class="hero animate delay-1">
    <div class="hero-label" style="font-size:24px">
      <i class="ti ti-command" style="font-size:24px"></i> Central Command Centre
    </div>
    <h1 class="hero-title">Find any page,<br /><span>instantly.</span></h1>
    <p class="hero-sub">Search across all modules, reports, and tools in your enterprise system. Use filters or browse your favourites below.</p>

    <%-- SEARCH --%>
    <div class="search-wrap">
      <input class="search-box" id="searchBox" type="text"
        placeholder="Search pages, reports, module (sample 'invoice')"
        autocomplete="off" spellcheck="false"/>
      <i class="ti ti-search search-icon" id="searchIcon"></i>
      <span class="search-count" id="searchCount"></span>
      <button class="search-clear" id="searchClear" title="Clear" type="button">
        <i class="ti ti-x"></i>
      </button>

      <%-- RESULTS DROPDOWN --%>
      <div id="search-results">
        <div class="results-panel" id="resultsPanel"></div>
      </div>
    </div>

    <%-- SHORTCUT FILTERS — rendered dynamically by renderShortcuts()
         after modules load so only groups the user can actually access appear --%>
    <div class="shortcut-row" id="shortcuts">
      <span class="shortcut-pill active" data-filter="all"><i class="ti ti-layout-grid"></i> All</span>
    </div>
  </div>

  <%-- SECTIONS --%>
  <div class="sections">

    <%-- FAVOURITES --%>
    <div class="animate delay-2" id="fav-section">
      <div class="section-header">
        <div class="section-title" style="color:#f59e0b">
          <i class="ti ti-star-filled" style="color:#f59e0b"></i> Favourite Pages
        </div>
        <span class="section-count" id="fav-count">0</span>
      </div>
      <div class="card-grid grid-5" id="fav-grid">
        <div class="fav-empty" id="fav-empty">
          <i class="ti ti-star"></i>
          Click the &#9733; on any page card below to add it to your favourites
        </div>
      </div>
    </div>

    <%-- RECENT --%>
    <div class="animate delay-3">
      <div class="section-header">
        <div class="section-title">
          <i class="ti ti-clock" style="color:var(--accent)"></i> Recently Visited
        </div>
        <button class="see-all" type="button" id="recent-seeall" onclick="toggleRecent()">
          See all <i class="ti ti-arrow-right"></i>
        </button>
      </div>
      <div class="card-grid grid-3" id="recent-grid"></div>
    </div>

    <%-- MOST ACTIVE --%>
    <div class="animate delay-4">
      <div class="section-header">
        <div class="section-title">
          <i class="ti ti-flame" style="color:var(--accent5)"></i> Most Active Pages
        </div>
        <button class="see-all" type="button" id="active-seeall" onclick="toggleActive()">
          See all <i class="ti ti-arrow-right"></i>
        </button>
      </div>
      <div class="card-grid grid-3" id="active-grid"></div>
    </div>

    <%-- ALL MODULES --%>
    <div class="animate delay-4" id="all-section">
      <div class="section-header">
        <div class="section-title">
          <i class="ti ti-layout-grid" style="color:var(--accent2)"></i> All Modules
        </div>
        <span class="section-count" id="all-count"></span>
      </div>
      <div id="all-grid"></div>
    </div>

  </div>

  <footer>
    <span>Enterprise Portal v2.0 &mdash; 121 forms across 15 modules</span>
    <span id="clock" style="font-family:var(--mono)"></span>
  </footer>
</div>

<%-- TOAST --%>
<div id="toast">
  <i class="ti ti-check" id="toast-icon"></i>
  <span id="toast-msg"></span>
</div>

<%-- BACK TO TOP --%>
<button type="button" id="backToTop" title="Back to Top" onclick="scrollToTop()">
  <i class="ti ti-arrow-up"></i>
  <span class="tip">Back to Top</span>
</button>

</form>

<script type="text/javascript">
// ── DATA — loaded from aModuleMaster via SP_GetModules ───────────
let MODULES = [];   // populated in initPage() from DB

// ── Home-button target registration ──────────────────────────────
// Lets the transaction pages' Home button find & focus THIS Smart Navigation
// tab instead of opening a duplicate. window.name makes the tab targetable by
// name; the BroadcastChannel answers "here" so the caller knows one exists.
try {
  window.name = 'PSI_SmartNav';
  var _psiNavBC = new BroadcastChannel('psi_smartnav');
  _psiNavBC.onmessage = function (ev) {
    if (ev && ev.data === 'ping') {
      _psiNavBC.postMessage('here');
      try { window.focus(); } catch (x) {}
    }
  };
} catch (e) { /* BroadcastChannel unsupported — Home will just open a tab */ }
const MODULES_STATIC = [
  // kept as emergency fallback only — normally DB is the source of truth
  // ── Masters ──
  {id:100, name:'Company',                       module:'Masters',              icon:'ti-building',             color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Masters/Company.aspx',                                    visits:210},
  {id:101, name:'Item Attribute',                module:'Masters',              icon:'ti-tag',                  color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Masters/Item_Attribute.aspx',                             visits:88},
  {id:102, name:'Item Property',                 module:'Masters',              icon:'ti-list-check',           color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Masters/Item_Property.aspx',                              visits:76},
  {id:216, name:'Customer Property',             module:'Masters',              icon:'ti-user-check',           color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Masters/Customer_Property.aspx',                          visits:54},
  {id:224, name:'Ledger Attribute',              module:'Masters',              icon:'ti-book',                 color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Masters/Ledger_Attribute.aspx',                           visits:62},
  {id:327, name:'Form Property',                 module:'Masters',              icon:'ti-forms',                color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Masters/Form_Property.aspx',                              visits:47},
  {id:329, name:'Module Form Property',          module:'Masters',              icon:'ti-layout-grid',          color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Masters/Module_Form_Property.aspx',                       visits:39},
  {id:103, name:'Customer',                      module:'Masters',              icon:'ti-users',                color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Masters/Customer.aspx',                                   visits:312},
  {id:104, name:'Executive',                     module:'Masters',              icon:'ti-user-star',            color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Masters/Executive.aspx',                                  visits:143},
  {id:105, name:'Supplier',                      module:'Masters',              icon:'ti-truck',                color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Masters/Supplier.aspx',                                   visits:189},
  {id:106, name:'Department',                    module:'Masters',              icon:'ti-building-community',   color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Masters/Department.aspx',                                 visits:97},
  {id:281, name:'Designation',                   module:'Masters',              icon:'ti-id-badge',             color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Masters/Designation.aspx',                                visits:84},
  {id:107, name:'Branch',                        module:'Masters',              icon:'ti-git-branch',           color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Masters/Branch.aspx',                                     visits:121},
  {id:108, name:'Tax',                           module:'Masters',              icon:'ti-receipt-tax',          color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Masters/tax.aspx',                                        visits:108},
  {id:174, name:'Tax Area',                      module:'Masters',              icon:'ti-map-pin',              color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Masters/Tax_area.aspx',                                   visits:76},
  {id:109, name:'Machine Group',                 module:'Masters',              icon:'ti-cpu',                  color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Masters/Machine_group.aspx',                              visits:65},
  {id:110, name:'Machine Model',                 module:'Masters',              icon:'ti-device-desktop',       color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Masters/Machine_modal.aspx',                              visits:58},
  {id:167, name:'DDL Master',                    module:'Masters',              icon:'ti-list',                 color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Masters/Item_Property_DDLE.aspx',                         visits:44},
  {id:215, name:'Customer DDL Master',           module:'Masters',              icon:'ti-user-cog',             color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Masters/Customer_Property_DDLE.aspx',                     visits:37},
  {id:328, name:'Form DDL Master',               module:'Masters',              icon:'ti-forms',                color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Masters/Form_Property_DDLE.aspx',                         visits:33},
  {id:111, name:'Complaint',                     module:'Masters',              icon:'ti-message-report',       color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Masters/Complaint.aspx',                                  visits:92},
  {id:112, name:'Service Status',                module:'Masters',              icon:'ti-circle-check',         color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Masters/service_status.aspx',                             visits:68},
  {id:113, name:'Other Charge',                  module:'Masters',              icon:'ti-cash',                 color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Masters/other_charge.aspx',                               visits:55},
  {id:114, name:'UOM',                           module:'Masters',              icon:'ti-ruler',                color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Masters/uom.aspx',                                        visits:74},
  {id:115, name:'Item Single',                   module:'Masters',              icon:'ti-box',                  color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Masters/Item.aspx?SngMltid=1',                            visits:198},
  {id:233, name:'Item Multi',                    module:'Masters',              icon:'ti-packages',             color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Masters/Item.aspx?SngMltid=2',                            visits:176},
  {id:116, name:'Bank',                          module:'Masters',              icon:'ti-building-bank',        color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Masters/Bank.aspx',                                       visits:112},
  {id:117, name:'Country',                       module:'Masters',              icon:'ti-world',                color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Masters/country.aspx',                                    visits:41},
  {id:118, name:'Currency',                      module:'Masters',              icon:'ti-currency-dollar',      color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Masters/currency.aspx',                                   visits:63},
  {id:119, name:'Ports',                         module:'Masters',              icon:'ti-anchor',               color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Masters/ports.aspx',                                      visits:29},
  {id:120, name:'Stock Point',                   module:'Masters',              icon:'ti-map-pin-2',            color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Masters/stock_point.aspx',                                visits:87},
  {id:263, name:'HSN/SAC Master',                module:'Masters',              icon:'ti-file-code',            color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Masters/ComodityMaster.aspx',                             visits:95},
  {id:264, name:'Commodity Item Group',          module:'Masters',              icon:'ti-category',             color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Masters/CommodityItmGroup.aspx',                          visits:52},
  {id:303, name:'LedgerDDL Master',              module:'Masters',              icon:'ti-book-2',               color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Masters/Ledger_Property.aspx',                            visits:38},
  {id:304, name:'Ageing Definition - FA',        module:'Masters',              icon:'ti-calendar-stats',       color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Masters/AgeingDefinition.aspx',                           visits:46},
  {id:305, name:'Ageing Definition - Stock',     module:'Masters',              icon:'ti-calendar-time',        color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Masters/StockAgeingDefinition.aspx',                      visits:43},
  // ── Maintenance ──
  {id:122, name:'Opening Stock',                 module:'Maintenance',          icon:'ti-archive',              color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Maintenance/Opening_StockFinal.aspx',                     visits:134},
  {id:123, name:'Item Pricing [Branch]',         module:'Maintenance',          icon:'ti-currency-rupee',       color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Maintenance/Item_Pricing_Final.aspx',                     visits:118},
  {id:217, name:'Item Pricing [Common]',         module:'Maintenance',          icon:'ti-tag',                  color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Maintenance/Item_Pricing_Final.aspx?BranchCommon=1',      visits:102},
  {id:235, name:'Item Pricing [Bulk]',           module:'Maintenance',          icon:'ti-stack',                color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Maintenance/ItemPricing_Bulk.aspx',                       visits:89},
  {id:156, name:'Customer Item Rate',            module:'Maintenance',          icon:'ti-user-dollar',          color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Maintenance/TN_CustomerItemRate.aspx',                    visits:76},
  {id:171, name:'Change Financial Year',         module:'Maintenance',          icon:'ti-calendar-event',       color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Maintenance/TN_Change_Finyear.aspx',                      visits:55},
  {id:234, name:'Executive Target',              module:'Maintenance',          icon:'ti-target',               color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Maintenance/TN_Executives_Target.aspx',                   visits:61},
  // ── Design ──
  {id:229, name:'Master Formulation',            module:'Design',               icon:'ti-flask',                color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Maintenance/TN_ProductDesign.aspx',                       visits:98},
  {id:230, name:'Pre Costing',                   module:'Design',               icon:'ti-calculator',           color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Maintenance/TN_PreCosting.aspx',                          visits:87},
  // ── Manufacture ──
  {id:241, name:'Work Order',                    module:'Manufacture',          icon:'ti-clipboard-list',       color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Manufacture/TN_WorkOrder.aspx',                           visits:221},
  {id:243, name:'New Job Card',                  module:'Manufacture',          icon:'ti-file-plus',            color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Manufacture/TN_JobCard.aspx',                             visits:198},
  {id:249, name:'View Job Card',                 module:'Manufacture',          icon:'ti-file-search',          color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Manufacture/TN_MfgViewJobs.aspx',                         visits:176},
  {id:242, name:'Production Issues',             module:'Manufacture',          icon:'ti-arrow-bar-up',         color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Manufacture/TN_Production_Issues.aspx',                   visits:154},
  {id:246, name:'Production Entry',              module:'Manufacture',          icon:'ti-pencil',               color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Manufacture/TN_ProductionEntry.aspx',                     visits:167},
  {id:248, name:'Finished Goods Receipt',        module:'Manufacture',          icon:'ti-package-import',       color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Manufacture/TN_GoodsReceivedNote.aspx',                   visits:143},
  {id:244, name:'Production Return',             module:'Manufacture',          icon:'ti-arrow-back-up',        color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Manufacture/TN_Production_Return.aspx',                   visits:89},
  {id:265, name:'Production Expenses',           module:'Manufacture',          icon:'ti-report-money',         color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Manufacture/TN_Production_Expenses.aspx',                 visits:112},
  // ── Purchase ──
  {id:124, name:'Purchase Order',                module:'Purchase',             icon:'ti-shopping-bag',         color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Purchase/TN_Purchase_Order.aspx?id=0',                    visits:321},
  {id:125, name:'DC Purchase',                   module:'Purchase',             icon:'ti-truck-delivery',       color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Purchase/TN_DC_Purchase.aspx?id=0',                       visits:187},
  {id:126, name:'Purchase Bill',                 module:'Purchase',             icon:'ti-receipt',              color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Purchase/TN_Purchase_bill.aspx?id=0',                     visits:278},
  {id:127, name:'Purchase Receipt',              module:'Purchase',             icon:'ti-package-import',       color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Purchase/TN_Purchase_Receipt.aspx',                       visits:245},
  {id:128, name:'DC Purchase Return',            module:'Purchase',             icon:'ti-arrow-back-up',        color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Purchase/TN_DC_PurReturn.aspx',                           visits:98},
  {id:129, name:'Purchase Return',               module:'Purchase',             icon:'ti-package-export',       color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Purchase/TN_Purchase_Return.aspx',                        visits:134},
  {id:153, name:'Payment Voucher',               module:'Purchase',             icon:'ti-cash',                 color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Purchase/TN_Payment_Voucher.aspx',                        visits:298},
  // ── Sales ──
  {id:157, name:'Quotation',                     module:'Sales',                icon:'ti-file-description',     color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Sales/TN_Quotation.aspx',                                 visits:176},
  {id:130, name:'Sales Order',                   module:'Sales',                icon:'ti-shopping-cart',        color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Sales/TN_Sales_Order.aspx',                               visits:487},
  {id:131, name:'Sales Delivery',                module:'Sales',                icon:'ti-truck',                color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Sales/TN_Sales_Delivery.aspx',                            visits:312},
  {id:132, name:'Delivery Return',               module:'Sales',                icon:'ti-arrow-back-up',        color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Sales/TN_Delivery_Return.aspx',                           visits:89},
  {id:134, name:'Proforma Invoice',              module:'Sales',                icon:'ti-file-invoice',         color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Sales/TN_Proforma_Invoice.aspx',                          visits:134},
  {id:9001,name:'Proforma Invoice OLD',          module:'Sales',                icon:'ti-file-time',            color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Sales/TN_Proforma_Invoice_Old.aspx',                      visits:67},
  {id:133, name:'Invoice',                       module:'Sales',                icon:'ti-receipt',              color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Sales/TN_InvoiceV1.aspx?id=0',                            visits:445},
  {id:135, name:'Sales Return',                  module:'Sales',                icon:'ti-package-export',       color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Sales/TN_Sales_Return.aspx?id=0',                         visits:112},
  {id:152, name:'Receipt Voucher',               module:'Sales',                icon:'ti-cash',                 color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Sales/TN_Receipts.aspx',                                  visits:267},
  // ── Services ──
  {id:140, name:'MRN',                           module:'Services',             icon:'ti-device-desktop-check', color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./service/TN_MachineRec_Notes.aspx',                        visits:154},
  {id:141, name:'Job',                           module:'Services',             icon:'ti-briefcase',            color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./service/TN_JobCardDetails.aspx',                          visits:198},
  {id:145, name:'Spares Issue',                  module:'Services',             icon:'ti-tool',                 color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./service/TN_Spares_Issues.aspx',                           visits:132},
  {id:146, name:'Spares Return',                 module:'Services',             icon:'ti-arrow-back-up',        color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./service/TN_Spares_Return.aspx',                           visits:76},
  {id:143, name:'Machine Delivery',              module:'Services',             icon:'ti-truck',                color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./service/TN_Machine_Delivery.aspx',                        visits:143},
  {id:142, name:'Job Completion',                module:'Services',             icon:'ti-circle-check',         color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./service/TN_JobCardDetails.aspx?PFlag=1',                  visits:167},
  // ── Stock ──
  {id:121, name:'Physical Stock',                module:'Stock',                icon:'ti-clipboard-check',      color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Maintenance/Physical_StockFinal.aspx',                    visits:212},
  {id:136, name:'Stock Out Stock Point',         module:'Stock',                icon:'ti-arrow-bar-up',         color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Stock/TN_Stock_Outward_Stock.aspx',                       visits:178},
  {id:137, name:'Stock In Stock Point',          module:'Stock',                icon:'ti-arrow-bar-down',       color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./stock/TN_StockInbranch.aspx?pathflag=1',                  visits:165},
  {id:226, name:'Stock Request',                 module:'Stock',                icon:'ti-clipboard-text',       color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Stock/TN_Stock_Request.aspx',                             visits:98},
  {id:138, name:'Stock Out Branch',              module:'Stock',                icon:'ti-git-branch',           color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Stock/TN_Stock_Outward_Branch.aspx',                      visits:143},
  {id:139, name:'Stock In Branch',               module:'Stock',                icon:'ti-git-branch',           color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./stock/TN_StockInbranches.aspx?pathflag=1',                visits:132},
  {id:159, name:'Ad-hoc Stock Out',              module:'Stock',                icon:'ti-package-export',       color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./stock/TN_AdhocStock_Out.aspx',                            visits:89},
  {id:160, name:'Ad-hoc Stock In',               module:'Stock',                icon:'ti-package-import',       color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./stock/TN_AdhocStock_IN.aspx',                             visits:94},
  {id:158, name:'Stock Modification',            module:'Stock',                icon:'ti-pencil',               color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./stock/TN_Stock_Modification.aspx',                        visits:76},
  {id:257, name:'Item Conversion',               module:'Stock',                icon:'ti-arrows-exchange',      color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./admin/AM_Item_Conversion.aspx',                           visits:65},
  // ── GSTR ──
  {id:331, name:'GSTR2B Download',               module:'GSTR',                 icon:'ti-cloud-download',       color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Purchase/GSTR2B.aspx',                                    visits:87},
  {id:333, name:'GSTR2B Reconciliation',         module:'GSTR',                 icon:'ti-arrows-exchange',      color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Purchase/TN_GSTR2B_Reconciliation.aspx',                  visits:74},
  {id:300, name:'GSTR1 Filing',                  module:'GSTR',                 icon:'ti-file-invoice',         color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Admin/GSTRFiling.aspx',                                   visits:68},
  // ── Finance ──
  {id:151, name:'Ledger Master',                 module:'Finance',              icon:'ti-book',                 color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./FA/TN_Ledger_Master.aspx',                                visits:234},
  {id:147, name:'Ledger Type',                   module:'Finance',              icon:'ti-bookmark',             color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./FA/TN_Ledger_Type.aspx',                                  visits:112},
  {id:148, name:'Openings',                      module:'Finance',              icon:'ti-database-import',      color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./FA/TN_Opening_Ledger.aspx',                               visits:87},
  {id:149, name:'Voucher Type',                  module:'Finance',              icon:'ti-file-invoice',         color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./FA/TN_Voucher_Type.aspx',                                 visits:98},
  {id:150, name:'Voucher',                       module:'Finance',              icon:'ti-file-dollar',          color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./FA/TN_Voucher.aspx',                                      visits:356},
  {id:225, name:'Bank Reconciliation',           module:'Finance',              icon:'ti-building-bank',        color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./FA/TN_BankReconciliation.aspx',                           visits:187},
  {id:308, name:'Transaction Reconciliation',    module:'Finance',              icon:'ti-arrows-exchange',      color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./FA/TN_TransactionReconciliation.aspx',                    visits:145},
  {id:319, name:'Audit',                         module:'Finance',              icon:'ti-shield-check',         color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./admin/AM_AuditingFacility.aspx',                          visits:123},
  {id:335, name:'Bank Statement Upload',         module:'Finance',              icon:'ti-upload',               color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./FA/BankStatementUpload.aspx',                             visits:98},
  // ── Upload to Voucher ──
  {id:336, name:'File Uploader',                 module:'Upload to Voucher',    icon:'ti-file-upload',          color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./Admin/A_DuplicationCheck.aspx',                           visits:67},
  {id:337, name:'Voucher Template',              module:'Upload to Voucher',    icon:'ti-template',             color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./Admin/CreateTemplate.aspx',                               visits:54},
  {id:338, name:'Voucher Upload',                module:'Upload to Voucher',    icon:'ti-cloud-upload',         color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./Admin/AM_UploadedFilesaspx.aspx',                         visits:72},
  {id:339, name:'Pending Voucher Files',         module:'Upload to Voucher',    icon:'ti-clock',                color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./Admin/AM_PendingVoucherFiles.aspx',                       visits:48},
  // ── General Transaction ──
  {id:155, name:'General Inward',                module:'Gen Trans',            icon:'ti-package-import',       color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./GeneralInOut/General_Inward.aspx',                        visits:134},
  {id:154, name:'General Delivery',              module:'Gen Trans',            icon:'ti-truck-delivery',       color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./GeneralInOut/General_Delivery.aspx',                      visits:118},
  // ── Web Sales ──
  {id:9002,name:'Invoice',                       module:'Web Sales',            icon:'ti-receipt',              color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./WebSales/TN_OnlineSaleOrders.aspx?pathflag=1',            visits:89},
  {id:218, name:'Despatch Advice',               module:'Web Sales',            icon:'ti-send',                 color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./WebSales/TN_Despatch_Advice.aspx',                        visits:76},
  // ── Admin ──
  {id:9010,name:'Change Password',               module:'Admin',                icon:'ti-lock',                 color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./admin/AM_Change_Pwd.aspx',                                visits:245},
  {id:9011,name:'Executive Group Assign',        module:'Admin',                icon:'ti-users-group',          color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./admin/AM_Group_ExeAssign.aspx',                           visits:87},
  {id:9012,name:'Group Rights',                  module:'Admin',                icon:'ti-shield',               color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./admin/UserGroupRights.aspx',                              visits:134},
  {id:9013,name:'User Rights',                   module:'Admin',                icon:'ti-user-shield',          color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./admin/AM_User_rights.aspx',                               visits:167},
  {id:9014,name:'User Group',                    module:'Admin',                icon:'ti-users',                color:'#a78bfa', bg:'rgba(167,139,250,.12)', path:'./admin/User_Group.aspx',                                   visits:112},
  {id:9015,name:'Ledger Merging',                module:'Admin',                icon:'ti-git-merge',            color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./admin/AM_LedgerMerging.aspx',                             visits:48},
  {id:175, name:'Ledger Binding',                module:'Admin',                icon:'ti-link',                 color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./FA/TN_Ledger_Binding.aspx',                               visits:43},
  {id:9016,name:'FA - Carry Forward',            module:'Admin',                icon:'ti-arrow-forward',        color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./FA/TN_FA_CarryForward.aspx',                              visits:67},
  {id:9017,name:'Stock - Carry Forward',         module:'Admin',                icon:'ti-stack-forward',        color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Admin/StockCarryForward.aspx',                            visits:59},
  {id:9018,name:'Property Regrouping',           module:'Admin',                icon:'ti-category-2',           color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./admin/AM_PropertyReGrouping.aspx',                        visits:38},
  {id:9019,name:'Attribute Regrouping',          module:'Admin',                icon:'ti-adjustments-horizontal',color:'#a78bfa',bg:'rgba(167,139,250,.12)', path:'./admin/AM_AttributeReGrouping.aspx',                       visits:34},
  {id:9020,name:'Customer Merging',              module:'Admin',                icon:'ti-users',                color:'#34d399', bg:'rgba(52,211,153,.12)',  path:'./admin/AM_CustomerMerging.aspx',                           visits:45},
  {id:9021,name:'Vasool Settings',               module:'Admin',                icon:'ti-settings',             color:'#f472b6', bg:'rgba(244,114,182,.12)', path:'./admin/VasoolSettings.aspx',                               visits:72},
  {id:9022,name:'Vasool Upload History',         module:'Admin',                icon:'ti-history',              color:'#fb923c', bg:'rgba(251,146,60,.12)',  path:'./admin/VasoolUploadHistory.aspx',                          visits:58},
  {id:285, name:'aOptions Settings',             module:'Admin',                icon:'ti-adjustments',          color:'#fbbf24', bg:'rgba(251,191,36,.12)',  path:'./Masters/OptionSettings.aspx',                             visits:81},
  {id:9023,name:'Logo Conversion',               module:'Admin',                icon:'ti-photo',                color:'#4f8ef7', bg:'rgba(79,142,247,.12)',  path:'./Masters/Logo.aspx',                                       visits:36},
];  // end MODULES_STATIC

let favourites        = [];
let allowedModuleIds  = [];   // base module IDs where exec can open the Form
let allowedReportIds  = [];   // base module IDs where exec has Report rights
let hasRightsFilter   = false; // false = admin/supervisor → show everything
let recentData        = [];   // [{id, minAgo}, ...]  — loaded from DB
let activeData        = [];   // [{id, count},  ...]  — loaded from DB
let activeFilter      = 'all';

// Convert minutes-since-visit to a human-readable "ago" string
function formatAgo(min) {
  min = parseInt(min, 10) || 0;
  if (min <   2) return 'Just now';
  if (min <  60) return min + ' min ago';
  if (min < 120) return '1 hr ago';
  if (min < 1440) return Math.round(min / 60) + ' hrs ago';
  if (min < 2880) return 'Yesterday';
  return Math.round(min / 1440) + ' days ago';
}

// Returns the subset of MODULES the current user is allowed to see.
// GetUserModules returns "formIds|reportIds" — pipe-separated two CSV lists.
//   hasRightsFilter = false → admin/supervisor → show everything (no filter).
//   Form cards  : visible when baseId is in allowedModuleIds.
//   Report cards: visible ONLY when baseId is in allowedReportIds
//                 (separate report right, independent of form view right).
function visibleMods() {
  if (!hasRightsFilter) return MODULES; // admin: show all forms + all reports
  return MODULES.filter(function(m) {
    var baseId   = m.baseId || m.id;
    var isReport = m.cardType && m.cardType !== 'form';
    if (isReport) {
      return allowedReportIds.includes(baseId);   // Report card: needs report right
    } else {
      return allowedModuleIds.includes(baseId);   // Form card: needs view right
    }
  });
}

// Generic fetch helper — returns a Promise.
function fetchService(url, body) {
  return fetch(url, {
    method: 'POST',
    headers: {'Content-Type': 'application/json; charset=utf-8'},
    body: body ? JSON.stringify(body) : '{}'
  }).then(function(r){ return r.json(); }).catch(function(){ return {d:''}; });
}

// Fire-and-forget helper for toggle calls (add / remove favourite).
function callService(url, body, done) {
  fetchService(url, body).then(done || function(){});
}

// Load all 5 data sources in parallel on page load.
function initPage() {
  Promise.all([
    fetchService('./WebService/SearchList.asmx/GetModules'),        // [0] module list from aModuleMaster
    fetchService('./WebService/SearchList.asmx/GetUserModules'),    // [1] allowed ModuleIDs from aPrivileges
    fetchService('./WebService/SearchList.asmx/GetUserFavourites'), // [2] favourite ModuleIDs
    fetchService('./WebService/SearchList.asmx/GetRecentPages'),    // [3] recently visited
    fetchService('./WebService/SearchList.asmx/GetMostActivePages') // [4] most active (last 30 days)
  ]).then(function(results) {

    // [0] Module master — JSON array from SP_GetModules (zModules table)
    var modJson = (results[0] && results[0].d) ? results[0].d : '[]';
    console.log('[PSI] GetModules raw (first 300 chars):', modJson.substring(0, 300));
    try { MODULES = JSON.parse(modJson); } catch(e) {
      console.warn('[PSI] GetModules JSON.parse failed:', e.message, '— using MODULES_STATIC');
      MODULES = MODULES_STATIC;
    }
    if (!MODULES || MODULES.length === 0) {
      console.warn('[PSI] GetModules returned empty array — using MODULES_STATIC');
      MODULES = MODULES_STATIC;
    }

    // [1] Allowed modules — format: "formIds|reportIds" (pipe-separated)
    //   Empty string → admin/supervisor → hasRightsFilter stays false → show all.
    var mRaw = (results[1] && results[1].d) ? results[1].d : '';
    if (mRaw) {
      hasRightsFilter  = true;
      var mParts       = mRaw.split('|');
      allowedModuleIds = mParts[0] ? mParts[0].split(',').map(Number) : [];
      allowedReportIds = mParts[1] ? mParts[1].split(',').map(Number) : [];
    } else {
      hasRightsFilter  = false;
      allowedModuleIds = [];
      allowedReportIds = [];
    }

    // [2] Favourites
    var fCsv = (results[2] && results[2].d) ? results[2].d : '';
    favourites = fCsv ? fCsv.split(',').map(Number) : [];

    // [3] Recently visited — CSV: "moduleId|minutesAgo,..."
    var rCsv = (results[3] && results[3].d) ? results[3].d : '';
    recentData = rCsv ? rCsv.split(',').map(function(s) {
      var p = s.split('|');
      return { id: parseInt(p[0], 10), minAgo: parseInt(p[1] || '0', 10) };
    }) : [];

    // [4] Most active — CSV: "moduleId|visitCount,..."
    var aCsv = (results[4] && results[4].d) ? results[4].d : '';
    activeData = aCsv ? aCsv.split(',').map(function(s) {
      var p = s.split('|');
      return { id: parseInt(p[0], 10), count: parseInt(p[1] || '0', 10) };
    }) : [];

    // ── DIAGNOSTICS (open browser F12 → Console to inspect) ────────
    console.log('[PSI] MODULES source:', MODULES === MODULES_STATIC ? 'STATIC fallback' : 'DB (' + MODULES.length + ' entries)');
    console.log('[PSI] MODULES sample (first 3):', MODULES.slice(0,3).map(function(m){return {id:m.id,name:m.name,module:m.module};}));
    console.log('[PSI] hasRightsFilter:', hasRightsFilter);
    console.log('[PSI] allowedModuleIds (' + allowedModuleIds.length + '):', allowedModuleIds.slice(0,10));
    console.log('[PSI] allowedReportIds (' + allowedReportIds.length + '):', allowedReportIds.slice(0,10));
    console.log('[PSI] visibleMods count:', visibleMods().length);
    var groupsFound = {};
    visibleMods().forEach(function(m){ groupsFound[m.module || '(empty)'] = (groupsFound[m.module || '(empty)'] || 0) + 1; });
    console.log('[PSI] Module groups in visible data:', groupsFound);
    console.log('[PSI] favourites:', favourites);
    console.log('[PSI] recentData:', recentData);
    console.log('[PSI] activeData:', activeData);
    // ───────────────────────────────────────────────────────────────

    renderShortcuts();
    renderFavs();
    renderRecent();
    renderActive();
    renderAll();
  });
}

// Re-pull ONLY the activity panels (Recently Visited + Most Active) from the DB
// and re-render them — used when the dashboard tab regains focus after the user
// opened pages elsewhere, so those visits appear WITHOUT a manual double-refresh.
var _lastActivityRefresh = 0;
function refreshActivity() {
  if (!MODULES || MODULES.length === 0) return;            // initial load not done yet
  var now = Date.now();
  if (now - _lastActivityRefresh < 1500) return;           // throttle rapid double-fires
  _lastActivityRefresh = now;
  Promise.all([
    fetchService('./WebService/SearchList.asmx/GetRecentPages'),
    fetchService('./WebService/SearchList.asmx/GetMostActivePages')
  ]).then(function (results) {
    var rCsv = (results[0] && results[0].d) ? results[0].d : '';
    recentData = rCsv ? rCsv.split(',').map(function (s) {
      var p = s.split('|'); return { id: parseInt(p[0], 10), minAgo: parseInt(p[1] || '0', 10) };
    }) : [];
    var aCsv = (results[1] && results[1].d) ? results[1].d : '';
    activeData = aCsv ? aCsv.split(',').map(function (s) {
      var p = s.split('|'); return { id: parseInt(p[0], 10), count: parseInt(p[1] || '0', 10) };
    }) : [];
    renderRecent();
    renderActive();
  });
}

// When the user returns to the Central Command tab (after opening pages in other
// tabs) refresh the activity panels. Covers tab-switch, window focus, and pages
// restored from the browser's back-forward cache.
document.addEventListener('visibilitychange', function () {
  if (document.visibilityState === 'visible') refreshActivity();
});
window.addEventListener('focus', refreshActivity);
window.addEventListener('pageshow', function (e) { if (e.persisted) refreshActivity(); });

// ── HELPERS ──────────────────────────────────────────────────────
function byId(id){return MODULES.find(m=>m.id===id)}
// Match a tracked ModuleID to its card. Recent/Active store the BaseModuleID,
// so match baseId first, then fall back to the card id (they are equal for most
// pages, but differ for some e.g. Sales Order — without this those entries would
// silently disappear from Recently Visited / Most Active).
function byModuleId(mid){return MODULES.find(function(m){return (m.baseId!=null&&m.baseId===mid)||m.id===mid;})}
function isFav(id){return favourites.includes(id)}
function toggleFav(id,e){
  e.stopPropagation();e.preventDefault();
  if(isFav(id)){
    favourites=favourites.filter(function(f){return f!==id;});
    showToast('Removed from favourites','ti-star');
    callService('./WebService/SearchList.asmx/RemoveUserFavourite',{moduleId:id},function(){});
  }else{
    favourites.push(id);
    showToast('Added to favourites \u2605','ti-star-filled');
    callService('./WebService/SearchList.asmx/AddUserFavourite',{moduleId:id},function(){});
  }
  renderFavs();renderAll(activeFilter, true);
  // Refresh the star inside the open search dropdown (keeps keyboard focus row)
  if(searchResults.style.display==='block'){
    var keepIdx=focusIdx;
    doSearch(searchBox.value);
    focusIdx=keepIdx;
    var items=resultsPanel.querySelectorAll('.result-item');
    if(focusIdx>=0&&items.length)updateFocus(items);
  }
}

function navigate(page, name) {
  var m = MODULES.find(function(x){ return x.path === page; });
  if (m) {
    // NOTE: DB tracking is handled by pagetracker.js when the opened page loads
    // (single source of truth). Tracking here as well would double-count every
    // open (counts climbing 2,4,6…). We only update the local UI optimistically.

    // Update recentData locally so UI reflects the click immediately
    var ri = recentData.findIndex(function(r){ return r.id === m.id; });
    if (ri > -1) recentData.splice(ri, 1);
    recentData.unshift({ id: m.id, minAgo: 0 });
    if (recentData.length > 6) recentData.pop();

    // Update activeData count locally
    var ai = activeData.find(function(a){ return a.id === m.id; });
    if (ai) { ai.count++; } else { activeData.push({ id: m.id, count: 1 }); }
    activeData.sort(function(a, b){ return b.count - a.count; });

    renderRecent();
    renderActive();   // ← update Most Active panel immediately on every click
  }
  window.open(page, '_blank');
}

// ── RENDER HELPERS ───────────────────────────────────────────────
function favBtn(id){
  return '<button class="m-card-fav '+(isFav(id)?'starred':'')+'" onclick="toggleFav('+id+',event)" title="'+(isFav(id)?'Remove favourite':'Add to favourites')+'">'
    +'<i class="ti '+(isFav(id)?'ti-star-filled':'ti-star')+'"></i>'
    +'</button>';
}

// cardType badge: 'form' = no badge, 'report' = small "Report" label, 'report2' = "Report 2"
function cardTypeBadge(m) {
  if (!m.cardType || m.cardType === 'form') return '';
  var label = (m.cardType === 'report2') ? 'Report 2' : 'Report';
  return '<span class="m-card-type-badge">'
    + '<i class="ti ti-chart-bar"></i> ' + label
    + '</span>';
}

function moduleCard(m){
  return '<a class="m-card' + (m.cardType && m.cardType !== 'form' ? ' m-card-report' : '') + '"'
    +' href="'+m.path+'" onclick="navigate(\''+m.path+'\',\''+m.name+'\');return false;"'
    +' style="--card-accent:'+m.bg+'">'
    +'<div class="m-card-icon" style="background:'+m.bg+';color:'+m.color+'">'
    +  '<i class="ti '+m.icon+'"></i>'
    +'</div>'
    +'<div class="m-card-name">'+m.name+'</div>'
    +'<div class="m-card-module">'+m.module+'</div>'
    + cardTypeBadge(m)
    + favBtn(m.id)
    +'</a>';
}

// ── RENDER FAVS ──────────────────────────────────────────────────
function renderFavs(){
  const grid=document.getElementById('fav-grid');
  document.getElementById('fav-count').textContent=favourites.length;
  if(favourites.length===0){
    grid.innerHTML='<div class="fav-empty" id="fav-empty"><i class="ti ti-star"></i>Click the \u2605 on any page card to add it to favourites</div>';
    return;
  }
  grid.innerHTML=favourites.map(function(id){var m=byId(id);return m?moduleCard(m):''}).join('');
}

// ── RENDER RECENT ─────────────────────────────────────────────────
function renderRecent(){
  const grid = document.getElementById('recent-grid');
  if (recentData.length === 0) {
    grid.innerHTML = '<div style="color:var(--text3);font-size:13px;padding:20px 4px;grid-column:1/-1">'
      + '<i class="ti ti-clock" style="margin-right:6px"></i>No recent pages yet — start navigating!</div>';
    return;
  }
  var data = recentExpanded ? recentData : recentData.slice(0, 6);
  grid.innerHTML = data.map(function(r) {
    const m = byId(r.id); if (!m) return '';
    return '<a class="r-card" href="' + m.path + '" onclick="navigate(\'' + m.path + '\',\'' + m.name + '\');return false;">'
      + '<div class="r-card-icon" style="background:' + m.bg + ';color:' + m.color + '"><i class="ti ' + m.icon + '"></i></div>'
      + '<div class="r-card-body">'
      + '<div class="r-card-name">' + m.name + '</div>'
      + '<div class="r-card-meta">' + m.module + '</div>'
      + '</div>'
      + '<span class="r-card-time">' + formatAgo(r.minAgo) + '</span>'
      + '</a>';
  }).join('');
  updateSeeAll('recent-seeall', recentData.length, recentExpanded);
}

// Toggle state + handlers for the "See all / Show less" buttons
var recentExpanded = false;
var activeExpanded = false;
var activeFullCount = 0;
function toggleRecent(){
  recentExpanded = !recentExpanded;
  renderRecent();
  if (recentExpanded && recentData.length <= 6)
    showToast('Showing all ' + recentData.length + ' recent page' + (recentData.length === 1 ? '' : 's'), 'ti-clock');
}
function toggleActive(){
  activeExpanded = !activeExpanded;
  renderActive();
  if (activeExpanded && activeFullCount <= 6)
    showToast('Showing all ' + activeFullCount + ' active page' + (activeFullCount === 1 ? '' : 's'), 'ti-flame');
}
function updateSeeAll(btnId, total, expanded){
  var btn = document.getElementById(btnId);
  if (!btn) return;
  btn.style.display = '';                                   // always visible
  btn.innerHTML = expanded
    ? 'Show less <i class="ti ti-arrow-up"></i>'
    : 'See all <i class="ti ti-arrow-right"></i>';
}

// ── RENDER ACTIVE ─────────────────────────────────────────────────
function renderActive(){
  var list;

  if (activeData.length > 0) {
    // Use real DB visit counts
    list = activeData.map(function(a) {
      var m = byId(a.id); if (!m) return null;
      return { m: m, count: a.count };
    }).filter(Boolean);
  } else {
    // Fallback: sort by hardcoded visits until user starts navigating
    list = [].concat(visibleMods())
      .sort(function(a, b){ return b.visits - a.visits; })
      .map(function(m){ return { m: m, count: m.visits }; });
  }

  if (list.length === 0) {
    document.getElementById('active-grid').innerHTML =
      '<div style="color:var(--text3);font-size:13px;padding:20px 4px">'
      + '<i class="ti ti-flame" style="margin-right:6px"></i>No activity data yet.</div>';
    return;
  }

  var fullCount = list.length;
  activeFullCount = fullCount;                     // remember for the See all / Show less toggle
  if (!activeExpanded) list = list.slice(0, 6);   // collapsed → top 6, expanded → all
  const max  = list[0].count || 1;
  const grid = document.getElementById('active-grid');
  grid.innerHTML = list.map(function(item, i) {
    var m = item.m, count = item.count;
    return '<a class="a-card" href="' + m.path + '" onclick="navigate(\'' + m.path + '\',\'' + m.name + '\');return false;">'
      + '<div class="a-rank ' + (i < 3 ? 'top' : '') + '">' + (i + 1) + '</div>'
      + '<div class="a-icon" style="background:' + m.bg + ';color:' + m.color + '"><i class="ti ' + m.icon + '"></i></div>'
      + '<div class="a-body">'
      + '<div class="a-name">' + m.name + '</div>'
      + '<div class="a-bar-wrap"><div class="a-bar" style="width:0%;background:' + m.color + '" data-w="' + Math.round(count / max * 100) + '"></div></div>'
      + '</div>'
      + '<span class="a-count">' + count + '</span>'
      + '</a>';
  }).join('');

  setTimeout(function(){
    document.querySelectorAll('.a-bar').forEach(function(b){ b.style.width = b.dataset.w + '%'; });
  }, 200);

  updateSeeAll('active-seeall', fullCount, activeExpanded);
}

// ── GROUP META — icon + accent colour for each category header ───
const GROUP_META = {
  'Masters':           { icon:'ti-database',          color:'var(--accent)'  },
  'Maintenance':       { icon:'ti-tool',              color:'var(--accent3)' },
  'Design':            { icon:'ti-flask',             color:'var(--accent2)' },
  'Manufacture':       { icon:'ti-cpu',               color:'var(--accent5)' },
  'Purchase':          { icon:'ti-shopping-bag',      color:'var(--accent4)' },
  'Sales':             { icon:'ti-shopping-cart',     color:'var(--accent3)' },
  'Services':          { icon:'ti-briefcase',         color:'var(--accent)'  },
  'Stock':             { icon:'ti-package',           color:'var(--accent2)' },
  'GSTR':              { icon:'ti-file-invoice',      color:'var(--accent4)' },
  'Finance':           { icon:'ti-cash',              color:'var(--accent5)' },
  'Upload to Voucher': { icon:'ti-upload',            color:'var(--accent2)' },
  'Gen Trans':         { icon:'ti-arrows-exchange',   color:'var(--accent3)' },
  'Web Sales':         { icon:'ti-world',             color:'var(--accent)'  },
  'Admin':             { icon:'ti-shield',            color:'var(--accent4)' }
};
const GROUP_ORDER = Object.keys(GROUP_META);

// ── TOGGLE a sub-panel open / collapsed ──────────────────────────
function toggleSubPanel(header) {
  var panel = header.parentElement;
  var isCollapsed = panel.classList.contains('collapsed');

  // Collapse all other open panels first (accordion behaviour)
  document.querySelectorAll('#all-grid .sub-panel:not(.collapsed)').forEach(function(p) {
    if (p !== panel) p.classList.add('collapsed');
  });

  // Toggle the clicked panel
  panel.classList.toggle('collapsed', !isCollapsed);
}

// ── SWITCH FORMS / REPORTS TAB ───────────────────────────────────
function switchTab(tabBarId, pane, btn) {
  // Deactivate all tabs in this bar
  var bar = document.getElementById(tabBarId);
  bar.querySelectorAll('.tab-btn').forEach(function(b){ b.classList.remove('active'); });
  // Activate clicked tab
  btn.classList.add('active');
  // Hide all panes for this group
  ['forms','reports'].forEach(function(p){
    var el = document.getElementById(tabBarId + '-' + p);
    if (el) el.classList.remove('active');
  });
  // Show selected pane
  var target = document.getElementById(tabBarId + '-' + pane);
  if (target) target.classList.add('active');
}

// ── RENDER ALL ────────────────────────────────────────────────────
// Groups modules by their actual .module value (dynamic — works for any
// Modulegroup values that come from the DB, not just the hardcoded GROUP_ORDER).
// Within each group, Form cards and Report cards are shown in separate
// sub-sections so they are easy to distinguish at a glance.
function renderAll(filter, preserveOpen) {
  filter = filter || 'all';
  const vm = visibleMods();

  // Keep currently-expanded panels ONLY when explicitly asked (e.g. toggling a
  // favourite ★ re-renders but shouldn't collapse the open group). When the
  // user clicks a filter chip we do NOT preserve — so "All" collapses
  // everything and a category chip expands just that group.
  var openIds = preserveOpen ? Array.prototype.map.call(
    document.querySelectorAll('#all-grid .sub-panel:not(.collapsed)'),
    function (p) { return p.id; }
  ) : [];

  // Also remember which Forms/Reports tab was active in each group, so a
  // re-render (e.g. toggling a favourite ★) doesn't snap every group back to
  // Forms — the user stays on the tab they were viewing.
  var activeTabs = {};
  if (preserveOpen) {
    Array.prototype.forEach.call(
      document.querySelectorAll('#all-grid .tab-pane.active'),
      function (pane) {
        var mt = pane.id.match(/^(tabs-.+)-(forms|reports)$/);
        if (mt) activeTabs[mt[1]] = mt[2];
      });
  }

  // Apply filter first
  var filtered = (filter === 'all')
    ? vm
    : vm.filter(function(m){ return m.module === filter; });

  // Update badge with accurate count immediately
  document.getElementById('all-count').textContent = filtered.length + ' pages';

  if (filtered.length === 0) {
    document.getElementById('all-grid').innerHTML =
      '<div style="color:var(--text3);font-size:13px;padding:20px 0">'
      + '<i class="ti ti-mood-empty" style="margin-right:6px"></i>'
      + (vm.length === 0 ? 'No pages loaded — check DB connection or browser console.'
                         : 'No pages in this category.')
      + '</div>';
    return;
  }

  // Build a map of group → modules using ACTUAL .module values from the data.
  // This handles any Modulegroup spelling/casing the DB returns.
  var groupMap = {};
  var seenOrder = [];
  filtered.forEach(function(m) {
    var grp = (m.module && m.module.trim()) ? m.module : 'Other';
    if (!groupMap[grp]) { groupMap[grp] = []; seenOrder.push(grp); }
    groupMap[grp].push(m);
  });

  // Sort groups: known GROUP_ORDER entries first (in order), then unknowns A-Z
  seenOrder.sort(function(a, b) {
    var ia = GROUP_ORDER.indexOf(a), ib = GROUP_ORDER.indexOf(b);
    if (ia >= 0 && ib >= 0) return ia - ib;
    if (ia >= 0) return -1;
    if (ib >= 0) return  1;
    return a.localeCompare(b);
  });

  var html = '';
  seenOrder.forEach(function(grp) {
    var mods = groupMap[grp];
    if (!mods || mods.length === 0) return;

    // Split cards: Forms (cardType = 'form' or absent) vs Reports (everything else)
    var forms   = mods.filter(function(m){ return !m.cardType || m.cardType === 'form'; });
    var reports = mods.filter(function(m){ return m.cardType && m.cardType !== 'form'; });
    var hasReports = reports.length > 0;
    var hasForms   = forms.length > 0;

    var meta    = GROUP_META[grp] || { icon:'ti-apps', color:'var(--text2)' };
    var panelId = 'grp-' + grp.replace(/\s+/g, '_');

    // Expand when a specific category filter is chosen (#1), or keep a panel
    // that was already open (#3); otherwise start collapsed.
    var startOpen = (filter !== 'all') || (openIds.indexOf(panelId) >= 0);

    // Header count badge: "6 forms  2 reports" when both exist, else "N pages"
    var countBadge = hasReports
      ? forms.length + ' forms &middot; ' + reports.length + ' reports'
      : mods.length + ' pages';

    html += '<div class="sub-panel' + (startOpen ? '' : ' collapsed') + '" id="' + panelId + '">'
      + '<div class="sub-panel-header" onclick="toggleSubPanel(this)">'
      +   '<div class="sub-panel-title">'
      +     '<i class="ti ' + meta.icon + '" style="color:' + meta.color + '"></i>'
      +     '<span>' + grp + '</span>'
      +     '<span class="sub-panel-count">' + countBadge + '</span>'
      +   '</div>'
      +   '<i class="ti ti-chevron-down sub-panel-chevron"></i>'
      + '</div>'
      + '<div class="sub-panel-body">';

    // ── Tab bar (only when BOTH forms AND reports exist) ────────────
    if (hasForms && hasReports) {
      var tabId = 'tabs-' + panelId;
      // Preserve the active Forms/Reports tab across re-renders (e.g. favourite
      // toggle); default to Forms on a fresh render or filter change.
      var activePane = (preserveOpen && activeTabs[tabId]) ? activeTabs[tabId] : 'forms';
      var formsOn    = (activePane !== 'reports');
      var reportsOn  = (activePane === 'reports');
      html += '<div class="tab-bar" id="' + tabId + '">'
        + '<button type="button" class="tab-btn' + (formsOn ? ' active' : '') + '" onclick="switchTab(\'' + tabId + '\',\'forms\',this)">'
        +   '<i class="ti ti-layout-grid"></i> Forms'
        +   '<span class="tab-pill">' + forms.length + '</span>'
        + '</button>'
        + '<button type="button" class="tab-btn report' + (reportsOn ? ' active' : '') + '" onclick="switchTab(\'' + tabId + '\',\'reports\',this)">'
        +   '<i class="ti ti-chart-bar"></i> Reports'
        +   '<span class="tab-pill">' + reports.length + '</span>'
        + '</button>'
        + '</div>'
        + '<div class="tab-pane' + (formsOn ? ' active' : '') + '" id="' + tabId + '-forms">'
        +   '<div class="card-grid grid-5">' + forms.map(function(m){ return moduleCard(m); }).join('') + '</div>'
        + '</div>'
        + '<div class="tab-pane' + (reportsOn ? ' active' : '') + '" id="' + tabId + '-reports">'
        +   '<div class="card-grid grid-5">' + reports.map(function(m){ return moduleCard(m); }).join('') + '</div>'
        + '</div>';
    } else if (hasForms) {
      html += '<div class="card-grid grid-5">'
        + forms.map(function(m){ return moduleCard(m); }).join('')
        + '</div>';
    } else if (hasReports) {
      html += '<div class="card-grid grid-5">'
        + reports.map(function(m){ return moduleCard(m); }).join('')
        + '</div>';
    }

    html += '</div></div>'; // close sub-panel-body + sub-panel
  });

  document.getElementById('all-grid').innerHTML = html;
}

// ── SEARCH ────────────────────────────────────────────────────────
const searchBox=document.getElementById('searchBox');
const searchResults=document.getElementById('search-results');
const resultsPanel=document.getElementById('resultsPanel');
const searchClear=document.getElementById('searchClear');
const searchCount=document.getElementById('searchCount');
let focusIdx=-1;

function highlight(text,q){
  if(!q)return text;
  const re=new RegExp('('+q.replace(/[.*+?^${}()|[\]\\]/g,'\\$&')+')','gi');
  return text.replace(re,'<mark>$1</mark>');
}

function catColor(module){
  const map={Masters:'var(--accent)',Maintenance:'var(--accent3)',Design:'var(--accent2)',Manufacture:'var(--accent5)',Purchase:'var(--accent4)',Sales:'var(--accent3)',Services:'var(--accent)',Stock:'var(--accent2)',GSTR:'var(--accent4)',Finance:'var(--accent5)','Upload to Voucher':'var(--accent2)','Gen Trans':'var(--accent3)','Web Sales':'var(--accent)',Admin:'var(--accent4)'};
  return map[module]||'var(--text2)';
}

function doSearch(q){
  q=q.trim();
  if(!q){closeSearch();return;}
  var results=visibleMods().filter(function(m){
    return m.name.toLowerCase().includes(q.toLowerCase())||
      m.module.toLowerCase().includes(q.toLowerCase())||
      m.path.toLowerCase().includes(q.toLowerCase());
  });
  if(activeFilter!=='all')results=results.filter(function(m){return m.module===activeFilter});
  results=results.sort(function(a,b){return b.visits-a.visits}).slice(0,10);

  searchClear.style.display='flex';
  searchCount.style.display='block';
  searchCount.textContent=results.length+' found';
  searchResults.style.display='block';
  focusIdx=-1;

  if(results.length===0){
    resultsPanel.innerHTML='<div class="no-results"><i class="ti ti-search-off"></i>No pages found for "<strong>'+q+'</strong>"<br><span style="font-size:12px;margin-top:4px;display:block">Try a different keyword</span></div>';
    return;
  }
  resultsPanel.innerHTML='<div class="results-header"><span>'+results.length+' result'+(results.length>1?'s':'')+' for "<strong style="color:var(--text2)">'+q+'</strong>"</span><span>\u2191\u2193 to navigate \u00b7 Enter to open</span></div>'
    +results.map(function(m,i){
      return '<a class="result-item" data-idx="'+i+'" href="'+m.path+'" onclick="navigate(\''+m.path+'\',\''+m.name+'\');closeSearch();return false;">'
        +'<div class="result-icon" style="background:'+m.bg+';color:'+m.color+'"><i class="ti '+m.icon+'"></i></div>'
        +'<div class="result-text">'
        +'<div class="result-name">'+highlight(m.name,q)+'</div>'
        +'<div class="result-path">'+m.path+'</div>'
        +'</div>'
        +'<button type="button" class="result-fav '+(isFav(m.id)?'starred':'')+'" onclick="toggleFav('+m.id+',event)" title="'+(isFav(m.id)?'Remove favourite':'Add to favourites')+'">'
        +  '<i class="ti '+(isFav(m.id)?'ti-star-filled':'ti-star')+'"></i>'
        +'</button>'
        +'<span class="result-badge" style="background:'+m.bg+';color:'+m.color+'">'+m.module+'</span>'
        +'<i class="ti ti-arrow-right result-arrow"></i>'
        +'</a>';
    }).join('');
}

function closeSearch(){
  searchResults.style.display='none';
  focusIdx=-1;
}

searchBox.addEventListener('input',function(e){doSearch(e.target.value)});
searchBox.addEventListener('focus',function(){if(searchBox.value)doSearch(searchBox.value)});
searchClear.addEventListener('click',function(){
  searchBox.value='';
  searchClear.style.display='none';
  searchCount.style.display='none';
  closeSearch();
  searchBox.focus();
});

// keyboard nav
searchBox.addEventListener('keydown',function(e){
  const items=resultsPanel.querySelectorAll('.result-item');
  if(!items.length)return;
  if(e.key==='ArrowDown'){e.preventDefault();focusIdx=Math.min(focusIdx+1,items.length-1);updateFocus(items)}
  else if(e.key==='ArrowUp'){e.preventDefault();focusIdx=Math.max(focusIdx-1,0);updateFocus(items)}
  else if(e.key==='Enter'&&focusIdx>=0){e.preventDefault();items[focusIdx].click()}
  else if(e.key==='Escape'){closeSearch();searchBox.blur()}
});
function updateFocus(items){
  items.forEach(function(item,i){item.classList.toggle('focused',i===focusIdx)});
  if(focusIdx>=0)items[focusIdx].scrollIntoView({block:'nearest'});
}
document.addEventListener('click',function(e){if(!e.target.closest('.search-wrap'))closeSearch()});

// ── SHORTCUT FILTERS ─────────────────────────────────────────────
// Renders only the groups the current user actually has access to.
// Called after modules + allowedModuleIds are loaded in initPage().
function renderShortcuts() {
  var vm = visibleMods();

  // Collect unique groups from the user's visible modules
  var groupsInData = {};
  vm.forEach(function(m) {
    var grp = (m.module && m.module.trim()) ? m.module : 'Other';
    groupsInData[grp] = true;
  });

  // Sort: known GROUP_ORDER entries first, then A-Z
  var groups = Object.keys(groupsInData).sort(function(a, b) {
    var ia = GROUP_ORDER.indexOf(a), ib = GROUP_ORDER.indexOf(b);
    if (ia >= 0 && ib >= 0) return ia - ib;
    if (ia >= 0) return -1;
    if (ib >= 0) return  1;
    return a.localeCompare(b);
  });

  // Build pill HTML — "All" always first
  var html = '<span class="shortcut-pill active" data-filter="all">'
    + '<i class="ti ti-layout-grid"></i> All</span>';

  groups.forEach(function(grp) {
    var meta  = GROUP_META[grp] || { icon: 'ti-apps', color: 'var(--text2)' };
    // Shorten long display labels to keep the pill bar compact
    var label = grp === 'Upload to Voucher' ? 'Upload' : grp;
    html += '<span class="shortcut-pill" data-filter="' + grp + '">'
      + '<i class="ti ' + meta.icon + '"></i> ' + label
      + '</span>';
  });

  document.getElementById('shortcuts').innerHTML = html;
}

// Event delegation on the shortcuts container — works for dynamically rendered pills
document.getElementById('shortcuts').addEventListener('click', function(e) {
  var pill = e.target.closest('.shortcut-pill');
  if (!pill) return;
  document.querySelectorAll('.shortcut-pill').forEach(function(p){ p.classList.remove('active'); });
  pill.classList.add('active');
  activeFilter = pill.dataset.filter;
  renderAll(activeFilter);
  var allSection = document.getElementById('all-section');
  if (searchBox.value) doSearch(searchBox.value);
  if (activeFilter !== 'all' && allSection)
    allSection.scrollIntoView({ behavior: 'smooth', block: 'start' });
});

// ── TOAST ─────────────────────────────────────────────────────────
var toastTimer;
function showToast(msg,icon){
  icon=icon||'ti-check';
  const t=document.getElementById('toast');
  document.getElementById('toast-msg').textContent=msg;
  document.getElementById('toast-icon').className='ti '+icon;
  t.classList.add('show');
  clearTimeout(toastTimer);
  toastTimer=setTimeout(function(){t.classList.remove('show')},2500);
}

// ── CLOCK ─────────────────────────────────────────────────────────
function tick(){
  const d=new Date();
  document.getElementById('clock').textContent=
    d.toLocaleDateString('en-IN',{weekday:'short',day:'2-digit',month:'short'})+
    '  '+d.toLocaleTimeString('en-IN',{hour:'2-digit',minute:'2-digit'});
}
tick();setInterval(tick,1000);

// ── INIT ──────────────────────────────────────────────────────────
initPage();   // fetches allowed modules + favourites from DB, then renders all

// ── BACK TO TOP ───────────────────────────────────────────────────
var backToTopBtn = document.getElementById('backToTop');

// Show button after scrolling 300px down
window.addEventListener('scroll', function() {
  if (window.scrollY > 300) {
    backToTopBtn.classList.add('visible');
  } else {
    backToTopBtn.classList.remove('visible');
  }
});

// Smooth scroll to top
function scrollToTop() {
  window.scrollTo({ top: 0, behavior: 'smooth' });
}

// ── THEME TOGGLE (Light / Dark) ───────────────────────────────────
function applyTheme(mode) {
  var icon = document.getElementById('themeIcon');
  if (mode === 'light') {
    document.body.classList.add('light-mode');
    icon.className = 'ti ti-sun';
    document.getElementById('themeToggle').title = 'Switch to Dark Mode';
  } else {
    document.body.classList.remove('light-mode');
    icon.className = 'ti ti-moon';
    document.getElementById('themeToggle').title = 'Switch to Light Mode';
  }
}
function toggleTheme() {
  var isLight = document.body.classList.contains('light-mode');
  var next = isLight ? 'dark' : 'light';
  localStorage.setItem('psi-theme', next);
  applyTheme(next);
}
// Apply saved theme on load
(function(){
  var saved = localStorage.getItem('psi-theme') || 'dark';
  applyTheme(saved);
})();

// ── CROSS-TAB LOGOUT ──────────────────────────────────────────────
// When the user logs out from any other tab, Logout.aspx broadcasts a
// "logout" signal. This tab (the menu / Smart Navigation) closes itself
// if it can (it was script-opened by the login page), otherwise it
// redirects to the logout page so it never stays logged in.
(function(){
  var done = false;
  function doLogout(){
    if (done) return; done = true;
    try { window.close(); } catch (e) {}
    // A user-opened tab can't be closed by script — fall back to redirect.
    setTimeout(function(){ window.location.href = 'General/Logout.aspx'; }, 250);
  }
  try {
    if ('BroadcastChannel' in window) {
      var ch = new BroadcastChannel('psi-auth');
      ch.onmessage = function(e){ if (e.data === 'logout') doLogout(); };
    }
  } catch (e) {}
  // Fallback for browsers without BroadcastChannel: storage event.
  window.addEventListener('storage', function(e){
    if (e.key === 'psi-logout') doLogout();
  });
})();

</script>
<!-- ============ Astra Assistant (Phase 1: Help/FAQ + Report launcher) ============ -->
<style>
#psiChatFab{position:fixed;right:22px;bottom:22px;z-index:9998;width:152px;height:152px;border:none;border-radius:0;
  background:transparent;color:#fff;cursor:pointer;overflow:visible;
  box-shadow:none;font-size:24px;display:flex;align-items:center;justify-content:center;transition:transform .15s ease}
#psiChatFab img{width:100%;height:100%;object-fit:contain;display:block;margin:auto;filter:drop-shadow(0 6px 10px rgba(0,0,0,.28));animation:psiBotFloat 2.8s ease-in-out infinite;transform-origin:50% 60%;pointer-events:none}
@keyframes psiBotFloat{0%,100%{transform:translateY(0) rotate(0deg)}25%{transform:translateY(-5px) rotate(-3deg)}50%{transform:translateY(-7px) rotate(0deg)}75%{transform:translateY(-5px) rotate(3deg)}}
#psiChatFab:hover img{animation-duration:1.1s}
#psiChatFab:hover{transform:scale(1.06)}
#psiChatPanel{position:fixed;right:22px;bottom:88px;z-index:9999;width:360px;max-width:calc(100vw - 32px);height:520px;max-height:calc(100vh - 120px);
  display:none;flex-direction:column;background:var(--bg2,#0f1117);border:1px solid var(--border2,#ffffff18);border-radius:var(--radius,14px);
  overflow:hidden;box-shadow:0 20px 60px rgba(0,0,0,.5);font-family:'Sora',system-ui,sans-serif}
#psiChatPanel.open{display:flex}
#psiChatHead{padding:14px 16px;background:var(--bg3,#161820);border-bottom:1px solid var(--border,#ffffff0d);display:flex;align-items:center;gap:10px}
#psiChatHead .dot{width:9px;height:9px;border-radius:50%;background:var(--accent3,#34d399);box-shadow:0 0 8px var(--accent3,#34d399)}
#psiChatHead .ttl{color:var(--text,#e8eaf0);font-weight:600;font-size:14px;flex:1}
#psiChatHead .cls{background:none;border:none;color:var(--text2,#9399a6);cursor:pointer;font-size:20px;line-height:1;padding:2px 6px;border-radius:6px}
#psiChatHead .cls:hover{background:var(--bg4,#1e2030);color:var(--text,#e8eaf0)}
#psiChatHead .clr{background:none;border:1px solid var(--border2,#ffffff18);color:var(--text2,#9399a6);cursor:pointer;font-size:11px;line-height:1;padding:4px 9px;border-radius:6px}
#psiChatHead .clr:hover{background:var(--bg4,#1e2030);color:var(--text,#e8eaf0)}
#psiChatBody{flex:1;overflow-y:auto;padding:14px;display:flex;flex-direction:column;gap:10px}
.psiMsg{max-width:85%;padding:9px 12px;border-radius:12px;font-size:13px;line-height:1.5;white-space:pre-wrap;word-wrap:break-word}
.psiMsg.bot{align-self:flex-start;background:var(--bg4,#1e2030);color:var(--text,#e8eaf0);border:1px solid var(--border,#ffffff0d)}
.psiMsg.user{align-self:flex-end;background:linear-gradient(135deg,var(--accent,#4f8ef7),var(--accent2,#a78bfa));color:#fff}
.psiCard{align-self:flex-start;max-width:92%;background:var(--bg3,#161820);border:1px solid var(--border2,#ffffff18);border-radius:12px;padding:11px 13px;font-size:13px}
.psiCard .ct{color:var(--text,#e8eaf0);font-weight:600;margin-bottom:3px;display:flex;align-items:center;gap:6px}
.psiCard .cb{color:var(--text2,#9399a6);line-height:1.5;margin-bottom:8px;white-space:pre-line}
.psiCard .tag{font-size:10px;font-weight:600;padding:2px 7px;border-radius:20px;text-transform:uppercase;letter-spacing:.4px}
.psiCard .tag.faq{background:rgba(79,142,247,.15);color:var(--accent,#4f8ef7)}
.psiCard .tag.report{background:rgba(52,211,153,.15);color:var(--accent3,#34d399)}
.psiCard .tag.form{background:rgba(167,139,250,.15);color:var(--accent2,#a78bfa)}
.psiCard .tag.stock{background:rgba(251,146,60,.15);color:var(--accent5,#fb923c)}
.psiCard .tag.count{background:rgba(244,114,182,.15);color:var(--accent4,#f472b6)}
.psiCard .tag.ledger{background:rgba(52,211,153,.15);color:var(--accent3,#34d399)}
.psiCard a.go{display:inline-flex;align-items:center;gap:5px;text-decoration:none;font-weight:600;font-size:12px;
  color:#fff;background:linear-gradient(135deg,var(--accent,#4f8ef7),var(--accent2,#a78bfa));padding:6px 12px;border-radius:8px}
.psiCardActs{display:flex;flex-wrap:wrap;gap:6px;margin-top:8px}
.psiCard a.cardAct{text-decoration:none;font-size:11px;font-weight:600;color:var(--accent,#4f8ef7);
  background:var(--bg4,#1e2030);border:1px solid var(--border2,#ffffff18);border-radius:8px;padding:5px 10px}
.psiCard a.cardAct:hover{border-color:var(--accent,#4f8ef7);color:var(--text,#e8eaf0)}
#psiChatFoot{padding:10px;border-top:1px solid var(--border,#ffffff0d);display:flex;gap:8px;background:var(--bg2,#0f1117)}
#psiChatInput{flex:1;background:var(--bg4,#1e2030);border:1px solid var(--border2,#ffffff18);border-radius:10px;padding:9px 12px;
  color:var(--text,#e8eaf0);font-size:13px;font-family:inherit;outline:none}
#psiChatInput:focus{border-color:var(--accent,#4f8ef7)}
#psiChatSend{border:none;border-radius:10px;padding:0 14px;cursor:pointer;color:#fff;font-size:16px;
  background:linear-gradient(135deg,var(--accent,#4f8ef7),var(--accent2,#a78bfa))}
.psiChips{display:flex;flex-wrap:wrap;gap:6px;margin-top:2px}
.psiChip{font-size:11px;color:var(--text2,#9399a6);background:var(--bg4,#1e2030);border:1px solid var(--border2,#ffffff18);
  border-radius:20px;padding:5px 10px;cursor:pointer}
.psiChip:hover{color:var(--text,#e8eaf0);border-color:var(--accent,#4f8ef7)}
.psiHelp{display:flex;flex-direction:column;gap:7px;align-self:flex-start;max-width:97%;width:97%}
.psiHelpItem{display:block}
.psiHelpRow{display:flex;align-items:center;gap:11px;background:var(--bg3,#161820);border:1px solid var(--border2,#ffffff18);
  border-radius:11px;padding:9px 11px}
.psiHelpEx{display:flex;flex-wrap:wrap;gap:6px;padding:7px 2px 0 44px}
.psiHelpRow .ico{font-size:19px;flex:0 0 auto;width:22px;text-align:center}
.psiHelpRow .txt{flex:1 1 auto;min-width:0}
.psiHelpRow .tt{font-size:12.5px;font-weight:600;color:var(--text,#e8eaf0);line-height:1.25}
.psiHelpRow .ds{font-size:11px;color:var(--text2,#9399a6);line-height:1.3;white-space:normal}
.psiHelpRow .try{flex:0 0 auto;font-size:11px;font-weight:600;color:#fff;border:none;border-radius:20px;cursor:pointer;
  padding:5px 13px;background:linear-gradient(135deg,var(--accent,#4f8ef7),var(--accent2,#a78bfa))}
.psiHelpRow .try:hover{filter:brightness(1.08)}
.psiHelpRow .try:active{transform:scale(.96)}
.psiActs{display:flex;flex-wrap:wrap;gap:6px;margin-top:2px}
.psiAct{font-size:12px;font-weight:600;color:#fff;border:none;border-radius:8px;padding:7px 12px;cursor:pointer;
  background:linear-gradient(135deg,var(--accent,#4f8ef7),var(--accent2,#a78bfa))}
.psiAct.secondary{background:var(--bg4,#1e2030);color:var(--text,#e8eaf0);border:1px solid var(--border2,#ffffff18)}
.psiAct:hover{filter:brightness(1.08)}
#psiChatFab.pulse::after{content:"";position:absolute;inset:0;border-radius:50%;
  box-shadow:0 0 0 0 var(--glow,rgba(79,142,247,.5));animation:psiPulse 2s infinite}
@keyframes psiPulse{0%{box-shadow:0 0 0 0 rgba(79,142,247,.5)}70%{box-shadow:0 0 0 14px rgba(79,142,247,0)}100%{box-shadow:0 0 0 0 rgba(79,142,247,0)}}
#psiNudge{position:fixed;right:88px;bottom:30px;z-index:9998;display:none;align-items:center;gap:8px;
  background:var(--bg3,#161820);color:var(--text,#e8eaf0);border:1px solid var(--border2,#ffffff18);
  border-radius:22px;padding:9px 14px;font-family:'Sora',system-ui,sans-serif;font-size:13px;font-weight:500;
  box-shadow:0 8px 24px rgba(0,0,0,.45);cursor:pointer;white-space:nowrap;animation:psiNudgeIn .35s ease}
#psiNudge.show{display:flex}
#psiNudge b{color:var(--accent,#4f8ef7);font-weight:700}
#psiNudge .wave{animation:psiWave 1.6s ease-in-out infinite;transform-origin:70% 70%;display:inline-block}
#psiNudge::after{content:"";position:absolute;right:-6px;top:50%;margin-top:-6px;width:12px;height:12px;
  background:var(--bg3,#161820);border-right:1px solid var(--border2,#ffffff18);border-bottom:1px solid var(--border2,#ffffff18);transform:rotate(-45deg)}
#psiNudge .x{margin-left:2px;color:var(--text3,#555c6e);font-size:15px;line-height:1}
#psiNudge .x:hover{color:var(--text,#e8eaf0)}
@keyframes psiNudgeIn{from{opacity:0;transform:translateX(10px)}to{opacity:1;transform:translateX(0)}}
@keyframes psiWave{0%,60%,100%{transform:rotate(0)}15%{transform:rotate(16deg)}30%{transform:rotate(-8deg)}45%{transform:rotate(14deg)}}
</style>

<%--<div id="psiNudge" onclick="psiToggleChat()">
 <span class="wave">&#128075;</span><span>Ask <b>Mr.Perfect</b></span>
 <span class="x" title="Dismiss" onclick="event.stopPropagation();psiHideNudge(true)">&times;</span>
</div>--%>
<button id="psiChatFab" title="Ask <%= BotNameHtml %>" height="100" width="100" onclick="psiToggleChat()"><img  src="images/chatbot.gif" alt="<%= BotNameHtml %>"/></button>
<div id="psiChatPanel" role="dialog" aria-label="<%= BotNameHtml %> Assistant">
  <div id="psiChatHead">
    <span class="dot"></span><span class="ttl"><%= BotNameHtml %></span>
    <button class="clr" onclick="psiClearChat()" title="Clear chat" aria-label="Clear chat">Clear</button>
    <button class="cls" onclick="psiToggleChat()" aria-label="Close">&times;</button>
  </div>
  <div id="psiChatBody"></div>
  <div id="psiChatFoot">
    <input id="psiChatInput" type="text" placeholder="Ask how to do something, or a form / report name..." autocomplete="off"
           onkeydown="if(event.keyCode===13){psiSend();}else if(event.keyCode===27){psiEscape();}"/>
    <button id="psiChatSend" onclick="psiSend()" aria-label="Send">&#10148;</button>
  </div>
</div>

<script>
(function(){
  var started = false, nudgeDone = false, psiPending = null;
  window.psiHideNudge = function(dismiss){
    var n = document.getElementById('psiNudge');
    if (n) n.classList.remove('show');
    var fab = document.getElementById('psiChatFab');
    if (fab) fab.classList.remove('pulse');
    // Only hide for THIS page view (in-memory). It comes back on the next page load,
    // so users keep being reminded that Mr.Perfect is available.
    if (dismiss){ nudgeDone = true; }
  };
  function psiMaybeNudge(){
    if (nudgeDone) return;
    var p = document.getElementById('psiChatPanel');
    if (p && p.classList.contains('open')) return;
    var n = document.getElementById('psiNudge');
    if (n) n.classList.add('show');
  }
  setTimeout(psiMaybeNudge, 1800);
  setInterval(psiMaybeNudge, 30000);

  window.psiToggleChat = function(){
    var p = document.getElementById('psiChatPanel');
    var open = p.classList.toggle('open');
    if (open){
      psiHideNudge(true);
      if (!started){ started = true; psiGreet(); }
      document.getElementById('psiChatInput').focus();
    }
  };
  function psiGreet(){
      psiBot("Hi, I'm <%= BotNameJs %>! I can help you get around the software. Ask me things like:");
      psiChips(["Goto Purchase order", "Available Stock of 001", "Todays Purchase count", "Invoice", "B&L", "help"]);
  }
  window.psiClearChat = function(){
    var body = document.getElementById('psiChatBody');
    if (body) body.innerHTML = '';
    psiPending = null;
    psiGreet();                                  // back to a fresh greeting
    // Also clear any server-side command mode.
    try {
      fetch('WebService/ChatService.asmx/Ask', {
        method:'POST',
        headers:{'Content-Type':'application/json; charset=utf-8'},
        body: JSON.stringify({question:'reset'})
      });
    } catch(e) {}
  };
  function esc(s){ return (s==null?'':String(s)).replace(/[&<>"]/g,function(c){return {'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;'}[c];}); }
  function scrollDown(){ var b=document.getElementById('psiChatBody'); b.scrollTop=b.scrollHeight; }
  function psiBot(text){
    var b=document.getElementById('psiChatBody');
    var d=document.createElement('div'); d.className='psiMsg bot'; d.textContent=text; b.appendChild(d); scrollDown();
  }
  function psiUser(text){
    var b=document.getElementById('psiChatBody');
    var d=document.createElement('div'); d.className='psiMsg user'; d.textContent=text; b.appendChild(d); scrollDown();
  }
  function psiChips(items){
    var b=document.getElementById('psiChatBody');
    var wrap=document.createElement('div'); wrap.className='psiChips';
    items.forEach(function(t){
      var c=document.createElement('span'); c.className='psiChip'; c.textContent=t;
      c.onclick=function(){ wrap.remove(); document.getElementById('psiChatInput').value=t; psiSend(); };
      wrap.appendChild(c);
    });
    b.appendChild(wrap); scrollDown();
  }
  function psiActions(items){
    var b=document.getElementById('psiChatBody');
    var wrap=document.createElement('div'); wrap.className='psiActs';
    items.forEach(function(a){
      var btn=document.createElement('button');
      btn.className = (a.kind==='say') ? 'psiAct secondary' : 'psiAct';
      btn.textContent=a.label;
      btn.onclick=function(){
        wrap.remove();   // hide the other options once one is chosen
        if(a.kind==='open'){ if(a.query) psiBot(a.query); if(a.url) window.open(a.url,'_blank'); }
        else if(a.kind==='send'){ document.getElementById('psiChatInput').value=a.query; psiSend(); }
        else if(a.kind==='ask'){ psiBot('Enter the voucher no and press Enter.'); psiPending=a.query; document.getElementById('psiChatInput').focus(); }
        else if(a.kind==='say'){ psiBot(a.query); }
      };
      wrap.appendChild(btn);
    });
    b.appendChild(wrap); scrollDown();
  }
  function psiSuggestFollow(items, title, collapse){
    if(title) psiBot(title);
    var b=document.getElementById('psiChatBody');
    var wrap=document.createElement('div'); wrap.className='psiChips';
    function addChip(it){
      var c=document.createElement('span'); c.className='psiChip'; c.textContent=it.label;
      c.onclick=function(){ wrap.remove(); document.getElementById('psiChatInput').value=it.query; psiSend(); };
      wrap.appendChild(c);
    }
    // Show only the first `collapse` chips + a "More options" chip that reveals the rest.
    if (collapse && collapse > 0 && items.length > collapse){
      for (var i=0;i<collapse;i++){ addChip(items[i]); }
      var more=document.createElement('span'); more.className='psiChip';
      more.textContent='More options ('+(items.length-collapse)+')';
      more.style.fontWeight='600';
      more.onclick=function(){ more.remove(); for (var j=collapse;j<items.length;j++){ addChip(items[j]); } scrollDown(); };
      wrap.appendChild(more);
    } else {
      items.forEach(addChip);
    }
    b.appendChild(wrap); scrollDown();
  }
  function psiHelpRows(rows){
    var colors={form:'var(--accent2,#a78bfa)',count:'var(--accent,#4f8ef7)',num:'var(--accent4,#f472b6)',
      stock:'var(--accent5,#fb923c)',ledger:'var(--accent3,#34d399)',cash:'var(--accent3,#34d399)',
      pending:'var(--accent,#4f8ef7)','in':'var(--accent2,#a78bfa)',out:'var(--accent2,#a78bfa)',
      doc:'var(--accent4,#f472b6)',report:'var(--accent3,#34d399)'};
    var b=document.getElementById('psiChatBody');
    var wrap=document.createElement('div'); wrap.className='psiHelp';
    function runQuery(q){ document.getElementById('psiChatInput').value=q; psiSend(); }
    function activate(e){
      if(e && e.fill){                                    // fill-stub: drop the phrase in, cursor at end, no highlight
        var inp=document.getElementById('psiChatInput'); inp.value=e.fill; inp.focus();
        try{ inp.setSelectionRange(e.fill.length, e.fill.length); }catch(_){ }
        return;
      }
      runQuery((e && e.query) || '');
    }
    rows.forEach(function(r){
      var ex = r.examples || [];
      var item=document.createElement('div'); item.className='psiHelpItem';
      var row=document.createElement('div'); row.className='psiHelpRow';
      var i=document.createElement('i'); i.className='ico ti '+(r.icon||'ti-point');
      i.style.color=colors[r.color]||'var(--accent,#4f8ef7)'; i.setAttribute('aria-hidden','true');
      var tx=document.createElement('div'); tx.className='txt';
      var tt=document.createElement('div'); tt.className='tt'; tt.textContent=r.title||'';
      var ds=document.createElement('div'); ds.className='ds'; ds.textContent=r.desc||'';
      tx.appendChild(tt); tx.appendChild(ds);
      var multi = ex.length>1;
      var btn=document.createElement('button'); btn.className='try'; btn.type='button'; btn.textContent='Try';
      btn.setAttribute('aria-label',(multi?'Show commands for ':'Try: ')+(r.title||''));
      row.appendChild(i); row.appendChild(tx); row.appendChild(btn);
      item.appendChild(row);
      var exWrap=null;
      btn.onclick=function(){
        if(!multi){ activate(ex.length?ex[0]:{query:(r.query||'')}); return; }
        if(exWrap){ exWrap.remove(); exWrap=null; btn.textContent='Try'; return; }  // toggle off
        exWrap=document.createElement('div'); exWrap.className='psiHelpEx';
        ex.forEach(function(e){
          var c=document.createElement('span'); c.className='psiChip'; c.textContent=e.label;
          c.onclick=function(){ activate(e); };
          exWrap.appendChild(c);
        });
        item.appendChild(exWrap); btn.textContent='Hide';
        try{ exWrap.scrollIntoView({block:'nearest'}); }catch(_){ }   // reveal commands, don't jump to bottom
      };
      wrap.appendChild(item);
    });
    b.appendChild(wrap); scrollDown();
  }
  function psiCard(r){
    var b=document.getElementById('psiChatBody');
    var d=document.createElement('div'); d.className='psiCard';
    var tag;
    if (r.type==='report' || r.type==='report2') tag='<span class="tag report">Report</span>';
    else if (r.type==='form') tag='<span class="tag form">Form</span>';
    else if (r.type==='stock') tag='<span class="tag stock">Stock</span>';
    else if (r.type==='count') tag='<span class="tag count">Count</span>';
    else if (r.type==='ledger') tag='<span class="tag ledger">Ledger</span>';
    else tag='<span class="tag faq">How&nbsp;to</span>';
    var link = r.url ? '<a class="go" href="'+esc(r.url)+'" target="_blank" rel="noopener">'+esc(r.linkText||'Open')+' &rarr;</a>' : '';
    var acts = '';
    if (r.cardActions && r.cardActions.length){
      acts = '<div class="psiCardActs">';
      r.cardActions.forEach(function(a){ acts += '<a class="cardAct" href="'+esc(a.url)+'" target="_blank" rel="noopener">'+esc(a.label)+'</a>'; });
      acts += '</div>';
    }
    d.innerHTML = '<div class="ct">'+esc(r.title)+' '+tag+'</div><div class="cb">'+esc(r.answer)+'</div>'+link+acts;
    b.appendChild(d); scrollDown();
  }
    window.psiEscape = function () {
        var inp = document.getElementById('psiChatInput');
        if (inp.value && inp.value.trim().length) { inp.value = ''; return; }  // 1st Esc: clear typed text
        inp.value = 'exit'; psiSend();                                          // 2nd Esc: leave command mode
    };
    window.psiSend = function () {
    var inp=document.getElementById('psiChatInput');
    var q=(inp.value||'').trim();
    if(!q) return;
    psiUser(q); inp.value='';
    var sendText = q;
    if (psiPending){ sendText = psiPending + ' ' + q; psiPending = null; }
    psiBot('...');
    var thinking = document.querySelector('#psiChatBody .psiMsg.bot:last-child');
    fetch('WebService/ChatService.asmx/Ask',{
      method:'POST',
      headers:{'Content-Type':'application/json; charset=utf-8'},
      body:JSON.stringify({question:sendText})
    }).then(function(res){ return res.json(); })
      .then(function(data){
        var payload = JSON.parse(data.d);
        if(thinking) thinking.remove();
        if (payload.reset){
          var body=document.getElementById('psiChatBody');
          if(body) body.innerHTML='';
          psiPending=null;
          psiGreet();
          return;
        }
        psiBot(payload.reply);
        if (payload.autoOpen && payload.openUrl){
          var w = window.open(payload.openUrl, '_blank');
          if (!w){
            // Popup blocked - fall back to a clickable card.
            psiBot('Your browser blocked the pop-up. Click to open:');
            (payload.results||[]).forEach(psiCard);
          }
          return;
        }
        (payload.results||[]).forEach(psiCard);
        if (payload.helpRows && payload.helpRows.length){
          psiHelpRows(payload.helpRows);
        }
        if (payload.suggestions && payload.suggestions.length){
          psiSuggestFollow(payload.suggestions, payload.suggestTitle, payload.suggestCollapse);
        }
        if (payload.actions && payload.actions.length){
          psiActions(payload.actions);
        }
        if (payload.pending){
          psiPending = payload.pending;
          document.getElementById('psiChatInput').focus();
        }
        if (payload.footer){ psiBot(payload.footer); }
      }).catch(function(){
        if(thinking) thinking.textContent='Sorry, I could not reach the assistant service.';
      });
  };
})();
</script>
<!-- ============ /Astra Assistant ============ -->


</body>
</html>
