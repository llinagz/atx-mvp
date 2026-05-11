$env:NEXT_PUBLIC_API_BASE_URL = "http://127.0.0.1:5160/api"
$webDir = Resolve-Path (Join-Path $PSScriptRoot "..\apps\web")
Set-Location $webDir
cmd.exe /c "ping -t 127.0.0.1 | ""$((Get-Command node).Source)"" ""$webDir\node_modules\next\dist\bin\next"" dev --hostname 0.0.0.0 --port 3000"
