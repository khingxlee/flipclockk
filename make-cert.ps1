# Run ONCE in PowerShell as Administrator. Creates your own signing certificate and trusts it on this PC.
$pw = Read-Host "Choose a password for the certificate (remember it)" -AsSecureString
$c = New-SelfSignedCertificate -Type CodeSigningCert -Subject "CN=Flip Clock" -CertStoreLocation Cert:\CurrentUser\My -KeyAlgorithm RSA -KeyLength 2048 -HashAlgorithm SHA256 -NotAfter (Get-Date).AddYears(5)
Export-PfxCertificate -Cert $c -FilePath "$PWD\FlipClock.pfx" -Password $pw | Out-Null
Export-Certificate -Cert $c -FilePath "$PWD\FlipClock.cer" | Out-Null
Import-Certificate -FilePath "$PWD\FlipClock.cer" -CertStoreLocation Cert:\LocalMachine\Root | Out-Null
Import-Certificate -FilePath "$PWD\FlipClock.cer" -CertStoreLocation Cert:\LocalMachine\TrustedPublisher | Out-Null
Set-Clipboard ([Convert]::ToBase64String([IO.File]::ReadAllBytes("$PWD\FlipClock.pfx")))
Write-Host "Certificate trusted on this PC. The text for SIGN_PFX_BASE64 is now on your clipboard."
Write-Host "Add it to GitHub as a secret named SIGN_PFX_BASE64, and your password as SIGN_PFX_PASSWORD."
Write-Host "Then delete FlipClock.pfx from this folder."
