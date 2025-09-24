@echo off
REM Script to run all four microservices in separate windows

start "ProductService" cmd /k "cd /d %~dp0ProductService && dotnet run"
start "OrderService" cmd /k "cd /d %~dp0OrderService && dotnet run"
start "CustomerService" cmd /k "cd /d %~dp0CustomerService && dotnet run"
start "NotificationService" cmd /k "cd /d %~dp0NotificationService && dotnet run"

echo All services are starting in new windows.
pause
