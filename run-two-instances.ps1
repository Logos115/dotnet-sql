param(
    [string]$Project = ".\src\SharedSqlSessionDemo.Web\SharedSqlSessionDemo.Web.csproj"
)

$projectPath = Resolve-Path $Project

Start-Process powershell -ArgumentList @(
    "-NoExit",
    "-Command",
    "`$env:InstanceName='Instance-A'; dotnet run --project `"$projectPath`" --urls `"http://localhost:5001`""
)

Start-Process powershell -ArgumentList @(
    "-NoExit",
    "-Command",
    "`$env:InstanceName='Instance-B'; dotnet run --project `"$projectPath`" --urls `"http://localhost:5002`""
)

Write-Host "Started Instance-A (5001) and Instance-B (5002)."
