@echo off
chcp 65001 >nul
echo ========================================
echo   CSV 转 events.js 工具
echo ========================================
echo.

where node >nul 2>nul
if %errorlevel% neq 0 (
    echo [错误] 未找到 Node.js，请先安装：https://nodejs.org
    echo.
    pause
    exit /b 1
)

node "%~dp0csv2events.js"

if %errorlevel% equ 0 (
    echo.
    echo ========================================
    echo   转换成功！刷新浏览器即可看到新事件
    echo ========================================
) else (
    echo.
    echo [错误] 转换失败，请检查 event.csv 格式
)

echo.
pause
