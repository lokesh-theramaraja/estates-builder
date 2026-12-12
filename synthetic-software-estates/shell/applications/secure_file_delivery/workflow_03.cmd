@echo off
setlocal
if "%~1"=="" exit /b 2
if not exist "%~1" exit /b 3
for %%F in ("%~1") do if %%~zF EQU 0 exit /b 4
echo Validated delivery payload for Secure File Delivery
exit /b 0
