@echo off
chcp 65001 >nul
title YMH219 - Cok Dilli Sozluk ve Ceviri Uygulamasi
cd /d "%~dp0"

echo ============================================================
echo   YMH219 - Cok Dilli Sozluk ve Ceviri Uygulamasi (API)
echo ============================================================
echo.
echo [1/2] Proje derleniyor...
dotnet build --nologo
if errorlevel 1 (
    echo.
    echo [HATA] Proje derlenirken bir sorun olustu!
    echo Lutfen .NET 10 SDK kurulu oldugundan emin olun.
    pause
    exit /b 1
)

echo.
echo [2/2] Uygulama baslatiliyor...
start "" dotnet run --no-build
exit /b 0
