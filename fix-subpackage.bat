@echo off
setlocal
cd /d "%~dp0tt-minigame"

if not exist game.json (
  echo [ERROR] game.json not found. Run this after a TTSDK build.
  pause
  exit /b 1
)

node -e "const fs=require('fs');const p='game.json';const j=JSON.parse(fs.readFileSync(p,'utf8'));const before=j.subpackages.map(s=>s.name).join(',');j.subpackages=j.subpackages.filter(s=>s.name!=='StreamingAssets');fs.writeFileSync(p,JSON.stringify(j,null,2));console.log('subpackages: '+before+' -> '+j.subpackages.map(s=>s.name).join(','));"
if errorlevel 1 (
  echo [ERROR] Failed to update game.json. Is Node.js installed?
  pause
  exit /b 1
)

if exist StreamingAssets rmdir /s /q StreamingAssets
if exist .dy-game-cache rmdir /s /q .dy-game-cache
if exist .dy-game-cache rmdir /s /q .dy-game-cache

echo.
echo Done. Recompile in Douyin DevTools.
pause
