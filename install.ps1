# Run in PowerShell as Administrator, from the folder you unzipped.
param([int]$Minutes = 2, [switch]$StayOnWhenCharging)
$admin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole('Administrator')
if (-not $admin) { Write-Host "Please run PowerShell as Administrator, then run this again."; exit 1 }
$dst = Join-Path $env:ProgramFiles 'FlipClock'
New-Item -ItemType Directory -Force $dst | Out-Null
Get-ChildItem $PSScriptRoot | Where-Object { $_.Name -ne 'install.ps1' } | Copy-Item -Destination $dst -Recurse -Force
Copy-Item "$dst\FlipClock.scr" "$env:WINDIR\System32\FlipClock.scr" -Force
$k = 'HKCU:\Control Panel\Desktop'
Set-ItemProperty $k SCRNSAVE.EXE "$env:WINDIR\System32\FlipClock.scr"
Set-ItemProperty $k ScreenSaveActive 1
Set-ItemProperty $k ScreenSaveTimeOut ($Minutes * 60)
Set-ItemProperty $k ScreenSaverIsSecure 0
if ($StayOnWhenCharging) { powercfg /change monitor-timeout-ac 0; powercfg /change standby-timeout-ac 0 }
rundll32.exe user32.dll,UpdatePerUserSystemParameters
Write-Host "Done. Flip Clock is now your screensaver and starts after $Minutes minute(s) idle."
